using Microsoft.AspNetCore.Http.Features;
using Serilog;

ServiceCollectionExtensions.LoadDotEnv();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = AppConstants.MaxUploadRequestBytes);
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = AppConstants.MaxUploadRequestBytes);

var connectionString =
    builder.Configuration.GetConnectionString("Default")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string belum dikonfigurasi.");

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(connectionString));

builder.Services
    .AddControllers(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = ModelStateResponse.Create);

builder.Services
    .AddApplicationServices()
    .AddApiVersioningSetup()
    .AddJwtAuth(builder.Configuration)
    .AddClientCors(builder.Configuration)
    .AddSwaggerWithJwt();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("Client");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Diekspos agar proyek test dapat menjalankan host ini via WebApplicationFactory.
public partial class Program;

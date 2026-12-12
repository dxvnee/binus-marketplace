using Microsoft.AspNetCore.Http.Features;

ServiceCollectionExtensions.LoadDotEnv();

var builder = WebApplication.CreateBuilder(args);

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

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors("Client");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
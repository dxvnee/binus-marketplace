namespace BinusMarketplace.WebClient.Forms;

public class LoginForm
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";

    public void Sanitize() => Username = (Username ?? "").Trim();

    public FieldErrors Validate() => new FieldErrors()
        .Require(nameof(Username), Username, "Username")
        .Require(nameof(Password), Password, "Password");
}

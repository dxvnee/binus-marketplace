namespace BinusMarketplace.WebClient.Helpers;

public static class Routes
{
    public const string Home = "/";
    public const string Login = "/login";
    public const string Register = "/register";
    public const string CreateListing = "/listings/new";
    public const string Profile = "/profile";
    public const string ProductTemplate = "/products/{id:int}";
    public const string EditProductTemplate = "/products/{id:int}/edit";

    public static string Product(int id) => $"/products/{id}";
    public static string EditProduct(int id) => $"/products/{id}/edit";
}

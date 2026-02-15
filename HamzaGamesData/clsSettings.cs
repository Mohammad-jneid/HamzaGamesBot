using Microsoft.Extensions.Configuration;
namespace HamzaGamesData;

public class clsSettings
{
    private static IConfiguration _configuration;

     public static void Initialize(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public static string ConnectionString =>
         _configuration.GetConnectionString("DefaultConnection")
         ?? throw new InvalidOperationException("Could not find 'DefaultConnection' in appsettings.json");
}
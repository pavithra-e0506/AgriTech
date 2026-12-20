using Microsoft.Extensions.Configuration;

namespace AgriTechPlatform.App.Util
{
    public static class PropertyUtil
    {
        public static string GetConnectionString(string name = "AgriTechDB")
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            return configuration.GetConnectionString(name)
                ?? throw new InvalidOperationException($"Connection string '{name}' not found in appsettings.json.");
        }
    }
}
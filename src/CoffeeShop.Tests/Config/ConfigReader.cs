using Microsoft.Extensions.Configuration;

namespace CoffeeShop.Tests.Config
{
    public static class ConfigReader
    {
        public static TestSettings Settings { get; }

        static ConfigReader()
        {
            var basePath = AppContext.BaseDirectory;
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            Settings = new TestSettings();

            var baseUrl = configuration["TestSettings:BaseUrl"] ?? configuration["TestSettings__BaseUrl"] ?? configuration["BaseUrl"];
            if (!string.IsNullOrEmpty(baseUrl)) Settings.BaseUrl = baseUrl.TrimEnd('/');

            var browser = configuration["TestSettings:Browser"] ?? configuration["TestSettings__Browser"] ?? configuration["Browser"];
            if (!string.IsNullOrEmpty(browser)) Settings.Browser = browser;

            var timeout = configuration["TestSettings:TimeoutSeconds"] ?? configuration["TestSettings__TimeoutSeconds"] ?? configuration["TimeoutSeconds"];
            if (int.TryParse(timeout, out var timeoutVal)) Settings.TimeoutSeconds = timeoutVal;

            var headless = configuration["TestSettings:Headless"] ?? configuration["TestSettings__Headless"] ?? configuration["Headless"];
            if (bool.TryParse(headless, out var headlessVal)) Settings.Headless = headlessVal;

            var mgrEmail = configuration["Accounts:ManagerEmail"] ?? configuration["Accounts__ManagerEmail"];
            if (!string.IsNullOrEmpty(mgrEmail)) Settings.ManagerEmail = mgrEmail;

            var mgrPass = configuration["Accounts:ManagerPassword"] ?? configuration["Accounts__ManagerPassword"];
            if (!string.IsNullOrEmpty(mgrPass)) Settings.ManagerPassword = mgrPass;

            var staffEmail = configuration["Accounts:StaffEmail"] ?? configuration["Accounts__StaffEmail"];
            if (!string.IsNullOrEmpty(staffEmail)) Settings.StaffEmail = staffEmail;

            var staffPass = configuration["Accounts:StaffPassword"] ?? configuration["Accounts__StaffPassword"];
            if (!string.IsNullOrEmpty(staffPass)) Settings.StaffPassword = staffPass;
        }
    }
}

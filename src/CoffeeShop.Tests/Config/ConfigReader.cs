using CoffeeShop.Tests.Config;
using Microsoft.Extensions.Configuration;

namespace CoffeeShop.Tests.Config
{
    public static class ConfigReader
    {
        public static TestSettings Settings { get; }
        public static ReportSettings Report { get; }

        static ConfigReader()
        {
            var basePath = AppContext.BaseDirectory;
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();
            Settings = new TestSettings();
            configuration.GetSection("TestSettings").Bind(Settings);
            configuration.GetSection("Accounts").Bind(Settings);
            Report = new ReportSettings();
            configuration.GetSection("Report").Bind(Report);

            // Cho phép cấu hình cũ ở root hoặc biến môi trường phẳng.
            var baseUrl = configuration["BaseUrl"];
            if (!string.IsNullOrEmpty(baseUrl)) Settings.BaseUrl = baseUrl.TrimEnd('/');
            var browser = configuration["Browser"];
            if (!string.IsNullOrEmpty(browser)) Settings.Browser = browser;
            var timeout = configuration["TimeoutSeconds"];
            if (int.TryParse(timeout, out var timeoutVal)) Settings.TimeoutSeconds = timeoutVal;
            var headless = configuration["Headless"];
            if (bool.TryParse(headless, out var headlessVal)) Settings.Headless = headlessVal;
        }
    }
}

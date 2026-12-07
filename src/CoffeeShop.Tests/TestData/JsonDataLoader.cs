using System.Text.Json;

namespace CoffeeShop.Tests.TestData
{
    public static class JsonDataLoader
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static List<T> Load<T>(string fileName)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
            var jsonContent = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<T>>(jsonContent, Options) ?? new List<T>();
        }
    }
}

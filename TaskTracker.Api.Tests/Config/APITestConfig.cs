namespace TaskTracker.Api.Tests.Helpers
{
    public class APITestConfig
    {
        public string BaseURL { get; set; } = "";
        public int TimeOutMS { get; set; } = 30000;

        public static APITestConfig Load(string filePath)
        {
            var config = new APITestConfig();

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (line.TrimStart().StartsWith("#"))
                    continue;

                var parts = line.Split('=', 2);

                if (parts.Length != 2)
                    continue;

                var key = parts[0].Trim();
                var value = parts[1].Trim();

                if (key.Equals("baseUrl", StringComparison.OrdinalIgnoreCase))
                    config.BaseURL = value;

                if (key.Equals("timeoutMs", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(value, out var timeoutMs))
                    config.TimeOutMS = timeoutMs;
            }

            return config;

        }
    }
}
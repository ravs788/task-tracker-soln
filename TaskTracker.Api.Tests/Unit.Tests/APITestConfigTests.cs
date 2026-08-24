using TaskTracker.Api.Tests.Helpers;

namespace TaskTracker.Api.Tests.Unit.Tests
{
    public class APITestConfigTests : IDisposable
    {
        private readonly List<string> _tempFiles = new();

        public void Dispose()
        {
            foreach (var tempFile in _tempFiles)
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void Load_ReadsBaseUrl()
        {
            var filePath = CreatePropertiesFile("""
                baseUrl=http://localhost:5120
                """);

            var config = APITestConfig.Load(filePath);

            Assert.Equal("http://localhost:5120", config.BaseURL);
        }

        [Fact]
        public void Load_ReadsTimeoutMs()
        {
            var filePath = CreatePropertiesFile("""
                timeoutMs=10000
                """);

            var config = APITestConfig.Load(filePath);

            Assert.Equal(10000, config.TimeOutMS);
        }

        [Fact]
        public void Load_IgnoresBlankLinesAndComments()
        {
            var filePath = CreatePropertiesFile("""
                # API test settings

                baseUrl=http://localhost:5120

                # timeout for API calls
                timeoutMs=15000
                """);

            var config = APITestConfig.Load(filePath);

            Assert.Equal("http://localhost:5120", config.BaseURL);
            Assert.Equal(15000, config.TimeOutMS);
        }

        [Fact]
        public void Load_KeepsDefaultTimeout_WhenTimeoutMsIsInvalid()
        {
            var filePath = CreatePropertiesFile("""
                baseUrl=http://localhost:5120
                timeoutMs=not-a-number
                """);

            var config = APITestConfig.Load(filePath);

            Assert.Equal("http://localhost:5120", config.BaseURL);
            Assert.Equal(30000, config.TimeOutMS);
        }

        private string CreatePropertiesFile(string content)
        {
            var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.properties");

            File.WriteAllText(filePath, content);
            _tempFiles.Add(filePath);

            return filePath;
        }
    }
}

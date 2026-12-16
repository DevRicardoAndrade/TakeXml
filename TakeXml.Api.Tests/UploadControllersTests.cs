
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text;
using Xunit;

namespace TakeXml.Api.Tests
{
    public class UploadControllersTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;

        public UploadControllersTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task UploadReturnBadRequestWhenNotHaveFiles()
        {
            var response = await _client.PostAsync("/api/upload/xml", null);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UploadReturnOkWhenHaveFiles()
        {
            var xml = """
                <?xml version="1.0" encoding="UTF-8"?>
                <nfe></nfe>
                """;

            using var contentBody = new MultipartFormDataContent();
            using var fileContent = new StringContent(
                xml,
                Encoding.UTF8,
                "application/xml");

            contentBody.Add(fileContent, "files", "nfe.xml");

            var response = await _client.PostAsync(
                "/api/upload/xml",
                contentBody);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        public void Dispose()
        {
            _client.Dispose();
            _factory.Dispose();
        }
    }
}

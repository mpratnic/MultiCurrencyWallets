using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using MultiCurrencyWallets.Configuration;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Models.NBP;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using MultiCurrencyWallets.Services.Interfaces;
using System.Net;
using System.Text.Json;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class NbpImportServiceTests
    {
        private readonly Mock<IImportLogRepository> _importLogRepositoryMock;
        private readonly Mock<IBrokerService> _brokerServiceMock;
        private readonly Mock<ICurrencyRateService> _currencyRateServiceMock;
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
        private readonly Mock<IOptions<NbpApiOptions>> _nbpApiOptionsMock;
        private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private readonly NbpImportService _nbpImportService;

        public NbpImportServiceTests()
        {
            _importLogRepositoryMock = new Mock<IImportLogRepository>();
            _brokerServiceMock = new Mock<IBrokerService>();
            _currencyRateServiceMock = new Mock<ICurrencyRateService>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _nbpApiOptionsMock = new Mock<IOptions<NbpApiOptions>>();

            var nbpApiOptions = new NbpApiOptions
            {
                BaseUrl = "http://api.nbp.pl",
                ExchangeRatesTableBEndpoint = "/api/exchangerates/tables/B"
            };
            _nbpApiOptionsMock.Setup(x => x.Value).Returns(nbpApiOptions);

            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var client = new HttpClient(_httpMessageHandlerMock.Object);
            _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(client);

            _nbpImportService = new NbpImportService(
                _importLogRepositoryMock.Object,
                _brokerServiceMock.Object,
                _currencyRateServiceMock.Object,
                _httpClientFactoryMock.Object,
                _nbpApiOptionsMock.Object
            );
        }

        private void SetupSuccessfulHttpResponse(string content)
        {
            _httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(content)
                });
        }

        private void SetupFailedHttpResponse(HttpStatusCode statusCode)
        {
            _httpMessageHandlerMock
                .Protected().Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                ).ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = statusCode
                });
        }

        [Fact]
        public async Task ImportCurrentRates_ThrowsException_WhenNoBrokerFound()
        {
            // Arrange
            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync((Broker?)null);

            // Act
            var result = await _nbpImportService.ImportCurrentRatesAsync();

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("No broker configuration found", result.ErrorMessage);
            Assert.Equal(0, result.RecordsProcessed);
            _importLogRepositoryMock.Verify(r => r.AddAsync(It.Is<ImportLog>(
                log => !log.IsSuccess && log.ErrorMessage == "No broker configuration found"
            )), Times.Once);
        }

        [Fact]
        public async Task ImportCurrentRates_ThrowsException_WhenApiCallFails()
        {
            // Arrange
            var broker = new Broker { Id = Guid.NewGuid(), Name = "Test Broker", BaseCurrency = "PLN" };
            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);

            SetupFailedHttpResponse(HttpStatusCode.InternalServerError);

            // Act
            var result = await _nbpImportService.ImportCurrentRatesAsync();

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotNull(result.ErrorMessage);
            Assert.Equal(0, result.RecordsProcessed);
            _importLogRepositoryMock.Verify(r => r.AddAsync(It.Is<ImportLog>(
                log => !log.IsSuccess && log.ErrorMessage != null
            )), Times.Once);
        }

        [Fact]
        public async Task ImportCurrentRates_ProcessesRates_WhenApiCallSucceeds()
        {
            // Arrange
            var broker = new Broker { Id = Guid.NewGuid(), Name = "Test Broker", BaseCurrency = "PLN" };
            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);

            var nbpResponse = new[]
            {
                new NbpExchangeRate
                {
                    EffectiveDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    Rates = new List<NbpRate>
                    {
                        new NbpRate { Code = "USD", Rate = 3.75m },
                        new NbpRate { Code = "EUR", Rate = 4.30m }
                    }
                }
            };
            var jsonResponse = JsonSerializer.Serialize(nbpResponse);
            SetupSuccessfulHttpResponse(jsonResponse);

            _currencyRateServiceMock
                .Setup(s => s.UpdateRateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<DateTime>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _nbpImportService.ImportCurrentRatesAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.RecordsProcessed);
            Assert.Equal(2, result.RecordsSucceeded);
            Assert.Equal(0, result.RecordsFailed);
            Assert.Equal(jsonResponse, result.RawData);

            _currencyRateServiceMock.Verify(
                s => s.UpdateRateAsync("PLN", "USD", 3.75m, It.IsAny<DateTime>()),
                Times.Once
            );
            _currencyRateServiceMock.Verify(
                s => s.UpdateRateAsync("PLN", "EUR", 4.30m, It.IsAny<DateTime>()),
                Times.Once
            );
        }

        [Fact]
        public async Task ImportCurrentRates_HandlesPartialFailures()
        {
            // Arrange
            var broker = new Broker { Id = Guid.NewGuid(), Name = "Test Broker", BaseCurrency = "PLN" };
            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);

            var nbpResponse = new[]
            {
                new NbpExchangeRate
                {
                    EffectiveDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    Rates = new List<NbpRate>()
                    {
                        new NbpRate { Code = "USD", Rate = 3.75m },
                        new NbpRate { Code = "EUR", Rate = 4.30m }
                    }
                }
            };
            var jsonResponse = JsonSerializer.Serialize(nbpResponse);
            SetupSuccessfulHttpResponse(jsonResponse);

            _currencyRateServiceMock
                .Setup(s => s.UpdateRateAsync("PLN", "EUR", 4.30m, It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Test error"));

            // Act
            var result = await _nbpImportService.ImportCurrentRatesAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.RecordsProcessed);
            Assert.Equal(1, result.RecordsSucceeded);
            Assert.Equal(1, result.RecordsFailed);
        }
    }
}

using Moq;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using MultiCurrencyWallets.Services.Interfaces;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class CurrencyRateServiceTests
    {
        private readonly Mock<ICurrencyRateRepository> _currencyRateRepositoryMock;
        private readonly Mock<IBrokerService> _brokerServiceMock;
        private readonly CurrencyRateService _currencyRateService;

        public CurrencyRateServiceTests()
        {
            _currencyRateRepositoryMock = new Mock<ICurrencyRateRepository>();
            _brokerServiceMock = new Mock<IBrokerService>();
            _currencyRateService = new CurrencyRateService(
                _currencyRateRepositoryMock.Object,
                _brokerServiceMock.Object
            );
        }

        [Fact]
        public async Task GetExchangeRate_ReturnsSameRate_WhenSameCurrency()
        {
            // Act
            var result = await _currencyRateService.GetExchangeRateAsync("USD", "USD");

            // Assert
            Assert.Equal(1m, result);
        }

        [Fact]
        public async Task GetExchangeRate_ReturnsDirectRate_WhenExists()
        {
            // Arrange
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "EUR",
                Rate = 0.85m
            };

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("USD", "EUR"))
                .ReturnsAsync(rate);

            // Act
            var result = await _currencyRateService.GetExchangeRateAsync("USD", "EUR");

            // Assert
            Assert.Equal(0.85m, result);
        }

        [Fact]
        public async Task GetExchangeRate_ReturnsInverseRate_WhenExists()
        {
            // Arrange
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "EUR",
                TargetCurrency = "USD",
                Rate = 1.18m
            };

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("USD", "EUR"))
                .ReturnsAsync((CurrencyRate?)null);
            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("EUR", "USD"))
                .ReturnsAsync(rate);

            // Act
            var result = await _currencyRateService.GetExchangeRateAsync("USD", "EUR");

            // Assert
            Assert.Equal(1m / 1.18m, result);
        }

        [Fact]
        public async Task GetExchangeRate_CalculatesViaBaseCurrency_WhenNoDirectRate()
        {
            // Arrange
            var broker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Test Broker",
                BaseCurrency = "USD"
            };

            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);

            // EUR -> USD -> GBP
            var eurUsdRate = new CurrencyRate
            {
                BaseCurrency = "EUR",
                TargetCurrency = "USD",
                Rate = 1.18m
            };

            var usdGbpRate = new CurrencyRate
            {
                BaseCurrency = "USD",
                TargetCurrency = "GBP",
                Rate = 0.73m
            };

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("EUR", "USD"))
                .ReturnsAsync(eurUsdRate);
            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("USD", "GBP"))
                .ReturnsAsync(usdGbpRate);

            // Act
            var result = await _currencyRateService.GetExchangeRateAsync("EUR", "GBP");

            // Assert
            Assert.Equal(1.18m * 0.73m, result);
        }

        [Fact]
        public async Task GetExchangeRate_ThrowsException_WhenNoRateFound()
        {
            // Arrange
            var broker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Test Broker",
                BaseCurrency = "USD"
            };

            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync((CurrencyRate?)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _currencyRateService.GetExchangeRateAsync("GBP", "JPY")
            );
        }

        [Fact]
        public async Task ConvertAmount_CalculatesCorrectAmount()
        {
            // Arrange
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "EUR",
                Rate = 0.85m
            };

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("USD", "EUR"))
                .ReturnsAsync(rate);

            // Act
            var result = await _currencyRateService.ConvertAmountAsync(100m, "USD", "EUR");

            // Assert
            Assert.Equal(85.00m, result);
        }

        [Fact]
        public async Task UpdateRate_ThrowsException_WhenRateNotPositive()
        {
            // Arrange
            var date = DateTime.UtcNow;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _currencyRateService.UpdateRateAsync("USD", "EUR", 0m, date)
            );

            await Assert.ThrowsAsync<ArgumentException>(
                () => _currencyRateService.UpdateRateAsync("USD", "EUR", -1m, date)
            );
        }

        [Fact]
        public async Task UpdateRate_UpdatesExistingRate_WhenExists()
        {
            // Arrange
            var date = DateTime.UtcNow;
            var existingRate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "EUR",
                Rate = 0.85m,
                EffectiveDate = date.AddDays(-1)
            };

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("USD", "EUR"))
                .ReturnsAsync(existingRate);

            // Act
            await _currencyRateService.UpdateRateAsync("USD", "EUR", 0.86m, date);

            // Assert
            _currencyRateRepositoryMock.Verify(r => r.UpdateAsync(It.Is<CurrencyRate>(
                cr => cr.Id == existingRate.Id && 
                      cr.Rate == 0.86m && 
                      cr.EffectiveDate == date
            )), Times.Once);
        }

        [Fact]
        public async Task UpdateRate_CreatesNewRate_WhenDoesNotExist()
        {
            // Arrange
            var date = DateTime.UtcNow;

            _currencyRateRepositoryMock.Setup(r => r.GetRateAsync("USD", "EUR"))
                .ReturnsAsync((CurrencyRate?)null);

            // Act
            await _currencyRateService.UpdateRateAsync("USD", "EUR", 0.85m, date);

            // Assert
            _currencyRateRepositoryMock.Verify(r => r.AddAsync(It.Is<CurrencyRate>(
                cr => cr.BaseCurrency == "USD" &&
                      cr.TargetCurrency == "EUR" &&
                      cr.Rate == 0.85m &&
                      cr.EffectiveDate == date
            )), Times.Once);
        }

        [Fact]
        public async Task GetAllRates_ReturnsAllRates()
        {
            // Arrange
            var rates = new[]
            {
                new CurrencyRate { BaseCurrency = "USD", TargetCurrency = "EUR", Rate = 0.85m },
                new CurrencyRate { BaseCurrency = "USD", TargetCurrency = "GBP", Rate = 0.73m }
            };

            _currencyRateRepositoryMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(rates);

            // Act
            var result = await _currencyRateService.GetAllRatesAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, r => r.TargetCurrency == "EUR" && r.Rate == 0.85m);
            Assert.Contains(result, r => r.TargetCurrency == "GBP" && r.Rate == 0.73m);
        }
    }
}

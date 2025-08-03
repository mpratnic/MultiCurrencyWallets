using Microsoft.AspNetCore.Mvc;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurrencyRatesController : ControllerBase
    {
        private readonly ICurrencyRateService _currencyRateService;
        private readonly INbpImportService _nbpImportService;

        public CurrencyRatesController(ICurrencyRateService currencyRateService, INbpImportService nbpImportService)
        {
            _currencyRateService = currencyRateService;
            _nbpImportService = nbpImportService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CurrencyRate>>> GetCurrencyRates()
        {
            var rates = await _currencyRateService.GetAllRatesAsync();
            return Ok(rates);
        }

        [HttpGet("{fromCurrency}/{toCurrency}")]
        public async Task<ActionResult<decimal>> GetExchangeRate(string fromCurrency, string toCurrency)
        {
            var rate = await _currencyRateService.GetExchangeRateAsync(fromCurrency, toCurrency);
            if (rate == 0)
            {
                return NotFound();
            }
            return Ok(rate);
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportRatesFromNbp()
        {
            var result = await _nbpImportService.ImportCurrentRatesAsync();
            if (!result.IsSuccess)
            {
                return BadRequest(result.ErrorMessage);
            }
            return Ok();
        }
    }
}

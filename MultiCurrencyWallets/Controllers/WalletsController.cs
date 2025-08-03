using Microsoft.AspNetCore.Mvc;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Controllers
{
    public class WalletOperationRequest
    {
        public required decimal Amount { get; set; }
        public required string Currency { get; set; }
    }

    public class ExchangeRequest
    {
        public required string FromCurrency { get; set; }
        public required string ToCurrency { get; set; }
        public required decimal Amount { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly IWalletService _walletService;
        private readonly IWalletCurrencyService _walletCurrencyService;

        public WalletsController(
            IWalletService walletService,
            IWalletCurrencyService walletCurrencyService)
        {
            _walletService = walletService;
            _walletCurrencyService = walletCurrencyService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Wallet>>> GetWallets()
        {
            var wallets = await _walletService.GetAllWalletsAsync();
            return Ok(wallets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Wallet>> GetWallet(Guid id)
        {
            var wallet = await _walletService.GetWalletByIdAsync(id);
            if (wallet == null)
            {
                return NotFound();
            }
            return Ok(wallet);
        }

        [HttpPost]
        public async Task<ActionResult<Wallet>> CreateWallet(Wallet wallet)
        {
            var createdWallet = await _walletService.CreateWalletAsync(wallet);
            return CreatedAtAction(nameof(GetWallet), new { id = createdWallet.Id }, createdWallet);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWallet(Guid id, Wallet wallet)
        {
            if (id != wallet.Id)
            {
                return BadRequest();
            }

            var result = await _walletService.UpdateWalletAsync(wallet);
            if (result is not null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWallet(Guid id)
        {
            var success = await _walletService.DeleteWalletAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("{id}/supply")]
        public async Task<IActionResult> SupplyWallet(Guid id, [FromBody] WalletOperationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _walletService.SupplyWalletAsync(id, request.Amount, request.Currency);
            return Ok();
        }

        [HttpPost("{id}/withdraw")]
        public async Task<IActionResult> WithdrawFromWallet(Guid id, [FromBody] WalletOperationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _walletService.WithdrawFromWalletAsync(id, request.Amount, request.Currency);
            return Ok();
        }

        [HttpPost("{id}/exchange")]
        public async Task<IActionResult> ExchangeCurrency(Guid id, [FromBody] ExchangeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _walletService.ExchangeCurrencyAsync(
                id,
                request.Amount,
                request.FromCurrency,
                request.ToCurrency);
            return Ok();
        }

        [HttpPost("{id}/currency")]
        public async Task<ActionResult<WalletCurrency>> AddWalletCurrency(Guid id, [FromBody] string currency)
        {
            var result = await _walletCurrencyService.AddWalletCurrencyAsync(id, currency);
            if (result == null)
            {
                return BadRequest("Failed to add currency to wallet");
            }
            return Ok(result);
        }

        [HttpGet("{id}/allcurrencies/{currency}")]
        public async Task<ActionResult<WalletCurrency>> GetWalletCurrency(Guid id, string currency)
        {
            var result = await _walletCurrencyService.GetWalletCurrencyAsync(id, currency);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("{id}/allcurrencies")]
        public async Task<ActionResult<IEnumerable<WalletCurrency>>> GetWalletCurrencies(Guid id)
        {
            var result = await _walletCurrencyService.GetWalletCurrenciesAsync(id);
            return Ok(result);
        }

        [HttpGet("currencies/{walletCurrencyId}/balance")]
        public async Task<ActionResult<decimal>> GetBalance(Guid walletCurrencyId)
        {
            var balance = await _walletCurrencyService.GetBalanceAsync(walletCurrencyId);
            return Ok(balance);
        }

        [HttpGet("currencies/{walletCurrencyId}/check-balance")]
        public async Task<ActionResult<bool>> CheckSufficientBalance(Guid walletCurrencyId, [FromQuery] decimal amount)
        {
            var hasSufficientBalance = await _walletCurrencyService.HasSufficientBalanceAsync(walletCurrencyId, amount);
            return Ok(hasSufficientBalance);
        }
    }
}

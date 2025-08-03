using Microsoft.AspNetCore.Mvc;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(Guid id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return Ok(transaction);
        }

        [HttpGet("wallet/{walletId}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetWalletTransactions(Guid walletId)
        {
            var transactions = await _transactionService.GetWalletTransactionsAsync(walletId);
            return Ok(transactions);
        }

        [HttpGet("wallet/{walletId}/currency/{currency}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetWalletCurrencyTransactions(Guid walletId, string currency)
        {
            var transactions = await _transactionService.GetWalletCurrencyTransactionsAsync(walletId, currency);
            return Ok(transactions);
        }
    }
}

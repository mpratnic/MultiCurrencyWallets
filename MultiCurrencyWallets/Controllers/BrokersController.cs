using Microsoft.AspNetCore.Mvc;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrokersController : ControllerBase
    {
        private readonly IBrokerService _brokerService;

        public BrokersController(IBrokerService brokerService)
        {
            _brokerService = brokerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Broker>>> GetBrokers()
        {
            var brokers = await _brokerService.GetAllBrokersAsync();
            return Ok(brokers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Broker>> GetBroker(Guid id)
        {
            var broker = await _brokerService.GetBrokerByIdAsync(id);
            if (broker == null)
            {
                return NotFound();
            }
            return Ok(broker);
        }

        [HttpGet("default")]
        public async Task<ActionResult<Broker>> GetDefaultBroker()
        {
            var broker = await _brokerService.GetDefaultBrokerAsync();
            if (broker == null)
            {
                return NotFound();
            }
            return Ok(broker);
        }


        [HttpPost]
        public async Task<ActionResult<Broker>> CreateBroker(Broker broker)
        {
            var createdBroker = await _brokerService.CreateBrokerAsync(broker);
            return CreatedAtAction(nameof(GetBroker), new { id = createdBroker.Id }, createdBroker);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBroker(Guid id, Broker broker)
        {
            if (id != broker.Id)
            {
                return BadRequest();
            }

            var success = await _brokerService.UpdateBrokerAsync(broker);
            if (success is null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBroker(Guid id)
        {
            var success = await _brokerService.DeleteBrokerAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

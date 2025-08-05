using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpeningApiController : ControllerBase
    {
        private readonly IStockMovementService _stockMovementService;

        public OpeningApiController(IStockMovementService stockMovementService)
        {
            _stockMovementService = stockMovementService;
        }

        // GET: api/openingapi?invoiceNumber=OPN-00123
        [HttpGet]
        public async Task<IActionResult> GetOpeningItem([FromQuery] string invoiceNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(invoiceNumber))
                    return BadRequest(new { message = "Invoice number is required." });

                var item = await _stockMovementService.GetByInvoiceNo(invoiceNumber, MovementType.Opening);
                if (item == null)
                    return NotFound(new { message = "Opening stock not found." });
                

                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ApiStockAdjustmentController : Controller
{
    // GET
    private readonly IStockMovementService _stockMovementService;

    public ApiStockAdjustmentController(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAdjustmentItem([FromQuery] string invoiceNumber)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                return BadRequest(new { message = "Invoice number is required." });

            var item = await _stockMovementService.GetByInvoiceNo(invoiceNumber, MovementType.Adjustment);
            if (item == null)
                return NotFound(new { message = "Adjustment stock not found." });
                

            return Ok(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
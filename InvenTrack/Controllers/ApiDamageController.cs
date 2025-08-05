using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ApiDamageController : Controller
{
    // GET
    private readonly IStockMovementService _stockMovementService;

    public ApiDamageController(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDamageItem([FromQuery] string invoiceNumber)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                return BadRequest(new { message = "Invoice number is required." });

            var item = await _stockMovementService.GetByInvoiceNo(invoiceNumber, MovementType.Damage);
            if (item == null)
                return NotFound(new { message = "Damage stock not found." });
                

            return Ok(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ApiPurchaseController : Controller
{
    private readonly IStockMovementService _stockMovementService;

    public ApiPurchaseController(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    // GET
    [HttpGet]
    public async Task<IActionResult> GetItem([FromQuery] Guid id,MovementType type)
    {
        try
        {
            if (id == Guid.Empty || id == Guid.Parse("00000000-0000-0000-0000-000000000000"))
                return BadRequest(new { message = "Purchase Id is required." });

            var item = await _stockMovementService.GetByInvoiceNo(id, type);
            if (item == null)
                return NotFound(new { message = "Purchase not found." });
                

            return Ok(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
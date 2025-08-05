using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ApiSaleController : Controller
{
    private readonly IStockMovementService _stockMovementService;

    public ApiSaleController(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDamageItem([FromQuery] Guid id,MovementType type)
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
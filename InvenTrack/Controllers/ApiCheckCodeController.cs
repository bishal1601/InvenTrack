using Microsoft.AspNetCore.Mvc;

namespace InvenTrack.Controllers;

public class ApiCheckCodeController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}
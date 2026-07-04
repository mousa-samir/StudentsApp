using Microsoft.AspNetCore.Mvc;

namespace StudentsApp.Controllers;

public class HomeController : Controller
{
    [Route("Home/Error")]
    public IActionResult Error()
    {
        return View();
    }
}

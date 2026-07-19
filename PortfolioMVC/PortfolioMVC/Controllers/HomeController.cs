using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View(); // This will show your portfolio
    }

    [HttpPost]
    public IActionResult Contact(string Name, string Email, string Message)
    {
        ViewBag.Message = "Thank you for your message! I'll get back to you soon.";
        return View("Index"); // Return to portfolio with message
    }
}
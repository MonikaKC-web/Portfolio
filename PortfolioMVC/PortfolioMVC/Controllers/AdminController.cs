using Microsoft.AspNetCore.Mvc;
using PortfolioMVC.Data;
namespace PortfolioMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Messages()
        {
            var list = _db.Contacts.OrderByDescending(x => x.Id).ToList();
            return View(list);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewAdminTask.DAL;
using NewAdminTask.Models;

namespace NewAdminTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db=db;
        }
        public IActionResult Index()
        {
            List<Product> products = _db.Products
                .Include(p=>p.Category)
                .ToList();
            return View(products);
        }
    }
}

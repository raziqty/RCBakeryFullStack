using Microsoft.AspNetCore.Mvc;
using RCBakeryFullStack.Data;
using RCBakeryFullStack.Models;
using System.Diagnostics;

namespace RCBakeryFullStack.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitOrder(OrderRequest request)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Add(request);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Order received! We are reviewing your request and will send you a confirmation email shortly.";
                return RedirectToAction("Index");
            }
            return View("Index", request);
        }
    }
}
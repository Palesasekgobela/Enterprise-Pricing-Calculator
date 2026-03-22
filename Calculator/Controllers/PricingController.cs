using Microsoft.AspNetCore.Mvc;
using Calculator.Data;
using Calculator.Models;
using Calculator.Services;

namespace Calculator.Controllers
{
    public class PricingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PricingService _pricingService;

        public PricingController(ApplicationDbContext context, PricingService pricingService)
        {
            _context = context;
            _pricingService = pricingService;
        }

        // Show the calculator form
        public IActionResult Index()
        {
            return View();
        }

        // Handle calculation POST
        [HttpPost]
        public IActionResult Index(decimal subtotal)
        {
            if (subtotal <= 0)
            {
                ModelState.AddModelError("", "Subtotal must be greater than 0");
                return View();
            }

            var result = _pricingService.Calculate(subtotal);

            var transaction = new Transaction
            {
                Subtotal = subtotal,
                Discount = result.discount,
                VAT = result.vat,
                FinalTotal = result.total,
                Date = DateTime.Now
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            // Pass results to the view
            ViewBag.Discount = result.discount;
            ViewBag.VAT = result.vat;
            ViewBag.FinalTotal = result.total;

            return View();
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // simple stats
            ViewBag.TotalProducts   = await _context.Products.CountAsync();
            ViewBag.TotalOrders     = await _context.Orders.CountAsync();
            ViewBag.PendingOrders   = await _context.Orders.CountAsync(o => o.Status == "Placed");
            ViewBag.ProcessedOrders = await _context.Orders.CountAsync(o => o.Status == "PROCESSED");

            // latest orders
            var latestOrders = await _context.Orders
                .OrderByDescending(o => o.CreatedDate)
                .Take(5)
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .ToListAsync();

            return View(latestOrders); // Views/Admin/Dashboard.cshtml
        }
    }
}
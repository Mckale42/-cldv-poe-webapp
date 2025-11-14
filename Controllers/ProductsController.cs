using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication3.Controllers
{
    [Authorize] // require login by default for this controller
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 👇 Everyone (even guests) can view products
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        // later, when you add these, only Admin will be allowed:
        /*
        [Authorize(Roles = "Admin")]
        public IActionResult Create() { ... }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Product product) { ... }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id) { ... }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Product product) { ... }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id) { ... }
        */
    }
}
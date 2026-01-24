using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_1.Context;
using Simulation_1.ViewModel.ProductViewModels;
using System.Diagnostics;

namespace Simulation_1.Controllers
{
    [Authorize]
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Select(x => new ProductGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                CategoryName = x.Category.Name,
                Price = x.Price,
                Rating = x.Rating
            }).ToListAsync();

            return View(products);
        }



    }
}

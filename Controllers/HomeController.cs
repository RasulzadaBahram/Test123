using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Test.Models;
using Test.Data;
using Microsoft.EntityFrameworkCore;
using Test.ViewModel;

namespace Test.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context=context;
        }


        public async Task<IActionResult> Index()
        {
            var products= await _context.Products.ToListAsync();
            var sliders = await _context.Sliders.ToListAsync();
            HomeVM homeVM = new HomeVM
            {
                Products = products,
                Sliders = sliders,
            };
            return View();
        }



    }
}

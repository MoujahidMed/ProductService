using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers;

public class HomeController : Controller
{
    private readonly ProductDbContext _context;

    public HomeController(ProductDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.ToListAsync();
        return View(products);
    }
    public IActionResult Cart()
    {
        return View();
    }
    public IActionResult Create()
    {
        return View();
    }
}
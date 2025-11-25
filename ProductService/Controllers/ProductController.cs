using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductDbContext _context;

    public ProductController(ProductDbContext context)
    {
        _context = context;
    }

    // GET: api/product
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    // GET: api/product/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        return product;
    }

    // POST: api/product
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
    {
        try
        {
            // Sécurité : On force l'ID à 0 pour être sûr que la BDD en génère un nouveau
            product.Id = 0;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
            // Log l'erreur dans la console Docker
            Console.WriteLine($"Erreur création produit : {ex.Message}");
            if (ex.InnerException != null) Console.WriteLine($"Détail : {ex.InnerException.Message}");

            // Renvoie l'erreur au format texte pour l'afficher dans l'alerte JS
            return StatusCode(500, $"Erreur serveur : {ex.Message} {(ex.InnerException != null ? " / " + ex.InnerException.Message : "")}");
        }
    }
}
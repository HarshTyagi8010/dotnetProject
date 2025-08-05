using Microsoft.AspNetCore.Mvc;
using DotNetStarterApi.Data;
using DotNetStarterApi.Models;

namespace DotNetStarterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() =>
        Ok(_context.Products.ToList());

    [HttpPost]
public IActionResult Create([FromBody] Product product)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    _context.Products.Add(product);
    _context.SaveChanges();
    return Ok(product);
}



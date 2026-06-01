using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Data;
using ProductCatalogAPI.DTOs;
using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Dependency Injection-এর মাধ্যমে ডাটাবেজ কন্টেক্সট নিয়ে আসা
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ১. GET: api/products (সব প্রোডাক্ট একসাথে দেখার জন্য)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts()
        {
            var products = await _context.Products.ToListAsync();

            // আসল প্রোডাক্ট মডেলকে Response DTO-তে কনভার্ট করা
            var response = products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock
            });

            return Ok(response);
        }

        // ২. POST: api/products (নতুন প্রোডাক্ট যোগ করার জন্য)
        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct(ProductCreateDto inputDto)
        {
            // Create DTO থেকে ডাটা নিয়ে আসল ডাটাবেজ মডেল (Product) তৈরি করা
            var product = new Product
            {
                Name = inputDto.Name,
                Description = inputDto.Description,
                Price = inputDto.Price,
                Stock = inputDto.Stock
            };

            // ডাটাবেজে সেভ করা
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // সেভ হওয়া প্রোডাক্টের ডাটা Response DTO আকারে ক্লায়েন্টকে ফেরত পাঠানো
            var responseDto = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock
            };

            return Ok(responseDto);
        }
    }
}
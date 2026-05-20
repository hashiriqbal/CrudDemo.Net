using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudDemo.Data;
using CrudDemo.Models;


namespace CrudDemo.Controllers{
    [ApiController]
    [Route("api/[controller]")]

    public class TaskController:Controller{


        public readonly ApplicationDbContext _context;

        public TaskController(ApplicationDbContext context){
            _context=context;
        }


        




        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> Get(){
            return await _context.Products.Select(p=> new ProductDto{
                Id=p.Id,
                Price=p.Price
            }).ToListAsync();
        }


        [HttpPost]
        public async Task<ActionResult<Product>> Post(Product products){

            _context.Products.Add(products);
            await _context.SaveChangesAsync();

            return products;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id, Product products){
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();
            return product;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, Product products){
           _context.Entry(products).State = EntityState.Modified;
           await _context.SaveChangesAsync(); 
           return NoContent();
        }


    }
    
}
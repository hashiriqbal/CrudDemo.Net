using CrudDemo.Data;
using CrudDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// using Dtos;

namespace CrudDemo.Controllers
{
    [ApiController] 
    [Route("api/[controller]")]
    public class ProductsApiController : ControllerBase
    {
       
        public readonly ApplicationDbContext _context;

        public ProductsApiController(ApplicationDbContext context)
        {
            _context = context;
        } 





  
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get(){
            return await _context.Products.ToListAsync();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id){

            var product= await _context.Products.FindAsync(id);
             if (product == null)
                return NotFound();

            return product;

        }

        [HttpPost]
        public async Task<ActionResult<Product>> Post(Product product){
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get),new{id=product.Id},product);

        }







        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Product product){
            if(id!=product.Id)
                return BadRequest();

            _context.Entry(product).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return NoContent();
          //  return createdAtAction(nameof(GET),new{id=products.id},product)

        }
        
        

      

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

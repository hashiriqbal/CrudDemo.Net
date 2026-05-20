using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudDemo.Data;
using CrudDemo.Models;
// using System.ComponentModel.DataAnnotations;

namespace CrudDemo.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase{
        public readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context){
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> Get()
        {
            return await _context.Employees.Include(e=> e.Product).Select(e=> new EmployeeDto{
                Id = e.Id,
                Name = e.Name,
                Age = e.Age,
                JobTitle = e.JobTitle,
                Salary = e.Salary,
                Password = e.Password,
                ProductId = e.Product.Id,
                ProductName = e.Product.Name
            }).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Post(Employee employees){

            _context.Employees.Add(employees);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get),new {id=employees.Id}, employees);
        }


    }




    // [ApiController]
    // [Route("api/[controller]")]
    // public class EmployeeController:ControllerBase{

    //     public readonly ApplicationDbContext _context;

    //     public EmployeeController(ApplicationDbContext context){
    //         _context=context;
    //     }

    //     [HttpGet]
    //     public async Task<ActionResult<IEnumerable<Employee>>> Get(){
    //         return await _context.Employees.ToListAsync();
    //     }


    //     [HttpPost]
    //     public async Task<ActionResult<Employee>> Post(Employee emplpoyees){

    //         _context.Employees.Add(emplpoyees);
    //         await _context.SaveChangesAsync();
    //         return CreatedAtAction(nameof(Get), new{id = emplpoyees.Id},employees);

    //     }


    // }






}

// dotnet ef migrations add Employee

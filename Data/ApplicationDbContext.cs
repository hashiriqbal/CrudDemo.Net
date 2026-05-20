using Microsoft.EntityFrameworkCore;
using CrudDemo.Models;

namespace CrudDemo.Data
{

    public class ApplicationDbContext:DbContext{
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options){

        }
        public DbSet<Product> Products {get;set;}
        public DbSet<Employee> Employees {get;set;}



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            //  modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        }


        //for multiple configuration files
        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     base.OnModelCreating(modelBuilder);

        //     modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        // }
    }


    
}
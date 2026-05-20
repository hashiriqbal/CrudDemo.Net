using System.ComponentModel.DataAnnotations;


namespace CrudDemo.Models;

public class Product
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public decimal Price { get; set; }


    public List<Employee>? Employees {get;set;} // mtlb product use kary ga employee ko
}
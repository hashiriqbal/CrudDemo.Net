using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudDemo.Data;
using System.ComponentModel.DataAnnotations;

namespace CrudDemo.Models;


public class Employee
{
    [Key]
    public int Id {get;set;}

    public string Name {get;set;}

    public int Age {get;set;}

    public string JobTitle {get;set;}

    public string Salary {get;set;}

    public string Password{get;set;}

    public int ProductId{get;set;}
            //type int    or is ka hoga coloum
    public Product? Product {get;set;} // mtlb employee use kary ga product ko

}
// dotnet ef migration add jo_bhii_table_hy_us_ka_name
// dotnet ef database update
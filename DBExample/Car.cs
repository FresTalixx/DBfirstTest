using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBExample;

public class Car
{
    //Id, Make, Model, Year, Color, InStock, Price
    public int Id { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public string Color { get; set; }
    public bool InStock { get; set; }
    public decimal Price { get; set; }
}



using DBExample;
using Microsoft.Data.SqlClient;

var connectionString = "Data Source=DESKTOP-P5LOGPJ\\MSSQLSERVER_2022;Initial Catalog=DBfirstTest;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Connect Timeout=60;Encrypt=True;Trust Server Certificate=True;Command Timeout=0";

var database = new Database(connectionString);

Console.WriteLine("Menu:");
Console.WriteLine("1. Get all cars");
Console.WriteLine("2. Get cars by color");
Console.WriteLine("3. Add new car");
Console.WriteLine("4. Update car");
Console.WriteLine("5. Delete car by id");

Console.WriteLine("Enter your choice:");

var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        var allCars = database.GetAllCars();
        foreach (var car in allCars)
        {
            Console.WriteLine($"{car.Id}: {car.Make} {car.Model} ({car.Year}) - {car.Color} - In Stock: {car.InStock} - Price: {car.Price}");
        }
        break;
    case "2":
        Console.WriteLine("Enter color:");
        var color = Console.ReadLine();
        var carsByColor = database.GetCarsByColor(color);
        foreach (var car in carsByColor)
        {
            Console.WriteLine($"{car.Id}: {car.Make} {car.Model} ({car.Year}) - {car.Color} - In Stock: {car.InStock} - Price: {car.Price}");
        }
        break;
    case "3":
        Console.WriteLine("Enter Make:");
        var make = Console.ReadLine();
        Console.WriteLine("Enter Model:");
        var model = Console.ReadLine();
        Console.WriteLine("Enter Year:");
        var year = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Color:");
        var newColor = Console.ReadLine();
        Console.WriteLine("Is it in stock? (true/false):");
        var inStock = bool.Parse(Console.ReadLine());
        Console.WriteLine("Enter Price:");
        var price = decimal.Parse(Console.ReadLine());

        var newCar = new Car
        {
            Make = make,
            Model = model,
            Year = year,
            Color = newColor,
            InStock = inStock,
            Price = price
        };

        database.AddCar(newCar);
        break;

    case "4":
        Console.WriteLine("Enter Id of the car to update:");
        var idToUpdate = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter new Make:");
        var newMake = Console.ReadLine();
        Console.WriteLine("Enter new Model:");
        var newModel = Console.ReadLine();
        Console.WriteLine("Enter new Year:");
        var newYear = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter new Color:");
        var updatedColor = Console.ReadLine();
        Console.WriteLine("Is it in stock? (true/false):");
        var updatedInStock = bool.Parse(Console.ReadLine());
        Console.WriteLine("Enter new Price:");
        var updatedPrice = decimal.Parse(Console.ReadLine());
        var updatedCar = new Car
        {
            Id = idToUpdate,
            Make = newMake,
            Model = newModel,
            Year = newYear,
            Color = updatedColor,
            InStock = updatedInStock,
            Price = updatedPrice
        };
        database.UpdateCar(updatedCar);
        break;

    
    case "5":
        Console.WriteLine("Enter Id of the car to delete:");
        var idToDelete = int.Parse(Console.ReadLine());
        database.DeleteCarById(idToDelete);
        break;


    default:
        Console.WriteLine("Invalid choice");
        break;
}




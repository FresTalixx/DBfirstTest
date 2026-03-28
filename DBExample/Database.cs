using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBExample;

public class Database
{
    private string _connectionString;
    public Database(string connectionString)
    {
        _connectionString = connectionString;
    }

    private Car MapReaderToCar(SqlDataReader reader)
    {
        return new Car
        {
            Id = reader.GetInt32(0), // або reader["Id"]
            Make = reader.GetString(1), // або reader["Make"]
            Model = reader.GetString(2), // або reader["Model"]
            Year = reader.GetInt32(3), // або reader["Year"]
            Color = reader.GetString(4), // або reader["Color"]
            InStock = reader.GetBoolean(5), // або reader["InStock"]
            Price = reader.GetDecimal(6) // або reader["Price"]
        };
    }


    public List<Car> GetAllCars()
    {
        var sql = "SELECT Id, Make, Model, Year, Color, InStock, Price FROM Cars";
        var cars = new List<Car>();
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var command = new SqlCommand(sql, connection);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    cars.Add(MapReaderToCar(reader));
                }
            }
        }
        return cars;
    }

    public void AddCar(Car car)
    {
        var sql = "INSERT INTO Cars (Make, Model, Year, Color, InStock, Price) VALUES (@make, @model, @year, @color, @instock, @price)";
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@make", car.Make);
            command.Parameters.AddWithValue("@model", car.Model);
            command.Parameters.AddWithValue("@year", car.Year);
            command.Parameters.AddWithValue("@color", car.Color);
            command.Parameters.AddWithValue("@instock", car.InStock);
            command.Parameters.AddWithValue("@price", car.Price);
            command.ExecuteNonQuery();
        }
    }


    public List<Car> GetCarsByColor(string color)
    {
        var cars = new List<Car>();

        var sql = "SELECT Id, Make, Model, Year, Color, InStock, Price FROM Cars WHERE Color=@color";
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@color", color);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    cars.Add(MapReaderToCar(reader));
                }
            }
        }
        return cars;
    }

    public void DeleteCarById(int carId)
    {
        var sql = "DELETE FROM Cars WHERE Id=@id";
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", carId);
            command.ExecuteNonQuery();
        }
    }

    public void UpdateCar(Car car)
    {
        var sql = "UPDATE Cars SET Make=@make, Model=@model, Year=@year, Color=@color, InStock=@instock, Price=@price WHERE Id=@id";
        
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            var command = new SqlCommand(sql,connection);

            command.Parameters.AddWithValue("@id", car.Id);
            command.Parameters.AddWithValue("@make", car.Make);
            command.Parameters.AddWithValue("@model", car.Model);
            command.Parameters.AddWithValue("@year", car.Year);
            command.Parameters.AddWithValue("@color", car.Color);
            command.Parameters.AddWithValue("@instock", car.InStock);
            command.Parameters.AddWithValue("@price", car.Price);

            command.ExecuteNonQuery();
        }

    }


}

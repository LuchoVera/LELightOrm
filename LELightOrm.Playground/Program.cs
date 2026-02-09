using LELightOrm.SqlServer;
using Microsoft.Data.SqlClient;

namespace LELightOrm.Playground
{
    class Program
    {
        const string ConnectionString = "Server=localhost,1433;Database=master;User Id=sa; Password=Hola123Mundo@;TrustServerCertificate=True;";
        static void Main(string[] args)
        {
            SetUpDatabase();

            RunOrmTest();



        }

        static void SetUpDatabase()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();

                    command.CommandText = @"
                        IF OBJECT_ID('Persons', 'U') IS NOT NULL
                            DROP TABLE Persons;
                        CREATE TABLE Persons(
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Name NVARCHAR(50) NOT NULL,
                            Salary DECIMAL(18,2) NOT NULL
                        );";
                    command.ExecuteNonQuery();
                    Console.WriteLine("Table 'Persons' created successfully");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating the table: {ex.Message}");
            }
        }

        static void RunOrmTest()
        {
            try
            {
                using (var db = new LConnection(ConnectionString))
                {
                    var p = new Person
                    {
                        Name = "Jhon",
                        Salary = 8000
                    };
                    Console.WriteLine($"Inserting Person: {p.Name}");
                    
                    db.Insert(p);

                    if(p.Id > 0)
                    {
                        Console.WriteLine($"{p.Name} Inserted");
                    }
                    Console.WriteLine($"{p.Name} will change his name to Alex and receive a raise.");
                    p.Name = "Alex";
                    p.Salary = 10000;

                    db.Update(p);

                    Console.WriteLine($"{p.Name} changed his name.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
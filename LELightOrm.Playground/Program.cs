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

        static void PrintList(List<Person> list)
        {
            Console.WriteLine($"Total Records: {list.Count}");
            foreach(var item in list)
            {
                Console.WriteLine($"ID: {item.Id} | Name: {item.Name} | Salary: {item.Salary}");
            }
        }
        
        static void RunOrmTest()
        {
            try
            {
                using (var db = new LConnection(ConnectionString))
                {
                    Console.WriteLine("Registering employees");
                    var employees = new List<Person>
                    {
                        new Person { Name = "Ana Garcia", Salary = 45000},
                        new Person { Name = "Aron Fuentes", Salary = 35000},
                        new Person { Name = "Juan Perez", Salary = 20000},
                        new Person { Name = "Esteban Villarroel", Salary = 2000}
                    };

                    foreach(var emp in employees)
                    {
                        db.Insert(emp);
                        Console.WriteLine($"Registered: {emp.Name}");
                    }
                    
                    Console.WriteLine();
                    Console.WriteLine("All registered employees:");
                    var currentStaff = db.GetAll<Person>();
                    PrintList(currentStaff);

                    int idToPromote = employees[0].Id;
                    Console.WriteLine();
                    Console.WriteLine($"Employee with id: {idToPromote} will be promoted");
                    
                    var employee = db.GetById<Person>(idToPromote);
                    if(employee != null)
                    {
                        Console.WriteLine($"Actual employee: Name: {employee.Name}, Salary: {employee.Salary} Anual Salary: {employee.AnualSalary}");

                        employee.Name += " (lead)";
                        employee.Salary += 5000;
                        
                        db.Update(employee);

                        var updatedEmployee = db.GetById<Person>(idToPromote);
                        Console.WriteLine($"Promoted employee. Name: {updatedEmployee.Name} Salary: {updatedEmployee.Salary} Anual Salary: {updatedEmployee.AnualSalary}");
                    }

                    var idFired = employees[3].Id;
                    Console.WriteLine();
                    Console.WriteLine($"Employee with ID: {idFired} will be fired");

                    var empToDelete = db.GetById<Person>(idFired);
                    if(empToDelete != null )
                    {
                        db.Delete(empToDelete);
                        Console.WriteLine($"The employee {empToDelete.Name} was fired.");
                    }
                    Console.WriteLine();
                    Console.WriteLine("FINAL EMPLOYEES");
                    var finalStaff = db.GetAll<Person>();
                    PrintList(finalStaff);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
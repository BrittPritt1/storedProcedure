using MySql.Data.MySqlClient;

public class storedProcedure
{
    public static void Main(string[] args)
    {
        string procedureCode = 
            @"DROP PROCEDURE IF EXISTS SetupTable;
            DROP TABLE IF EXISTS Employees;
            
            CREATE PROCEDURE `SetupTable` ()
            BEGIN
                CREATE TABLE IF NOT EXISTS Employees (
                EmployeeId INT AUTO_INCREMENT PRIMARY KEY,
                FirstName VARCHAR(50),
                LastName VARCHAR(50),
                Age INT,
                Gender ENUM('Male', 'Female', 'Other'),
                Department VARCHAR(50),
                Position VARCHAR(50),
                Salary DECIMAL(10,2)
                );

                INSERT INTO Employees (FirstName, LastName, Age, Gender, Department, Position, Salary) VALUES 
                ('John', 'Doe', 30, 'Male', 'IT', 'Software Engineer', 60000.00),
                ('Jane', 'Smith', 35, 'Female', 'HR', 'HR Manager', 70000.00),
                ('Alice', 'Johnson', 40, 'Female', 'Finance', 'Accountant', 55000.00),
                ('Bob', 'Jones', 45, 'Male', 'Marketing', 'Marketing Manager', 75000.00),
                ('Emily', 'Brown', 28, 'Female', 'Sales', 'Sales Representative', 50000.00);

                SELECT FirstName, LastName, Position, Salary FROM Employees ORDER BY Salary DESC LIMIT 3;
            END;";
            
        using(MySqlConnection connection = new MySqlConnection("server=localhost;user=root;password=Spot1234;database=procedures;"))
        {
            connection.Open();

            var cmd = new MySqlCommand(procedureCode, connection);
            cmd.ExecuteNonQuery();

            var callCmd = new MySqlCommand("CALL SetupTable();",connection);

            using(MySqlDataReader reader = callCmd.ExecuteReader())
            {
                Console.WriteLine("Name, Position, Salary");
                while (reader.Read())
                {
                    string firstName = reader.GetString("FirstName");
                    string lastName = reader.GetString("LastName");
                    string position = reader.GetString("Position");
                    float salary = reader.GetFloat("Salary");

                    Console.WriteLine($"{firstName} {lastName} {position} {salary}");
                }
            }
        }
    }
}

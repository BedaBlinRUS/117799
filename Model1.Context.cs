using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace RestaurantManagement
{
    public class RestaurantDbContext
    {
        private readonly string _connectionString;

        public RestaurantDbContext()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["RestaurantConnection"].ConnectionString;
        }

        // Метод для выполнения запросов с возвратом DataTable
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка выполнения запроса: {ex.Message}");
                }
            }

            return dataTable;
        }

        // Метод для выполнения команд без возврата данных
        public int ExecuteNonQuery(string commandText, SqlParameter[] parameters = null)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(commandText, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка выполнения команды: {ex.Message}");
                }
            }
        }

        // Метод для получения скалярного значения
        public object ExecuteScalar(string commandText, SqlParameter[] parameters = null)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(commandText, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    connection.Open();
                    return command.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка выполнения скалярного запроса: {ex.Message}");
                }
            }
        }

        // Пример метода для работы с сотрудниками
        public DataTable GetAllEmployees()
        {
            string query = "SELECT EmployeeID, LastName, FirstName, MiddleName, PhoneNumber, Position, Salary FROM Employees";
            return ExecuteQuery(query);
        }

        // Пример метода для добавления сотрудника
        public int AddEmployee(Employee employee)
        {
            string commandText = @"INSERT INTO Employees 
                                (LastName, FirstName, MiddleName, Address, PhoneNumber, Age, Position, HireDate, Salary) 
                                VALUES 
                                (@LastName, @FirstName, @MiddleName, @Address, @PhoneNumber, @Age, @Position, @HireDate, @Salary)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@LastName", employee.LastName),
                new SqlParameter("@FirstName", employee.FirstName),
                new SqlParameter("@MiddleName", employee.MiddleName ?? (object)DBNull.Value),
                new SqlParameter("@Address", employee.Address),
                new SqlParameter("@PhoneNumber", employee.PhoneNumber),
                new SqlParameter("@Age", employee.Age),
                new SqlParameter("@Position", employee.Position),
                new SqlParameter("@HireDate", DateTime.Now),
                new SqlParameter("@Salary", employee.Salary)
            };

            return ExecuteNonQuery(commandText, parameters);
        }
    }
}

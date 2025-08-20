using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace RestaurantManagement
{
    public class DbContext : IDisposable
    {
        private readonly SqlConnection _connection;

        public DbContext()
        {
            _connection = new SqlConnection(
                ConfigurationManager.ConnectionStrings["RestaurantConnection"].ConnectionString);
        }

        public void OpenConnection()
        {
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
        }

        public void CloseConnection()
        {
            if (_connection.State != ConnectionState.Closed)
                _connection.Close();
        }

        // Базовые CRUD-операции

        protected DataTable GetDataTable(string query, params SqlParameter[] parameters)
        {
            using (var command = new SqlCommand(query, _connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                var dataTable = new DataTable();
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
                return dataTable;
            }
        }

        protected int ExecuteNonQuery(string commandText, params SqlParameter[] parameters)
        {
            using (var command = new SqlCommand(commandText, _connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                return command.ExecuteNonQuery();
            }
        }

        protected object ExecuteScalar(string commandText, params SqlParameter[] parameters)
        {
            using (var command = new SqlCommand(commandText, _connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                return command.ExecuteScalar();
            }
        }

        // Специфичные методы для работы с сотрудниками

        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();
            var query = "SELECT * FROM Employees";

            try
            {
                OpenConnection();
                var dataTable = GetDataTable(query);

                foreach (DataRow row in dataTable.Rows)
                {
                    employees.Add(new Employee
                    {
                        EmployeeID = Convert.ToInt32(row["EmployeeID"]),
                        LastName = row["LastName"].ToString(),
                        FirstName = row["FirstName"].ToString(),
                        MiddleName = row["MiddleName"]?.ToString(),
                        Address = row["Address"].ToString(),
                        PhoneNumber = row["PhoneNumber"].ToString(),
                        Age = Convert.ToInt32(row["Age"]),
                        Position = row["Position"].ToString(),
                        HireDate = Convert.ToString(row["HireDate"]), // Убедитесь, что это DateTime
                        Salary = Convert.ToDecimal(row["Salary"])
                    });
                }
            }
            finally
            {
                CloseConnection();
            }

            return employees;
        }

        public int AddEmployee(Employee employee)
        {
            var commandText = @"
                INSERT INTO Employees 
                (LastName, FirstName, MiddleName, Address, PhoneNumber, Age, Position, HireDate, Salary) 
                VALUES 
                (@LastName, @FirstName, @MiddleName, @Address, @PhoneNumber, @Age, @Position, @HireDate, @Salary);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var parameters = new[]
            {
                new SqlParameter("@LastName", employee.LastName),
                new SqlParameter("@FirstName", employee.FirstName),
                new SqlParameter("@MiddleName", (object)employee.MiddleName ?? DBNull.Value),
                new SqlParameter("@Address", employee.Address),
                new SqlParameter("@PhoneNumber", employee.PhoneNumber),
                new SqlParameter("@Age", employee.Age),
                new SqlParameter("@Position", employee.Position),
                new SqlParameter("@HireDate", employee.HireDate), // Передаем DateTime
                new SqlParameter("@Salary", employee.Salary)
            };

            try
            {
                OpenConnection();
                return Convert.ToInt32(ExecuteScalar(commandText, parameters));
            }
            finally
            {
                CloseConnection();
            }
        }

        public void UpdateEmployee(Employee employee)
        {
            var commandText = @"
                UPDATE Employees SET 
                LastName = @LastName,
                FirstName = @FirstName,
                MiddleName = @MiddleName,
                Address = @Address,
                PhoneNumber = @PhoneNumber,
                Age = @Age,
                Position = @Position,
                Salary = @Salary
                WHERE EmployeeID = @EmployeeID";

            var parameters = new[]
            {
                new SqlParameter("@EmployeeID", employee.EmployeeID),
                new SqlParameter("@LastName", employee.LastName),
                new SqlParameter("@FirstName", employee.FirstName),
                new SqlParameter("@MiddleName", (object)employee.MiddleName ?? DBNull.Value),
                new SqlParameter("@Address", employee.Address),
                new SqlParameter("@PhoneNumber", employee.PhoneNumber),
                new SqlParameter("@Age", employee.Age),
                new SqlParameter("@Position", employee.Position),
                new SqlParameter("@Salary", employee.Salary)
            };

            try
            {
                OpenConnection();
                ExecuteNonQuery(commandText, parameters);
            }
            finally
            {
                CloseConnection();
            }
        }

        public void DeleteEmployee(int employeeId)
        {
            var commandText = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";

            try
            {
                OpenConnection();
                ExecuteNonQuery(commandText, new SqlParameter("@EmployeeID", employeeId));
            }
            finally
            {
                CloseConnection();
            }
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}

using restoran;
using System;
using System.Data;
using System.Windows;

namespace RestaurantManagement
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                string query = "SELECT EmployeeID, LastName, FirstName, MiddleName, PhoneNumber, Position, Salary FROM Employees";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                EmployeesDataGrid.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EmployeeEditDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string query = $"INSERT INTO Employees (LastName, FirstName, MiddleName, Address, PhoneNumber, Age, Position, HireDate, Salary) " +
                                  $"VALUES ('{dialog.Employee.LastName}', '{dialog.Employee.FirstName}', '{dialog.Employee.MiddleName}', " +
                                  $"'{dialog.Employee.Address}', '{dialog.Employee.PhoneNumber}', {dialog.Employee.Age}, " +
                                  $"'{dialog.Employee.Position}', '{DateTime.Now:yyyy-MM-dd}', {dialog.Employee.Salary})";

                    int result = DatabaseHelper.ExecuteNonQuery(query);
                    if (result > 0)
                    {
                        MessageBox.Show("Сотрудник успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadEmployees();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления сотрудника: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)EmployeesDataGrid.SelectedItem;
                Employee employee = new Employee
                {
                    EmployeeID = (int)row["EmployeeID"],
                    LastName = row["LastName"].ToString(),
                    FirstName = row["FirstName"].ToString(),
                    MiddleName = row["MiddleName"].ToString(),
                    PhoneNumber = row["PhoneNumber"].ToString(),
                    Position = row["Position"].ToString(),
                    Salary = (decimal)row["Salary"]
                };

                var dialog = new EmployeeEditDialog(employee);
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        string query = $"UPDATE Employees SET LastName = '{dialog.Employee.LastName}', " +
                                      $"FirstName = '{dialog.Employee.FirstName}', " +
                                      $"MiddleName = '{dialog.Employee.MiddleName}', " +
                                      $"PhoneNumber = '{dialog.Employee.PhoneNumber}', " +
                                      $"Position = '{dialog.Employee.Position}', " +
                                      $"Salary = {dialog.Employee.Salary} " +
                                      $"WHERE EmployeeID = {dialog.Employee.EmployeeID}";

                        int result = DatabaseHelper.ExecuteNonQuery(query);
                        if (result > 0)
                        {
                            MessageBox.Show("Данные сотрудника успешно обновлены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadEmployees();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка обновления данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)EmployeesDataGrid.SelectedItem;
                int employeeId = (int)row["EmployeeID"];
                string employeeName = $"{row["LastName"]} {row["FirstName"]}";

                if (MessageBox.Show($"Вы действительно хотите удалить сотрудника {employeeName}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        string query = $"DELETE FROM Employees WHERE EmployeeID = {employeeId}";
                        int result = DatabaseHelper.ExecuteNonQuery(query);
                        if (result > 0)
                        {
                            MessageBox.Show("Сотрудник успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadEmployees();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления сотрудника: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                try
                {
                    string query = $"SELECT EmployeeID, LastName, FirstName, MiddleName, PhoneNumber, Position, Salary FROM Employees " +
                                   $"WHERE LastName LIKE '%{searchText}%' OR FirstName LIKE '%{searchText}%' OR PhoneNumber LIKE '%{searchText}%'";
                    DataTable dt = DatabaseHelper.ExecuteQuery(query);
                    EmployeesDataGrid.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                LoadEmployees();
            }
        }
    }
}

using System.Windows;

namespace RestaurantManagement
{
    public partial class EmployeeEditDialog : Window
    {
        public Employee Employee { get; set; }

        public EmployeeEditDialog()
        {
            InitializeComponent();
            Employee = new Employee();
            DataContext = this;
        }

        public EmployeeEditDialog(Employee employee) : this()
        {
            Employee = employee;
            DataContext = this;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Employee.LastName) ||
                string.IsNullOrWhiteSpace(Employee.FirstName) ||
                string.IsNullOrWhiteSpace(Employee.PhoneNumber) ||
                string.IsNullOrWhiteSpace(Employee.Position))
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Телефон, Должность)",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true; // Закрывает окно и возвращает true
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // Закрывает окно и возвращает false
        }
    }
}

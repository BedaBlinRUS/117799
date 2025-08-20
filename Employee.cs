namespace RestaurantManagement
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }
        public string HireDate { get; set; }
        public decimal Salary { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}";
    }
}

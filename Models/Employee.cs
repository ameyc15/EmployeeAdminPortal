namespace EmployeeAdminPortal.Models
{
    public class Employee
    {
        public Guid EmployeeId { get; set; }
        public required string EmployeeName { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeePhone { get; set; }   
        public decimal EmployeeSalary { get; set; }

    }
}

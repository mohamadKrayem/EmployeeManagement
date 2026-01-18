namespace EmployeeManagement.Models
{
    public class AppOptions
    {
        public const string SectionName = "AppOptions";
        public string ApplicationName { get; set; } = "Employee Management System";
        public int MaxEmployees { get; set; } = 100;
        public bool EnableLogging { get; set; } = true;
    }
}
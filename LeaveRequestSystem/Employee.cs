namespace LeaveRequestSystem
{
    public class Employee : Person
    {
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Employee";

        public Employee(int id, string name, string password, string role = "Employee")
        {
            ID = id;
            Name = name;
            Password = password;
            Role = role;
        }
    }
}
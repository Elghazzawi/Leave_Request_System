namespace LeaveRequestSystem
{
    public class Employee : Person
    {
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Employee";
        public int LeaveBalance { get; set; } = 30;

        public Employee(int id, string name, string password, string role = "Employee", int leaveBalance = 30)
        {
            ID = id;
            Name = name;
            Password = password;
            Role = role;
            LeaveBalance = leaveBalance;
        }
    }
}
namespace Models
{
    public class Employee
    {
        public string Name { get; set; }
        public bool IsSuccessful { get; set; }
        public decimal Salary { get; internal set; }
        public Employee(string name, bool isSuccessful, decimal salary)
        {
            Name = name;
            IsSuccessful = isSuccessful;
            Salary = salary;
        }
    }
}

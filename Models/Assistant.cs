namespace Models
{
    public class Assistant : Manager
    {
        public void GetFeedBack(Employee employee)
        {
            if (employee.IsSuccessful)
            {
                GetPromotion(employee);
                Console.WriteLine($"{employee.Name} has been promoted. New Salary: {employee.Salary}");
            }
            else
            {
                Console.WriteLine($"{employee.Name} has not been promoted.");
            }
        }
    }
}

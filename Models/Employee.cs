namespace Models
{
    public class Employee
    {
        public string Name { get; set; }
        public bool IsSuccessfull { get; set; }

        public decimal Salary { get; internal set; }
    }
}

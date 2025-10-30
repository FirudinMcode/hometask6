using System;
using Models;

namespace hometask6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee
            {
                Name = "Firudin",
                IsSuccessfull = true
            };

            Assistant assistant = new Assistant();
            assistant.GetFeedBack(emp);

            Console.WriteLine($"{emp.Name} - Successful: {emp.IsSuccessfull} - Salary: {emp.Salary}");
        }
    }
}

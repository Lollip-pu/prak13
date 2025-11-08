using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace прак13
{
    class Employee
    {
        private string name;
        private string post;
        private double salary;
        private DateTime date;
        public string Name { get; set; }
        public string Post { get; set; }
        public double Salary { get; set; }
        public DateTime Date { get; set; }

        public Employee(string name, string post, double salary, DateTime date)
        {
            Name = name;
            Post = post;
            Salary = salary;
            Date = date;
        }


    }
    class Employee1 : Employee
    {
        public Employee1(string name, double salary, DateTime date)
        : base(name, "Сотрудник", salary, date)
        {
        }
        public void Info()
        {
            Console.WriteLine($"Имя: {Name}, должность: {Post}, зп: {Salary}, дата приема: {Date}");
        }
    }
    class Manager : Employee
    {
        public int Size { get; set; }
        public Manager(string name, double salary, DateTime date, int size) : base(name, "Менеджер", salary, date)
        {
            Size = size;
        }
        public void Info1() {
            Console.WriteLine($"Имя: {Name}, должность: {Post}, зп: {Salary}, дата приема: {Date}");
            Console.WriteLine($"{Name} проводит собрание с командой в размере {Size}"); }

    }
    class Developer : Employee
    {
        public string Language { get; set; }
        public Developer(string name, double salary, DateTime date, string language) : base(name, "Разработчик", salary, date)
        {
            Language = language;
        }
        public void Info2()
        {
            Console.WriteLine($"Имя: {Name}, должность: {Post}, зп: {Salary}, дата приема: {Date}");
            Console.WriteLine($"{Name} пишет код на {Language}"); }
    }
    class Director : Employee
    {
        public string Department { get; set; }
        public Director(string name, double salary, DateTime date, string department)
       : base(name, "Директор", salary, date)
        {
            Department = department;
        }
        public void Info3()
        {
            Console.WriteLine($"Имя: {Name}, должность: {Post}, зп: {Salary}, дата приема: {Date}");
            Console.WriteLine($"{Name} утверждает бюджет для отдела {Department}"); }

    }
 internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] employees = {
                new Employee1("Иван", 58086, new DateTime(2025, 1, 15)),
                new Manager("Анна", 85858, new DateTime(2025, 3, 10), 5),
                new Developer("Петр", 76000, new DateTime(2025, 6, 20), "C#"),
                new Director("Мария", 120000, new DateTime(2025, 2, 5), "IT")

            };
            foreach (var employee in employees)
            {
                Console.WriteLine($"{employee.Name} - {employee.Post}");
                if (employee is Manager manager)
                    manager.Info1();
                else if (employee is Developer developer)
                    developer.Info2();
                else if (employee is Director director)
                    director.Info3();
                else if (employee is Employee1 emp)
                    emp.Info();
            }
        }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    class Course
    {
        public string Name {  get; set; }
        public string Description { get; set; }
        public string Author {  get; set; }
        public double Price {  get; set; }
        public Course (string name, string description, string author, double price)
        {
            Name = name;
            Description = description;
            Author = author;    
            Price = price;
        }
        public void Info()
        {
            Console.WriteLine($"Название курса: {Name}, описание: {Description}, автор: {Author}, цена: {Price} руб.");
        }
    }
    class VideoCourse: Course
    {
    public int Quantity {  get; set; }
        public double Duration {  get; set; }
        public VideoCourse(string name, string description, string author, double price, int quantity, double duration) : base(name, description, author,price)
        {
            Quantity = quantity;
            Duration = duration;
        }
        public void Info() {
            base.Info();
            Console.WriteLine($"Количество видео: {Quantity}, общая длительность: {Duration} часов."); }
    }
    class TextCourse : Course
    {
        public int Сhapters {  get; set; }
        public int Volume {  get; set; }
        public TextCourse(string name, string description, string author, double price, int сhapters, int volume) : base(name, description, author, price)
        {
            Сhapters = сhapters;
            Volume = volume;
        }
        public void Info() { base.Info();
            Console.WriteLine($"Количество глав: {Сhapters}, объем текста: {Volume} символов"); }
    }
    class InteractiveCourse : Course
    {
        public int Exercises {  get; set; }
        public string Verification {  get; set; }
        public InteractiveCourse(string name, string description, string author, double price, int exercises, string verification) : base(name, description, author, price)
        {
            Exercises = exercises;
            Verification = verification;
        }
        public void Info() { base.Info();
            Console.WriteLine($"Количество упражнений: {Exercises}, система проверки - {Verification}"); }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var videoCourse = new VideoCourse("C# для новичков", "Основы программирования", "Я", 4999, 101, 10.30);
            var textCourse = new TextCourse("Алгоритмы и структуры данных", "Подробное руководство по алгоритмам","Я", 3500, 20, 200000 );
            var interactiveCourse = new InteractiveCourse("Веб- разработка", " Полный курс по созданию веб-приложений", "Я", 5380, 93, "Автоматическая проверка кода");
            Console.WriteLine("~Видеоурок~");
            videoCourse.Info();
            Console.WriteLine("~Текстовый курс~");
            textCourse.Info();
            Console.WriteLine("~Интерактивные курсы~");
            interactiveCourse.Info();

        }
    }
}

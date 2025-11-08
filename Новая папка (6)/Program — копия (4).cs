using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    class Animal
    {
        public string Type {  get; set; }
        public int Age {  get; set; }
        public string Habitat {  get; set; }
        public string Diet {  get; set; }
        public Animal(string type, int age, string habitat, string diet)
        {
            Type = type;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }
        public void Info()
        {
            Console.WriteLine($"Вид: {Type}, возраст: {Age} лет, среда обитания: {Habitat}, рацион: {Diet}");
        }
    }
    class Mammal: Animal
    {
        public string Fur {  get; set; }
        public int Pregnancy {  get; set; }
        public Mammal(string type, int age, string habitat, string diet, string fur, int pregnancy) : base(type, age, habitat, diet) {
        Fur = fur;
            Pregnancy = pregnancy;
        }
        public void Info() { base.Info();
            Console.WriteLine($"Тип меха: {Fur}, продолжительность беременности: {Pregnancy} месяца");
        }
    }
    class Bird : Animal
    {
        public int Wingspan {  get; set; }
        public string Nesting {  get; set; }
        public Bird(string type, int age, string habitat, string diet, int wingspan, string nesting): base(type, age, habitat, diet)
        {
            Wingspan = wingspan;
            Nesting = nesting;
        }
        public void Info() { base.Info();
            Console.WriteLine($"Размах крыльев: {Wingspan} см, тип гнездования: {Nesting}");
        }
    }
    class Reptile: Animal
    {
        public string Skin {  get; set; }
        public int Temp {  get; set; }
        public Reptile(string type, int age, string habitat, string diet, string skin, int temp) : base (type, age, habitat, diet)
        {
            Skin = skin;
            Temp = temp;
        }
        public void Info() { base.Info();Console.WriteLine($"Тип кожи: {Skin}, температура среды: {Temp}°C"); }
    }
    class Fish : Animal
    {
        public string Scales {  get; set; }
        public int Depth {  get; set; }
        public Fish(string type, int age, string habitat, string diet, string scales, int depth) : base(type, age, habitat, diet)
        {
            Scales = scales;
            Depth = depth;
        }
        public void Info() { base.Info();Console.WriteLine($"Тип чешуи: {Scales}, глубина обитания: {Depth} м"); }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            var mammal = new Mammal("Суматранский тигр", 15, "тропические леса", "обезьяны, птицы и рыба", "короткий, густой и жесткий", 3 );
            var bird = new Bird("Красный ара", 25, "тропические леса", "плоды, орехи, семена", 100, " дуплатели");
            var reptile = new Reptile("Зелёная игуана", 10 , " тропические леса", "листья, цветы, фрукты", "сухая и ороговевшая, покрытая чешуйками", 30 );
            var fish = new Fish("Рыба-наполеон", 30, "тропические воды", "моллюски, ракообразные, морскимие ежи", "ктеноидная чешуя", 60);
            Console.WriteLine("~Млекопитающие~");
            mammal.Info();
            Console.WriteLine("~Птица~");
            bird.Info();
            Console.WriteLine("~Рептилия~");
            reptile.Info();
            Console.WriteLine("~Рыба~");
            fish.Info();    
        }
    }
}

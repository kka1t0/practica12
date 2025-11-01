using practica12;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------- Задание 1 ---------");

            double add = Calculator.Add(8, 2);
            double sub = Calculator.Subtract(10, 6);
            double mult = Calculator.Multiply(6, 3);
            double div = Calculator.Divide(10, 2);
            Console.WriteLine($"8 + 2 = {add}\n10 - 6 = {sub}\n6 * 3 = {mult}\n10 : 2 = {div}");

            double div2 = Calculator.Divide(5, 0);
            Console.WriteLine($"5 : 0 = {div2}");

            Console.WriteLine();

            Console.WriteLine("--------- Задание 2 ---------");

            ProgramConfig.Info();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 3 ---------");

            ObjectCounter.Count();
            ObjectCounter obj1 = new ObjectCounter();
            ObjectCounter obj2 = new ObjectCounter();
            ObjectCounter obj3 = new ObjectCounter();
            ObjectCounter.Count();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 4 ---------");

            Book book = new Book("978-5-389-07435-4", "Гарри Поттер и философский камень", "Джоан Кэтлин Роулинг");
            book.BookInfo();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 5 ---------");

            Settings.FilePath();

            Console.WriteLine();

            Console.ReadKey();
        }
    }
}
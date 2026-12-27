using System;
using System.Text;
using CounterLibrary;

namespace CounterDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("Введіть дані лічильника a");
            Counter a = new Counter();
            try
            {
                a.Input();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Помилка: " + e.Message);
                a = new Counter(0, 10, 3, 2);
            }
            Console.WriteLine($"a = {a}");

            Console.WriteLine();
            Console.WriteLine("Додавання та віднімання числа");
            Counter c = new Counter(0, 10, 3, 2);
            Console.WriteLine($"c       = {c}");
            Console.WriteLine($"c + 4   = {c + 4}");
            Console.WriteLine($"1.5 + c = {1.5 + c}");
            Console.WriteLine($"c - 2   = {c - 2}");

            Console.WriteLine();
            Console.WriteLine("Операції ++ та --");
            c++;
            Console.WriteLine($"після c++: {c}");
            c--;
            Console.WriteLine($"після c--: {c}");

            Console.WriteLine();
            Console.WriteLine("Порівняння");
            Counter copy = new Counter(c);
            Counter big = c + 5;
            Console.WriteLine($"copy = {copy}");
            Console.WriteLine($"big  = {big}");
            Console.WriteLine($"c == copy: {c == copy}, c != copy: {c != copy}");
            Console.WriteLine($"c == big:  {c == big}, c != big:  {c != big}");
            Console.WriteLine($"c > big:   {c > big}, c < big:   {c < big}");

            Console.WriteLine();
            Console.WriteLine("Операції true та false (чи можна зробити ще крок)");
            while (c)
            {
                c++;
                Console.WriteLine($"крок зроблено: {c}");
            }
            Console.WriteLine(c ? "крок можливий" : "крок неможливий");

            Console.WriteLine();
            Console.WriteLine("Приведення типів");
            double number = c;
            Counter fromNumber = (Counter)42.5;
            Console.WriteLine($"неявне, Counter -> double: {number}");
            Console.WriteLine($"явне, double -> Counter:   {fromNumber}");

            Console.WriteLine();
            Console.WriteLine("Вихід за межі");
            try
            {
                c = c + 100;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("c + 100: " + e.Message);
            }

            Console.ReadKey();
        }
    }
}

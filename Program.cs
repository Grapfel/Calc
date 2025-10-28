using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Привет! Давай посчитаем?");
            Console.WriteLine("Введи первое число:");
            int first = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введи второе число:");
            int second = Convert.ToInt32(Console.ReadLine());
            int plus = first + second;
            int minus = first - second;
            int multiplay = first * second;
            double divide = first / second;
            Console.WriteLine($"Результаты");
            Console.WriteLine($"{first} + {second} = {plus}");
            Console.WriteLine($"{first} - {second} = {minus}");
            Console.WriteLine($"{first} * {second} = {multiplay}");
            Console.WriteLine($"{first} / {second} = {divide}");
            Console.ReadLine();
        }
    }
}

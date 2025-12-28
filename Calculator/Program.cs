using System;
using System.Formats.Asn1;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("Welcome! Wath math operation would like to perform?");
            Console.WriteLine("1 - Addition");
            Console.WriteLine("2 - Subtraction");
            Console.WriteLine("3 - Division");
            Console.WriteLine("4 - Multiplication");
            Console.WriteLine("5 - Exit");

            Console.WriteLine("-----------");
            Console.WriteLine("Choose an option: ");
            short ans = short.Parse(Console.ReadLine());

            switch (ans)
            {
                case 1: Addition(); break;
                case 2: Subtraction(); break;
                case 3: Division(); break;
                case 4: Multiplication(); break;
                case 5: Environment.Exit(0); ; break;
                default: Menu(); break;
            }

        }

        static void Addition()
        {
            Console.Clear();
            Console.WriteLine("First value: ");
            double a1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Second value: ");
            double a2 = double.Parse(Console.ReadLine());

            Console.WriteLine("---------");

            double aResult = a1 + a2;

            Console.WriteLine($"The result of the addition equals {aResult}");
            Console.ReadKey();
            Menu();
        }

        static void Subtraction()
        {
            Console.Clear();
            System.Console.WriteLine("First value: ");
            double s1 = double.Parse(Console.ReadLine());

            System.Console.WriteLine("Second value: ");
            double s2 = double.Parse(Console.ReadLine());

            System.Console.WriteLine("---------");

            double result = s1 - s2;

            System.Console.WriteLine($"The result of the subtraction equals {result}");
            Console.ReadKey();
            Menu();
        }

        static void Division()
        {
            Console.Clear();

            System.Console.WriteLine("First value of dividend: ");
            double d1 = double.Parse(Console.ReadLine());

            System.Console.WriteLine($"Second value to divide {d1} by: ");
            double d2 = double.Parse(Console.ReadLine());

            Console.WriteLine("---------");

            double result = d1 / d2;

            System.Console.WriteLine($"The result of the division equals {result}");
            Console.ReadKey();
            Menu();
        }

        static void Multiplication()
        {
            Console.Clear();

            System.Console.WriteLine("First value to multiply: ");
            double m1 = double.Parse(Console.ReadLine());

            System.Console.WriteLine($"Second value to multiply {m1} by: ");
            double m2 = double.Parse(Console.ReadLine());

            Console.WriteLine("---------");

            double result = m1 * m2;

            System.Console.WriteLine($"The result of the multiplication equals {result}");
            Console.ReadKey();
            Menu();

        }

    }

}


using System;
using System.IO;
using System.Runtime.Intrinsics.Arm;

namespace TextEditor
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
            System.Console.WriteLine("What would you like to do?");
            System.Console.WriteLine("1 - Open File");
            System.Console.WriteLine("2 - Create a new file");
            System.Console.WriteLine("0 - Exit");

            short option = short.Parse(Console.ReadLine());

            switch (option)
            {
                case 0: System.Environment.Exit(0); break;
                case 1: Open(); break;
                case 2: Edit(); break;
            }

            static void Open()
            {
                Console.Clear();
                System.Console.WriteLine("What's the path to the file you want to open?");
                string path = Console.ReadLine();

                using (var file = new StreamReader(path))
                {
                    string text = file.ReadToEnd();
                    System.Console.WriteLine(text);
                }
                System.Console.WriteLine("");
                Console.ReadLine();
                Menu();
            }


            static void Edit()
            {
                Console.Clear();
                System.Console.WriteLine("Input your text: (Press ESC to exit)");
                System.Console.WriteLine("----------------");
                string text = "";

                do
                {
                    text += Console.ReadLine();
                    text += Environment.NewLine;
                }
                while (Console.ReadKey().Key != ConsoleKey.Escape);
                Save(text);
            }

            static void Save(string text)
            {
                Console.Clear();
                System.Console.WriteLine("What's the path to save the file?");
                var path = Console.ReadLine();

                using (var file = new StreamWriter(path))
                {
                    file.Write(text);
                }

                System.Console.WriteLine($"File {path} saved successfully!");
                Console.ReadLine();
                Menu();
            }
        }

    }
}
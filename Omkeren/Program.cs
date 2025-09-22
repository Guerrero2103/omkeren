// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
using System;

namespace OmkerenApp
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("============================");
                Console.WriteLine("   String Omkeren - Menu");
                Console.WriteLine("============================");
                Console.WriteLine("1. For-loop");
                Console.WriteLine("2. While-loop");
                Console.WriteLine("3. Do-While-loop");
                Console.WriteLine("4. Recursie");
                Console.WriteLine("5. Afsluiten");
                Console.Write("Maak een keuze (1-5): ");

                string keuze = Console.ReadLine();

                if (keuze == "5")
                {
                    running = false;
                    Console.WriteLine("Programma afgesloten.");
                    break;
                }

                Console.Write("Geef een string in: ");
                string input = Console.ReadLine();

                switch (keuze)
                {
                    case "1":
                        Console.WriteLine("Omgekeerd (for-loop): " + ReverseWithFor(input));
                        break;
                    case "2":
                        Console.WriteLine("Omgekeerd (while-loop): " + ReverseWithWhile(input));
                        break;
                    case "3":
                        Console.WriteLine("Omgekeerd (do-while-loop): " + ReverseWithDoWhile(input));
                        break;
                    case "4":
                        Console.WriteLine("Omgekeerd (recursie): " + ReverseWithRecursion(input));
                        break;
                    default:
                        Console.WriteLine("Ongeldige keuze, probeer opnieuw.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static string ReverseWithFor(string s)
        {
            string result = "";
            for (int i = s.Length - 1; i >= 0; i--)
            {
                result += s[i];
            }
            return result;
        }

        static string ReverseWithWhile(string s)
        {
            string result = "";
            int i = s.Length - 1;
            while (i >= 0)
            {
                result += s[i];
                i--;
            }
            return result;
        }

        static string ReverseWithDoWhile(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            string result = "";
            int i = s.Length - 1;
            do
            {
                result += s[i];
                i--;
            } while (i >= 0);
            return result;
        }

        static string ReverseWithRecursion(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return ReverseWithRecursion(s.Substring(1)) + s[0];
        }
    }
}

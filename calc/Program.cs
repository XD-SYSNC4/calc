using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace calc
{
    class Program
    {

        static void Main(string[] args)
        {

            SaveTasks();
            while (true)
            {
                Console.Title = "Calculator";
                Console.Clear();
                RunCalc();

                Console.WriteLine();
                Console.WriteLine("Do you want to perform another calculation? (yes/no).");
                string another = Console.ReadLine().ToLower();

                if (another != "yes")
                {
                    Console.WriteLine();
                    Console.WriteLine("Exiting Calculator...");
                    break;
                }
            }
        }   

        static void RunCalc()
        {
            Console.WriteLine("Calculator");
            Console.WriteLine();

            int a = Derive("Enter first number: ");
            int b = Derive("Enter second number: ");

            Console.WriteLine("What would you like to do with these numbers? ");
            Console.WriteLine("(1) Add  (2) Subtract (3) Multiply");
            string pick = Console.ReadLine();
            int userPick = Convert.ToInt32(pick);

            Console.WriteLine();

            if (userPick == 1)
            {
                int result = Add(a, b);
                Console.WriteLine($"Sum: {result}");
            }
            else if (userPick == 2)
            {
                int result = Subtract(a, b);
                Console.WriteLine($"Subtraction: {result}");
            }
            else if (userPick == 3)
            {
                int result = Multiply(a, b);
                Console.WriteLine($"Multiplication: {result}");
            }

        }

        static int Add(int a, int b)
        {
            return a + b;
        }
        static int Multiply(int a, int b)
        {
            return a * b;
        }
        static int Subtract(int a, int b)
        {
            if(a > b)
            {
                return a - b;
            }
            else
            {
                return b - a;
            }
        }

        static int Derive(string message)
        {
            Console.Write(message);
            return Convert.ToInt32(Console.ReadLine());
        } 
        
        /*static void SaveTasks()
        {
            string text = "This is my first file";
            File.WriteAllText("calculator.txt", text );
        }*/
    }
}

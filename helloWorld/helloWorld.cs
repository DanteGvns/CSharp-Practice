//This is meant to be a simple Hello World program in C#
using System;

namespace helloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int number = 5;

            Console.WriteLine("Hello World!");
            Console.WriteLine("The number is " + number);

            for (int i = 0; i < 3; i++)
            {
                number++;
                Console.WriteLine("The Number is now " + number);
            }

        }
    }
}
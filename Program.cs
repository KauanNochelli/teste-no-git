using System;

namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("Hello World! How old are you?: ");
            int years = int.Parse(Console.ReadLine());
            if (years <= 17)
            {
            Console.WriteLine("You are so much young!");
            }
            else
            {
            Console.WriteLine("You are a old boy, haha!");
            }       
        }
    }
}
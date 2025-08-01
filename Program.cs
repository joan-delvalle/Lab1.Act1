using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Act1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is your First name? ");
            String firstName = Console.ReadLine();
            Console.WriteLine("What is your Last name? ");
            String lastName = Console.ReadLine();
            Console.WriteLine($"Your full name is: {firstName} {lastName}");
        }
    }
}

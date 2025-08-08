using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act4.Who_are_you.Really
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ask user to input name
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            //Ask user to input age
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            //Ask user to input height
            Console.Write("Enter your height: ");
            float height = float.Parse(Console.ReadLine());

            //Print name,age and height
            Console.WriteLine("Name:" + name + "," + "Age:" + age + "," + "Heght:" + height);

        }
    }
}

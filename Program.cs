using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String fname, lname, occupation, Nofchild;
            string education, gender;
            int age;
            float height;
            // Prompt the user for their name
            Console.WriteLine("Enter your first name: ");
            fname = Console.ReadLine();
            Console.WriteLine("Enter your last name: ");
            lname = Console.ReadLine();
            // Prompt the user for their age
            Console.WriteLine("Enter your age: ");
            age = Convert.ToInt32(Console.ReadLine());
            // Prompt the user for their height
            Console.WriteLine("Enter your height (in meters): ");
            height = Convert.ToSingle(Console.ReadLine());
            // Prompt the user for their occupation
            Console.WriteLine("Enter your occupation: ");
            occupation = Console.ReadLine();
            // Prompt the user for their number of children
            Console.WriteLine("Enter your number of children: ");
            Nofchild = Console.ReadLine();
            // Prompt the user for their education
            Console.WriteLine("Enter your education level: ");
            education = Console.ReadLine();
            // Prompt the user for their gender
            Console.WriteLine("Enter your gender: ");
            gender = Console.ReadLine();

            // Display the collected information
            Console.WriteLine("");
            Console.WriteLine("Here is the information you provided:");
            Console.WriteLine("Name: {0} {1}", fname, lname);
            Console.WriteLine("Age: {0}", age);
            Console.WriteLine("Height: {0} meters", height);
            Console.WriteLine("Occupation: {0}", occupation);
            Console.WriteLine("Number of Children: {0}", Nofchild);
            Console.WriteLine("Education Level: {0}", education);
            Console.WriteLine("Gender: {0}", gender);
            Console.ReadLine();
        }
    }
}

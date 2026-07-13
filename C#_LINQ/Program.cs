using System;
using System.Collections.Generic;
using System.Linq;

namespace C__LINQ
{
    // Task 3
    class Student
    {
        public string Name { get; set; }
        public string SecondName { get; set; }
        public string SchoolName { get; set; }

        private int _age;

        public int Age
        {
            get { return _age; }
            set
            {
                if (value >= 10 && value <= 70)
                    _age = value;
                else
                    throw new ArgumentException("False Age");
            }
        }

        public Student(string name, string secondName, string schoolName, int age)
        {
            Name = name;
            SecondName = secondName;
            SchoolName = schoolName;
            Age = age;
        }
    }


    internal class Program
    {
        static void PrintInt(IEnumerable<int> arr)
        {
            foreach (int i in arr)
                Console.Write(i + " ");

            Console.WriteLine();
        }


        static void PrintString(IEnumerable<string> arr)
        {
            foreach (string i in arr)
                Console.Write(i + " ");

            Console.WriteLine();
        }


        static void PrintStudent(IEnumerable<Student> arr)
        {
            foreach (Student item in arr)
            {
                Console.WriteLine(
                    $"Name: {item.Name}, Surname: {item.SecondName}, Age: {item.Age}, School: {item.SchoolName}");
            }

            Console.WriteLine();
        }


        static void Main(string[] args)
        {

            // TASK 1


            Console.WriteLine("TASK 1");

            int[] arrayInt = { 5, 34, 67, 12, 94, 42, 7, 14 };


            Console.Write("Enter value: ");
            int value = int.Parse(Console.ReadLine());


            Console.Write("Enter range start: ");
            int start = int.Parse(Console.ReadLine());


            Console.Write("Enter range end: ");
            int end = int.Parse(Console.ReadLine());


            IEnumerable<int> all =
                from i in arrayInt
                select i;


            IEnumerable<int> even =
                from i in arrayInt
                where i % 2 == 0
                select i;


            IEnumerable<int> odd =
                from i in arrayInt
                where i % 2 != 0
                select i;


            IEnumerable<int> bigger =
                from i in arrayInt
                where i > value
                select i;


            IEnumerable<int> range =
                from i in arrayInt
                where i >= start && i <= end
                select i;


            IEnumerable<int> seven =
                from i in arrayInt
                where i % 7 == 0
                orderby i ascending
                select i;


            IEnumerable<int> eight =
                from i in arrayInt
                where i % 8 == 0
                orderby i descending
                select i;



            PrintInt(all);
            PrintInt(even);
            PrintInt(odd);
            PrintInt(bigger);
            PrintInt(range);
            PrintInt(seven);
            PrintInt(eight);




            // TASK 2

            Console.WriteLine("\nTASK 2");


            string[] cities =
            {
                "London",
                "Berlin",
                "Paris",
                "Rome",
                "Madrid",
                "Vienna",
                "Amsterdam",
                "Prague",
                "Lisbon",
                "Athens",
                "Newark"
            };


            Console.Write("Enter length: ");
            int length = int.Parse(Console.ReadLine());



            IEnumerable<string> allCities =
                from i in cities
                select i;


            IEnumerable<string> sameLength =
                from i in cities
                where i.Length == length
                select i;


            IEnumerable<string> startA =
                from i in cities
                where i.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                select i;


            IEnumerable<string> endM =
                from i in cities
                where i.EndsWith("M", StringComparison.OrdinalIgnoreCase)
                select i;


            IEnumerable<string> startNendK =
                from i in cities
                where i.StartsWith("N", StringComparison.OrdinalIgnoreCase)
                &&
                i.EndsWith("K", StringComparison.OrdinalIgnoreCase)
                select i;


            IEnumerable<string> startNe =
                from i in cities
                where i.StartsWith("Ne", StringComparison.OrdinalIgnoreCase)
                orderby i descending
                select i;



            PrintString(allCities);
            PrintString(sameLength);
            PrintString(startA);
            PrintString(endM);
            PrintString(startNendK);
            PrintString(startNe);



            // TASK 3


            Console.WriteLine("\nTASK 3");


            Student[] students =
            {
                new Student("Alex", "Smith", "Berlin School", 16),
                new Student("John", "Brown", "Oxford", 19),
                new Student("Boris", "Miller", "MIT", 21),
                new Student("Anna", "Brown", "Oxford", 22)
            };



            IEnumerable<Student> allStudents =
                from i in students
                select i;


            IEnumerable<Student> Boris =
                from i in students
                where i.Name == "Boris"
                select i;


            IEnumerable<Student> Bro =
                from i in students
                where i.SecondName.StartsWith("Bro")
                select i;


            IEnumerable<Student> older19 =
                from i in students
                where i.Age > 19
                select i;


            IEnumerable<Student> age20_23 =
                from i in students
                where i.Age > 20 && i.Age < 23
                select i;


            IEnumerable<Student> MIT =
                from i in students
                where i.SchoolName == "MIT"
                select i;


            IEnumerable<Student> Oxford =
                from i in students
                where i.SchoolName == "Oxford" && i.Age > 18
                orderby i.Age descending
                select i;



            PrintStudent(allStudents);
            PrintStudent(Boris);
            PrintStudent(Bro);
            PrintStudent(older19);
            PrintStudent(age20_23);
            PrintStudent(MIT);
            PrintStudent(Oxford);




            // TASK 4
            Console.WriteLine("\nTASK 4");


            string[] words =
            {
                "Computer",
                "AI",
                "Programming",
                "CSharp",
                "LINQ"
            };


            IEnumerable<string> sortAscending =
                from i in words
                orderby i.Length ascending
                select i;


            IEnumerable<string> sortDescending =
                from i in words
                orderby i.Length descending
                select i;



            Console.WriteLine("Sort ascending:");
            PrintString(sortAscending);


            Console.WriteLine("Sort descending:");
            PrintString(sortDescending);


            Console.ReadKey();
        }
    }
}
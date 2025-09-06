using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.IO;

namespace StudentRecordSystem
{
    internal class Program
    {
        //TODO Diserialize the Json
        //TODO Add more students
        //TODO try-catch statement at User Input Module

        // Main Module
        static void Main(string[] args)
        {
            Student student = UserInput();

            var people = new List<Student> { student };

            string json = Json(people);

            Save(json, "students.json");
            Console.WriteLine("\nJSON Output:");
            Console.WriteLine(json);
        }

        //User Input Module
        static Student UserInput()
        {
            Console.Write("Enter Name: "); string name = Console.ReadLine();
            Console.Write("Enter Course: "); string course = Console.ReadLine();
            Console.Write("Enter Year: "); string year = Console.ReadLine();
            Console.Write("Enter Id: "); int id = int.Parse(Console.ReadLine());

            return new Student { StudentName = name, Course = course, Year = year, Id = id};

        }

        //Json Helpers
        static string Json(List<Student> people) => JsonConvert.SerializeObject(people, Formatting.Indented);
        static void Save(string json, string file) => File.WriteAllText(file, json);

        public class Student
        {
            public string? StudentName { get; set; }
            public string? Course { get; set; }
            public string? Year { get; set; }
            public int? Id { get; set; }
        }
    }
}

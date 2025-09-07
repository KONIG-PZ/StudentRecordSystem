using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.IO;

namespace StudentRecordSystem
{
    internal class Program
    {
        //TODO Add more students

        // Main Module
        static void Main(string[] args)
        {
            Student student = UserInput();

            var people = new List<Student> { student };

            string json = Json(people);

            Save(json, "students.json");

            var loadedPeople = Load("students.json");
            Display(loadedPeople);
        }

        //User Input Module
            static Student UserInput()
        {
            Console.Write("Enter Name: "); string name = Console.ReadLine();
            Console.Write("Enter Course: "); string course = Console.ReadLine();
            Console.Write("Enter Year: "); string year = Console.ReadLine(); 
            Console.Write("Enter Id: "); string id = Console.ReadLine();

            return new Student { StudentName = name, Course = course, Year = year, Id = id};
        }

        // Display deserialized objects
        static void Display(List<Student> people)
        {
            foreach (var student in people)
            {
                Console.WriteLine($"Name: {student.StudentName}, Course: {student.Course}, Year: {student.Year}, Id: {student.Id}");
            }
        }

        public class Student
        {
            public string? StudentName { get; set; }
            public string? Course { get; set; }
            public string? Year { get; set; }
            public string? Id { get; set; }
        }

                //Json Helpers
        static string Json(List<Student> people) => JsonConvert.SerializeObject(people, Formatting.Indented);
        static List<Student> Load(string file) => JsonConvert.DeserializeObject<List<Student>>(File.ReadAllText(file));
        static void Save(string json, string file) => File.WriteAllText(file, json);

    }
}

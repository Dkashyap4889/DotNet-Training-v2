using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Generics_FileIO_Exception_Assignment
{

    internal static class ErrorLogger
    {
        private static readonly string LogFilePath = "errorlog.txt";

        public static void Log(Exception ex)
        {
            try
            {
                using (var writer = new StreamWriter(LogFilePath, true, Encoding.UTF8))
                {
                    writer.WriteLine("=================================");
                    writer.WriteLine($"DateTime : {DateTime.Now}");
                    writer.WriteLine($"Type     : {ex.GetType().Name}");
                    writer.WriteLine($"Message  : {ex.Message}");
                    writer.WriteLine($"StackTrace:");
                    writer.WriteLine(ex.StackTrace);
                    writer.WriteLine();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }

    internal class GenericFileHandler<T>
    {
        private string FilePath { get; set; }
        List<T> Records;
        FileStream Fs = null;
        public GenericFileHandler(string FilePath)
        {
            this.FilePath = FilePath;
            CreateFile();
        }


        public void CreateFile()
        {
            // Handled FileNotFoundException without try-catch
            this.Fs = new FileStream(this.FilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        }

        public void AddToList(T ItemToAdd)
        {
            if(this.Records == null)
                this.Records = new List<T>();
            this.Records.Add(ItemToAdd);
        }

        public void WriteToFile()
        {
            foreach (T item in this.Records)
            {
                byte[] info = new UTF8Encoding(true).GetBytes(item.ToString() + Environment.NewLine);
                this.Fs.Write(info, 0, info.Length);
            }
        }

        public string ReadFile()
        {
            this.Fs.Flush();
            this.Fs.Seek(0, SeekOrigin.Begin);

            var sb = new StringBuilder();

            using (var reader = new StreamReader(this.Fs, Encoding.UTF8, true, 1024, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    sb.AppendLine(line);
                }
            }

            return sb.ToString();
        }

        public List<string> ReadAllLines()
        {
            this.Fs.Flush();
            this.Fs.Seek(0, SeekOrigin.Begin);

            var lines = new List<string>();

            using (var reader = new StreamReader(this.Fs, Encoding.UTF8, true, 1024, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            return lines;
        }

        public void OverwriteFile(IEnumerable<string> lines)
        {
            this.Fs.SetLength(0); // clear file
            this.Fs.Seek(0, SeekOrigin.Begin);

            foreach (var line in lines)
            {
                byte[] info = Encoding.UTF8.GetBytes(line + Environment.NewLine);
                this.Fs.Write(info, 0, info.Length);
            }
        }

    }

    class Student {
        private int Id { get; set; }
        private string Name { get; set; }
        private int Age { get; set; }
        private int Marks { get; set; }

        public Student(int id, string name, int age, int marks)
        {
            Id = id;
            Name = name;
            Age = age;
            Marks = marks;
        }

        public static Student ToStudent(string StudentDetails)
        {
            string[] split = StudentDetails.Split(',');
            int Id = int.Parse(split[0]);
            string Name = split[1];
            int Age = int.Parse(split[2]);
            int Marks = int.Parse(split[3]);
            return new Student(Id, Name, Age, Marks);
        }

        
        public override string ToString()
        {
            return $"{this.Id},{this.Name},{this.Age},{this.Marks}";
        }
    }

    class ConsoleApplication<T>
    {
        private readonly string typeName = typeof(T).Name;
        private int Selection;
        private readonly Func<string, T> parser;
        private readonly GenericFileHandler<T> FileHandler;

        public ConsoleApplication(GenericFileHandler<T> fileHandler, Func<string, T> parser)
        {
            this.FileHandler = fileHandler;
            this.parser = parser;
        }

        private void Menu(string exceptionMessage)
        {
            if (!string.IsNullOrEmpty(exceptionMessage))
            {
                Console.WriteLine(exceptionMessage);
            }

            Console.WriteLine($"1. Add {typeName}");
            Console.WriteLine($"2. View All {typeName}s");
            Console.WriteLine($"3. Search {typeName}");
            Console.WriteLine($"4. Update {typeName}");
            Console.WriteLine("5. Commit");
            Console.WriteLine("6. Exit");
        }

        private void ProcessInput()
        {
            try
            {
                if (!int.TryParse(Console.ReadLine(), out Selection))
                {
                    throw new ArgumentException("Please enter a valid number");
                }

                if (Selection < 1 || Selection > 6)
                {
                    throw new ArgumentException("Please select a value between 1 and 5");
                }

                HandleSelection();
            }
            catch (ArgumentException ex)
            {
                ErrorLogger.Log(ex);
                Menu(ex.Message);
                ProcessInput(); // retry
            }
        }

        private void HandleSelection()
        {
            switch (Selection)
            {
                case 1:
                    Console.WriteLine($"Add {typeName} selected");
                    Console.WriteLine("Please Enter Student Details in This Format {Id,Name,Age,Marks}");
                    string Input = Console.ReadLine();
                    T Student = this.parser(Input);
                    Console.WriteLine(Student.ToString());
                    FileHandler.AddToList(Student);
                    break;

                case 2:
                    Console.WriteLine($"View all {typeName}s selected");
                    Console.WriteLine(this.FileHandler.ReadFile());
                    break;

                case 3:
                    Console.WriteLine($"Search {typeName} selected");
                    Console.Write("Enter Id to search: ");
                    string searchId = Console.ReadLine();

                    var lines = FileHandler.ReadAllLines();
                    var result = lines.FirstOrDefault(l => l.StartsWith(searchId + ","));

                    if (result != null)
                        Console.WriteLine("Found: " + result);
                    else
                        Console.WriteLine($"{typeName} not found.");
                    break;

                case 4:
                    Console.WriteLine($"Update {typeName} selected");
                    Console.Write("Enter Id to update: ");
                    string updateId = Console.ReadLine();

                    var allLines = FileHandler.ReadAllLines();
                    int index = allLines.FindIndex(l => l.StartsWith(updateId + ","));

                    if (index == -1)
                    {
                        Console.WriteLine($"{typeName} not found.");
                        break;
                    }

                    Console.WriteLine("Existing Record:");
                    Console.WriteLine(allLines[index]);

                    Console.WriteLine("Enter new details {Id,Name,Age,Marks}:");
                    string newData = Console.ReadLine();

                    allLines[index] = newData;
                    FileHandler.OverwriteFile(allLines);

                    Console.WriteLine($"{typeName} updated successfully.");
                    break;

                case 5:
                    // Commits Transaction
                    this.FileHandler.WriteToFile();
                    break;
                default: 
                    Environment.Exit(0);
                    break;
            }
        }

        public void Play()
        {
            while (true)
            {
                Menu(string.Empty);
                ProcessInput();
            }
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            GenericFileHandler<Student> FileHandler = new GenericFileHandler<Student>("students.txt");
            ConsoleApplication<Student> ConsoleApplication = new ConsoleApplication<Student>(FileHandler, Student.ToStudent);
            ConsoleApplication.Play();
            Console.ReadKey();
        }
    }
}

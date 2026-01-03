using System;
using System.Data.SQLite;
using System.Collections.Generic;

namespace StudentManagerFixed
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int Age { get; set; }
        public string StudentCode { get; set; } = "";
    }

    public class Database : IDisposable
    {
        private SQLiteConnection conn;

        public Database()
        {
            conn = new SQLiteConnection("Data Source=students.db;Version=3;");
            conn.Open();
            CreateTable();
        }

        private void CreateTable()
        {
            var cmd = new SQLiteCommand(conn);
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT,
                    LastName TEXT,
                    Age INTEGER,
                    StudentCode TEXT
                )";
            cmd.ExecuteNonQuery();
        }

        public void AddStudent(string firstName, string lastName, int age, string code)
        {
            var cmd = new SQLiteCommand(conn);
            cmd.CommandText = "INSERT INTO Students (FirstName, LastName, Age, StudentCode) VALUES (@f, @l, @a, @c)";
            cmd.Parameters.AddWithValue("@f", firstName);
            cmd.Parameters.AddWithValue("@l", lastName);
            cmd.Parameters.AddWithValue("@a", age);
            cmd.Parameters.AddWithValue("@c", code);
            cmd.ExecuteNonQuery();
        }

        public List<Student> GetStudents()
        {
            var students = new List<Student>();
            var cmd = new SQLiteCommand("SELECT * FROM Students", conn);

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Age = Convert.ToInt32(reader["Age"]),
                        StudentCode = reader["StudentCode"].ToString()
                    });
                }
            }
            return students;
        }

        public bool DeleteStudent(int id)
        {
            var cmd = new SQLiteCommand(conn);
            cmd.CommandText = "DELETE FROM Students WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public void Dispose() => conn?.Close();
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Student Manager ===\n");

            using (var db = new Database())
            {
                // اضافه کردن دانشجوی نمونه
                db.AddStudent("Ali", "Ahmadi", 20, "ST001");
                db.AddStudent("Maryam", "Rezaei", 22, "ST002");

                // نمایش دانشجویان
                var students = db.GetStudents();
                Console.WriteLine("ID\tName\t\tAge\tCode");
                Console.WriteLine("------------------------------");

                foreach (var s in students)
                {
                    Console.WriteLine($"{s.Id}\t{s.FirstName} {s.LastName}\t{s.Age}\t{s.StudentCode}");
                }

                // حذف یک دانشجو
                Console.Write("\nEnter student ID to delete (or 0 to skip): ");
                if (int.TryParse(Console.ReadLine(), out int id) && id > 0)
                {
                    if (db.DeleteStudent(id))
                        Console.WriteLine("Student deleted.");
                    else
                        Console.WriteLine("Student not found.");
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
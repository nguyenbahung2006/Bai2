using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai2
{
    internal class Student
    {
        // 1. Field
        private int id;
        private string name = "";
        private int age;

        // 2. Property
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }

        // 3. Constructor
        public Student()
        {
        }

        public Student(int id, string name, int age)
        {
            this.id = id;
            this.name = name;
            this.age = age;
        }

        // 4. Methods
        public void Show()
        {
            Console.WriteLine("ID: {0} | Tên: {1} | Tuổi: {2}", this.Id, this.Name, this.Age);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Tạo danh sách (List) chứa 5 đối tượng Student
            List<Student> studentList = new List<Student>
            {
                new Student(1, "An", 16),
                new Student(2, "Bình", 14),
                new Student(3, "Anh", 18),
                new Student(4, "Chi", 19),
                new Student(5, "Dũng", 15)
            };

            // a. In danh sách toàn bộ học sinh
            Console.WriteLine("=== a. Danh sách toàn bộ học sinh ===");
            DisplayStudentList(studentList);

            // b. Tìm và in ra danh sách các học sinh có tuổi từ 15 đến 18
            DisplayStudentsByAgeRange(studentList, 15, 18);

            // c. Tìm và in ra học sinh có tên bắt đầu bằng chữ "A"
            DisplayStudentsNameStartsWith(studentList, "A");

            // d. Tính tổng tuổi của tất cả học sinh trong danh sách
            DisplayTotalAge(studentList);

            // e. Tìm và in ra học sinh có tuổi lớn nhất
            DisplayOldestStudents(studentList);

            // f. Sắp xếp danh sách học sinh theo tuổi tăng dần và in ra danh sách sau khi sắp xếp
            SortStudentsByAge(studentList);

            Console.ReadKey();
        }

        // Hàm xuất danh sách học sinh
        static void DisplayStudentList(List<Student> studentList)
        {
            foreach (Student student in studentList)
            {
                student.Show();
            }
        }

        // Câu b: Tìm và in ra danh sách các học sinh có tuổi từ 15 đến 18
        static void DisplayStudentsByAgeRange(List<Student> studentList, int minAge, int maxAge)
        {
            Console.WriteLine("\n=== b. Danh sách học sinh có tuổi từ {0} đến {1} ===", minAge, maxAge);
            var students = studentList.Where(s => s.Age >= minAge && s.Age <= maxAge).ToList();
            DisplayStudentList(students);
        }

        // Câu c: Tìm và in ra học sinh có tên bắt đầu bằng chữ "A"
        static void DisplayStudentsNameStartsWith(List<Student> studentList, string prefix)
        {
            Console.WriteLine("\n=== c. Danh sách học sinh có tên bắt đầu bằng chữ \"{0}\" ===", prefix);
            var students = studentList.Where(s => s.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        // Câu d: Tính tổng tuổi của tất cả học sinh trong danh sách
        static void DisplayTotalAge(List<Student> studentList)
        {
            int totalAge = studentList.Sum(s => s.Age);
            Console.WriteLine("\n=== d. Tổng tuổi của tất cả học sinh trong danh sách: {0} ===", totalAge);
        }

        // Câu e: Tìm và in ra học sinh có tuổi lớn nhất
        static void DisplayOldestStudents(List<Student> studentList)
        {
            Console.WriteLine("\n=== e. Học sinh có tuổi lớn nhất ===");
            int maxAge = studentList.Max(s => s.Age);
            var oldestStudents = studentList.Where(s => s.Age == maxAge).ToList();
            DisplayStudentList(oldestStudents);
        }

        // Câu f: Sắp xếp danh sách học sinh theo tuổi tăng dần và in ra danh sách sau khi sắp xếp
        static void SortStudentsByAge(List<Student> studentList)
        {
            Console.WriteLine("\n=== f. Danh sách học sinh sắp xếp theo tuổi tăng dần ===");
            var sortedStudents = studentList.OrderBy(s => s.Age).ToList();
            DisplayStudentList(sortedStudents);
        }
    }
}
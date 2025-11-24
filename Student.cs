using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_HS
{
    internal class Student
    {
        //1. Field
        private string studentID;
        private string fullName;
        private float averageScore;
        private string faculty;

        //2. Property
        public string StudentID {get => studentID; set => studentID = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public float AverageScore { get => averageScore; set => averageScore = value; }
        public string Faculty { get => faculty; set => faculty = value;
        }

        //3. Constructor
        public Student()
        {
        }
        public Student(string studentID, string fullName, float averageScore, string faculty)
        {
            this.studentID = studentID;
            this.fullName = fullName;
            this.averageScore = averageScore;
            this.faculty = faculty;
        }

        //4. Method 
        public void Input()
        {
            Console.Write("Nhập MSSV: ");
            StudentID = Console.ReadLine();
            Console.Write("Nhập Họ & Tên Sinh viên: ");
            FullName = Console.ReadLine();
            Console.Write("Nhập Điểm TB: ");
            AverageScore = float.Parse(Console.ReadLine()); //ép kiểu sang Float
            Console.Write("Nhập Khoa: ");
            Faculty = Console.ReadLine();
        }

        public void Show()
        {
            Console.WriteLine("MSSV: {0,-10} || Họ Tên: {1,-30} || Khoa: {2,-20} || Điểm TB: {3,5}",
                this.StudentID, this.FullName, this.Faculty, this.AverageScore);
        }
    }
}

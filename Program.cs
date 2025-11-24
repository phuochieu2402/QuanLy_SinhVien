using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_HS
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            List<Student> studentList = new List<Student>();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n~~~ Menu Quản Lý ~~~");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Hiển thị danh sách sinh viên");
                Console.WriteLine("3. Hiển thị sinh viên thuộc Khoa CNTT");
                Console.WriteLine("4. Hiển thị sinh viên có Điểm TB >= 5");
                Console.WriteLine("5. Sắp xếp sinh viên theo Điểm TB tăng dần");
                Console.WriteLine("6. Hiển thị sinh viên có Điểm TB >= 5 & Khoa CNTT");
                Console.WriteLine("7. Hiển thị sinh viên có Điểm TB cao nhất thuộc Khoa CNTT");
                Console.WriteLine("8. Số lượng của từng xếp loại");
                Console.WriteLine("0. Kết thúc");
                Console.Write("\nHãy chọn chức năng: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentWithHighAverageScore(studentList, 5);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentByFacultyAndScore(studentList, "CNTT", 5);
                        break;
                    case "7":
                        DisplayTopStudentInFaculty(studentList);
                        break;
                    case "8":
                        DisplayStudentStatistics(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Chương trình kết thúc!");
                        break;
                    default:
                        Console.WriteLine("Tùy chọn không hợp lệ, Vui lòng chọn lại.");
                        break;
                }
                Console.WriteLine();
            }

        }
        static void AddStudent(List<Student> studentList) //1: Thêm sinh viên
        {
            Console.WriteLine("\nHãy nhập sinh viên mới:");
            Student student = new Student();
            student.Input();
            studentList.Add(student);
            Console.WriteLine("\nĐã thêm sinh viên thành công.");
        }
        static void DisplayStudentList(List<Student> studentList) //2: Hiển thị danh sách sinh viên
        {
            Console.WriteLine("\n~~~ Danh sách chi tiết sinh viên: ~~~");
            foreach (var student in studentList)
            {
                student.Show();
            }
        }
        
        static void DisplayStudentByFaculty(List<Student> studentList, string faculty) // 3. Hiển thị sinh viên theo khoa CNTT
        {
            Console.WriteLine($"\n~~~ Lọc sinh viên thuộc khoa: {faculty} ~~~");
            var filteredList = studentList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(filteredList);
        }

   
        static void DisplayStudentWithHighAverageScore(List<Student> studentList, float minDTB) // 4. Hiển thị sinh viên có điểm TB >= 5
        {
            Console.WriteLine($"\n~~~ Lọc sinh viên có ĐTB >= {minDTB} ~~~");
            var filteredList = studentList.Where(s => s.AverageScore >= minDTB).ToList();
            DisplayStudentList(filteredList);
        }

        static void SortStudentsByAverageScore(List<Student> studentList) // 5. Sắp xếp sinh viên theo điểm TB tăng dần
        {
            Console.WriteLine("\n~~~ Danh sách sau khi sắp xếp ĐTB tăng dần: ~~~");
            var sortedList = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(sortedList);
        }

        
        static void DisplayStudentByFacultyAndScore(List<Student> studentList, string faculty, float minDTB) // 6. Hiển thị sinh viên theo khoa CNTT và điểm TB >= 5
        {
            Console.WriteLine($"\n~~~ Lọc sinh viên khoa {faculty} và ĐTB >= {minDTB} ~~~");
            var filteredList = studentList.Where(s => s.AverageScore >= minDTB && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(filteredList);
        }

      
        static void DisplayTopStudentInFaculty(List<Student> studentList)  //  7: Xuất ra danh sách sinh viên có điểm trung bình cao nhất và thuộc khoa “CNTT”
        {
            Console.WriteLine("\n~~~ Sinh viên có Điểm TB cao nhất của Khoa CNTT: ~~~");

            var cnttStudents = studentList
                .Where(s => s.Faculty.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (cnttStudents.Count == 0)
            {
                Console.WriteLine("=> Không tìm thấy sinh viên nào thuộc khoa CNTT.");
                return;
            }

            double maxScore = cnttStudents.Max(s => s.AverageScore);

            var topStudents = cnttStudents.Where(s => s.AverageScore == maxScore).ToList();

            Console.WriteLine($"=> Điểm cao nhất khoa CNTT là: {maxScore}");
            DisplayStudentList(topStudents);
        }

        
        static void DisplayStudentStatistics(List<Student> studentList) // 8: Thống kê xếp loại học lực
        {
            Console.WriteLine("\n~~~ Thống kê xếp loại học lực: ~~~");

            if (studentList.Count == 0)
            {
                Console.WriteLine("=> Danh sách trống, không thể thống kê.");
                return;
            }
            int xuatSac = 0, gioi = 0, kha = 0, trungBinh = 0, yeu = 0, kem = 0;

            foreach (var sv in studentList)
            {
                if (sv.AverageScore >= 9.0)
                {
                    xuatSac++;
                }
                else if (sv.AverageScore >= 8.0)
                {
                    gioi++;
                }
                else if (sv.AverageScore >= 7.0)
                {
                    kha++;
                }
                else if (sv.AverageScore >= 5.0)
                {
                    trungBinh++;
                }
                else if (sv.AverageScore >= 4.0)
                {
                    yeu++;
                }
                else
                {
                    kem++;
                }
            }

            //Console.WriteLine("---------------------------------------");
            //Console.WriteLine($"{"Xếp loại",-20} | {"Số lượng",10}");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine($"{"Xuất sắc (9.0-10)",-20} | {xuatSac,10}");
            Console.WriteLine($"{"Giỏi (8.0-9.0)",-20} | {gioi,10}");
            Console.WriteLine($"{"Khá (7.0-8.0)",-20} | {kha,10}");
            Console.WriteLine($"{"Trung Bình (5.0-7.0)",-20} | {trungBinh,10}");
            Console.WriteLine($"{"Yếu (4.0-5.0)",-20} | {yeu,10}");
            Console.WriteLine($"{"Kém (< 4.0)",-20} | {kem,10}");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine($"TỔNG CỘNG: {studentList.Count} sinh viên");
        }

    }
}

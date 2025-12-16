using Lab03_03;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public delegate void Form3Delegate(Student student);
    public partial class Form3 : Form
    {
        public Form3(List<Student> listStudents)
        {
            InitializeComponent();
            LoadDataAndRank(listStudents);
        }

        public void LoadDataAndRank(List<Student> students)
        {
            List<Student> sortedStudents = students.OrderByDescending(s => s.AverageScore).ToList();
            
            dgvStudent.Rows.Clear();

            for (int i = 0; i < sortedStudents.Count; i++)
            {
                var s = sortedStudents[i];
                int index = dgvStudent.Rows.Add();

                // Cột 0: Số TT. Vì đã sắp xếp, STT chính là thứ hạng
                dgvStudent.Rows[index].Cells[0].Value = i + 1;

                // Các cột còn lại (Kiểm tra lại thứ tự cột của bạn: MSSV, FullName, Faculty, AverageScore)
                dgvStudent.Rows[index].Cells[1].Value = s.StudentID;
                dgvStudent.Rows[index].Cells[2].Value = s.FullName;
                dgvStudent.Rows[index].Cells[3].Value = s.Faculty;
                dgvStudent.Rows[index].Cells[4].Value = s.AverageScore;

                string rank = GetXepLoai(s.AverageScore);
                if (dgvStudent.Columns["colXepLoai"] != null)
                {
                    dgvStudent.Rows[index].Cells["colXepLoai"].Value = rank;
                }
            }
        }

        private string GetXepLoai(double diem)
        {
            if (diem < 5)
                return "Yếu";
            else if (diem < 6.5)
                return "Trung Bình";
            else if (diem < 7.5)
                return "Khá";
            else if (diem < 9)
                return "Giỏi";
            else
                return "Xuất Sắc";
        }
    }
}

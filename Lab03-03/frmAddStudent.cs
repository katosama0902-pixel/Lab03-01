using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_03
{
    public delegate void AddStudentDelegate(Student student);
    public partial class frmAddStudent : Form
    {
        public AddStudentDelegate OnAddStudent;
        public frmAddStudent()
        {
            InitializeComponent();
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu nhập [cite: 362]
                if (string.IsNullOrEmpty(txtStudentID.Text) || string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtAverageScore.Text))
                {
                    throw new Exception("Vui lòng nhập đầy đủ thông tin!");
                }

                // Kiểm tra ràng buộc điểm
                float score = float.Parse(txtAverageScore.Text);
                if (score < 0 || score > 10)
                {
                    throw new Exception("Điểm trung bình phải từ 0 đến 10!");
                }

                // Tạo đối tượng sinh viên mới
                Student newStudent = new Student(
                    txtStudentID.Text,
                    txtFullName.Text,
                    cmbFaculty.Text,
                    score
                );

                // 3. Gọi Delegate để đẩy dữ liệu về Form cha [cite: 363]
                if (OnAddStudent != null)
                {
                    OnAddStudent(newStudent);
                }

                // Đóng form sau khi thêm thành công
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string GetXepLoai(double diem)
        {
            if (diem >= 9.0) return "Xuất sắc";
            if (diem >= 8.0) return "Giỏi";
            if (diem >= 6.5) return "Khá";
            if (diem >= 5.0) return "Trung bình";
            return "Yếu";
        }
    }
}

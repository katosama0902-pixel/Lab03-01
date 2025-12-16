using Lab03_02;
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
    public partial class frmStudentManagement : Form
    {
        List<Student> listStudent = new List<Student>();
        public frmStudentManagement()
        {
            InitializeComponent();
        }
        private void BindGrid(List<Student> students)
        {
            dgvStudent.Rows.Clear();
            foreach (var s in students)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = index + 1; 
                dgvStudent.Rows[index].Cells[1].Value = s.StudentID;
                dgvStudent.Rows[index].Cells[2].Value = s.FullName;
                dgvStudent.Rows[index].Cells[3].Value = s.Faculty;
                dgvStudent.Rows[index].Cells[4].Value = s.AverageScore;
            }
        }
        private void ReceiveStudentData(Student s)
        {
 
            if (listStudent.Any(x => x.StudentID == s.StudentID))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            listStudent.Add(s);
            BindGrid(listStudent);
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo");
        }
        private void OpenAddForm()
        {
            frmAddStudent frm = new frmAddStudent();
            frm.OnAddStudent += new AddStudentDelegate(ReceiveStudentData);

            frm.ShowDialog();
        }
        private void btnAddStrip_Click(object sender, EventArgs e)
        {
            OpenAddForm();
        }

        private void menuAddNew_Click(object sender, EventArgs e)
        {
            OpenAddForm();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchName = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    string studentName = row.Cells[2].Value.ToString().ToLower();
                    row.Visible = studentName.Contains(searchName);
                }
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // 1. Sử dụng nguồn dữ liệu gốc (listStudent)
            List<Student> currentList = this.listStudent;

            if (currentList == null || currentList.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu sinh viên để xếp loại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Khởi tạo Form 3
            // Vì Form3 nằm trong cùng namespace Lab03_03, lỗi CS0246 sẽ được khắc phục.
            Form3 frm3 = new Form3(listStudent);

            // 3. Gọi hàm nhận dữ liệu và sắp xếp
            frm3.LoadDataAndRank(currentList);

            // 4. Hiển thị Form 3
            frm3.ShowDialog();
        }
    }
}

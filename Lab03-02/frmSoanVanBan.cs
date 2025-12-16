using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace Lab03_02
{

    public partial class frmSoanVanBan : Form
    {
        private string currentFileName = "";
        private bool isModified = false;
        public frmSoanVanBan()
        {
            InitializeComponent();
        }

        private void LoadFonts()
        {
            cmbFont.Items.Clear();

            // Lấy tất cả fonts từ hệ thống
            foreach (FontFamily font in new System.Drawing.Text.InstalledFontCollection().Families)
            {
                cmbFont.Items.Add(font.Name);
            }
        }

        private void LoadSizes()
        {
            cmbSize.Items.Clear();

            // Thêm các size chuẩn
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbSize.Items.Add(size);
            }
        }
        // Sự kiện Load: Chạy ngay khi Form mở lên để nạp Font chữ
        private void frmSoanVanBan_Load(object sender, EventArgs e)
        {
            // Nạp danh sách Font hệ thống
            LoadFonts();

            LoadSizes();

            // Thiết lập giá trị mặc định: Tahoma, Size 14
            cmbFont.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;

            richTextBox1.Font = new Font("Tahoma", 14);

            
        }
        private void tạoVănBảnMớiToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Văn bản đã thay đổi. Bạn có muốn lưu không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    SaveFile();
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            // Xóa nội dung
            richTextBox1.Clear();
            currentFileName = "";
            isModified = false;
            this.Text = "Soạn thảo văn bản - Văn bản mới";

            cmbFont.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void mởTậpTinToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (Path.GetExtension(openFileDialog.FileName).ToLower() == ".rtf")
                    {
                        richTextBox1.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        richTextBox1.Text = File.ReadAllText(openFileDialog.FileName);
                    }

                    currentFileName = openFileDialog.FileName;
                    isModified = false;
                    this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFileName);
                    MessageBox.Show("Mở tập tin thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi");
                }
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void SaveFile()
        {
            try
            {
                // Nếu là văn bản mới (chưa lưu lần nào)
                if (string.IsNullOrEmpty(currentFileName))
                {
                    SaveFileDialog dlg = new SaveFileDialog();
                    dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";
                    dlg.FilterIndex = 1;
                    dlg.Title = "Lưu tập tin";
                    dlg.FileName = "VanBanMoi.rtf";

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        currentFileName = dlg.FileName;
                    }
                    else
                    {
                        return;
                    }
                }

                // Lưu file
                string extension = Path.GetExtension(currentFileName).ToLower();
                if (extension == ".rtf")
                {
                    richTextBox1.SaveFile(currentFileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    richTextBox1.SaveFile(currentFileName, RichTextBoxStreamType.PlainText);
                }

                isModified = false;
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Xử lý nút In đậm (Bold)
        private void btnBold_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                FontStyle style = richTextBox1.SelectionFont.Style;
                // Nếu đang đậm thì bỏ đậm, ngược lại thì thêm đậm
                if (richTextBox1.SelectionFont.Bold)
                    style = style & ~FontStyle.Bold;
                else
                    style = style | FontStyle.Bold;

                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, style);
            }
        }

        // Xử lý nút Nghiêng (Italic)
        private void btnItalic_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                FontStyle style = richTextBox1.SelectionFont.Style;
                // Nếu đang nghiêng thì bỏ nghiêng, ngược lại thì thêm nghiêng
                if (richTextBox1.SelectionFont.Italic)
                    style = style & ~FontStyle.Italic;
                else
                    style = style | FontStyle.Italic;

                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, style);
            }
        }

        // Xử lý nút Gạch chân (Underline)
        private void btnUnderline_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                FontStyle style = richTextBox1.SelectionFont.Style;
                // Nếu đang gạch chân thì bỏ gạch chân, ngược lại thì thêm gạch chân
                if (richTextBox1.SelectionFont.Underline)
                    style = style & ~FontStyle.Underline;
                else
                    style = style | FontStyle.Underline;

                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, style);
            }
        }
       
        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            // Set font hiện tại
            if (richTextBox1.SelectionLength > 0 && richTextBox1.SelectionFont != null)
            {
                fontDlg.Font = richTextBox1.SelectionFont;
                fontDlg.Color = richTextBox1.SelectionColor;
            }
            else
            {
                fontDlg.Font = richTextBox1.Font;
            }

            // Hiển thị dialog
            if (fontDlg.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionFont = fontDlg.Font;
                    richTextBox1.SelectionColor = fontDlg.Color;
                }
                else
                {
                    richTextBox1.Font = fontDlg.Font;
                    richTextBox1.ForeColor = fontDlg.Color;
                }

                isModified = true;
            }
        }

        private void cmbFont_Click(object sender, EventArgs e)
        {
            if (cmbFont.SelectedItem != null && richTextBox1 != null)
            {
                try
                {
                    string fontName = cmbFont.SelectedItem.ToString();
                    float fontSize = richTextBox1.SelectionFont?.Size ?? 14;
                    FontStyle fontStyle = richTextBox1.SelectionFont?.Style ?? FontStyle.Regular;

                    Font newFont = new Font(fontName, fontSize, fontStyle);

                    if (richTextBox1.SelectionLength > 0)
                    {
                        richTextBox1.SelectionFont = newFont;
                    }
                    else
                    {
                        richTextBox1.Font = newFont;
                    }

                    isModified = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thay đổi font: " + ex.Message);
                }
            }
        }

        private void cmbSize_Click(object sender, EventArgs e)
        {
            if (cmbSize.SelectedItem is int size)
            {
                string fontName = richTextBox1.SelectionFont?.FontFamily.Name ?? "Tahoma";
                FontStyle fontStyle = richTextBox1.SelectionFont?.Style ?? FontStyle.Regular;
                var newFont = new Font(fontName, size, fontStyle);
                if (richTextBox1.SelectionLength > 0)
                    richTextBox1.SelectionFont = newFont;
                else
                    richTextBox1.Font = newFont;
                isModified = true;
            }
        }
    }
}
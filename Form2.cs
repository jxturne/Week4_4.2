using System;
using System.Linq;
using System.Windows.Forms;

namespace Week4_4._2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Program.Students;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var newStudent = new Student
            {
                Name = txtStuName.Text,
                id = int.TryParse(txtSTUID.Text, out int id) ? id : 0,
                GPA = float.TryParse(txtSTUGPA.Text, out float gpa) ? gpa : 0f
            };
            Program.Students.Add(newStudent);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Program.Students;
            dataGridView1.Refresh();

        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            var selectedStudent = dataGridView1.CurrentRow?.DataBoundItem as Student;
            if (selectedStudent != null)
            {
                Program.Students.Remove(selectedStudent);
                MessageBox.Show("Student deleted successfully.");
            }
            else
            {
                MessageBox.Show("Student not found.");
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Program.Students;
            dataGridView1.Refresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            var top = Program.Students.OrderByDescending(s => s.GPA).FirstOrDefault();
            using var sfd = new SaveFileDialog

            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                FileName = "TopStudent.txt",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                
                top.SaveToTextFile(sfd.FileName);
                MessageBox.Show($"Saved top student to: {sfd.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving student: {ex.Message}");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}


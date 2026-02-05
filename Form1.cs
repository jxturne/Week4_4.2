namespace Week4_4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtUID.Text != "Teacher" && txtPassword.Text !="Admin")
            {
                MessageBox.Show("Invalid username or password");
            }
            else
            {
                MessageBox.Show("Login successful");
                new Form2().Show();
                this.Hide();
            }
        }
    }
}

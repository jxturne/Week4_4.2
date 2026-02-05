namespace Week4_4._2
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSTUID = new TextBox();
            txtStuName = new TextBox();
            lblSTUID = new Label();
            lblStuName = new Label();
            btnExit = new Button();
            btnSubmit = new Button();
            lblHeading2 = new Label();
            lblSTUGPA = new Label();
            txtSTUGPA = new TextBox();
            btnSave = new Button();
            btnDel = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtSTUID
            // 
            txtSTUID.Location = new Point(620, 490);
            txtSTUID.Name = "txtSTUID";
            txtSTUID.PlaceholderText = "Input Student ID";
            txtSTUID.Size = new Size(150, 31);
            txtSTUID.TabIndex = 14;
            // 
            // txtStuName
            // 
            txtStuName.Location = new Point(620, 398);
            txtStuName.Name = "txtStuName";
            txtStuName.PlaceholderText = "Input Student Name";
            txtStuName.Size = new Size(150, 31);
            txtStuName.TabIndex = 13;
            // 
            // lblSTUID
            // 
            lblSTUID.AutoSize = true;
            lblSTUID.Location = new Point(415, 490);
            lblSTUID.Name = "lblSTUID";
            lblSTUID.Size = new Size(96, 25);
            lblSTUID.TabIndex = 12;
            lblSTUID.Text = "Student ID";
            // 
            // lblStuName
            // 
            lblStuName.AutoSize = true;
            lblStuName.Location = new Point(415, 398);
            lblStuName.Name = "lblStuName";
            lblStuName.Size = new Size(125, 25);
            lblStuName.TabIndex = 11;
            lblStuName.Text = "Student Name";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(515, 755);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(515, 682);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 34);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblHeading2
            // 
            lblHeading2.AutoSize = true;
            lblHeading2.Font = new Font("Stencil", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHeading2.Location = new Point(269, 85);
            lblHeading2.Name = "lblHeading2";
            lblHeading2.Size = new Size(667, 43);
            lblHeading2.TabIndex = 8;
            lblHeading2.Text = "View/Manage Student Information";
            // 
            // lblSTUGPA
            // 
            lblSTUGPA.AutoSize = true;
            lblSTUGPA.Location = new Point(415, 549);
            lblSTUGPA.Name = "lblSTUGPA";
            lblSTUGPA.Size = new Size(111, 25);
            lblSTUGPA.TabIndex = 15;
            lblSTUGPA.Text = "Student GPA";
            // 
            // txtSTUGPA
            // 
            txtSTUGPA.Location = new Point(620, 549);
            txtSTUGPA.Name = "txtSTUGPA";
            txtSTUGPA.PlaceholderText = "Input GPA";
            txtSTUGPA.Size = new Size(150, 31);
            txtSTUGPA.TabIndex = 16;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(729, 682);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(167, 34);
            btnSave.TabIndex = 17;
            btnSave.Text = "Save Highest GPA";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(759, 755);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(112, 34);
            btnDel.TabIndex = 18;
            btnDel.Text = "Delete Student";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(283, 150);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(726, 225);
            dataGridView1.TabIndex = 19;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1210, 944);
            Controls.Add(btnDel);
            Controls.Add(btnSave);
            Controls.Add(txtSTUGPA);
            Controls.Add(lblSTUGPA);
            Controls.Add(txtSTUID);
            Controls.Add(txtStuName);
            Controls.Add(lblSTUID);
            Controls.Add(lblStuName);
            Controls.Add(btnExit);
            Controls.Add(btnSubmit);
            Controls.Add(lblHeading2);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Student Information Manager";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSTUID;
        private TextBox txtStuName;
        private Label lblSTUID;
        private Label lblStuName;
        private Button btnExit;
        private Button btnSubmit;
        private Label lblHeading2;
        private Label lblSTUGPA;
        private TextBox txtSTUGPA;
        private Button btnSave;
        private Button btnDel;
        private DataGridView dataGridView1;
    }
}
namespace Week4_4._2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeading = new Label();
            btnSubmit = new Button();
            btnExit = new Button();
            lblUserId = new Label();
            lblPassword = new Label();
            txtUID = new TextBox();
            txtPassword = new TextBox();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Stencil", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(449, 100);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(427, 43);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Teacher Home Portal";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(572, 458);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 34);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(572, 529);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(472, 257);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(70, 25);
            lblUserId.TabIndex = 4;
            lblUserId.Text = "User ID";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(455, 349);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 25);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // txtUID
            // 
            txtUID.Location = new Point(677, 257);
            txtUID.Name = "txtUID";
            txtUID.PlaceholderText = "Input User ID";
            txtUID.Size = new Size(150, 31);
            txtUID.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(677, 349);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Input Password";
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 946);
            Controls.Add(txtPassword);
            Controls.Add(txtUID);
            Controls.Add(lblPassword);
            Controls.Add(lblUserId);
            Controls.Add(btnExit);
            Controls.Add(btnSubmit);
            Controls.Add(lblHeading);
            Name = "Form1";
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Button btnSubmit;
        private Button btnExit;
        private Label lblUserId;
        private Label lblPassword;
        private TextBox txtUID;
        private TextBox txtPassword;
    }
}

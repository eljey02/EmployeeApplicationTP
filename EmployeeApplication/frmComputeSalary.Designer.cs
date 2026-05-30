namespace EmployeeApplication
{
    partial class frmComputeSalary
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
            label1 = new Label();
            label2 = new Label();
            lblLastNameds = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnComputeSalary = new Button();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblBasicSalary = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtDepartment = new TextBox();
            txtJobTitle = new TextBox();
            txtRatePerHour = new TextBox();
            txtTotalHours = new TextBox();
            panel1 = new Panel();
            label8 = new Label();
            label3 = new Label();
            label7 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(9, 161);
            label1.Name = "label1";
            label1.Size = new Size(98, 21);
            label1.TabIndex = 0;
            label1.Text = "Department";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(9, 86);
            label2.Name = "label2";
            label2.Size = new Size(85, 21);
            label2.TabIndex = 0;
            label2.Text = "First name";
            // 
            // lblLastNameds
            // 
            lblLastNameds.AutoSize = true;
            lblLastNameds.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblLastNameds.Location = new Point(260, 85);
            lblLastNameds.Name = "lblLastNameds";
            lblLastNameds.Size = new Size(83, 21);
            lblLastNameds.TabIndex = 0;
            lblLastNameds.Text = "Last name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(260, 161);
            label4.Name = "label4";
            label4.Size = new Size(69, 21);
            label4.TabIndex = 0;
            label4.Text = "Job title";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(8, 257);
            label5.Name = "label5";
            label5.Size = new Size(110, 21);
            label5.TabIndex = 0;
            label5.Text = "Rate per hour";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(259, 257);
            label6.Name = "label6";
            label6.Size = new Size(149, 21);
            label6.TabIndex = 0;
            label6.Text = "Total hours worked";
            // 
            // btnComputeSalary
            // 
            btnComputeSalary.BackColor = Color.SteelBlue;
            btnComputeSalary.FlatStyle = FlatStyle.Popup;
            btnComputeSalary.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnComputeSalary.ForeColor = Color.White;
            btnComputeSalary.Location = new Point(111, 328);
            btnComputeSalary.Name = "btnComputeSalary";
            btnComputeSalary.Size = new Size(255, 42);
            btnComputeSalary.TabIndex = 1;
            btnComputeSalary.Text = "Compute Salary";
            btnComputeSalary.UseVisualStyleBackColor = false;
            btnComputeSalary.Click += btnComputeSalary_Click;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblFirstName.Location = new Point(9, 373);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(130, 21);
            lblFirstName.TabIndex = 5;
            lblFirstName.Text = "(first name here)";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblLastName.Location = new Point(9, 406);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(126, 21);
            lblLastName.TabIndex = 6;
            lblLastName.Text = "(last name here)";
            // 
            // lblBasicSalary
            // 
            lblBasicSalary.AutoSize = true;
            lblBasicSalary.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblBasicSalary.Location = new Point(13, 441);
            lblBasicSalary.Name = "lblBasicSalary";
            lblBasicSalary.Size = new Size(50, 21);
            lblBasicSalary.TabIndex = 7;
            lblBasicSalary.Text = "00.00";
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(9, 110);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(211, 29);
            txtFirstName.TabIndex = 8;
            txtFirstName.Text = "e.g. Jack";
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI Light", 12F);
            txtLastName.Location = new Point(260, 110);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(200, 29);
            txtLastName.TabIndex = 9;
            txtLastName.Text = "e.g. Ordiz";
            // 
            // txtDepartment
            // 
            txtDepartment.BorderStyle = BorderStyle.FixedSingle;
            txtDepartment.Font = new Font("Segoe UI Light", 12F);
            txtDepartment.Location = new Point(9, 185);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(211, 29);
            txtDepartment.TabIndex = 10;
            txtDepartment.Text = "e.g. IT DEPARTMENT";
            // 
            // txtJobTitle
            // 
            txtJobTitle.BorderStyle = BorderStyle.FixedSingle;
            txtJobTitle.Font = new Font("Segoe UI Light", 12F);
            txtJobTitle.Location = new Point(260, 185);
            txtJobTitle.Name = "txtJobTitle";
            txtJobTitle.Size = new Size(200, 29);
            txtJobTitle.TabIndex = 11;
            txtJobTitle.Text = "e.g. Senior Programmer";
            // 
            // txtRatePerHour
            // 
            txtRatePerHour.BorderStyle = BorderStyle.FixedSingle;
            txtRatePerHour.Font = new Font("Segoe UI Light", 12F);
            txtRatePerHour.Location = new Point(8, 281);
            txtRatePerHour.Name = "txtRatePerHour";
            txtRatePerHour.Size = new Size(211, 29);
            txtRatePerHour.TabIndex = 12;
            txtRatePerHour.Text = "e.g. 800";
            // 
            // txtTotalHours
            // 
            txtTotalHours.BorderStyle = BorderStyle.FixedSingle;
            txtTotalHours.Font = new Font("Segoe UI Light", 12F);
            txtTotalHours.Location = new Point(260, 281);
            txtTotalHours.Name = "txtTotalHours";
            txtTotalHours.Size = new Size(200, 29);
            txtTotalHours.TabIndex = 13;
            txtTotalHours.Text = "e.g. 8";
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(label8);
            panel1.Location = new Point(-2, -4);
            panel1.Name = "panel1";
            panel1.Size = new Size(478, 54);
            panel1.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(15, 22);
            label8.Name = "label8";
            label8.Size = new Size(246, 23);
            label8.TabIndex = 15;
            label8.Text = "💼  Employee Salary Calculator";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(8, 53);
            label3.Name = "label3";
            label3.Size = new Size(212, 23);
            label3.TabIndex = 15;
            label3.Text = "PERSONAL INFORMATION";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(8, 232);
            label7.Name = "label7";
            label7.Size = new Size(135, 23);
            label7.TabIndex = 15;
            label7.Text = "SALARY DETAILS";
            // 
            // frmComputeSalary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(471, 478);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(txtTotalHours);
            Controls.Add(txtRatePerHour);
            Controls.Add(txtJobTitle);
            Controls.Add(txtDepartment);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblBasicSalary);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(btnComputeSalary);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(lblLastNameds);
            Controls.Add(label1);
            Name = "frmComputeSalary";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee Salary Calculator";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblLastNameds;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnComputeSalary;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblBasicSalary;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtDepartment;
        private TextBox txtJobTitle;
        private TextBox txtRatePerHour;
        private TextBox txtTotalHours;
        private Panel panel1;
        private Label label3;
        private Label label7;
        private Label label8;
    }
}

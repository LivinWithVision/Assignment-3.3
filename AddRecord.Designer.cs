namespace Assignment_3._3
{
    partial class AddRecord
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
            lblStudentID = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblStudentAddress = new Label();
            lblMonth = new Label();
            lblGrade = new Label();
            txtStudentID = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtAddress = new TextBox();
            comboMonth = new ComboBox();
            comboGrade = new ComboBox();
            btnSubmitStudentInfo = new Button();
            SuspendLayout();
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI", 12F);
            lblStudentID.Location = new Point(456, 122);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(127, 32);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 12F);
            lblFirstName.Location = new Point(364, 199);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(219, 32);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "Student First Name";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 12F);
            lblLastName.Location = new Point(367, 289);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(216, 32);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Student Last Name";
            // 
            // lblStudentAddress
            // 
            lblStudentAddress.AutoSize = true;
            lblStudentAddress.Font = new Font("Segoe UI", 12F);
            lblStudentAddress.Location = new Point(395, 386);
            lblStudentAddress.Name = "lblStudentAddress";
            lblStudentAddress.Size = new Size(188, 32);
            lblStudentAddress.TabIndex = 3;
            lblStudentAddress.Text = "Student Address";
            // 
            // lblMonth
            // 
            lblMonth.AutoSize = true;
            lblMonth.Font = new Font("Segoe UI", 12F);
            lblMonth.Location = new Point(351, 477);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(232, 32);
            lblMonth.TabIndex = 4;
            lblMonth.Text = "Month of Admission";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Font = new Font("Segoe UI", 12F);
            lblGrade.Location = new Point(506, 564);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(77, 32);
            lblGrade.TabIndex = 5;
            lblGrade.Text = "Grade";
            // 
            // txtStudentID
            // 
            txtStudentID.Font = new Font("Segoe UI", 12F);
            txtStudentID.Location = new Point(766, 122);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.PlaceholderText = "Enter Student ID";
            txtStudentID.Size = new Size(325, 39);
            txtStudentID.TabIndex = 6;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 12F);
            txtFirstName.Location = new Point(766, 199);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "Enter Student's First Name";
            txtFirstName.Size = new Size(325, 39);
            txtFirstName.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 12F);
            txtLastName.Location = new Point(766, 289);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Enter Student's Last Name";
            txtLastName.Size = new Size(325, 39);
            txtLastName.TabIndex = 8;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 12F);
            txtAddress.Location = new Point(766, 386);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Enter Student's Address";
            txtAddress.Size = new Size(325, 39);
            txtAddress.TabIndex = 9;
            // 
            // comboMonth
            // 
            comboMonth.FormattingEnabled = true;
            comboMonth.Location = new Point(766, 477);
            comboMonth.Name = "comboMonth";
            comboMonth.Size = new Size(325, 33);
            comboMonth.TabIndex = 10;
            // 
            // comboGrade
            // 
            comboGrade.FormattingEnabled = true;
            comboGrade.Location = new Point(766, 564);
            comboGrade.Name = "comboGrade";
            comboGrade.Size = new Size(325, 33);
            comboGrade.TabIndex = 11;
            // 
            // btnSubmitStudentInfo
            // 
            btnSubmitStudentInfo.Font = new Font("Segoe UI", 12F);
            btnSubmitStudentInfo.Location = new Point(506, 703);
            btnSubmitStudentInfo.Name = "btnSubmitStudentInfo";
            btnSubmitStudentInfo.Size = new Size(336, 46);
            btnSubmitStudentInfo.TabIndex = 12;
            btnSubmitStudentInfo.Text = "Submit Student Information";
            btnSubmitStudentInfo.UseVisualStyleBackColor = true;
            btnSubmitStudentInfo.Click += btnSubmitStudentInfo_Click;
            // 
            // AddRecord
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1430, 969);
            Controls.Add(btnSubmitStudentInfo);
            Controls.Add(comboGrade);
            Controls.Add(comboMonth);
            Controls.Add(txtAddress);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtStudentID);
            Controls.Add(lblGrade);
            Controls.Add(lblMonth);
            Controls.Add(lblStudentAddress);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblStudentID);
            Name = "AddRecord";
            Text = "AddRacord";
            Load += AddRacord_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentID;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblStudentAddress;
        private Label lblMonth;
        private Label lblGrade;
        private TextBox txtStudentID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAddress;
        private ComboBox comboMonth;
        private ComboBox comboGrade;
        private Button btnSubmitStudentInfo;
    }
}
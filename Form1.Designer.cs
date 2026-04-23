namespace Assignment_3._3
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
            studentGrid = new DataGridView();
            btnAddRecords = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)studentGrid).BeginInit();
            SuspendLayout();
            // 
            // studentGrid
            // 
            studentGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentGrid.Location = new Point(352, 85);
            studentGrid.Name = "studentGrid";
            studentGrid.RowHeadersWidth = 62;
            studentGrid.Size = new Size(931, 386);
            studentGrid.TabIndex = 0;
            // 
            // btnAddRecords
            // 
            btnAddRecords.BackColor = SystemColors.ControlLight;
            btnAddRecords.Font = new Font("Segoe UI", 14F);
            btnAddRecords.ForeColor = Color.ForestGreen;
            btnAddRecords.Location = new Point(352, 594);
            btnAddRecords.Name = "btnAddRecords";
            btnAddRecords.Size = new Size(355, 56);
            btnAddRecords.TabIndex = 1;
            btnAddRecords.Text = "Add a new Record";
            btnAddRecords.UseVisualStyleBackColor = false;
            btnAddRecords.Click += btnAddRecords_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ControlLight;
            btnDelete.Font = new Font("Segoe UI", 14F);
            btnDelete.ForeColor = Color.Red;
            btnDelete.Location = new Point(1017, 594);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(266, 56);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete Record";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1663, 831);
            Controls.Add(btnDelete);
            Controls.Add(btnAddRecords);
            Controls.Add(studentGrid);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)studentGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView studentGrid;
        private Button btnAddRecords;
        private Button btnDelete;
    }
}

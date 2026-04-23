namespace Assignment_3._3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete? ", "Warning", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Data.Students.RemoveAt(studentGrid.CurrentRow.Index);
                studentGrid.DataSource = null;
                studentGrid.DataSource = Data.Students;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            studentGrid.DataSource = Data.Students;
        }

        private void btnAddRecords_Click(object sender, EventArgs e)
        {
            AddRecord addRecord = new AddRecord();
            addRecord.ShowDialog();
        }
    }
}

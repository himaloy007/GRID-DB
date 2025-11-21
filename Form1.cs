namespace grid
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize the form when it loads
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(IDbox.Text))
            {
                MessageBox.Show("Please enter an ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                IDbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Namebox.Text))
            {
                MessageBox.Show("Please enter a Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Namebox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Deptbox.Text))
            {
                MessageBox.Show("Please enter a Department.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Deptbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(CGPAbox.Text))
            {
                MessageBox.Show("Please enter a CGPA.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CGPAbox.Focus();
                return;
            }

            // Validate CGPA is a valid number
            if (!double.TryParse(CGPAbox.Text, out double cgpa) || cgpa < 0 || cgpa > 4.0)
            {
                MessageBox.Show("Please enter a valid CGPA (0.0 - 4.0).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CGPAbox.Focus();
                return;
            }

            // Get gender selection
            string gender = "";
            if (maleCheck.Checked)
                gender = "Male";
            else if (femaleCheck.Checked)
                gender = "Female";
            else
            {
                MessageBox.Show("Please select a Gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get confirmation status
            string confirmStatus = confirmCheck.Checked ? "Yes" : "No";

            // Add row to DataGridView
            gridView1.Rows.Add(IDbox.Text, Namebox.Text, Deptbox.Text, CGPAbox.Text, gender, confirmStatus);

            // Clear input fields after submission
            ClearFields();

            MessageBox.Show("Student information added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MaleCheck_CheckedChanged(object sender, EventArgs e)
        {
            
            if (maleCheck.Checked)
            {
                femaleCheck.Checked = false;
            }
        }

        private void FemaleCheck_CheckedChanged(object sender, EventArgs e)
        {
         
            if (femaleCheck.Checked)
            {
                maleCheck.Checked = false;
            }
        }

        private void ClearFields()
        {

            IDbox.Clear();
            Namebox.Clear();
            Deptbox.Clear();
            CGPAbox.Clear();
            maleCheck.Checked = false;
            femaleCheck.Checked = false;
            confirmCheck.Checked = false;
            IDbox.Focus();
        }

        private void CGPAbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

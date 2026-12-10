namespace Application06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtName.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a name.");
            }
            else
            {
                if ((!int.TryParse(txtMidterm.Text, out int midterm) || !int.TryParse(txtFinal.Text, out int final)))
                {
                    MessageBox.Show("Please enter valid integer values midterm or final.");

                }
                else if (midterm < 0 || midterm > 100 || final < 0 || final > 100)
                {
                    MessageBox.Show("Please enter valid integer values between 0 and 100 for midterm and final.");
                }
                else
                {
                    Student student = new Student(txtName.Text, midterm, final);
                    lstStatus.Items.Add(student.ToString());
                }
            }
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstStatus.Items.Clear();
            txtName.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();
            txtName.Focus();
        }
    }
    class Student
    {
        public string Name { get; set; }
        public int Midterm { get; set; }
        public int Final { get; set; }

        public Student(string name, int midterm, int final)
        {
            this.Name = name;
            this.Midterm = midterm;
            this.Final = final;
        }
        public double average => Midterm * 0.4 + Final * 0.6;
        public override string ToString()
        {
            return $"Name: {Name}, Midterm: {Midterm}, Final: {Final}, Average: {average:F2}, Status: {(average >= 50 ? "Pass" : "Fail")}";
        }
    }
}

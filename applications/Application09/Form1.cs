namespace Application09
{

    public partial class Form1 : Form
    {
        List<Student> studentList = new List<Student>();
        public Form1()
        {
            InitializeComponent();
 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            updateAll();
            txtName.Focus();
        }
        public void updateAll()
        {
            listBox1.Items.Clear();
            foreach (Student student in studentList)
            {
                listBox1.Items.Add($"ID:{student.studentId} - {student.name} - Midterm: {student.midterm}, Final: {student.final}, Average: {student.average}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrEmpty(txtMidterm.Text) || string.IsNullOrWhiteSpace(txtFinal.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (double.TryParse(txtMidterm.Text, out double midterm) && double.TryParse(txtFinal.Text, out double final))
            {
                double average = (midterm * 0.4 + final * 0.6);
                Student student = new Student(
                    studentList.Count + 1,
                    txtName.Text,
                    midterm,
                    final
                );
                studentList.Add(student);
            }
            else
            {
                MessageBox.Show("Please enter valid numbers for the grades.");
            }
            updateAll();
            txtName.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();

        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            var sortedList=studentList.OrderByDescending(s => s.average).ToList();
            listBox1.Items.Clear();
            foreach (Student student in sortedList)
            {
                listBox1.Items.Add(student.ToString());
            }
        }

        private void btnPassed_Click(object sender, EventArgs e)
        {
            var passedStudents = studentList.Where(s => s.isPassing).ToList();
            listBox1.Items.Clear();
            foreach (Student student in passedStudents)
            {
                listBox1.Items.Add(student.ToString());
            }
            txtName.Focus();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            updateAll();
        }
    }
    public class Student
    {
        public int studentId { get; }
        public string name { get; private set; }

        public double midterm { get; private set; }
        public double final { get; private set ; }
        public double average { get; set; }

        public Student(int studentId, string name, double midterm, double final)
        {
            if (studentId <= 0)
            {
                throw new ArgumentException("Student ID must be greater than 0.");
            }

            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Name cannot be null or empty.");
            }

            if (midterm < 0 || midterm > 100)
            {
                throw new ArgumentException("Midterm grade must be between 0 and 100.");
            }

            if (final < 0 || final > 100)
            {
                throw new ArgumentException("Final grade must be between 0 and 100.");
            }

            this.studentId = studentId;
            this.name = name;
            this.midterm = midterm;
            this.final = final;
            this.average = midterm * 0.4 + final * 0.6;
        }

        public bool isPassing
        {
            get { return average >= 50; }
        }
        public override string ToString()
        {
            return $"{studentId} - {name} | Average: {average:F2}";
        }



    }
}

namespace Application03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbConversion.SelectedIndex = 0;
            cmbConversion.DropDownStyle = ComboBoxStyle.DropDownList; // Only allow selection from the list
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (cmbConversion.SelectedIndex == 0)
            {
                double celcius;
                if (!double.TryParse(txtValue.Text, out celcius))
                {
                    MessageBox.Show("Please enter a valid number for Celcius.");
                    return;
                }
                double result = (celcius * 9 / 5) + 32;
                lblResult.Text = $"Result: {result:F2} °F";

            }
            else if (cmbConversion.SelectedIndex == 1)
            {
                double km;
                if (!double.TryParse(txtValue.Text, out km))
                {
                    MessageBox.Show("Please enter a valid number for Kilometers.");
                    return;
                }
                double result = km * 0.621371;
                lblResult.Text = $"Result: {result:F2} miles";
            }
            else if (cmbConversion.SelectedIndex == 2)
            {
                double kilograms;
                if (!double.TryParse(txtValue.Text, out kilograms))
                {
                    MessageBox.Show("Please enter a valid number for Kilograms.");
                    return;
                }
                double result = kilograms * 2.20462;
                lblResult.Text = $"Result: {result:F2} lbs";
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtValue.Clear();
            lblResult.Text = "Result: ";
            txtValue.Focus();// Set focus back to the input field
        }

  
        
    }
}

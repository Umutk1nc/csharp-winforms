namespace Application07
{
    public partial class Form1 : Form
    {
        List<string> cities = new List<string>();
        private readonly Random rnd = new Random();
        string[] defaultCities = { "Adana", "Antalya", "Bursa", "İstanbul", "Ankara" };
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cities.AddRange(defaultCities);
            cmbCities.Items.AddRange(defaultCities);
            lstOutput.Items.AddRange(defaultCities);
        }

        private void cmbCities_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCity.Text) && !cmbCities.Items.Contains(txtCity.Text))
            {
                cmbCities.Items.Add(txtCity.Text);
                cities.Add(txtCity.Text);
                lstOutput.Items.Add(txtCity.Text);
                txtCity.Clear();

            }
            else
            {
                MessageBox.Show("Please enter a valid city name that is not already in the list.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = cmbCities.SelectedIndex;
            if (cmbCities.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a city to delete.");
                return;
            }
            else
            {
                string deletedCity = cities.ElementAt(index);
                cities.RemoveAt(index);
                cmbCities.Items.RemoveAt(index);
                lstOutput.Items.RemoveAt(index);
                MessageBox.Show($"{deletedCity} has been deleted from the list.");
            }


        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            cmbCities.SelectedIndex = rnd.Next(0, cmbCities.Items.Count);
        }
    }
}

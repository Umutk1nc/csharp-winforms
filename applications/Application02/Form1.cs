namespace Application02
{
    public partial class Form1 : Form
    {
        private void UpdateTotal()
        {
            decimal total = 0m;
            if (chkPrinting.Checked)
            {
                total += 20m;
            }
            if (chkBinding.Checked)
            {
                total += 35m;
            }
            if (chkLamination.Checked)
            {
                total += 15m;
            }
            lblTotal.Text = $"Total: {total} TL";
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void chkPrinting_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void chkBinding_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void chkLamination_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }
    }
}

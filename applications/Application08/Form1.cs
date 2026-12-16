using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application08
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            lstOutputs.Items.Clear();
            int number = 0;
            if (!int.TryParse(txtRows.Text, out number))
            {
                MessageBox.Show("Please enter a valid integer."); return;
            }
            else
            {
                if (number >= 0 && number <=10)
                {
                    for (int i = 0; i < number; i++)
                    {
                        string spaces = new string(' ', (number - i) * 2);
                        string row = "";
                        int val = 1;

                        for (int j = 0; j <= i; j++)
                        {
                            row +=val + "  ";
                            val = val * (i - j) / (j + 1);
                        }

                        lstOutputs.Items.Add(spaces + row.TrimEnd());
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a number between 0 and 10.");
                }
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstOutputs.Items.Clear();
        }
    }
}

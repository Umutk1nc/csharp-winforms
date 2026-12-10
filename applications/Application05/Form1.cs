
namespace Application05
{
    using System.Collections;
    public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            MyClass myObject = new MyClass();
            myObject.myList.Clear();
            lstNumbers.Items.Clear();
            int number=0;
            while(myObject.myList.Count < 6)
            {
                number = myObject.randomNumber();
                if (myObject.myList.Contains(number))
                {
                    continue;
                }
                myObject.myList.Add(number);
            }
            foreach(int item in myObject.myList)
            {
                lstNumbers.Items.Add(item);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
    public class MyClass
    {
        public ArrayList myList = new ArrayList();
        private static readonly Random rnd = new Random();
        public int randomNumber()
        {
            return rnd.Next(1, 50);
        }
    }
}

namespace Application04
{
    public partial class Form1 : Form
    {
        private List<int> orderTotals = new List<int>();
        public Form1()
        {
            InitializeComponent();
        }
        public void Form1_Load(object sender, EventArgs e)
        {
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.SelectedIndex = 0;
            rdoStandart.Checked = true;
            txtQuantity.Text = "1";
            UpdateTotal();
            UpdateAllPrice();
        }
        private void UpdateTotal()
        {
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0 || quantity > 100)
            {
                lblTotal.Text = "Item Price: Invalid quantity";
                UpdateAllPrice();
                return;
            }

            int productOnlyTotal = GetProductPrice() * quantity;
            lblTotal.Text = $"Item Price: {productOnlyTotal:F2} TL";
            UpdateAllPrice();
        }

        private void UpdateAllPrice()
        {
            int currentExtra = 0;
            if (int.TryParse(txtQuantity.Text, out int quantity) && quantity > 0 && quantity <= 100)
            {
                currentExtra = calculateTotalPrice(quantity) - (GetProductPrice() * quantity);
            }

            int allTotal = orderTotals.Sum() + GetShippingCost() + currentExtra;
            lblAllPrice.Text = $"All Price: {allTotal:F2} TL";
        }


        public int GetProductPrice()
        {
            if (cmbProduct.SelectedIndex == 0)
            {
                return 10; // Book
            }

            if (cmbProduct.SelectedIndex == 1)
            {
                return 20; // Bag
            }

            if (cmbProduct.SelectedIndex == 2)
            {
                return 50; // Headphones
            }
            return 0; // Default case
        }


        private int calculateTotalPrice(int quantity)
        {
            int totalPrice = 0;
            totalPrice += GetProductPrice() * quantity;
            if (chkGift.Checked)
            {
                totalPrice += 10; // Gift wrapping cost
            }

            return totalPrice;
        }
        private void rdoStandart_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void rdoExpress_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void chkGift_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                return;
            }
            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }
            if (quantity <= 0 || quantity > 100)
            {
                MessageBox.Show("Quantity must be greater than zero and less than or equal to 100.");
                return;
            }
            int totalPrice = calculateTotalPrice(quantity);
            lstOrders.Items.Add($"{cmbProduct.SelectedItem} x {quantity} - {totalPrice:F2} TL");
            orderTotals.Add(totalPrice);
            UpdateAllPrice();

        }
        private void btnRemoveOrder_Click(object sender, EventArgs e)
        {
            if (lstOrders.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an order to remove.");
                return;
            }
            orderTotals.RemoveAt(lstOrders.SelectedIndex);
            lstOrders.Items.RemoveAt(lstOrders.SelectedIndex);
            UpdateAllPrice();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstOrders.Items.Clear();
            orderTotals.Clear();
            UpdateAllPrice();
        }

        private void lstOrders_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            int shippingCost = GetShippingCost();
            if (shippingCost == 0)
            {
                MessageBox.Show("Please select a shipping method.");
                return;
            }

            if (orderTotals.Count == 0)
            {
                MessageBox.Show("There are no orders to complete.");
                return;
            }

            int allProductsTotal = orderTotals.Sum();
            int finalPayment = allProductsTotal + shippingCost;

            lblAllPrice.Text = $"All Price: {finalPayment:F2} TL";
            MessageBox.Show($"Total Payment: {finalPayment} TL (Products: {allProductsTotal} TL + Shipping: {shippingCost} TL)");

            lstOrders.Items.Clear();
            orderTotals.Clear();
            UpdateAllPrice();
        }

        private int GetShippingCost()
        {
            if (rdoExpress.Checked) return 90;
            if (rdoStandart.Checked) return 40;
            return 0;
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void lblAllPrice_Click(object sender, EventArgs e)
        {

        }
    }
}
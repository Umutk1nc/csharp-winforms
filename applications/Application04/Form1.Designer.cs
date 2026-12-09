namespace Application04
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbProduct = new ComboBox();
            txtQuantity = new TextBox();
            groupDelivery = new GroupBox();
            rdoExpress = new RadioButton();
            rdoStandart = new RadioButton();
            chkGift = new CheckBox();
            lblTotal = new Label();
            lstOrders = new ListBox();
            btnAddOrder = new Button();
            btnRemoveOrder = new Button();
            btnClear = new Button();
            btnCompleteOrder = new Button();
            lblAllPrice = new Label();
            groupDelivery.SuspendLayout();
            SuspendLayout();
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Items.AddRange(new object[] { "Book", "Bag", "Headphones" });
            cmbProduct.Location = new Point(37, 23);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(151, 28);
            cmbProduct.TabIndex = 0;
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(37, 66);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(151, 27);
            txtQuantity.TabIndex = 1;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // groupDelivery
            // 
            groupDelivery.Controls.Add(rdoExpress);
            groupDelivery.Controls.Add(rdoStandart);
            groupDelivery.Location = new Point(36, 115);
            groupDelivery.Name = "groupDelivery";
            groupDelivery.Size = new Size(250, 125);
            groupDelivery.TabIndex = 2;
            groupDelivery.TabStop = false;
            groupDelivery.Text = "Delivery Type";
            // 
            // rdoExpress
            // 
            rdoExpress.AutoSize = true;
            rdoExpress.Location = new Point(6, 78);
            rdoExpress.Name = "rdoExpress";
            rdoExpress.Size = new Size(114, 24);
            rdoExpress.TabIndex = 1;
            rdoExpress.TabStop = true;
            rdoExpress.Text = "Fast (+90 TL)";
            rdoExpress.UseVisualStyleBackColor = true;
            rdoExpress.CheckedChanged += rdoExpress_CheckedChanged;
            // 
            // rdoStandart
            // 
            rdoStandart.AutoSize = true;
            rdoStandart.Location = new Point(6, 39);
            rdoStandart.Name = "rdoStandart";
            rdoStandart.Size = new Size(145, 24);
            rdoStandart.TabIndex = 0;
            rdoStandart.TabStop = true;
            rdoStandart.Text = "Standart (+40 TL)";
            rdoStandart.UseVisualStyleBackColor = true;
            rdoStandart.CheckedChanged += rdoStandart_CheckedChanged;
            // 
            // chkGift
            // 
            chkGift.AutoSize = true;
            chkGift.Location = new Point(36, 256);
            chkGift.Name = "chkGift";
            chkGift.Size = new Size(143, 24);
            chkGift.TabIndex = 3;
            chkGift.Text = "Gift Box (+10 TL)";
            chkGift.UseVisualStyleBackColor = true;
            chkGift.CheckedChanged += chkGift_CheckedChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(36, 307);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(45, 20);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total:";
            lblTotal.Click += lblTotal_Click;
            // 
            // lstOrders
            // 
            lstOrders.FormattingEnabled = true;
            lstOrders.Location = new Point(338, 23);
            lstOrders.Name = "lstOrders";
            lstOrders.Size = new Size(309, 224);
            lstOrders.TabIndex = 5;
            lstOrders.SelectedIndexChanged += lstOrders_SelectedIndexChanged;
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(338, 256);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(146, 58);
            btnAddOrder.TabIndex = 6;
            btnAddOrder.Text = "Add Order";
            btnAddOrder.UseVisualStyleBackColor = true;
            btnAddOrder.Click += btnAddOrder_Click;
            // 
            // btnRemoveOrder
            // 
            btnRemoveOrder.Location = new Point(503, 256);
            btnRemoveOrder.Name = "btnRemoveOrder";
            btnRemoveOrder.Size = new Size(144, 58);
            btnRemoveOrder.TabIndex = 7;
            btnRemoveOrder.Text = "Remove Order";
            btnRemoveOrder.UseVisualStyleBackColor = true;
            btnRemoveOrder.Click += btnRemoveOrder_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(338, 329);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(146, 43);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clean";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnCompleteOrder
            // 
            btnCompleteOrder.Location = new Point(503, 329);
            btnCompleteOrder.Name = "btnCompleteOrder";
            btnCompleteOrder.Size = new Size(144, 43);
            btnCompleteOrder.TabIndex = 9;
            btnCompleteOrder.Text = "Complete Order";
            btnCompleteOrder.UseVisualStyleBackColor = true;
            btnCompleteOrder.Click += btnCompleteOrder_Click;
            // 
            // lblAllPrice
            // 
            lblAllPrice.AutoSize = true;
            lblAllPrice.Location = new Point(37, 340);
            lblAllPrice.Name = "lblAllPrice";
            lblAllPrice.Size = new Size(86, 20);
            lblAllPrice.TabIndex = 10;
            lblAllPrice.Text = "Order Price:";
            lblAllPrice.Click += lblAllPrice_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 382);
            Controls.Add(lblAllPrice);
            Controls.Add(btnCompleteOrder);
            Controls.Add(btnClear);
            Controls.Add(btnRemoveOrder);
            Controls.Add(btnAddOrder);
            Controls.Add(lstOrders);
            Controls.Add(lblTotal);
            Controls.Add(chkGift);
            Controls.Add(groupDelivery);
            Controls.Add(txtQuantity);
            Controls.Add(cmbProduct);
            Name = "Form1";
            Text = "Form1";
            groupDelivery.ResumeLayout(false);
            groupDelivery.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProduct;
        private TextBox txtQuantity;
        private GroupBox groupDelivery;
        private RadioButton rdoExpress;
        private RadioButton rdoStandart;
        private CheckBox chkGift;
        private Label lblTotal;
        private ListBox lstOrders;
        private Button btnAddOrder;
        private Button btnRemoveOrder;
        private Button btnClear;
        private Button btnCompleteOrder;
        private Label lblAllPrice;
    }
}

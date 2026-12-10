namespace Application06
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
            txtName = new TextBox();
            txtMidterm = new TextBox();
            txtFinal = new TextBox();
            btnCalculate = new Button();
            btnClear = new Button();
            lstStatus = new ListBox();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(25, 22);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 0;
            // 
            // txtMidterm
            // 
            txtMidterm.Location = new Point(25, 70);
            txtMidterm.Name = "txtMidterm";
            txtMidterm.Size = new Size(125, 27);
            txtMidterm.TabIndex = 1;
            // 
            // txtFinal
            // 
            txtFinal.Location = new Point(25, 118);
            txtFinal.Name = "txtFinal";
            txtFinal.Size = new Size(125, 27);
            txtFinal.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(25, 172);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(125, 47);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(25, 241);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 53);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lstStatus
            // 
            lstStatus.FormattingEnabled = true;
            lstStatus.Location = new Point(267, 22);
            lstStatus.Name = "lstStatus";
            lstStatus.Size = new Size(412, 284);
            lstStatus.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 426);
            Controls.Add(lstStatus);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(txtFinal);
            Controls.Add(txtMidterm);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtMidterm;
        private TextBox txtFinal;
        private Button btnCalculate;
        private Button btnClear;
        private ListBox lstStatus;
    }
}

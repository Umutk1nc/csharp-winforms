namespace Application03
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
            txtValue = new TextBox();
            cmbConversion = new ComboBox();
            btnConvert = new Button();
            btnClear = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtValue
            // 
            txtValue.Location = new Point(81, 46);
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(125, 27);
            txtValue.TabIndex = 0;
            // 
            // cmbConversion
            // 
            cmbConversion.FormattingEnabled = true;
            cmbConversion.Items.AddRange(new object[] { "Celcius to Fahrenheit", "Kilometers to Miles", "Kilogram to Pounds" });
            cmbConversion.Location = new Point(81, 100);
            cmbConversion.Name = "cmbConversion";
            cmbConversion.Size = new Size(248, 28);
            cmbConversion.TabIndex = 1;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(81, 151);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(94, 29);
            btnConvert.TabIndex = 2;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(81, 202);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(81, 248);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(56, 20);
            lblResult.TabIndex = 4;
            lblResult.Text = "Result: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnClear);
            Controls.Add(btnConvert);
            Controls.Add(cmbConversion);
            Controls.Add(txtValue);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtValue;
        private ComboBox cmbConversion;
        private Button btnConvert;
        private Button btnClear;
        private Label lblResult;
    }
}

namespace Application02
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
            chkPrinting = new CheckBox();
            chkBinding = new CheckBox();
            chkLamination = new CheckBox();
            lblTotal = new Label();
            SuspendLayout();
            // 
            // chkPrinting
            // 
            chkPrinting.AutoSize = true;
            chkPrinting.Location = new Point(58, 93);
            chkPrinting.Name = "chkPrinting";
            chkPrinting.Size = new Size(141, 24);
            chkPrinting.TabIndex = 0;
            chkPrinting.Text = "Printing (+20 TL)";
            chkPrinting.UseVisualStyleBackColor = true;
            chkPrinting.CheckedChanged += chkPrinting_CheckedChanged;
            // 
            // chkBinding
            // 
            chkBinding.AutoSize = true;
            chkBinding.Location = new Point(58, 123);
            chkBinding.Name = "chkBinding";
            chkBinding.Size = new Size(141, 24);
            chkBinding.TabIndex = 1;
            chkBinding.Text = "Binding (+35 TL)";
            chkBinding.UseVisualStyleBackColor = true;
            chkBinding.CheckedChanged += chkBinding_CheckedChanged;
            // 
            // chkLamination
            // 
            chkLamination.AutoSize = true;
            chkLamination.Location = new Point(58, 153);
            chkLamination.Name = "chkLamination";
            chkLamination.Size = new Size(164, 24);
            chkLamination.TabIndex = 2;
            chkLamination.Text = "Lamination (+15 TL)";
            chkLamination.UseVisualStyleBackColor = true;
            chkLamination.CheckedChanged += chkLamination_CheckedChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(58, 193);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(76, 20);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: 0 TL";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotal);
            Controls.Add(chkLamination);
            Controls.Add(chkBinding);
            Controls.Add(chkPrinting);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkPrinting;
        private CheckBox chkBinding;
        private CheckBox chkLamination;
        private Label lblTotal;
    }
}

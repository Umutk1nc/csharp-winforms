namespace Application08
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
            txtRows = new TextBox();
            lstOutputs = new ListBox();
            btnGenerate = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtRows
            // 
            txtRows.Location = new Point(83, 27);
            txtRows.Name = "txtRows";
            txtRows.Size = new Size(125, 27);
            txtRows.TabIndex = 0;
            // 
            // lstOutputs
            // 
            lstOutputs.FormattingEnabled = true;
            lstOutputs.Location = new Point(313, 27);
            lstOutputs.Name = "lstOutputs";
            lstOutputs.Size = new Size(326, 304);
            lstOutputs.TabIndex = 1;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(83, 95);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(125, 61);
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(83, 195);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 56);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(697, 350);
            Controls.Add(btnClear);
            Controls.Add(btnGenerate);
            Controls.Add(lstOutputs);
            Controls.Add(txtRows);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtRows;
        private ListBox lstOutputs;
        private Button btnGenerate;
        private Button btnClear;
    }
}

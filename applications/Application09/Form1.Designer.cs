namespace Application09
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
            txtMidterm = new TextBox();
            txtFinal = new TextBox();
            btnAdd = new Button();
            txtName = new TextBox();
            listBox1 = new ListBox();
            btnSort = new Button();
            btnPassed = new Button();
            btnShowAll = new Button();
            SuspendLayout();
            // 
            // txtMidterm
            // 
            txtMidterm.Location = new Point(29, 103);
            txtMidterm.Name = "txtMidterm";
            txtMidterm.Size = new Size(125, 27);
            txtMidterm.TabIndex = 1;
            // 
            // txtFinal
            // 
            txtFinal.Location = new Point(29, 157);
            txtFinal.Name = "txtFinal";
            txtFinal.Size = new Size(125, 27);
            txtFinal.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(29, 211);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(29, 47);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 0;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(177, 47);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(433, 224);
            listBox1.TabIndex = 4;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(177, 291);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(77, 29);
            btnSort.TabIndex = 5;
            btnSort.Text = "Sort";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnPassed
            // 
            btnPassed.Location = new Point(285, 291);
            btnPassed.Name = "btnPassed";
            btnPassed.Size = new Size(94, 29);
            btnPassed.TabIndex = 6;
            btnPassed.Text = "Passed";
            btnPassed.UseVisualStyleBackColor = true;
            btnPassed.Click += btnPassed_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(402, 291);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(94, 29);
            btnShowAll.TabIndex = 7;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(622, 343);
            Controls.Add(btnShowAll);
            Controls.Add(btnPassed);
            Controls.Add(btnSort);
            Controls.Add(listBox1);
            Controls.Add(txtName);
            Controls.Add(btnAdd);
            Controls.Add(txtFinal);
            Controls.Add(txtMidterm);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMidterm;
        private TextBox txtFinal;
        private Button btnAdd;
        private TextBox txtName;
        private ListBox listBox1;
        private Button btnSort;
        private Button btnPassed;
        private Button btnShowAll;
    }
}

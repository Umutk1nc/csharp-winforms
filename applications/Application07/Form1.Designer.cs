namespace Application07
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
            txtCity = new TextBox();
            cmbCities = new ComboBox();
            lstOutput = new ListBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnRandom = new Button();
            SuspendLayout();
            // 
            // txtCity
            // 
            txtCity.Location = new Point(72, 76);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(133, 27);
            txtCity.TabIndex = 0;
            // 
            // cmbCities
            // 
            cmbCities.FormattingEnabled = true;
            cmbCities.Location = new Point(247, 75);
            cmbCities.Name = "cmbCities";
            cmbCities.Size = new Size(151, 28);
            cmbCities.TabIndex = 1;
            cmbCities.SelectedIndexChanged += cmbCities_SelectedIndexChanged;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(425, 30);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(208, 284);
            lstOutput.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(72, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(133, 54);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(247, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(151, 54);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Remove";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRandom
            // 
            btnRandom.Location = new Point(72, 139);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(326, 79);
            btnRandom.TabIndex = 5;
            btnRandom.Text = "Choose Random City";
            btnRandom.UseVisualStyleBackColor = true;
            btnRandom.Click += btnRandom_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 392);
            Controls.Add(btnRandom);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lstOutput);
            Controls.Add(cmbCities);
            Controls.Add(txtCity);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCity;
        private ComboBox cmbCities;
        private ListBox lstOutput;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnRandom;
    }
}

namespace Atestat
{
    partial class Rental
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelMU = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.labelCosId = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonRADD = new System.Windows.Forms.Button();
            this.buttonREDIT = new System.Windows.Forms.Button();
            this.buttonRDELETE = new System.Windows.Forms.Button();
            this.buttonRBack = new System.Windows.Forms.Button();
            this.textBoxRentId = new System.Windows.Forms.TextBox();
            this.textBoxRentName = new System.Windows.Forms.TextBox();
            this.textBoxFees = new System.Windows.Forms.TextBox();
            this.comboBoxCarReg = new System.Windows.Forms.ComboBox();
            this.RetalDate = new System.Windows.Forms.DateTimePicker();
            this.dataGridViewRental = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.ReturnDate = new System.Windows.Forms.DateTimePicker();
            this.comboBoxCustId = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRental)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panel1.Controls.Add(this.labelMU);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1233, 149);
            this.panel1.TabIndex = 4;
            // 
            // labelMU
            // 
            this.labelMU.AutoSize = true;
            this.labelMU.Font = new System.Drawing.Font("Rockwell", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMU.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.labelMU.Location = new System.Drawing.Point(503, 75);
            this.labelMU.Name = "labelMU";
            this.labelMU.Size = new System.Drawing.Size(208, 32);
            this.labelMU.TabIndex = 11;
            this.labelMU.Text = "Manage Rental";
            this.labelMU.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Ravie", 13F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label5.Location = new System.Drawing.Point(1186, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 36);
            this.label5.TabIndex = 10;
            this.label5.Text = "X";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(462, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(355, 48);
            this.label1.TabIndex = 3;
            this.label1.Text = "Your ride, your way!";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 709);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1233, 40);
            this.panel2.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Imprint MT Shadow", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label3.Location = new System.Drawing.Point(571, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 21);
            this.label3.TabIndex = 9;
            this.label3.Text = "@WheelBase";
            // 
            // labelCosId
            // 
            this.labelCosId.AutoSize = true;
            this.labelCosId.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.labelCosId.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelCosId.Location = new System.Drawing.Point(34, 182);
            this.labelCosId.Name = "labelCosId";
            this.labelCosId.Size = new System.Drawing.Size(54, 40);
            this.labelCosId.TabIndex = 21;
            this.labelCosId.Text = "Id";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Location = new System.Drawing.Point(34, 510);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 40);
            this.label2.TabIndex = 22;
            this.label2.Text = "Fees";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label4.Location = new System.Drawing.Point(34, 409);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(213, 40);
            this.label4.TabIndex = 23;
            this.label4.Text = "Rental Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label6.Location = new System.Drawing.Point(36, 353);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 40);
            this.label6.TabIndex = 24;
            this.label6.Text = "Name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label7.Location = new System.Drawing.Point(34, 298);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 40);
            this.label7.TabIndex = 25;
            this.label7.Text = "CustId";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label8.Location = new System.Drawing.Point(34, 239);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(135, 40);
            this.label8.TabIndex = 26;
            this.label8.Text = "CarReg";
            // 
            // buttonRADD
            // 
            this.buttonRADD.BackColor = System.Drawing.Color.Teal;
            this.buttonRADD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRADD.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRADD.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonRADD.Location = new System.Drawing.Point(43, 568);
            this.buttonRADD.Name = "buttonRADD";
            this.buttonRADD.Size = new System.Drawing.Size(135, 50);
            this.buttonRADD.TabIndex = 31;
            this.buttonRADD.Text = "ADD";
            this.buttonRADD.UseVisualStyleBackColor = false;
            this.buttonRADD.Click += new System.EventHandler(this.buttonRADD_Click);
            // 
            // buttonREDIT
            // 
            this.buttonREDIT.BackColor = System.Drawing.Color.Teal;
            this.buttonREDIT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonREDIT.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonREDIT.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonREDIT.Location = new System.Drawing.Point(202, 568);
            this.buttonREDIT.Name = "buttonREDIT";
            this.buttonREDIT.Size = new System.Drawing.Size(135, 50);
            this.buttonREDIT.TabIndex = 32;
            this.buttonREDIT.Text = "EDIT";
            this.buttonREDIT.UseVisualStyleBackColor = false;
            this.buttonREDIT.Click += new System.EventHandler(this.buttonREDIT_Click);
            // 
            // buttonRDELETE
            // 
            this.buttonRDELETE.BackColor = System.Drawing.Color.Teal;
            this.buttonRDELETE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRDELETE.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRDELETE.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonRDELETE.Location = new System.Drawing.Point(357, 568);
            this.buttonRDELETE.Name = "buttonRDELETE";
            this.buttonRDELETE.Size = new System.Drawing.Size(135, 50);
            this.buttonRDELETE.TabIndex = 33;
            this.buttonRDELETE.Text = "DELETE";
            this.buttonRDELETE.UseVisualStyleBackColor = false;
            this.buttonRDELETE.Click += new System.EventHandler(this.buttonRDELETE_Click);
            // 
            // buttonRBack
            // 
            this.buttonRBack.BackColor = System.Drawing.Color.Teal;
            this.buttonRBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRBack.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRBack.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonRBack.Location = new System.Drawing.Point(202, 634);
            this.buttonRBack.Name = "buttonRBack";
            this.buttonRBack.Size = new System.Drawing.Size(135, 50);
            this.buttonRBack.TabIndex = 34;
            this.buttonRBack.Text = "Back";
            this.buttonRBack.UseVisualStyleBackColor = false;
            this.buttonRBack.Click += new System.EventHandler(this.buttonRBack_Click);
            // 
            // textBoxRentId
            // 
            this.textBoxRentId.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxRentId.Location = new System.Drawing.Point(202, 195);
            this.textBoxRentId.Name = "textBoxRentId";
            this.textBoxRentId.Size = new System.Drawing.Size(343, 26);
            this.textBoxRentId.TabIndex = 35;
            // 
            // textBoxRentName
            // 
            this.textBoxRentName.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxRentName.Enabled = false;
            this.textBoxRentName.Location = new System.Drawing.Point(202, 366);
            this.textBoxRentName.Name = "textBoxRentName";
            this.textBoxRentName.Size = new System.Drawing.Size(343, 26);
            this.textBoxRentName.TabIndex = 37;
            // 
            // textBoxFees
            // 
            this.textBoxFees.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxFees.Location = new System.Drawing.Point(202, 523);
            this.textBoxFees.Name = "textBoxFees";
            this.textBoxFees.Size = new System.Drawing.Size(343, 26);
            this.textBoxFees.TabIndex = 38;
            // 
            // comboBoxCarReg
            // 
            this.comboBoxCarReg.FormattingEnabled = true;
            this.comboBoxCarReg.Items.AddRange(new object[] {
            "YES ",
            "NO"});
            this.comboBoxCarReg.Location = new System.Drawing.Point(202, 251);
            this.comboBoxCarReg.Name = "comboBoxCarReg";
            this.comboBoxCarReg.Size = new System.Drawing.Size(243, 28);
            this.comboBoxCarReg.TabIndex = 39;
            this.comboBoxCarReg.SelectedIndexChanged += new System.EventHandler(this.comboBoxCarReg_SelectedIndexChanged);
            this.comboBoxCarReg.SelectionChangeCommitted += new System.EventHandler(this.comboBoxCarReg_SelectionChangeCommitted);
            // 
            // RetalDate
            // 
            this.RetalDate.Location = new System.Drawing.Point(253, 420);
            this.RetalDate.Name = "RetalDate";
            this.RetalDate.Size = new System.Drawing.Size(292, 26);
            this.RetalDate.TabIndex = 40;
            // 
            // dataGridViewRental
            // 
            this.dataGridViewRental.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dataGridViewRental.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRental.Location = new System.Drawing.Point(615, 216);
            this.dataGridViewRental.Name = "dataGridViewRental";
            this.dataGridViewRental.RowHeadersWidth = 62;
            this.dataGridViewRental.RowTemplate.Height = 28;
            this.dataGridViewRental.Size = new System.Drawing.Size(595, 468);
            this.dataGridViewRental.TabIndex = 41;
            this.dataGridViewRental.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridViewRental.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewRental_CellContentClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label9.Location = new System.Drawing.Point(806, 163);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(203, 40);
            this.label9.TabIndex = 42;
            this.label9.Text = "Rental List";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label10.Location = new System.Drawing.Point(36, 460);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(218, 40);
            this.label10.TabIndex = 43;
            this.label10.Text = "Return Date";
            // 
            // ReturnDate
            // 
            this.ReturnDate.Location = new System.Drawing.Point(253, 474);
            this.ReturnDate.Name = "ReturnDate";
            this.ReturnDate.Size = new System.Drawing.Size(292, 26);
            this.ReturnDate.TabIndex = 44;
            // 
            // comboBoxCustId
            // 
            this.comboBoxCustId.FormattingEnabled = true;
            this.comboBoxCustId.Items.AddRange(new object[] {
            "YES ",
            "NO"});
            this.comboBoxCustId.Location = new System.Drawing.Point(202, 310);
            this.comboBoxCustId.Name = "comboBoxCustId";
            this.comboBoxCustId.Size = new System.Drawing.Size(243, 28);
            this.comboBoxCustId.TabIndex = 45;
            this.comboBoxCustId.SelectedIndexChanged += new System.EventHandler(this.comboBoxCustId_SelectedIndexChanged);
            this.comboBoxCustId.SelectionChangeCommitted += new System.EventHandler(this.comboBoxCustId_SelectionChangeCommitted);
            // 
            // Rental
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 749);
            this.Controls.Add(this.comboBoxCustId);
            this.Controls.Add(this.ReturnDate);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dataGridViewRental);
            this.Controls.Add(this.RetalDate);
            this.Controls.Add(this.comboBoxCarReg);
            this.Controls.Add(this.textBoxFees);
            this.Controls.Add(this.textBoxRentName);
            this.Controls.Add(this.textBoxRentId);
            this.Controls.Add(this.buttonRBack);
            this.Controls.Add(this.buttonRDELETE);
            this.Controls.Add(this.buttonREDIT);
            this.Controls.Add(this.buttonRADD);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelCosId);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Rental";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rental";
            this.Load += new System.EventHandler(this.Rental_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRental)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelMU;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelCosId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonRADD;
        private System.Windows.Forms.Button buttonREDIT;
        private System.Windows.Forms.Button buttonRDELETE;
        private System.Windows.Forms.Button buttonRBack;
        private System.Windows.Forms.TextBox textBoxRentId;
        private System.Windows.Forms.TextBox textBoxRentName;
        private System.Windows.Forms.TextBox textBoxFees;
        private System.Windows.Forms.ComboBox comboBoxCarReg;
        private System.Windows.Forms.DateTimePicker RetalDate;
        private System.Windows.Forms.DataGridView dataGridViewRental;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker ReturnDate;
        private System.Windows.Forms.ComboBox comboBoxCustId;
    }
}
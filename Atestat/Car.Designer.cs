namespace Atestat
{
    partial class Car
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
            this.labelId = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxRegNumber = new System.Windows.Forms.TextBox();
            this.textBoxBrand = new System.Windows.Forms.TextBox();
            this.textBoxModel = new System.Windows.Forms.TextBox();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonCADD = new System.Windows.Forms.Button();
            this.buttonCEDIT = new System.Windows.Forms.Button();
            this.buttonCDELETE = new System.Windows.Forms.Button();
            this.buttonCBack = new System.Windows.Forms.Button();
            this.Available = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridViewCar = new System.Windows.Forms.DataGridView();
            this.Search = new System.Windows.Forms.ComboBox();
            this.Refresh = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCar)).BeginInit();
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
            this.panel1.Size = new System.Drawing.Size(1377, 149);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // labelMU
            // 
            this.labelMU.AutoSize = true;
            this.labelMU.Font = new System.Drawing.Font("Rockwell", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMU.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.labelMU.Location = new System.Drawing.Point(595, 96);
            this.labelMU.Name = "labelMU";
            this.labelMU.Size = new System.Drawing.Size(185, 32);
            this.labelMU.TabIndex = 11;
            this.labelMU.Text = "Manage Cars";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Ravie", 13F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label5.Location = new System.Drawing.Point(1325, 9);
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
            this.label1.Location = new System.Drawing.Point(514, 48);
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
            this.panel2.Location = new System.Drawing.Point(0, 832);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1377, 40);
            this.panel2.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Imprint MT Shadow", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label3.Location = new System.Drawing.Point(646, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 21);
            this.label3.TabIndex = 9;
            this.label3.Text = "@WheelBase";
            // 
            // labelId
            // 
            this.labelId.AutoSize = true;
            this.labelId.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.labelId.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelId.Location = new System.Drawing.Point(12, 197);
            this.labelId.Name = "labelId";
            this.labelId.Size = new System.Drawing.Size(217, 40);
            this.labelId.TabIndex = 19;
            this.labelId.Text = "Reg Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Location = new System.Drawing.Point(52, 459);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 40);
            this.label2.TabIndex = 20;
            this.label2.Text = "Price";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label4.Location = new System.Drawing.Point(52, 372);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 40);
            this.label4.TabIndex = 21;
            this.label4.Text = "Model";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label6.Location = new System.Drawing.Point(52, 289);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 40);
            this.label6.TabIndex = 22;
            this.label6.Text = "Brand";
            // 
            // textBoxRegNumber
            // 
            this.textBoxRegNumber.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxRegNumber.Location = new System.Drawing.Point(223, 210);
            this.textBoxRegNumber.Name = "textBoxRegNumber";
            this.textBoxRegNumber.Size = new System.Drawing.Size(343, 26);
            this.textBoxRegNumber.TabIndex = 23;
            // 
            // textBoxBrand
            // 
            this.textBoxBrand.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxBrand.Location = new System.Drawing.Point(223, 302);
            this.textBoxBrand.Name = "textBoxBrand";
            this.textBoxBrand.Size = new System.Drawing.Size(343, 26);
            this.textBoxBrand.TabIndex = 24;
            // 
            // textBoxModel
            // 
            this.textBoxModel.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxModel.Location = new System.Drawing.Point(223, 386);
            this.textBoxModel.Name = "textBoxModel";
            this.textBoxModel.Size = new System.Drawing.Size(343, 26);
            this.textBoxModel.TabIndex = 25;
            this.textBoxModel.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxPrice.Location = new System.Drawing.Point(223, 472);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(343, 26);
            this.textBoxPrice.TabIndex = 26;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label7.Location = new System.Drawing.Point(957, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(151, 40);
            this.label7.TabIndex = 28;
            this.label7.Text = "Car List";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // buttonCADD
            // 
            this.buttonCADD.BackColor = System.Drawing.Color.Teal;
            this.buttonCADD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCADD.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCADD.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCADD.Location = new System.Drawing.Point(94, 623);
            this.buttonCADD.Name = "buttonCADD";
            this.buttonCADD.Size = new System.Drawing.Size(135, 50);
            this.buttonCADD.TabIndex = 29;
            this.buttonCADD.Text = "ADD";
            this.buttonCADD.UseVisualStyleBackColor = false;
            this.buttonCADD.Click += new System.EventHandler(this.buttonCADD_Click);
            // 
            // buttonCEDIT
            // 
            this.buttonCEDIT.BackColor = System.Drawing.Color.Teal;
            this.buttonCEDIT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCEDIT.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCEDIT.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCEDIT.Location = new System.Drawing.Point(293, 623);
            this.buttonCEDIT.Name = "buttonCEDIT";
            this.buttonCEDIT.Size = new System.Drawing.Size(135, 50);
            this.buttonCEDIT.TabIndex = 30;
            this.buttonCEDIT.Text = "EDIT";
            this.buttonCEDIT.UseVisualStyleBackColor = false;
            this.buttonCEDIT.Click += new System.EventHandler(this.buttonCEDIT_Click);
            // 
            // buttonCDELETE
            // 
            this.buttonCDELETE.BackColor = System.Drawing.Color.Teal;
            this.buttonCDELETE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCDELETE.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCDELETE.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCDELETE.Location = new System.Drawing.Point(489, 623);
            this.buttonCDELETE.Name = "buttonCDELETE";
            this.buttonCDELETE.Size = new System.Drawing.Size(135, 50);
            this.buttonCDELETE.TabIndex = 31;
            this.buttonCDELETE.Text = "DELETE";
            this.buttonCDELETE.UseVisualStyleBackColor = false;
            this.buttonCDELETE.Click += new System.EventHandler(this.buttonCDELETE_Click);
            // 
            // buttonCBack
            // 
            this.buttonCBack.BackColor = System.Drawing.Color.Teal;
            this.buttonCBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCBack.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCBack.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCBack.Location = new System.Drawing.Point(293, 707);
            this.buttonCBack.Name = "buttonCBack";
            this.buttonCBack.Size = new System.Drawing.Size(135, 50);
            this.buttonCBack.TabIndex = 32;
            this.buttonCBack.Text = "Back";
            this.buttonCBack.UseVisualStyleBackColor = false;
            this.buttonCBack.Click += new System.EventHandler(this.buttonCBack_Click);
            // 
            // Available
            // 
            this.Available.FormattingEnabled = true;
            this.Available.Items.AddRange(new object[] {
            "YES",
            "NO"});
            this.Available.Location = new System.Drawing.Point(223, 548);
            this.Available.Name = "Available";
            this.Available.Size = new System.Drawing.Size(193, 28);
            this.Available.TabIndex = 33;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label8.Location = new System.Drawing.Point(32, 536);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(173, 40);
            this.label8.TabIndex = 34;
            this.label8.Text = "Available";
            // 
            // dataGridViewCar
            // 
            this.dataGridViewCar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCar.Location = new System.Drawing.Point(702, 279);
            this.dataGridViewCar.Name = "dataGridViewCar";
            this.dataGridViewCar.RowHeadersWidth = 62;
            this.dataGridViewCar.RowTemplate.Height = 28;
            this.dataGridViewCar.Size = new System.Drawing.Size(641, 524);
            this.dataGridViewCar.TabIndex = 35;
            this.dataGridViewCar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCar_CellClick);
            this.dataGridViewCar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCar_CellContentClick);
            // 
            // Search
            // 
            this.Search.FormattingEnabled = true;
            this.Search.Items.AddRange(new object[] {
            "Available",
            "Rented"});
            this.Search.Location = new System.Drawing.Point(878, 233);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(173, 28);
            this.Search.TabIndex = 36;
            this.Search.SelectionChangeCommitted += new System.EventHandler(this.Search_SelectionChangeCommitted);
            // 
            // Refresh
            // 
            this.Refresh.BackColor = System.Drawing.Color.Teal;
            this.Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Refresh.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Refresh.ForeColor = System.Drawing.SystemColors.Control;
            this.Refresh.Location = new System.Drawing.Point(1057, 222);
            this.Refresh.Name = "Refresh";
            this.Refresh.Size = new System.Drawing.Size(135, 51);
            this.Refresh.TabIndex = 37;
            this.Refresh.Text = "Refresh";
            this.Refresh.UseVisualStyleBackColor = false;
            this.Refresh.Click += new System.EventHandler(this.Refresh_Click);
            // 
            // Car
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1377, 872);
            this.Controls.Add(this.Refresh);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.dataGridViewCar);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Available);
            this.Controls.Add(this.buttonCBack);
            this.Controls.Add(this.buttonCDELETE);
            this.Controls.Add(this.buttonCEDIT);
            this.Controls.Add(this.buttonCADD);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBoxPrice);
            this.Controls.Add(this.textBoxModel);
            this.Controls.Add(this.textBoxBrand);
            this.Controls.Add(this.textBoxRegNumber);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelId);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Car";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Car";
            this.Load += new System.EventHandler(this.Car_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCar)).EndInit();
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
        private System.Windows.Forms.Label labelId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxRegNumber;
        private System.Windows.Forms.TextBox textBoxBrand;
        private System.Windows.Forms.TextBox textBoxModel;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonCADD;
        private System.Windows.Forms.Button buttonCEDIT;
        private System.Windows.Forms.Button buttonCDELETE;
        private System.Windows.Forms.Button buttonCBack;
        private System.Windows.Forms.ComboBox Available;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridViewCar;
        private System.Windows.Forms.ComboBox Search;
        private System.Windows.Forms.Button Refresh;
    }
}
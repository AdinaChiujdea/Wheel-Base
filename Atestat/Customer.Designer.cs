namespace Atestat
{
    partial class Customer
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
            this.labelCosName = new System.Windows.Forms.Label();
            this.labelAddress = new System.Windows.Forms.Label();
            this.textBoxCosId = new System.Windows.Forms.TextBox();
            this.textBoxCosName = new System.Windows.Forms.TextBox();
            this.textBoxCosAddress = new System.Windows.Forms.TextBox();
            this.dataGridViewCustomer = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonCosADD = new System.Windows.Forms.Button();
            this.buttonCosEDIT = new System.Windows.Forms.Button();
            this.buttonCosDELETE = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            this.labelPhone = new System.Windows.Forms.Label();
            this.textBoxCosPhone = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCustomer)).BeginInit();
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
            this.panel1.Size = new System.Drawing.Size(1238, 149);
            this.panel1.TabIndex = 3;
            // 
            // labelMU
            // 
            this.labelMU.AutoSize = true;
            this.labelMU.Font = new System.Drawing.Font("Rockwell", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMU.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.labelMU.Location = new System.Drawing.Point(503, 75);
            this.labelMU.Name = "labelMU";
            this.labelMU.Size = new System.Drawing.Size(251, 32);
            this.labelMU.TabIndex = 11;
            this.labelMU.Text = "Manage Customer";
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
            this.panel2.Location = new System.Drawing.Point(0, 734);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1238, 40);
            this.panel2.TabIndex = 19;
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
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // labelCosId
            // 
            this.labelCosId.AutoSize = true;
            this.labelCosId.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.labelCosId.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelCosId.Location = new System.Drawing.Point(51, 179);
            this.labelCosId.Name = "labelCosId";
            this.labelCosId.Size = new System.Drawing.Size(54, 40);
            this.labelCosId.TabIndex = 20;
            this.labelCosId.Text = "Id";
            // 
            // labelCosName
            // 
            this.labelCosName.AutoSize = true;
            this.labelCosName.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.labelCosName.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelCosName.Location = new System.Drawing.Point(51, 259);
            this.labelCosName.Name = "labelCosName";
            this.labelCosName.Size = new System.Drawing.Size(109, 40);
            this.labelCosName.TabIndex = 21;
            this.labelCosName.Text = "Name";
            // 
            // labelAddress
            // 
            this.labelAddress.AutoSize = true;
            this.labelAddress.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.labelAddress.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelAddress.Location = new System.Drawing.Point(51, 339);
            this.labelAddress.Name = "labelAddress";
            this.labelAddress.Size = new System.Drawing.Size(144, 40);
            this.labelAddress.TabIndex = 22;
            this.labelAddress.Text = "Address";
            // 
            // textBoxCosId
            // 
            this.textBoxCosId.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxCosId.Location = new System.Drawing.Point(241, 192);
            this.textBoxCosId.Name = "textBoxCosId";
            this.textBoxCosId.Size = new System.Drawing.Size(343, 26);
            this.textBoxCosId.TabIndex = 24;
            // 
            // textBoxCosName
            // 
            this.textBoxCosName.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxCosName.Location = new System.Drawing.Point(241, 273);
            this.textBoxCosName.Name = "textBoxCosName";
            this.textBoxCosName.Size = new System.Drawing.Size(343, 26);
            this.textBoxCosName.TabIndex = 25;
            // 
            // textBoxCosAddress
            // 
            this.textBoxCosAddress.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxCosAddress.Location = new System.Drawing.Point(241, 352);
            this.textBoxCosAddress.Name = "textBoxCosAddress";
            this.textBoxCosAddress.Size = new System.Drawing.Size(343, 26);
            this.textBoxCosAddress.TabIndex = 26;
            // 
            // dataGridViewCustomer
            // 
            this.dataGridViewCustomer.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dataGridViewCustomer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCustomer.Location = new System.Drawing.Point(658, 207);
            this.dataGridViewCustomer.Name = "dataGridViewCustomer";
            this.dataGridViewCustomer.RowHeadersWidth = 62;
            this.dataGridViewCustomer.RowTemplate.Height = 28;
            this.dataGridViewCustomer.Size = new System.Drawing.Size(557, 503);
            this.dataGridViewCustomer.TabIndex = 36;
            this.dataGridViewCustomer.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCustomer_CellClick);
            this.dataGridViewCustomer.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCustomer_CellContentClick);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label6.Location = new System.Drawing.Point(813, 152);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(244, 40);
            this.label6.TabIndex = 37;
            this.label6.Text = "Customer List";
            // 
            // buttonCosADD
            // 
            this.buttonCosADD.BackColor = System.Drawing.Color.Teal;
            this.buttonCosADD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCosADD.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCosADD.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCosADD.Location = new System.Drawing.Point(83, 538);
            this.buttonCosADD.Name = "buttonCosADD";
            this.buttonCosADD.Size = new System.Drawing.Size(135, 50);
            this.buttonCosADD.TabIndex = 30;
            this.buttonCosADD.Text = "ADD";
            this.buttonCosADD.UseVisualStyleBackColor = false;
            this.buttonCosADD.Click += new System.EventHandler(this.buttonCosADD_Click);
            // 
            // buttonCosEDIT
            // 
            this.buttonCosEDIT.BackColor = System.Drawing.Color.Teal;
            this.buttonCosEDIT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCosEDIT.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCosEDIT.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCosEDIT.Location = new System.Drawing.Point(269, 538);
            this.buttonCosEDIT.Name = "buttonCosEDIT";
            this.buttonCosEDIT.Size = new System.Drawing.Size(135, 50);
            this.buttonCosEDIT.TabIndex = 38;
            this.buttonCosEDIT.Text = "EDIT";
            this.buttonCosEDIT.UseVisualStyleBackColor = false;
            this.buttonCosEDIT.Click += new System.EventHandler(this.buttonCosEDIT_Click);
            // 
            // buttonCosDELETE
            // 
            this.buttonCosDELETE.BackColor = System.Drawing.Color.Teal;
            this.buttonCosDELETE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCosDELETE.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCosDELETE.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonCosDELETE.Location = new System.Drawing.Point(449, 538);
            this.buttonCosDELETE.Name = "buttonCosDELETE";
            this.buttonCosDELETE.Size = new System.Drawing.Size(135, 50);
            this.buttonCosDELETE.TabIndex = 39;
            this.buttonCosDELETE.Text = "DELETE";
            this.buttonCosDELETE.UseVisualStyleBackColor = false;
            this.buttonCosDELETE.Click += new System.EventHandler(this.buttonCosDELETE_Click);
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.Teal;
            this.buttonBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBack.Font = new System.Drawing.Font("Gill Sans Ultra Bold Condensed", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBack.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonBack.Location = new System.Drawing.Point(269, 619);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(135, 50);
            this.buttonBack.TabIndex = 40;
            this.buttonBack.Text = "Back";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Font = new System.Drawing.Font("Modern No. 20", 19F, System.Drawing.FontStyle.Bold);
            this.labelPhone.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelPhone.Location = new System.Drawing.Point(51, 423);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(120, 40);
            this.labelPhone.TabIndex = 41;
            this.labelPhone.Text = "Phone";
            // 
            // textBoxCosPhone
            // 
            this.textBoxCosPhone.BackColor = System.Drawing.Color.Honeydew;
            this.textBoxCosPhone.Location = new System.Drawing.Point(241, 436);
            this.textBoxCosPhone.Name = "textBoxCosPhone";
            this.textBoxCosPhone.Size = new System.Drawing.Size(343, 26);
            this.textBoxCosPhone.TabIndex = 42;
            // 
            // Customer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1238, 774);
            this.Controls.Add(this.textBoxCosPhone);
            this.Controls.Add(this.labelPhone);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonCosDELETE);
            this.Controls.Add(this.buttonCosEDIT);
            this.Controls.Add(this.buttonCosADD);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dataGridViewCustomer);
            this.Controls.Add(this.textBoxCosAddress);
            this.Controls.Add(this.textBoxCosName);
            this.Controls.Add(this.textBoxCosId);
            this.Controls.Add(this.labelAddress);
            this.Controls.Add(this.labelCosName);
            this.Controls.Add(this.labelCosId);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Customer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer";
            this.Load += new System.EventHandler(this.Customer_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCustomer)).EndInit();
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
        private System.Windows.Forms.Label labelCosName;
        private System.Windows.Forms.Label labelAddress;
        private System.Windows.Forms.TextBox textBoxCosId;
        private System.Windows.Forms.TextBox textBoxCosName;
        private System.Windows.Forms.TextBox textBoxCosAddress;
        private System.Windows.Forms.DataGridView dataGridViewCustomer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonCosADD;
        private System.Windows.Forms.Button buttonCosEDIT;
        private System.Windows.Forms.Button buttonCosDELETE;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.TextBox textBoxCosPhone;
    }
}
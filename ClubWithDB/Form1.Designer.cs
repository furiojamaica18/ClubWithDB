namespace ClubWithDB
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
            label1 = new Label();
            txtStuentID = new TextBox();
            label2 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            txtAge = new TextBox();
            label4 = new Label();
            txtFirstName = new TextBox();
            label5 = new Label();
            txtMiddleName = new TextBox();
            label6 = new Label();
            cmbGender = new ComboBox();
            label7 = new Label();
            cmbProgram = new ComboBox();
            btnRegister = new Button();
            btnUpdate = new Button();
            label8 = new Label();
            dataGridView1 = new DataGridView();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 0;
            label1.Text = "Student ID:";
            // 
            // txtStuentID
            // 
            txtStuentID.Location = new Point(12, 29);
            txtStuentID.Name = "txtStuentID";
            txtStuentID.Size = new Size(191, 23);
            txtStuentID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 55);
            label2.Name = "label2";
            label2.Size = new Size(73, 17);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(12, 75);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(209, 23);
            txtLastName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 101);
            label3.Name = "label3";
            label3.Size = new Size(34, 17);
            label3.TabIndex = 4;
            label3.Text = "Age:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(12, 121);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(233, 55);
            label4.Name = "label4";
            label4.Size = new Size(74, 17);
            label4.TabIndex = 6;
            label4.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(233, 75);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(209, 23);
            txtFirstName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(451, 55);
            label5.Name = "label5";
            label5.Size = new Size(91, 17);
            label5.TabIndex = 8;
            label5.Text = "Middle Name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(451, 75);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(209, 23);
            txtMiddleName.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(233, 101);
            label6.Name = "label6";
            label6.Size = new Size(54, 17);
            label6.TabIndex = 10;
            label6.Text = "Gender:";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(233, 121);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(121, 23);
            cmbGender.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(451, 9);
            label7.Name = "label7";
            label7.Size = new Size(62, 17);
            label7.TabIndex = 12;
            label7.Text = "Program:";
            // 
            // cmbProgram
            // 
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Location = new Point(451, 29);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(236, 23);
            cmbProgram.TabIndex = 13;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(713, 12);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(713, 49);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 184);
            label8.Name = "label8";
            label8.Size = new Size(158, 21);
            label8.TabIndex = 16;
            label8.Text = "List of Club Members";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 208);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(675, 196);
            dataGridView1.TabIndex = 17;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(713, 208);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 18;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 416);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView1);
            Controls.Add(label8);
            Controls.Add(btnUpdate);
            Controls.Add(btnRegister);
            Controls.Add(cmbProgram);
            Controls.Add(label7);
            Controls.Add(cmbGender);
            Controls.Add(label6);
            Controls.Add(txtMiddleName);
            Controls.Add(label5);
            Controls.Add(txtFirstName);
            Controls.Add(label4);
            Controls.Add(txtAge);
            Controls.Add(label3);
            Controls.Add(txtLastName);
            Controls.Add(label2);
            Controls.Add(txtStuentID);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtStuentID;
        private Label label2;
        private TextBox txtLastName;
        private Label label3;
        private TextBox txtAge;
        private Label label4;
        private TextBox txtFirstName;
        private Label label5;
        private TextBox txtMiddleName;
        private Label label6;
        private ComboBox cmbGender;
        private Label label7;
        private ComboBox cmbProgram;
        private Button btnRegister;
        private Button btnUpdate;
        private Label label8;
        private DataGridView dataGridView1;
        private Button btnRefresh;
    }
}

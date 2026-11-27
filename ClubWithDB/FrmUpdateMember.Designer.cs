namespace ClubWithDB
{
    partial class FrmUpdateMember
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
            label1 = new Label();
            cmbStudentID = new ComboBox();
            label2 = new Label();
            txtLname = new TextBox();
            label3 = new Label();
            txtFname = new TextBox();
            label4 = new Label();
            txtMname = new TextBox();
            label5 = new Label();
            txtEdge = new TextBox();
            label6 = new Label();
            cbGender = new ComboBox();
            label7 = new Label();
            cbProgram = new ComboBox();
            btnConfirm = new Button();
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
            // cmbStudentID
            // 
            cmbStudentID.FormattingEnabled = true;
            cmbStudentID.Location = new Point(12, 29);
            cmbStudentID.Name = "cmbStudentID";
            cmbStudentID.Size = new Size(235, 23);
            cmbStudentID.TabIndex = 1;
            cmbStudentID.SelectedIndexChanged += cmbStudentID_SelectedIndexChanged;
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
            // txtLname
            // 
            txtLname.Location = new Point(12, 75);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(187, 23);
            txtLname.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 101);
            label3.Name = "label3";
            label3.Size = new Size(74, 17);
            label3.TabIndex = 4;
            label3.Text = "First Name:";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(12, 121);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(187, 23);
            txtFname.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 147);
            label4.Name = "label4";
            label4.Size = new Size(91, 17);
            label4.TabIndex = 6;
            label4.Text = "Middle Name:";
            // 
            // txtMname
            // 
            txtMname.Location = new Point(12, 167);
            txtMname.Name = "txtMname";
            txtMname.Size = new Size(187, 23);
            txtMname.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 193);
            label5.Name = "label5";
            label5.Size = new Size(34, 17);
            label5.TabIndex = 8;
            label5.Text = "Age:";
            // 
            // txtEdge
            // 
            txtEdge.Location = new Point(12, 213);
            txtEdge.Name = "txtEdge";
            txtEdge.Size = new Size(100, 23);
            txtEdge.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 239);
            label6.Name = "label6";
            label6.Size = new Size(54, 17);
            label6.TabIndex = 10;
            label6.Text = "Gender:";
            // 
            // cbGender
            // 
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(12, 259);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(121, 23);
            cbGender.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 285);
            label7.Name = "label7";
            label7.Size = new Size(62, 17);
            label7.TabIndex = 12;
            label7.Text = "Program:";
            // 
            // cbProgram
            // 
            cbProgram.FormattingEnabled = true;
            cbProgram.Location = new Point(12, 305);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(235, 23);
            cbProgram.TabIndex = 13;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(77, 353);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(98, 31);
            btnConfirm.TabIndex = 14;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(259, 391);
            Controls.Add(btnConfirm);
            Controls.Add(cbProgram);
            Controls.Add(label7);
            Controls.Add(cbGender);
            Controls.Add(label6);
            Controls.Add(txtEdge);
            Controls.Add(label5);
            Controls.Add(txtMname);
            Controls.Add(label4);
            Controls.Add(txtFname);
            Controls.Add(label3);
            Controls.Add(txtLname);
            Controls.Add(label2);
            Controls.Add(cmbStudentID);
            Controls.Add(label1);
            Name = "FrmUpdateMember";
            Text = "FrmUpdateMember";
            Load += FrmUpdateMember_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbStudentID;
        private Label label2;
        private TextBox txtLname;
        private Label label3;
        private TextBox txtFname;
        private Label label4;
        private TextBox txtMname;
        private Label label5;
        private TextBox txtEdge;
        private Label label6;
        private ComboBox cbGender;
        private Label label7;
        private ComboBox cbProgram;
        private Button btnConfirm;
    }
}
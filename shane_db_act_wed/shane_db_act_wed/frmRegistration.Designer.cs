namespace shane_db_act_wed
{
    partial class frmRegistration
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
            txtFirstname = new TextBox();
            txtLastName = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtAge = new TextBox();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(82, 49);
            label1.Name = "label1";
            label1.Size = new Size(327, 25);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // txtFirstname
            // 
            txtFirstname.BorderStyle = BorderStyle.FixedSingle;
            txtFirstname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstname.Location = new Point(203, 102);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(237, 29);
            txtFirstname.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(203, 137);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(237, 29);
            txtLastName.TabIndex = 2;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(203, 172);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(237, 29);
            cmbCourse.TabIndex = 3;
            cmbCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(203, 207);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(237, 29);
            cmbSection.TabIndex = 4;
            // 
            // txtAge
            // 
            txtAge.BorderStyle = BorderStyle.FixedSingle;
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(203, 242);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(237, 29);
            txtAge.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(203, 277);
            button1.Name = "button1";
            button1.Size = new Size(237, 53);
            button1.TabIndex = 6;
            button1.Text = "SAVE RECORD";
            button1.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(90, 104);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 7;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(92, 145);
            label3.Name = "label3";
            label3.Size = new Size(94, 21);
            label3.TabIndex = 8;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(120, 180);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 9;
            label4.Text = "Course:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(115, 215);
            label5.Name = "label5";
            label5.Size = new Size(71, 21);
            label5.TabIndex = 10;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(142, 250);
            label6.Name = "label6";
            label6.Size = new Size(44, 21);
            label6.TabIndex = 11;
            label6.Text = "Age:";
            // 
            // frmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(577, 389);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(txtAge);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstname);
            Controls.Add(label1);
            Name = "frmRegistration";
            Text = "frmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtFirstname;
        private TextBox txtLastName;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtAge;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
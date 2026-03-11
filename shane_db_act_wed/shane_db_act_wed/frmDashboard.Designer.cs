namespace shane_db_act_wed
{
    partial class frmDashboard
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
            btnReg = new Button();
            btnNew = new Button();
            SuspendLayout();
            // 
            // btnReg
            // 
            btnReg.BackColor = SystemColors.ActiveBorder;
            btnReg.FlatStyle = FlatStyle.Popup;
            btnReg.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReg.Location = new Point(62, 114);
            btnReg.Name = "btnReg";
            btnReg.Size = new Size(279, 74);
            btnReg.TabIndex = 0;
            btnReg.Text = "Register Student";
            btnReg.UseVisualStyleBackColor = false;
            btnReg.Click += btnReg_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = SystemColors.ActiveBorder;
            btnNew.FlatStyle = FlatStyle.Popup;
            btnNew.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNew.ForeColor = SystemColors.ActiveCaptionText;
            btnNew.Location = new Point(425, 114);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(279, 74);
            btnNew.TabIndex = 1;
            btnNew.Text = "Student List";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(774, 296);
            Controls.Add(btnNew);
            Controls.Add(btnReg);
            Name = "frmDashboard";
            Text = "frmDashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnReg;
        private Button btnNew;
    }
}
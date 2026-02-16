namespace _11_January.Forms
{
    partial class EmployeeCardForm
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
            picBoxempPhoto = new PictureBox();
            lbl_empFullname = new Label();
            lbl_empPosition = new Label();
            lbl_empBranch = new Label();
            lbl_empEmail = new Label();
            lbl_empPhone = new Label();
            btn_editEmployee = new Button();
            txt_empFullname = new TextBox();
            txt_empPosition = new TextBox();
            txt_empBranch = new TextBox();
            txt_empEmail = new TextBox();
            txt_empPhone = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picBoxempPhoto).BeginInit();
            SuspendLayout();
            // 
            // picBoxempPhoto
            // 
            picBoxempPhoto.BorderStyle = BorderStyle.FixedSingle;
            picBoxempPhoto.Location = new Point(12, 12);
            picBoxempPhoto.Name = "picBoxempPhoto";
            picBoxempPhoto.Size = new Size(150, 150);
            picBoxempPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picBoxempPhoto.TabIndex = 0;
            picBoxempPhoto.TabStop = false;
            // 
            // lbl_empFullname
            // 
            lbl_empFullname.AutoSize = true;
            lbl_empFullname.Location = new Point(168, 12);
            lbl_empFullname.Name = "lbl_empFullname";
            lbl_empFullname.Size = new Size(38, 15);
            lbl_empFullname.TabIndex = 1;
            lbl_empFullname.Text = "label1";
            // 
            // lbl_empPosition
            // 
            lbl_empPosition.AutoSize = true;
            lbl_empPosition.Location = new Point(168, 36);
            lbl_empPosition.Name = "lbl_empPosition";
            lbl_empPosition.Size = new Size(38, 15);
            lbl_empPosition.TabIndex = 2;
            lbl_empPosition.Text = "label2";
            // 
            // lbl_empBranch
            // 
            lbl_empBranch.AutoSize = true;
            lbl_empBranch.Location = new Point(168, 64);
            lbl_empBranch.Name = "lbl_empBranch";
            lbl_empBranch.Size = new Size(38, 15);
            lbl_empBranch.TabIndex = 3;
            lbl_empBranch.Text = "label3";
            // 
            // lbl_empEmail
            // 
            lbl_empEmail.AutoSize = true;
            lbl_empEmail.Location = new Point(168, 90);
            lbl_empEmail.Name = "lbl_empEmail";
            lbl_empEmail.Size = new Size(38, 15);
            lbl_empEmail.TabIndex = 4;
            lbl_empEmail.Text = "label4";
            // 
            // lbl_empPhone
            // 
            lbl_empPhone.AutoSize = true;
            lbl_empPhone.Location = new Point(168, 116);
            lbl_empPhone.Name = "lbl_empPhone";
            lbl_empPhone.Size = new Size(38, 15);
            lbl_empPhone.TabIndex = 5;
            lbl_empPhone.Text = "label5";
            // 
            // btn_editEmployee
            // 
            btn_editEmployee.Location = new Point(12, 415);
            btn_editEmployee.Name = "btn_editEmployee";
            btn_editEmployee.Size = new Size(75, 23);
            btn_editEmployee.TabIndex = 6;
            btn_editEmployee.Text = "Изменить";
            btn_editEmployee.UseVisualStyleBackColor = true;
            btn_editEmployee.Click += btn_editEmployee_Click;
            // 
            // txt_empFullname
            // 
            txt_empFullname.Location = new Point(168, 9);
            txt_empFullname.Name = "txt_empFullname";
            txt_empFullname.Size = new Size(300, 23);
            txt_empFullname.TabIndex = 7;
            txt_empFullname.Visible = false;
            // 
            // txt_empPosition
            // 
            txt_empPosition.Location = new Point(168, 33);
            txt_empPosition.Name = "txt_empPosition";
            txt_empPosition.Size = new Size(300, 23);
            txt_empPosition.TabIndex = 8;
            txt_empPosition.Visible = false;
            // 
            // txt_empBranch
            // 
            txt_empBranch.Location = new Point(168, 61);
            txt_empBranch.Name = "txt_empBranch";
            txt_empBranch.Size = new Size(300, 23);
            txt_empBranch.TabIndex = 9;
            txt_empBranch.Visible = false;
            // 
            // txt_empEmail
            // 
            txt_empEmail.Location = new Point(168, 87);
            txt_empEmail.Name = "txt_empEmail";
            txt_empEmail.Size = new Size(300, 23);
            txt_empEmail.TabIndex = 10;
            txt_empEmail.Visible = false;
            // 
            // txt_empPhone
            // 
            txt_empPhone.Location = new Point(168, 113);
            txt_empPhone.Name = "txt_empPhone";
            txt_empPhone.Size = new Size(300, 23);
            txt_empPhone.TabIndex = 11;
            txt_empPhone.Visible = false;
            // 
            // EmployeeCardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_editEmployee);
            Controls.Add(lbl_empPhone);
            Controls.Add(lbl_empEmail);
            Controls.Add(lbl_empBranch);
            Controls.Add(lbl_empPosition);
            Controls.Add(lbl_empFullname);
            Controls.Add(picBoxempPhoto);
            Controls.Add(txt_empFullname);
            Controls.Add(txt_empPosition);
            Controls.Add(txt_empBranch);
            Controls.Add(txt_empEmail);
            Controls.Add(txt_empPhone);
            Name = "EmployeeCardForm";
            Text = "EmployeeCardForm";
            Load += EmployeeCardForm_Load;
            ((System.ComponentModel.ISupportInitialize)picBoxempPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();


        }

        #endregion

        private PictureBox picBoxempPhoto;
        private Label lbl_empFullname;
        private Label lbl_empPosition;
        private Label lbl_empBranch;
        private Label lbl_empEmail;
        private Label lbl_empPhone;
        private Button btn_editEmployee;

        private TextBox txt_empFullname;
        private TextBox txt_empPosition;
        private TextBox txt_empBranch;
        private TextBox txt_empEmail;
        private TextBox txt_empPhone;
    }
}
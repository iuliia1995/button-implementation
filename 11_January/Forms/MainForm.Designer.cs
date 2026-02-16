namespace _11_January.Forms
{
    partial class MainForm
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
            listView_employees = new ListView();
            SuspendLayout();
            // 
            // listView_employees
            // 
            listView_employees.Alignment = ListViewAlignment.Default;
            listView_employees.BorderStyle = BorderStyle.FixedSingle;
            listView_employees.Dock = DockStyle.Fill;
            listView_employees.HeaderStyle = ColumnHeaderStyle.None;
            listView_employees.Location = new Point(0, 0);
            listView_employees.MultiSelect = false;
            listView_employees.Name = "listView_employees";
            listView_employees.Size = new Size(800, 446);
            listView_employees.TabIndex = 0;
            listView_employees.UseCompatibleStateImageBehavior = false;
            listView_employees.View = View.SmallIcon;
            listView_employees.SelectedIndexChanged += listView_employees_SelectedIndexChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 446);
            Controls.Add(listView_employees);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
        }

        #endregion

        private ListView listView_employees;
    }
}
using _11_January.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11_January.Forms
{
    public partial class EmployeeCardForm : Form
    {
        private bool isEditMode = false;
        private Employee currentEmployee;
        public EmployeeCardForm(Models.Employee? selected_emp)
        {
            InitializeComponent();
            currentEmployee = selected_emp; // Сохраняем сотрудника
            LoadData(selected_emp);

            isEditMode = false;
            btn_editEmployee.Text = "Изменить";
        }

        private void LoadData(Employee selected_emp)
        {
            string path_to_photo = Path.Combine(Application.StartupPath, "res", "images", "default.png");

            lbl_empFullname.Text = selected_emp.FullName;
            lbl_empPosition.Text = selected_emp.Position;
            lbl_empBranch.Text = selected_emp.Branch;
            lbl_empPhone.Text = selected_emp.Phone;
            lbl_empEmail.Text = selected_emp.WorkEmail;

            if (selected_emp.PhotoFileName != null && selected_emp.PhotoFileName != "null" && File.Exists(path_to_photo))
            {
                picBoxempPhoto.ImageLocation = path_to_photo;
                picBoxempPhoto.Visible = true;
            }
            else
            {
                picBoxempPhoto.Visible = false;
            }
            //привет.
        }

        private void EmployeeCardForm_Load(object sender, EventArgs e)
        {

        }

        private void btn_editEmployee_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                txt_empFullname.Text = lbl_empFullname.Text;
                txt_empPosition.Text = lbl_empPosition.Text;
                txt_empBranch.Text = lbl_empBranch.Text;
                txt_empEmail.Text = lbl_empEmail.Text;
                txt_empPhone.Text = lbl_empPhone.Text;

                lbl_empFullname.Visible = false;
                lbl_empPosition.Visible = false;
                lbl_empBranch.Visible = false;
                lbl_empEmail.Visible = false;
                lbl_empPhone.Visible = false;

                txt_empFullname.Visible = true;
                txt_empPosition.Visible = true;
                txt_empBranch.Visible = true;
                txt_empEmail.Visible = true;
                txt_empPhone.Visible = true;

                btn_editEmployee.Text = "Сохранить";

                isEditMode = true;
            }
            else
            {
                currentEmployee.FullName = txt_empFullname.Text;
                currentEmployee.Position = txt_empPosition.Text;
                currentEmployee.Branch = txt_empBranch.Text;
                currentEmployee.WorkEmail = txt_empEmail.Text;
                currentEmployee.Phone = txt_empPhone.Text;

                lbl_empFullname.Text = txt_empFullname.Text;
                lbl_empPosition.Text = txt_empPosition.Text;
                lbl_empBranch.Text = txt_empBranch.Text;
                lbl_empEmail.Text = txt_empEmail.Text;
                lbl_empPhone.Text = txt_empPhone.Text;

                txt_empFullname.Visible = false;
                txt_empPosition.Visible = false;
                txt_empBranch.Visible = false;
                txt_empEmail.Visible = false;
                txt_empPhone.Visible = false;

                lbl_empFullname.Visible = true;
                lbl_empPosition.Visible = true;
                lbl_empBranch.Visible = true;
                lbl_empEmail.Visible = true;
                lbl_empPhone.Visible = true;

                btn_editEmployee.Text = "Изменить";

                isEditMode = false;
            }
        }
    }
}

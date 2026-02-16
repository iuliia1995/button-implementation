using _11_January.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11_January.Forms
{
    public partial class MainForm : Form
    {
        private List<Employee> employees = new List<Employee>();

        public MainForm()
        {
            InitializeComponent();
            LoadData();
            InsertData();
        }
        //привет.

        public void LoadData()
        {
            employees = new List<Employee>
            {
                new Employee
                    {
                        FullName = "Брекоткин Евгений Анатольевич",
                        Position = "Руководитель отдела по найму сотрудников",
                        Branch = "Уфа",
                        WorkEmail = "brekottkin1999@mail.ru",
                        Phone = "89174901234",
                        PhotoFileName = "null"
                    }
            };
        }

        private void InsertData()
        {
            listView_employees.Items.Clear(); //Визуально подчищаем таблицу

            foreach (var emp in employees)
            {
                var zapis = new ListViewItem(emp.FullName);
                zapis.SubItems.Add(emp.Position);
                zapis.Tag = emp;
                listView_employees.Items.Add(zapis);
            }
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            if (listView_employees.SelectedItems.Count == 0)
            {
                return;
            }

            var selected_emp = (Employee)listView_employees.SelectedItems[0].Tag;

            var NewCardForm = new EmployeeCardForm(selected_emp);
            NewCardForm.ShowDialog();
        }

        private void listView_employees_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView_employees.SelectedItems.Count == 0)
            {
                return;
            }

            var selected_emp = (Employee)listView_employees.SelectedItems[0].Tag;

            var NewCardForm = new EmployeeCardForm(selected_emp);
            NewCardForm.ShowDialog();
        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_January.Models
{
    public class Employee
    {
        public string FullName { get; set; } //ФИО
        public string Position { get; set; } //Должность
        public string Branch { get; set; } //Филиал
        public string WorkEmail { get; set; } //Рабочая почта
        public string Phone { get; set; } //Личный номер телефона
        public string PhotoFileName { get; set; } //Название картинки

    }
}

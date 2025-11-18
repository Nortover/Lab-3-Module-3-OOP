using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_3_Module_3_OOP
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int Course { get; set; }
        public string StudentTicket { get; set; }

        public bool IsHobbySport { get; set; }
        public string IdentificationCode { get; set; }

        public override string ToString()
        {
            string hobby = IsHobbySport ? "Спорт" : "Немає";
            return $"[Квиток: {StudentTicket}] {LastName} {FirstName}, {Course} курс. Хобі: {hobby}. Код: {IdentificationCode}";
        }
    }
}

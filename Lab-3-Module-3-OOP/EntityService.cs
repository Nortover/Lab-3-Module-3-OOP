using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_3_Module_3_OOP
{
    public class EntityService
    {
        private readonly EntityContext _context;

        public EntityService()
        {
            _context = new EntityContext();
        }

        public List<Student> GetAllStudents()
        {
            return _context.LoadStudents();
        }

        public void AddNewStudent(string lastName, string firstName, int course, string studentTicket, bool isHobbySport, string idCode)
        {
            List<Student> students = _context.LoadStudents();

            students.Add(new Student
            {
                LastName = lastName,
                FirstName = firstName,
                Course = course,
                StudentTicket = studentTicket,
                IsHobbySport = isHobbySport,
                IdentificationCode = idCode
            });

            _context.SaveStudents(students);
        }

        public List<Student> GetSecondYearsWithSportHobby()
        {
            List<Student> allStudents = _context.LoadStudents();

            List<Student> filteredStudents = allStudents
                .Where(s => s.Course == 2 && s.IsHobbySport == true)
                .ToList();

            return filteredStudents;
        }
    }
}

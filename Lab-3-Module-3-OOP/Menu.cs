using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_3_Module_3_OOP
{
    public class Menu
    {
        private readonly EntityService _service;

        public Menu()
        {
            _service = new EntityService();
        }

        public void MainMenu()
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("Меню Частини 2");
                Console.WriteLine("1. Додати нового студента");
                Console.WriteLine("2. Показати всіх студентів");
                Console.WriteLine("3. Показати студентів 2-го курсу, які займаються спортом");
                Console.WriteLine("4. Повернутися до головного меню");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        ShowAllStudents();
                        break;
                    case "3":
                        ShowFilteredStudents();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void AddStudent()
        {
            try
            {
                Console.WriteLine("\nДодавання нового студента");
                Console.Write("Прізвище: ");
                string lastName = Console.ReadLine();
                Console.Write("Ім'я: ");
                string firstName = Console.ReadLine();
                Console.Write("Курс (1-6): ");
                int course = int.Parse(Console.ReadLine());
                Console.Write("Номер студ. квитка: ");
                string ticket = Console.ReadLine();
                Console.Write("Хобі - спорт? (true/false): ");
                bool isHobbySport = bool.Parse(Console.ReadLine());
                Console.Write("Ідентифікаційний код: ");
                string idCode = Console.ReadLine();

                _service.AddNewStudent(lastName, firstName, course, ticket, isHobbySport, idCode);

                Console.WriteLine("Студента успішно додано. Натисніть Enter...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка вводу: {ex.Message}. Натисніть Enter...");
                Console.ReadLine();
            }
        }

        private void ShowAllStudents()
        {
            List<Student> students = _service.GetAllStudents();

            Console.WriteLine("\nСписок всіх студентів");
            if (students.Count == 0)
            {
                Console.WriteLine("Список студентів порожній.");
            }
            else
            {
                students.ForEach(s => Console.WriteLine(s));
            }
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
        }

        private void ShowFilteredStudents()
        {
            List<Student> filteredStudents = _service.GetSecondYearsWithSportHobby();

            Console.WriteLine($"\n--- Студенти 2-го курсу, які займаються спортом ({filteredStudents.Count} знайдено) ---");

            if (filteredStudents.Count == 0)
            {
                Console.WriteLine("Таких студентів не знайдено.");
            }
            else
            {
                filteredStudents.ForEach(s => Console.WriteLine(s));
            }
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
        }
    }
}

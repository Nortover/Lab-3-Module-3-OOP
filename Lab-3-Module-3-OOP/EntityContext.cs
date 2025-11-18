using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lab_3_Module_3_OOP
{
    public class EntityContext
    {
        private const string FilePath = "students.json";

        public List<Student> LoadStudents()
        {
            if (!File.Exists(FilePath))
            {
                return new List<Student>();
            }

            string json = File.ReadAllText(FilePath);

            return JsonSerializer.Deserialize<List<Student>>(json);
        }

        public void SaveStudents(List<Student> students)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            string json = JsonSerializer.Serialize(students, options);

            File.WriteAllText(FilePath, json);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lab_3_Module_3_OOP
{
    public static class Part1exe
    {
        public static void Run()
        {
            Console.Clear(); 
            Console.WriteLine("Лабораторна 3, Частина 1");
            Console.WriteLine("Демонстрація серіалізації");
        
            List<Trapeze> trapezesList = new List<Trapeze>
            {
                new Trapeze { FillColor = "Червоний", ContourColor = "Чорний", BaseA = 10, BaseB = 20, Height = 8 },
                new Trapeze { FillColor = "Синій", ContourColor = "Білий", BaseA = 5, BaseB = 12, Height = 4 },
                new Trapeze { FillColor = "Зелений", ContourColor = "Жовтий", BaseA = 7, BaseB = 7, Height = 5 },
                new Trapeze { FillColor = "Жовтий", ContourColor = "Чорний", BaseA = 15, BaseB = 5, Height = 6 }
            };

            Console.WriteLine("\nСтворено початкову колекцію об'єктів:");
            trapezesList.ForEach(t => Console.WriteLine(t));

            string filePath = "trapezes.json";
            var options = new JsonSerializerOptions { WriteIndented = true };

            try
            {
                string jsonString = JsonSerializer.Serialize(trapezesList, options);
                File.WriteAllText(filePath, jsonString);
                Console.WriteLine($"\nОб'єкти успішно серіалізовано у файл: {filePath}");

                List<Trapeze> deserializedList;

                string jsonFromFile = File.ReadAllText(filePath);

                deserializedList = JsonSerializer.Deserialize<List<Trapeze>>(jsonFromFile);

                Console.WriteLine("\nОб'єкти успішно десеріалізовано з файлу:");
                deserializedList.ForEach(t => Console.WriteLine(t));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nВиникла помилка: {ex.Message}");
            }

            Console.WriteLine("\nЗавершення Частини 1. Натисніть Enter...");
            Console.ReadLine();
        }
    }
}

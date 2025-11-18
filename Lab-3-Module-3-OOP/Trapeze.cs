using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Lab_3_Module_3_OOP
{
    public class Trapeze
    {
        public string FillColor { get; set; }
        public string ContourColor { get; set; }
        public double BaseA { get; set; } 
        public double BaseB { get; set; } 
        public double Height { get; set; } 

        public double GetArea()
        {
            return (BaseA + BaseB) / 2 * Height;
        }
        public double GetPerimeter()
        {
            double sideC = Math.Sqrt(Math.Pow(Height, 2) + Math.Pow((Math.Abs(BaseA - BaseB) / 2), 2));
            return BaseA + BaseB + 2 * sideC;
        }

        public override string ToString()
        {
            return $"Трапеція ({FillColor}/{ContourColor}): Основи={BaseA}, {BaseB}; Висота={Height}. Площа={GetArea():F2}, Периметр={GetPerimeter():F2}";
        }
    }
}

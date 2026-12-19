using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework1314
{
    internal class Program
    {
        [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
        public class DeveloperInfoAttribute : Attribute
        {
            public string Developer { get; }
            public string Date { get; }

            public DeveloperInfoAttribute(string developer, string date = "")
            {
                Developer = developer;
                Date = date;
            }
        }

        [DeveloperInfo("Иван Иванов", "19.12.2026")]
        [DeveloperInfo("Петр Петров", "20.12.2026")]
        public class Rational
        {
            private int _numerator;
            private int _denominator;

            public Rational(int numerator, int denominator)
            {
                if (denominator == 0)
                {
                    throw new ArgumentException("Знаменатель не может быть равен нулю");
                }

                _numerator = numerator;
                _denominator = denominator;
            }

            public void Print()
            {
                Console.WriteLine(_numerator + "/" + _denominator);
            }

            public double ToDouble()
            {
                return (double)_numerator / _denominator;
            }
        }

        class Program
        {
            static void Main()
            {
                Rational number = new Rational(3, 4);

                Console.WriteLine("Рациональное число:");
                number.Print();

                Console.WriteLine("В десятичном виде: " + number.ToDouble());

                Console.WriteLine();
                Console.WriteLine("Информация о разработчиках:");

                Type type = typeof(Rational);

                object[] attributes = Attribute.GetCustomAttributes(type);

                foreach (DeveloperInfoAttribute attribute in attributes)
                {
                    Console.WriteLine("Разработчик: " + attribute.Developer);
                    Console.WriteLine("Дата разработки: " + attribute.Date);
                    Console.WriteLine();
                }
            }
        }
    }
}

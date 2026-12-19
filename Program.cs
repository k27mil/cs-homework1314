using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework1314
{
    internal class Program
    {
        [AttributeUsage(AttributeTargets.Class)]
        public class DeveloperOrganizationAttribute : Attribute
        {
            public string Developer { get; }
            public string Organization { get; }

            public DeveloperOrganizationAttribute(string developer, string organization)
            {
                Developer = developer;
                Organization = organization;
            }
        }

        [DeveloperOrganization("Иван Иванов", "Моя организация")]
        public class Building
        {
            private static int _lastId = 0;

            private int _id;
            private double _height;
            private int _floors;
            private int _apartments;
            private int _entrances;

            public Building()
            {
                _lastId++;
                _id = _lastId;
            }

            public int Id
            {
                get { return _id; }
            }

            public double Height
            {
                get { return _height; }
                set { _height = value; }
            }

            public int Floors
            {
                get { return _floors; }
                set { _floors = value; }
            }

            public int Apartments
            {
                get { return _apartments; }
                set { _apartments = value; }
            }

            public int Entrances
            {
                get { return _entrances; }
                set { _entrances = value; }
            }

            public double GetFloorHeight()
            {
                return _height / _floors;
            }

            public int GetApartmentsPerEntrance()
            {
                return _apartments / _entrances;
            }

            public int GetApartmentsPerFloor()
            {
                return _apartments / _floors;
            }

            public void Print()
            {
                Console.WriteLine("Номер здания: " + _id);
                Console.WriteLine("Высота: " + _height);
                Console.WriteLine("Этажей: " + _floors);
                Console.WriteLine("Квартир: " + _apartments);
                Console.WriteLine("Подъездов: " + _entrances);
            }
        }

        class Program
        {
            static void Main()
            {
                Building building = new Building();

                building.Height = 30;
                building.Floors = 10;
                building.Apartments = 100;
                building.Entrances = 2;

                building.Print();

                Console.WriteLine();

                Type type = typeof(Building);

                DeveloperOrganizationAttribute attribute =
                    (DeveloperOrganizationAttribute)Attribute.GetCustomAttribute(
                        type, typeof(DeveloperOrganizationAttribute));

                Console.WriteLine("Информация о разработчике:");
                Console.WriteLine("Разработчик: " + attribute.Developer);
                Console.WriteLine("Организация: " + attribute.Organization);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework1314
{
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

    public class Buildings
    {
        private Building[] _buildings = new Building[10];

        public Building this[int index]
        {
            get { return _buildings[index]; }
            set { _buildings[index] = value; }
        }
    }

    class Program
    {
        static void Main()
        {
            Buildings buildings = new Buildings();

            buildings[0] = new Building();
            buildings[0].Height = 30;
            buildings[0].Floors = 10;
            buildings[0].Apartments = 100;
            buildings[0].Entrances = 2;

            buildings[1] = new Building();
            buildings[1].Height = 45;
            buildings[1].Floors = 15;
            buildings[1].Apartments = 150;
            buildings[1].Entrances = 3;

            Console.WriteLine("Первое здание:");
            buildings[0].Print();

            Console.WriteLine();

            Console.WriteLine("Второе здание:");
            buildings[1].Print();
        }
    }
}

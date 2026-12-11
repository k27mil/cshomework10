using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Building
{
    private static int lastNumber = 0;

    private int number;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    internal Building() : this(10, 3, 12, 1)
    {
    }

    internal Building(double height, int floors) : this(height, floors, 12, 1)
    {
    }

    internal Building(double height, int floors, int apartments, int entrances)
    {
        lastNumber++;
        this.number = lastNumber;
        this.height = height;
        this.floors = floors;
        this.apartments = apartments;
        this.entrances = entrances;
    }

    public int Number
    {
        get { return number; }
    }

    public double FloorHeight()
    {
        return height / floors;
    }

    public int ApartmentsPerEntrance()
    {
        return apartments / entrances;
    }

    public double ApartmentsPerFloor()
    {
        return (double)apartments / entrances / floors;
    }

    public override string ToString()
    {
        return "Здание №" + number + ": высота " + height + " м, этажей " + floors +
               ", квартир " + apartments + ", подъездов " + entrances;
    }
}

class Creator
{
    private static Hashtable buildings = new Hashtable();

    private Creator()
    {
    }

    public static int CreateBuild()
    {
        return Add(new Building());
    }

    public static int CreateBuild(double height, int floors)
    {
        return Add(new Building(height, floors));
    }

    public static int CreateBuild(double height, int floors, int apartments, int entrances)
    {
        return Add(new Building(height, floors, apartments, entrances));
    }

    public static bool RemoveBuild(int number)
    {
        if (!buildings.ContainsKey(number))
        {
            return false;
        }
        buildings.Remove(number);
        return true;
    }

    public static Building GetBuild(int number)
    {
        return (Building)buildings[number];
    }

    private static int Add(Building building)
    {
        buildings.Add(building.Number, building);
        return building.Number;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 11.1. Фабрика зданий Creator (действий от пользователя не требуется).");

        int n1 = Creator.CreateBuild();
        int n2 = Creator.CreateBuild(30, 10);
        int n3 = Creator.CreateBuild(45, 15, 120, 4);

        Console.WriteLine(Creator.GetBuild(n1));
        Console.WriteLine(Creator.GetBuild(n2));
        Console.WriteLine(Creator.GetBuild(n3));
        Console.WriteLine("Высота этажа в здании " + n3 + ": " + Creator.GetBuild(n3).FloorHeight());
        Console.WriteLine("Квартир в подъезде здания " + n3 + ": " + Creator.GetBuild(n3).ApartmentsPerEntrance());
        Console.WriteLine("Удаление здания " + n2 + ": " + Creator.RemoveBuild(n2));
        Console.WriteLine("Повторное удаление здания " + n2 + ": " + Creator.RemoveBuild(n2));
    }
}


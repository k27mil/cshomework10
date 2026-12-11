using System;
using BuildingLibs;

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 11.2. Классы зданий лежат в сборке BuildingLib.dll.");

        int n1 = Creator.CreateBuild();
        int n2 = Creator.CreateBuild(30, 10);
        int n3 = Creator.CreateBuild(45, 15, 120, 4);

        Console.WriteLine(Creator.GetBuild(n1));
        Console.WriteLine(Creator.GetBuild(n2));
        Console.WriteLine(Creator.GetBuild(n3));
        Console.WriteLine("Высота этажа в здании " + n3 + ": " + Creator.GetBuild(n3).FloorHeight());
        Console.WriteLine("Удаление здания " + n2 + ": " + Creator.RemoveBuild(n2));
        Console.WriteLine("Сборка класса Building: " + typeof(Building).Assembly.GetName().Name);
    }
}

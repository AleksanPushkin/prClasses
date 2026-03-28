using System;

interface IDrivable { void Drive(); }
interface IFuelable { void Fuel(); }
interface ICargo { void Load(); }
interface IPassenger { void TakePassengers(); }

abstract class Transport
{
    public string Name;
}

class Truck : Transport, IDrivable, IFuelable, ICargo
{
    public void Drive() => Console.WriteLine("Грузовик едет");
    public void Fuel() => Console.WriteLine("Заправка");
    public void Load() => Console.WriteLine("Загрузка груза");
}

class Bus : Transport, IDrivable, IFuelable, IPassenger
{
    public void Drive() => Console.WriteLine("Автобус едет");
    public void Fuel() => Console.WriteLine("Заправка");
    public void TakePassengers() => Console.WriteLine("Перевозка пассажиров");
}

class Program
{
    static void Main()
    {
        Truck t = new Truck();
        t.Drive(); t.Load();

        Bus b = new Bus();
        b.Drive(); b.TakePassengers();
    }
}

// See https://aka.ms/new-console-template for more information
using System;
using System.Diagnostics.Contracts;

class Vehicle
{
    protected int speed, fuel;
    public Vehicle()
    {
        speed = 0;
        fuel = 100;
    }
    public  virtual void show_info()
    {
               Console.WriteLine($"Speed: {speed}, Fuel: {fuel}");
    }
    public virtual void drive()
    {
        fuel -= 5;
        Console.WriteLine("“Vehicle is moving...”");
    }
}

class Car : Vehicle
{
    private int passengers;
    public Car()
    {
        passengers = 4;
    }
    public override void show_info()
    {
        Console.WriteLine($"Speed: {speed}, Fuel: {fuel}, Passenger count: {passengers}");
    }
    public override void drive()
    {
        fuel -= 10;
        Console.WriteLine("Car is moving with passenger");
    }
}

class Truck : Vehicle
{
    private int cargoWeight;
    public Truck()
    {
        cargoWeight = 1000;
    }
    public override void drive()
    {
        fuel -= 15;
        Console.WriteLine("Truck is moving with cargo");
    }

    public override void show_info()
    {
        Console.WriteLine($"Speed: {speed}, Fuel: {fuel}, Cargo Weight: {cargoWeight} Kg");
    }
}

    class Program
{
    private int data;
    private static int counter = 0;
    public Program()
    {
        data = 0; //initializing data to 0
        counter++;
        Console.WriteLine($"Constructor called. Active objects: {counter}");
    }
    ~Program()
    {
        counter--;
        Console.WriteLine($"Destructor called. Active objects: {counter}");

    }
    public void set_data(int x) 
    {
        data = x;
    }
    public void show_data()
    {
        Console.WriteLine(data);
    }
    static public void declare_set_show()
    {
        Program obj1 = new Program();
        Program obj2 = new Program();
        Program obj3 = new Program();
        obj1.set_data(10);
        obj2.set_data(20);
        obj3.set_data(30);
        obj1.show_data();
        obj2.show_data();
        obj3.show_data();

    }
    static void Main(string[] args)
    {
        declare_set_show();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}


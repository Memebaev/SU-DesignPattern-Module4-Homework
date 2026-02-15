public interface IVehicle
{
    void Drive();
    void Refuel();
}
public class Car : IVehicle
{
    public string marka { get; set; }
    public string model { get; set; }
    public string fuel { get; set; }
    public Car(string marka, string model, string fuel)
    {
        this.marka = marka;
        this.model = model;
        this.fuel = fuel;
    }
    public void Drive()
    {
        Console.WriteLine($"{marka} {model} {fuel}: drive");
    }
    public void Refuel()
    {
        Console.WriteLine($"{marka} {model} {fuel}: zapravka");
    }
}
public class Motorcycle : IVehicle
{
    string type { get; set; }
    int volume { get; set; }
    public Motorcycle(string type, int volume)
    {
        this.type = type;
        this.volume = volume;
    }
    public void Drive()
    {
        Console.WriteLine($"{type} {volume}: drive");
    }
    public void Refuel()
    {
        Console.WriteLine($"{type} {volume}: zapravka");
    }
}
public class Truck : IVehicle
{
    double gruz { get; set; }
    int osi { get; set; }
    public Truck(double gruz, int osi)
    {
        this.gruz = gruz;
        this.osi = osi;
    }
    public void Drive()
    {
        Console.WriteLine($"{gruz} {osi}: drive");
    }
    public void Refuel()
    {
        Console.WriteLine($"{gruz} {osi}: zapravka");
    }
}
public class Bus : IVehicle
{
    int seats;
    int num;
    public Bus(int seats, int num)
    {
        this.seats = seats;
        this.num = num;
    }
    public void Drive()
    {
        Console.WriteLine($"{seats} {num}: drive");
    }
    public void Refuel()
    {
        Console.WriteLine($"{seats} {num}: zapravka");
    }
}
public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}
public class CarFactory : VehicleFactory
{
    public string marka { get; set; }
    public string model { get; set; }
    public string fuel { get; set; }
    public CarFactory(string marka, string model, string fuel)
    {
        this.marka = marka;
        this.model = model;
        this.fuel = fuel;
    }
    public override IVehicle CreateVehicle()
    {
        return new Car(marka, model, fuel);
    }
}
public class MotorcycleFactory : VehicleFactory
{
    public string type { get; set; }
    public int volume { get; set; }
    public MotorcycleFactory(string type, int volume)
    {
        this.type = type;
        this.volume = volume;
    }
    public override IVehicle CreateVehicle()
    {
        return new Motorcycle(type, volume);
    }
}
public class TruckFactory : VehicleFactory
{
    public double gruz { get; set; }
    public int osi { get; set; }
    public TruckFactory(double gruz, int osi)
    {
        this.gruz = gruz;
        this.osi = osi;
    }
    public override IVehicle CreateVehicle()
    {
        return new Truck(gruz, osi);
    }
}
public class BusFactory : VehicleFactory
{
    public int seats { get; set; }
    public int num { get; set; }
    public BusFactory(int seats, int num)
    {
        this.seats = seats;
        this.num = num;
    }
    public override IVehicle CreateVehicle()
    {
        return new Bus(seats, num);
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("tip transporta:");
        Console.WriteLine("1 - car");
        Console.WriteLine("2 - motorcycle");
        Console.WriteLine("3 - truck");
        Console.WriteLine("4 - bus");
        int n = int.Parse(Console.ReadLine());
        VehicleFactory fabrika = null;
        switch (n)
        {
            case 1:
                Console.Write("marka:");
                string marka = Console.ReadLine();
                Console.Write("model:");
                string model = Console.ReadLine();
                Console.Write("fuel: ");
                string fuel = Console.ReadLine();
                fabrika = new CarFactory(marka, model, fuel);
                break;
            case 2:
                Console.Write("type: ");
                string type = Console.ReadLine();
                Console.Write("volume: ");
                int volume = int.Parse(Console.ReadLine());
                fabrika = new MotorcycleFactory(type, volume);
                break;
            case 3:
                Console.Write("gruz:");
                double gruz = double.Parse(Console.ReadLine());
                Console.Write("osi:");
                int osi = int.Parse(Console.ReadLine());
                fabrika = new TruckFactory(gruz, osi);
                break;
            case 4:
                Console.Write("seats:");
                int seats = int.Parse(Console.ReadLine());
                Console.Write("num:");
                int num = int.Parse(Console.ReadLine());
                fabrika = new BusFactory(seats, num);
                break;
            default:
                Console.WriteLine("oshibka");
                return;
        }
        IVehicle vehicle = fabrika.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }
}
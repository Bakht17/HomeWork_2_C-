using System;

namespace CarFactoryApp
{
    public enum CarType
    {
        Tesla,
        Toyota,
        Lada
    }

    public interface ICar
    {
        string GetDescription();
    }

    public interface IElectric 
    { 
        int BatteryCapacity { get; } 
    }
    public interface IMechanicalCar 
    { 
        double EngineVolume { get; } 
    }

    public interface IAutomatical 
    { 
        int NumberOfModes { get; } 
    }
    public interface IMechanicalGearbox 
    { 
        int NumberOfGears { get; } 
    }

    public abstract class ACar : ICar
    {
        public string Brand { get; protected set; }
        public int Seats { get; protected set; }
        public string OnBoardSystem { get; protected set; }

        protected ACar(string brand, int seats, string onBoardSystem)
        {
            Brand = brand;
            Seats = seats;
            OnBoardSystem = onBoardSystem;
        }

        public virtual void StartEngine() => Console.WriteLine($"{Brand}: Двигатель запущен.");
        public virtual void StopEngine() => Console.WriteLine($"{Brand}: Двигатель остановлен.");
        public virtual void TurnOnLights() => Console.WriteLine($"{Brand}: Фары включены.");
        public virtual void Honk() => Console.WriteLine($"{Brand}: Би-бип!");
        public virtual void LockDoors() => Console.WriteLine($"{Brand}: Двери заблокированы.");

        public virtual string GetDescription()
        {
            string carTypeStr = this is IElectric ? "electrical car" : "mechanical car";
            string gearboxStr = this is IAutomatical ? "автоматической коробкой передач" : "механической коробкой передач";
            
            return $"{Brand}: {carTypeStr} with {gearboxStr}, {Seats} местами, {OnBoardSystem}";
        }
    }


    public abstract class AbstractElectricCar : ACar, IElectric
    {
        public int BatteryCapacity { get; protected set; }

        protected AbstractElectricCar(string brand, int seats, string onBoardSystem, int batteryCapacity) 
            : base(brand, seats, onBoardSystem)
        {
            BatteryCapacity = batteryCapacity;
        }
        
        public void ChargeBattery() => Console.WriteLine($"{Brand}: Батарея заряжается...");
    }

    public abstract class AbstractCombustionCar : ACar, IMechanicalCar
    {
        public double EngineVolume { get; protected set; }

        protected AbstractCombustionCar(string brand, int seats, string onBoardSystem, double engineVolume) 
            : base(brand, seats, onBoardSystem)
        {
            EngineVolume = engineVolume;
        }

        public void Refuel() => Console.WriteLine($"{Brand}: Заправка топливом...");
    }


    public class Tesla : AbstractElectricCar, IAutomatical
    {
        public int NumberOfModes => 3; // Eco, Standard, Sport

        public Tesla() : base("Tesla", 5, "Андроид на борту", 100)
        {
        }
    }

    public class Toyota : AbstractCombustionCar, IAutomatical
    {
        public int NumberOfModes => 4;

        public Toyota() : base("Toyota", 5, "Штатная мультимедиа", 2.5)
        {
        }
    }

    public class Lada : AbstractCombustionCar, IMechanicalGearbox
    {
        public int NumberOfGears => 5;

        public Lada() : base("Lada", 5, "Без ОС (Радио)", 1.6)
        {
        }
    }

    public static class CarFactory
    {
        public static ICar CreateCar(CarType carType)
        {
            switch (carType)
            {
                case CarType.Tesla: return new Tesla();
                case CarType.Toyota: return new Toyota();
                case CarType.Lada: return new Lada();
                default: throw new ArgumentException("Неизвестный тип автомобиля");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Введите марку автомобиля (Tesla, Toyota, Lada) или done для остановки ввода : ");
                string input = Console.ReadLine()?.Trim();

                if (string.Equals(input, "done", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                // Пытаемся распарсить ввод пользователя в enum CarType
                if (Enum.TryParse<CarType>(input, true, out CarType carType))
                {
                    ICar car = CarFactory.CreateCar(carType);
                    Console.WriteLine($"Программа: «{car.GetDescription()}»");
                }
                else
                {
                    Console.WriteLine("Программа: «Неизвестная марка автомобиля. Доступные: Tesla, Toyota, Lada»");
                }
                
                Console.WriteLine(); // Пустая строка для красоты вывода
            }
        }
    }
}
using System;

namespace Homework
{
    internal class Money
    {
        protected int _wholePart;
        protected int _centsPart;
        protected string _currency;

        public int WholePart
        {
            get { return _wholePart; }
            set { _wholePart = value; }
        }

        public int CentsPart
        {
            get { return _centsPart; }
            set { _centsPart = value; }
        }

        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        public Money()
        {
            _wholePart = 0;
            _centsPart = 0;
            _currency = "USD";
        }

        public Money(int wholePart, int centsPart, string currency)
        {
            SetValues(wholePart, centsPart, currency);
        }

        public void SetValues(int wholePart, int centsPart, string currency)
        {
            int totalCents = wholePart * 100 + centsPart;
            _wholePart = totalCents / 100;
            _centsPart = totalCents % 100;
            if (_centsPart < 0)
            {
                _centsPart = -_centsPart;
            }
            _currency = currency;
        }

        public void PrintAmount()
        {
            Console.WriteLine($"{_wholePart}.{_centsPart:D2} {_currency}");
        }
    }

    internal class Product : Money
    {
        private string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public Product(string name, int wholePart, int centsPart, string currency)
            : base(wholePart, centsPart, currency)
        {
            _name = name;
        }

        public void DecreasePrice(double amount)
        {
            double currentTotal = _wholePart + _centsPart / 100.0;
            double newTotal = currentTotal - amount;
            if (newTotal < 0)
            {
                newTotal = 0;
            }

            int whole = (int)newTotal;
            int cents = (int)Math.Round((newTotal - whole) * 100);
            if (cents == 100)
            {
                whole++;
                cents = 0;
            }

            _wholePart = whole;
            _centsPart = cents;
        }

        public void PrintProduct()
        {
            Console.WriteLine($"Product: {_name}, Price: {_wholePart}.{_centsPart:D2} {_currency}");
        }
    }

    internal class Device
    {
        protected string _name;
        protected string _description;

        public Device(string name, string description)
        {
            _name = name;
            _description = description;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Device sound");
        }

        public virtual void Show()
        {
            Console.WriteLine($"Device name: {_name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Description: {_description}");
        }
    }

    internal class Kettle : Device
    {
        private double _volume;

        public Kettle(string name, string description, double volume) : base(name, description)
        {
            _volume = volume;
        }

        public override void Sound()
        {
            Console.WriteLine("Shhhhhh / whistle");
        }

        public override void Show()
        {
            Console.WriteLine($"Kettle: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, volume: {_volume}L");
        }
    }

    internal class Microwave : Device
    {
        private int _power;

        public Microwave(string name, string description, int power) : base(name, description)
        {
            _power = power;
        }

        public override void Sound()
        {
            Console.WriteLine("Beeeeep");
        }

        public override void Show()
        {
            Console.WriteLine($"Microwave: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, power: {_power}W");
        }
    }

    internal class Car : Device
    {
        private string _fuelType;

        public Car(string name, string description, string fuelType) : base(name, description)
        {
            _fuelType = fuelType;
        }

        public override void Sound()
        {
            Console.WriteLine("Vroom vroom");
        }

        public override void Show()
        {
            Console.WriteLine($"Car: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, fuel: {_fuelType}");
        }
    }

    internal class Steamboat : Device
    {
        private int _decksCount;

        public Steamboat(string name, string description, int decksCount) : base(name, description)
        {
            _decksCount = decksCount;
        }

        public override void Sound()
        {
            Console.WriteLine("Toooot toooot");
        }

        public override void Show()
        {
            Console.WriteLine($"Steamboat: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, decks: {_decksCount}");
        }
    }

    internal class MusicalInstrument
    {
        protected string _name;
        protected string _description;
        protected string _history;

        public MusicalInstrument(string name, string description, string history)
        {
            _name = name;
            _description = description;
            _history = history;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Instrument sound");
        }

        public virtual void Show()
        {
            Console.WriteLine($"Instrument: {_name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Description: {_description}");
        }

        public virtual void History()
        {
            Console.WriteLine($"History: {_history}");
        }
    }

    internal class Violin : MusicalInstrument
    {
        private int _stringsCount;

        public Violin(string name, string description, string history, int stringsCount)
            : base(name, description, history)
        {
            _stringsCount = stringsCount;
        }

        public override void Sound()
        {
            Console.WriteLine("Violin melody");
        }

        public override void Show()
        {
            Console.WriteLine($"Violin: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, strings: {_stringsCount}");
        }

        public override void History()
        {
            Console.WriteLine($"Violin history: {_history}");
        }
    }

    internal class Trombone : MusicalInstrument
    {
        private string _material;

        public Trombone(string name, string description, string history, string material)
            : base(name, description, history)
        {
            _material = material;
        }

        public override void Sound()
        {
            Console.WriteLine("Bwah bwah");
        }

        public override void Show()
        {
            Console.WriteLine($"Trombone: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, material: {_material}");
        }

        public override void History()
        {
            Console.WriteLine($"Trombone history: {_history}");
        }
    }

    internal class Ukulele : MusicalInstrument
    {
        private string _size;

        public Ukulele(string name, string description, string history, string size)
            : base(name, description, history)
        {
            _size = size;
        }

        public override void Sound()
        {
            Console.WriteLine("Plink plonk strum");
        }

        public override void Show()
        {
            Console.WriteLine($"Ukulele: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, size: {_size}");
        }

        public override void History()
        {
            Console.WriteLine($"Ukulele history: {_history}");
        }
    }

    internal class Cello : MusicalInstrument
    {
        private double _height;

        public Cello(string name, string description, string history, double height)
            : base(name, description, history)
        {
            _height = height;
        }

        public override void Sound()
        {
            Console.WriteLine("Deep cello notes");
        }

        public override void Show()
        {
            Console.WriteLine($"Cello: {_name}");
        }

        public override void Desc()
        {
            Console.WriteLine($"{_description}, height: {_height}cm");
        }

        public override void History()
        {
            Console.WriteLine($"Cello history: {_history}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Money m = new Money();
            m.SetValues(12, 50, "EUR");
            m.PrintAmount();

            Product prod = new Product("Hoodie", 85, 90, "EUR");
            prod.PrintProduct();
            prod.DecreasePrice(10.5);
            prod.PrintProduct();

            Console.WriteLine("==========");

            // Task 2
            Device[] devices = new Device[4];
            devices[0] = new Kettle("Bosch Kettle", "Electric water kettle", 1.7);
            devices[1] = new Microwave("LG Microwave", "Kitchen oven", 800);
            devices[2] = new Car("BMW M3", "Sport car", "Petrol");
            devices[3] = new Steamboat("Titanic", "Old passenger ship", 4);

            for (int i = 0; i < devices.Length; i++)
            {
                devices[i].Show();
                devices[i].Desc();
                devices[i].Sound();
            }

            Console.WriteLine("==========");

            // Task 3
            MusicalInstrument[] instruments = new MusicalInstrument[4];
            instruments[0] = new Violin("Classic Violin", "Stringed instrument", "Appeared in 16th century Italy", 4);
            instruments[1] = new Trombone("Brass Trombone", "Wind brass instrument", "Developed in 15th century", "Brass");
            instruments[2] = new Ukulele("Soprano Ukulele", "Small four-string guitar", "Created in Hawaii in 19th century", "Soprano");
            instruments[3] = new Cello("Concert Cello", "Large bowed string instrument", "Evolved in 16th century", 120);

            for (int i = 0; i < instruments.Length; i++)
            {
                instruments[i].Show();
                instruments[i].Desc();
                instruments[i].Sound();
                instruments[i].History();
            }
        }
    }
}
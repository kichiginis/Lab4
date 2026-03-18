using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Лаб._4
{
    
    public class Computer : ICloneable
    {
        public string Name { get; set; }
        public string Processor { get; set; }
        public int RamSize { get; set; } 
        public string GraphicsCard { get; set; }
        public List<string> ExtraComponents { get; set; }

        public Computer()
        {
            ExtraComponents = new List<string>();
        }

        public object Clone(bool deepCopy = false)
        {
            if (!deepCopy)
            {
              
                return this.MemberwiseClone();
            }
            else
            {
                
                Computer clone = new Computer
                {
                    Name = this.Name,
                    Processor = this.Processor,
                    RamSize = this.RamSize,
                    GraphicsCard = this.GraphicsCard,
                    ExtraComponents = new List<string>(this.ExtraComponents)
                };
                return clone;
            }
        }

        public object Clone()
        {
            return Clone(false);
        }

        public override string ToString()
        {
            return $"Компьютер: {Name}\n" +
                   $"  Процессор: {Processor}\n" +
                   $"  Память: {RamSize} ГБ\n" +
                   $"  Видеокарта: {GraphicsCard}\n" +
                   $"  Доп. комплектующие: {string.Join(", ", ExtraComponents)}";
        }
    }

    public interface IComputerBuilder
    {
        void SetProcessor(string processor);
        void SetRam(int ram);
        void SetGraphicsCard(string graphicsCard);
        void AddExtraComponent(string component);
        Computer GetComputer();
    }

    public class ComputerBuilder : IComputerBuilder
    {
        private Computer _computer;

        public ComputerBuilder()
        {
            Reset();
        }

        public void Reset()
        {
            _computer = new Computer();
        }

        public void SetProcessor(string processor)
        {
            _computer.Processor = processor;
        }

        public void SetRam(int ram)
        {
            _computer.RamSize = ram;
        }

        public void SetGraphicsCard(string graphicsCard)
        {
            _computer.GraphicsCard = graphicsCard;
        }

        public void AddExtraComponent(string component)
        {
            _computer.ExtraComponents.Add(component);
        }

        public Computer GetComputer()
        {
            Computer result = _computer;
            Reset();
            return result;
        }
    }

    public class ComputerDirector
    {
        private IComputerBuilder _builder;

        public ComputerDirector(IComputerBuilder builder)
        {
            _builder = builder;
        }

        public Computer Construct(IComputerFactory factory)
        {
            factory.ConfigureBuilder(_builder);
            return _builder.GetComputer();
        }
    }

    public interface IComputerFactory
    {
        void ConfigureBuilder(IComputerBuilder builder);
    }

    public class OfficePCFactory : IComputerFactory
    {
        public void ConfigureBuilder(IComputerBuilder builder)
        {
            builder.SetProcessor("Intel Core i3-12100");
            builder.SetRam(8);
            builder.SetGraphicsCard("Встроенная Intel UHD 730");
            builder.AddExtraComponent("Клавиатура Logitech");
            builder.AddExtraComponent("Мышь Logitech");
        }
    }

    public class GamingPCFactory : IComputerFactory
    {
        public void ConfigureBuilder(IComputerBuilder builder)
        {
            builder.SetProcessor("Intel Core i9-14900K");
            builder.SetRam(32);
            builder.SetGraphicsCard("NVIDIA RTX 4090 24GB");
            builder.AddExtraComponent("Игровая клавиатура RGB");
            builder.AddExtraComponent("Игровая мышь 16000 DPI");
            builder.AddExtraComponent("Коврик для мыши");
        }
    }

    public class HomePCFactory : IComputerFactory
    {
        public void ConfigureBuilder(IComputerBuilder builder)
        {
            builder.SetProcessor("AMD Ryzen 5 5600X");
            builder.SetRam(16);
            builder.SetGraphicsCard("AMD Radeon RX 6600");
            builder.AddExtraComponent("Wi-Fi адаптер");
            builder.AddExtraComponent("Кардридер");
        }
    }

  
    public sealed class PrototypeRegistry
    {
        private static PrototypeRegistry _instance;
        private static readonly object _lock = new object();
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        private Dictionary<string, Computer> _prototypes;

        private PrototypeRegistry()
        {
            _prototypes = new Dictionary<string, Computer>();
        }

        public static async Task<PrototypeRegistry> GetInstance()
        {

            if (_instance == null)
            {
                await _semaphore.WaitAsync();
                try
                {
                    if (_instance == null)
                    {
                        _instance = new PrototypeRegistry();
                    }
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            return _instance;
        }

        
        public static PrototypeRegistry GetInstanceSync()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new PrototypeRegistry();
                    }
                }
            }
            return _instance;
        }

      
        public void RegisterPrototype(string key, Computer prototype)
        {
            lock (_lock)
            {
                if (_prototypes.ContainsKey(key))
                {
                    _prototypes[key] = prototype;
                }
                else
                {
                    _prototypes.Add(key, prototype);
                }
            }
        }

        
        public Computer GetPrototype(string key)
        {
            lock (_lock)
            {
                if (_prototypes.ContainsKey(key))
                {
                    return (Computer)_prototypes[key].Clone(); 
                }
                throw new KeyNotFoundException($"Прототип с ключом '{key}' не найден");
            }
        }

        public Computer GetPrototypeDeep(string key)
        {
            lock (_lock)
            {
                if (_prototypes.ContainsKey(key))
                {
                    return (Computer)_prototypes[key].Clone(true); 
                }
                throw new KeyNotFoundException($"Прототип с ключом '{key}' не найден");
            }
        }

        public bool RemovePrototype(string key)
        {
            lock (_lock)
            {
                return _prototypes.Remove(key);
            }
        }
    }
}
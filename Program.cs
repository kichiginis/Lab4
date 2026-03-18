
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Лаб._4
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== КОНФИГУРАТОР КОМПЬЮТЕРНЫХ СИСТЕМ ===\n");

            var registry = await PrototypeRegistry.GetInstance();

            var officePC = CreateComputer(new OfficePCFactory(), "Офисный ПК #1");
            var gamingPC = CreateComputer(new GamingPCFactory(), "Игровой ПК #1");
            var homePC = CreateComputer(new HomePCFactory(), "Домашний ПК #1");

            registry.RegisterPrototype("office.prototype", officePC);
            registry.RegisterPrototype("gaming.prototype", gamingPC);
            registry.RegisterPrototype("home.prototype", homePC);

            DemonstratePatterns(registry);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static Computer CreateComputer(IComputerFactory factory, string name)
        {
            var builder = new ComputerBuilder();
            var director = new ComputerDirector(builder);

            var computer = director.Construct(factory);
            computer.Name = name;

            return computer;
        }

        static void DemonstratePatterns(PrototypeRegistry registry)
        {
            Console.WriteLine("\n--- ПАТТЕРН ПРОТОТИП (КЛОНИРОВАНИЕ) ---");

            var original = registry.GetPrototype("gaming.prototype");
            Console.WriteLine($"Оригинал: {original}");

            var shallowCopy = (Computer)original.Clone(false);
            Console.WriteLine($"\nПоверхностная копия: {shallowCopy}");

            Console.WriteLine("\n--- ДЕМОНСТРАЦИЯ ПРОБЛЕМЫ ПОВЕРХНОСТНОГО КОПИРОВАНИЯ ---");
            Console.WriteLine("Изменяем доп. комплектующее в копии...");

            if (shallowCopy.ExtraComponents.Count > 0)
            {
                shallowCopy.ExtraComponents[0] = "CHANGED COMPONENT";
                Console.WriteLine($"Оригинал после изменения в копии: {original.ExtraComponents[0]}");
                Console.WriteLine($"Копия после изменения: {shallowCopy.ExtraComponents[0]}");
            }

            Console.WriteLine("\n--- ГЛУБОКОЕ КОПИРОВАНИЕ ---");
            var deepCopy = (Computer)original.Clone(true);
            Console.WriteLine($"Глубокая копия: {deepCopy}");

            if (deepCopy.ExtraComponents.Count > 0)
            {
                deepCopy.ExtraComponents[0] = "DEEP CHANGED";
                Console.WriteLine($"Оригинал после изменения глубокой копии: {original.ExtraComponents[0]}");
                Console.WriteLine($"Глубокая копия после изменения: {deepCopy.ExtraComponents[0]}");
            }
        }
    }
}
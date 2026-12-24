using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ПР17
{
    abstract class WaterAnimal
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string WaterType { get; set; }
        public double Size { get; set; }
        public double Weight { get; set; }
        public double Speed { get; set; }

        public WaterAnimal()
        {
            Console.WriteLine("---Сработал конструктор. Это абстрактное водное животное---");
        }
        public WaterAnimal(string name, string type, string waterType, double size, double weight, double speed)
        {
            if (String.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название животного не может быть пустым.");
            if (String.IsNullOrWhiteSpace(type)) throw new ArgumentException("Вид животного не может быть пустым.");
            if (String.IsNullOrWhiteSpace(waterType)) throw new ArgumentException("Вид воды не может быть пустым.");
            if (size <= 0) throw new ArgumentException("Размер должен быть больше нуля.");
            if (weight <= 0) throw new ArgumentException("Масса должна быть больше нуля.");
            if (speed <= 0) throw new ArgumentException("Скорость должна быть больше нуля.");
            Name = name;
            Type = type;
            WaterType = waterType;
            Size = size;
            Weight = weight;
            Speed = speed;
        }

        ~WaterAnimal()
        {
            Console.WriteLine("---Сработал деструктор. Объект будет уничтожен---");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Животное: {Name}");
            Console.WriteLine($"Вид животного: {Type}");
            Console.WriteLine($"Вид воды: {WaterType}");
            Console.WriteLine($"Размер: {Size}");
            Console.WriteLine($"Масса: {Weight}");
            Console.WriteLine($"Скорость: {Speed}");
        }
    }

    class Fish : WaterAnimal
    {
        public bool IsPredator { get; set; }
        public int FinCount { get; set; }

        public Fish(string name, string type, string watertype, double size, double weight, double speed, bool isPredator, int finCount)
            : base(name, type, watertype, size, weight, speed)
        {
            if (finCount < 0)
                throw new ArgumentOutOfRangeException("Количество плавников не может быть отрицательным.");
            this.IsPredator = isPredator;
            this.FinCount = finCount;
        }

        ~Fish()
        {
            Console.WriteLine("---Сработал деструктор. Объект 'Рыба' будет уничтожен.---");
        }
        public double CalculateSwimSpeed(double bodyLength)
        {
            if (bodyLength <= 0)
                throw new ArgumentException("Длина тела не может быть отрицательным число.");
            double multiplier = IsPredator ? 8.5 : 4.5;
            return Math.Round(bodyLength * multiplier, 2);
        }

        public override void PrintInfo()
        {
            Console.WriteLine("\n--- Информация о рыбе ---");
            base.PrintInfo();
            Console.WriteLine($"Тип питания: {(IsPredator ? "Хищник" : "Мирная рыба")}");
            Console.WriteLine($"Количество плавников: {FinCount}");
        }
    }

    class MarineMammal : WaterAnimal
    {
        public int BreathHoldMinutes { get; set; }

        public MarineMammal(string name, string type, string waterType, double size, double weight, double speed, int breathHoldMinutes)
            : base(name, type, waterType, size, weight, speed)
        {
            if (breathHoldMinutes <= 0) throw new ArgumentOutOfRangeException("Время задержки дыхания должно быть больше нуля.");
            this.BreathHoldMinutes = breathHoldMinutes;
        }

        ~MarineMammal()
        {
            Console.WriteLine($"---Сработал деструктор. Объект 'Морское млекопитающее'");
        }

        public void CheckOxygenStatus(int minutesUnderwater)
        {
            if (minutesUnderwater <= 0)
                throw new ArgumentException("Время под водой не может быть отрицательным.");

            int remaining = BreathHoldMinutes - minutesUnderwater;
            if (remaining <= 0)
                Console.WriteLine($"Внимание! {Name} срочно нужно всплывать за воздухом!");
            else
                Console.WriteLine($"Запас кислорода в норме. Осталось примерно {remaining} мин.");
        }

        public override void PrintInfo()
        {
            Console.WriteLine("\n--- Информация о морском млекопитающем ---");
            base.PrintInfo();
            Console.WriteLine($"Макс. задержка дыхания: {BreathHoldMinutes} мин.");
        }
    }
    internal class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка выполнения. {ex.Message}");

            if (ex is FormatException)
            {
                Console.WriteLine("Неверный формат ввода.");
            }
            else if (ex is ArgumentOutOfRangeException)
            {
                Console.WriteLine($"Значение вне допустимого диапазона. {ex.Message}");
            }
            else if (ex is ArgumentException)
            {
                Console.WriteLine($"Неверный аргумент. {ex.Message}");
            }
            else if (ex is OverflowException)
            {
                Console.WriteLine("Слишком большое или маленькое число.");
            }
            else
            {
                Console.WriteLine($"Общая ошибка: {ex.GetType().Name}");
            }

            Console.ResetColor();
        }
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа №17";
            Console.Clear();
            bool repeat = true;

            while (repeat)
            {
                Console.Clear();
                Console.WriteLine("=============================================");
                Console.WriteLine(" Учет водных животных (Наследование классов)");
                Console.WriteLine("=============================================");
                Console.WriteLine("Выберите тип объекта для создания:");
                Console.WriteLine("1 - Рыба (класс Fish)");
                Console.WriteLine("2 - Морское млекопитающее (класс MarineMammal)");
                Console.WriteLine("0 -  Выход из программы");
                Console.Write("\nВаш выбор: ");

                try
                {
                    string choice = Console.ReadLine();

                    if (choice == "0")
                    {
                        repeat = false;
                        continue;
                    }
                    if (choice != "1" && choice != "2")
                    {
                        throw new ArgumentException("Пункт меню не существует. Введите 1, 2 или 0.");
                    }
                    Console.Write("Введите название животного: ");
                    string name = Console.ReadLine();

                    Console.Write("Введите вид животного: ");
                    string type = Console.ReadLine();

                    Console.Write("Введите вид воды: ");
                    string watertype = Console.ReadLine();

                    Console.Write("Введите размер животного: ");
                    double size = Double.Parse(Console.ReadLine());

                    Console.Write("Введите массу животного: ");
                    double weight = Double.Parse(Console.ReadLine());

                    Console.Write("Введите скорость плавания: ");
                    double speed = Double.Parse(Console.ReadLine());

                    if (choice == "1")
                    {
                        Console.Write("Это хищник? (да/нет):");
                        string predInput = Console.ReadLine();
                        if (predInput != "да" && predInput != "нет")
                            throw new FormatException("Ожидался ответ 'да' или 'нет'.");

                        bool isPredator = (predInput == "да");

                        Console.Write("Введите количество плавников: ");
                        int fins = Int32.Parse(Console.ReadLine());

                        Fish fish = new Fish(name, type, watertype, size, weight, speed, isPredator, fins);
                        fish.PrintInfo();

                        Console.Write("\nВведите длину тела рыбы (в метрах) для расчета скорости: ");
                        double length = Double.Parse(Console.ReadLine());
                        Console.WriteLine($"Расчетная скорость плавания: {fish.CalculateSwimSpeed(length)} м/с");
                    }

                    else if (choice == "2")
                    {
                        Console.Write("Введите время задержки дыхания (в минутах): ");
                        int breathTime = Int32.Parse(Console.ReadLine());

                        MarineMammal mammal = new MarineMammal(name, type, watertype, size, weight, speed, breathTime);
                        mammal.PrintInfo();

                        Console.Write("\nСколько минут животное уже находится под водой?");
                        int underwater = Int32.Parse(Console.ReadLine());
                        mammal.CheckOxygenStatus(underwater);
                    }
                }
                catch (FormatException ex)
                {
                    HandleError(ex);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    HandleError(ex);
                }
                catch (ArgumentException ex)
                {
                    HandleError(ex);
                }
                catch (OverflowException ex)
                {
                    HandleError(ex);
                }
                Console.ReadKey();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace TDD.main
{
    internal class Program
    {
        // 5. Статические методы (TDD Тесты)
        private static void RunHardwareTests()
        {
            Console.WriteLine("Запуск автоматических тестов совместимости железа...");

            ComputerCase testCase = new ComputerCase();

            // Создаем заведомо несовместимые детали (разные сокеты)
            Motherboard intelBoard = new Motherboard("ASUS lga1700", 12000m, "LGA1700");
            Processor amdCpu = new Processor("AMD Ryzen 5", 15000m, "AM5", 65);

            testCase.AddComponent(intelBoard);
            testCase.AddComponent(amdCpu);

            // Тест 1: Должна сработать ошибка сокетов
            string socketResult = testCase.CheckCompatibility();
            Debug.Assert(socketResult.Contains("ОШИБКА СОВМЕСТИМОСТИ"));
            Console.WriteLine("Тест 1 (Проверка несовместимых сокетов) — пройден.");

            // Тест 2: Должна сработать ошибка нехватки ватт
            ComputerCase powerTestCase = new ComputerCase();
            powerTestCase.AddComponent(new Processor("Intel i9", 40000m, "LGA1700", 125));
            powerTestCase.AddComponent(new VideoCard("RTX 4090", 150000m, 450));
            powerTestCase.AddComponent(new PowerSupply("Слабый БП", 3000m, 500)); // 125 + 450 = 575W (больше чем 500W БП)

            string powerResult = powerTestCase.CheckCompatibility();
            Debug.Assert(powerResult.Contains("ОШИБКА ПИТАНИЯ"));
            Console.WriteLine("Тест 2 (Проверка перегрузки Блока Питания) — пройден.");

            Console.WriteLine("Все Unit-тесты успешно пройдены!\n");
        }

        private static void Main(string[] args)
        {
            // Обязательный запуск тестов по TDD
            RunHardwareTests();

            // Интерактивный симулятор сборщика ПК
            ComputerCase myPC = new ComputerCase();

            // Наборы комплектующих на выбор
            List<IComponent> shopStorage = new List<IComponent>
            {
                new Motherboard("MSI PRO B650", 16000m, "AM5"),
                new Processor("AMD Ryzen 7 7800X3D", 35000m, "AM5", 120),
                new VideoCard("NVIDIA RTX 4070 Ti", 85000m, 285),
                new PowerSupply("Deepcool 750W", 7000m, 750),
                new PowerSupply("Aerocool VX 400W", 2000m, 400) // "Взрывоопасный" слабый БП для проверки
            };

            bool building = true;
            while (building)
            {
                Console.WriteLine("=== ДОСТУПНЫЕ ДЕТАЛИ НА СКЛАДЕ ===");
                for (int i = 0; i < shopStorage.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {shopStorage[i].GetInfo()}");
                }
                Console.WriteLine($"{shopStorage.Count + 1}. Проверить сборку и включить ПК");
                Console.WriteLine("----------------------------------");

                // 7. Приглашение к вводу
                Console.Write("Введите номер детали, чтобы установить её в корпус >> ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= shopStorage.Count)
                {
                    IComponent selected = shopStorage[choice - 1];
                    myPC.AddComponent(selected);
                    Console.WriteLine($"\n[Успех] Добавлено: {selected.Title}");
                }
                else if (choice == shopStorage.Count + 1)
                {
                    building = false;
                }
                else
                {
                    Console.WriteLine("\nОшибка: неверный пункт выбора.");
                }
            }

            // Выводим итог конфигурации компьютера
            Console.WriteLine("\n=== ТЕКУЩИЙ СОСТАВ СИСТЕМНОГО БЛОКА ===");
            foreach (IComponent part in myPC.Components)
            {
                Console.WriteLine($"- {part.Title}");
            }
            Console.WriteLine($"Общая стоимость железа: {myPC.TotalPrice} руб.");

            // Финальный вердикт совместимости библиотеки
            Console.WriteLine(myPC.CheckCompatibility());
        }
    }
}


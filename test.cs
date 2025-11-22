namespace Programm;

using System;

using System.Collections.Generic;
using System.Linq;



class Program
{
    static void Main()
    {
        var billing = new BillingService();

        var subscribers = new List<Subscriber>
        {
            new Subscriber("A-1", Region.EU, SubscriptionStatus.Trial, 1, 1, 9.99) 
            { 
                id = "A-1-UPDATED",
                devices = 2 
            },
            
            new Subscriber("B-2", Region.US, SubscriptionStatus.Pro, 18, 4, 14.99),
            
            new Subscriber("C-3", Region.EU, SubscriptionStatus.Student, 6, 2, 12.99),
            
            new Subscriber("D-4", Region.US, SubscriptionStatus.Pro, 30, 1, 19.99)
            {
                tenureMonth = 32
            }
        };

        //Использование

        Console.WriteLine("=== ТЕСТИРОВАНИЕ ВАЛИДНЫХ ДАННЫХ ===");
        foreach (var subscriber in subscribers)
        {
            try
            {
                var (isValid, error) = billing.Validate(subscriber);
                if (isValid)
                {
                    double total = billing.CalcTotal(subscriber);
                    Console.WriteLine($"✅ {subscriber.id}: {subscriber.status} in {subscriber.region}, " +
                                    $"{subscriber.tenureMonth} months, {subscriber.devices} devices -> {total:F2} EUR");
                }
                else
                {
                    Console.WriteLine($"❌ {subscriber.id}: {error}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 {subscriber.id}: {ex.Message}");
            }
        }

        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ НЕВАЛИДНЫХ ДАННЫХ ===");
        
        // Коллекция с невалидными данными
        var invalidSubscribers = new List<Subscriber>
        {
            // Пустой ID
            new Subscriber("", Region.EU, SubscriptionStatus.Trial, 1, 1, 9.99),
            
            // Отрицательный tenure
            new Subscriber("E-5", Region.US, SubscriptionStatus.Pro, -5, 2, 14.99),
            
            // Нулевые устройства
            new Subscriber("F-6", Region.EU, SubscriptionStatus.Student, 6, 0, 12.99),
            
            // Отрицательная цена
            new Subscriber("G-7", Region.US, SubscriptionStatus.Pro, 12, 3, -5.99)
        };

        foreach (var subscriber in invalidSubscribers)
        {
            try
            {
                var (isValid, error) = billing.Validate(subscriber);
                if (!isValid)
                {
                    Console.WriteLine($"❌ Валидация провалена: {subscriber.id} -> {error}");
                }
                else
                {
                    double total = billing.CalcTotal(subscriber);
                    Console.WriteLine($"✅ {subscriber.id}: {total:F2} EUR");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Ошибка при обработке {subscriber.id}: {ex.Message}");
            }
        }

        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ ГРАНИЧНЫХ СЛУЧАЕВ ===");
        
        // Граничные случаи
        var edgeCases = new List<Subscriber>
        {
            // Ровно 12 месяцев для Pro скидки
            new Subscriber("H-8", Region.EU, SubscriptionStatus.Pro, 12, 2, 15.99),
            
            // Ровно 24 месяца для максимальной Pro скидки
            new Subscriber("I-9", Region.US, SubscriptionStatus.Pro, 24, 2, 15.99),

        };

        foreach (var subscriber in edgeCases)
        {
            try
            {
                var (isValid, error) = billing.Validate(subscriber);
                if (isValid)
                {
                    double total = billing.CalcTotal(subscriber);
                    Console.WriteLine($"📊 {subscriber.id}: {subscriber.status}, {subscriber.tenureMonth} months, " +
                                    $"{subscriber.devices} devices -> {total:F2} EUR");
                }
                else
                {
                    Console.WriteLine($"❌ {subscriber.id}: {error}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 {subscriber.id}: {ex.Message}");
            }
        }

        // Демонстрация работы с невалидным Subscriber (null)
        Console.WriteLine("\n=== ТЕСТ С NULL ===");
        try
        {
            var (isValid, error) = billing.Validate(null);
            Console.WriteLine($"Null проверка: {error}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при null проверке: {ex.Message}");
        }

        // Тестирование сеттеров с невалидными значениями
        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ СЕТТЕРОВ ===");
        try
        {
            var testSubscriber = new Subscriber("TEST-1", Region.EU, SubscriptionStatus.Trial, 1, 1, 10.99);
            
            // Валидное изменение
            testSubscriber.devices = 5;
            Console.WriteLine($"✅ Устройств изменено на: {testSubscriber.devices}");
            
            // Невалидное изменение
            testSubscriber.basePrice = -100; // Выбросит исключение
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Исключение в сеттере: {ex.Message}");
        }
    }
}
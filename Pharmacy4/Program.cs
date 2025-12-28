// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, (double price, int qty)> medicines = new Dictionary<string, (double, int)>
    {
        {"Парацетамол", (50, 20)},
        {"Ібупрофен", (65, 15)},
        {"Активоване вугілля", (45, 25)},
        {"Септефрил", (80, 12)},
        {"Амоксицилін", (120, 18)},
        {"Цетрин", (90, 22)},
        {"Магній B6", (150, 14)},
        {"Вітамін C", (170, 30)}
    };

    static Dictionary<string, int> cart = new Dictionary<string, int>();

   
    class Client
    {
        public int ID;
        public string Name;
        public int Age;
        public string Phone;

        public Client(int id, string name, int age, string phone)
        {
            ID = id;
            Name = name;
            Age = age;
            Phone = phone;
        }
    }

    static List<Client> clients = new List<Client>()
    {
        new Client(101, "Іван Петренко", 34, "+380981112233"),
        new Client(102, "Марія Коваль", 28, "+380631234567"),
        new Client(103, "Олег Дорошенко", 45, "+380501234111"),
        new Client(104, "Анастасія Руденко", 22, "+380983218765"),
        new Client(105, "Володимир Сірко", 39, "+380733009988"),
        new Client(106, "Софія Кобець", 31, "+380671112244")
    };
    
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (!Login())
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Перевищено кількість спроб. Програма завершується.");
            Console.ResetColor();
            return;
        }

        ShowMainMenu();
    }
    
    static bool Login()
    {
        string correctLogin = "House44";
        string correctPassword = "123456789";
        int attempts = 0;

        do
        {
            Console.Write("Логін: ");
            string login = Console.ReadLine();

            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            if (login == correctLogin && password == correctPassword)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Вхід успішний!");
                Console.ResetColor();
                return true;
            }

            attempts++;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Невірний логін або пароль. Спроба {attempts}/3");
            Console.ResetColor();

        } while (attempts < 3);

        return false;
    }
    static void ShowMainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== АПТЕКА =====");
            Console.ResetColor();

            Console.WriteLine("1. Перегляд ліків");
            Console.WriteLine("2. Купити ліки");
            Console.WriteLine("3. Інформація про аптеку");
            Console.WriteLine("4. Перевірка взаємодії ліків");
            Console.WriteLine("5. Статистика ліків");
            Console.WriteLine("6. Робота з клієнтами");
            Console.WriteLine("0. Вихід");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Ваш вибір: ");

            int choice = SafeInput();

            switch (choice)
            {
                case 1: ShowMedicines(); break;
                case 2: PurchaseMenu(); break;
                case 3: PharmacyInfo(); break;
                case 4: DrugInteraction(); break;
                case 5: ShowStatistics(); break;
                case 6: ClientMenu(); break;
                case 0:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Вихід з програми...");
                    Console.ResetColor();
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірний вибір!");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nНатисніть клавішу...");
            Console.ReadKey();
        }
    }
    
    static int SafeInput()
    {
        int x;
        if (int.TryParse(Console.ReadLine(), out x)) return x;

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Помилка! Введіть число!");
        Console.ResetColor();
        return -1;
    }
    
    static void ShowMedicines()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=== Список ліків (ціна / кількість) ===");
        Console.ResetColor();

        foreach (var m in medicines)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{m.Key}");
            Console.ResetColor();
            Console.Write($" — {m.Value.price} грн — ");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{m.Value.qty} шт");
            Console.ResetColor();
        }
    }
    
    static void PurchaseMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("=== КУПІВЛЯ ЛІКІВ ===");
            Console.ResetColor();

            ShowMedicines();

            Console.WriteLine("\n1 — додати товар");
            Console.WriteLine("2 — видалити товар");
            Console.WriteLine("3 — оформити покупку");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("0 — назад");
            Console.ResetColor();

            Console.Write("Ваш вибір: ");
            int choice = SafeInput();

            if (choice == 0) return;

            switch (choice)
            {
                case 1: AddToCart(); break;
                case 2: RemoveFromCart(); break;
                case 3: Checkout(); return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірно!");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nНатисніть клавішу...");
            Console.ReadKey();
        }
    }
    static void AddToCart()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Додавання товару");
        Console.ResetColor();

        Console.Write("Введіть назву ліків: ");
        string name = Console.ReadLine();

        if (!medicines.ContainsKey(name))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Такого товару нема!");
            Console.ResetColor();
            return;
        }

        Console.Write("Скільки штук? ");
        int qty = SafeInput();

        if (qty <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Невірна кількість!");
            Console.ResetColor();
            return;
        }

        if (medicines[name].qty < qty)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("На складі недостатньо!");
            Console.ResetColor();
            return;
        }

        if (!cart.ContainsKey(name)) cart[name] = 0;

        cart[name] += qty;
        medicines[name] = (medicines[name].price, medicines[name].qty - qty);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Додано {qty} шт {name}");
        Console.ResetColor();
    }
    
    static void RemoveFromCart()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Видалення товару");
        Console.ResetColor();

        Console.Write("Введіть назву товару: ");
        string name = Console.ReadLine();

        if (!cart.ContainsKey(name))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Цього товару нема у кошику!");
            Console.ResetColor();
            return;
        }

        Console.Write("Скільки повернути? ");
        int qty = SafeInput();

        if (qty <= 0 || qty > cart[name])
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Невірна кількість!");
            Console.ResetColor();
            return;
        }

        cart[name] -= qty;

        if (cart[name] == 0) cart.Remove(name);

        medicines[name] = (medicines[name].price, medicines[name].qty + qty);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Повернено {qty} шт {name}");
        Console.ResetColor();
    }
    
    static void Checkout()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=== ОФОРМЛЕННЯ ПОКУПКИ ===");
        Console.ResetColor();

        if (cart.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Кошик порожній!");
            Console.ResetColor();
            return;
        }

        double total = 0;

        foreach (var item in cart)
        {
            double price = medicines[item.Key].price;
            total += price * item.Value;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{item.Key}: ");
            Console.ResetColor();

            Console.WriteLine($"{item.Value} шт × {price} грн");
        }

        double discount = total * 0.05;
        double finalSum = total - discount;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Сума: {total} грн");
        Console.WriteLine($"Знижка 5%: {discount} грн");
        Console.WriteLine($"До оплати: {finalSum} грн");
        Console.ResetColor();

        cart.Clear();
    }

    static void PharmacyInfo()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Інформація про аптеку ===");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Аптека 'Подорожник'");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Адреса: вул. Університецька, 12");
        Console.WriteLine("Графік: 8:00 – 23:00");
        Console.WriteLine("Номер телефону: (+380) 9835480");
    }
    
    static void DrugInteraction()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("=== Перевірка взаємодії ===");
        Console.ResetColor();

        Console.Write("Введіть перший препарат: ");
        string a = Console.ReadLine();

        Console.Write("Введіть другий препарат: ");
        string b = Console.ReadLine();

        if ((a == "Ібупрофен" && b == "Парацетамол") || (b == "Ібупрофен" && a == "Парацетамол"))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✔ Можна приймати разом.");
            Console.ResetColor();
            return;
        }

        if ((a == "Ібупрофен" && b == "Септефрил") || (b == "Ібупрофен" && a == "Септефрил"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("⚠ Не рекомендовано без консультації.");
            Console.ResetColor();
            return;
        }

        if ((a == "Парацетамол" && b == "Активоване вугілля") || (b == "Парацетамол" && a == "Активоване вугілля"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ Вугілля може знизити дію препарату.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("ℹ Даних про взаємодію не знайдено.");
        Console.ResetColor();
    }
    
    static void ShowStatistics()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Статистика ліків ===");
        Console.ResetColor();

        double totalSum = 0;
        double minPrice = double.MaxValue;
        double maxPrice = double.MinValue;
        int countAbove100 = 0;

        foreach (var med in medicines)
        {
            totalSum += med.Value.price;

            if (med.Value.price > 100) countAbove100++;
            if (med.Value.price < minPrice) minPrice = med.Value.price;
            if (med.Value.price > maxPrice) maxPrice = med.Value.price;
        }

        double avgPrice = totalSum / medicines.Count;

        Console.WriteLine($"Загальна вартість ліків: {totalSum} грн");
        Console.WriteLine($"Середня ціна ліків: {avgPrice:F2} грн");
        Console.WriteLine($"Кількість ліків дорожчих 100 грн: {countAbove100}");
        Console.WriteLine($"Мінімальна ціна: {minPrice} грн");
        Console.WriteLine($"Максимальна ціна: {maxPrice} грн");
    }
    static void ClientMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== РОБОТА З КЛІЄНТАМИ ===");
            Console.ResetColor();

            Console.WriteLine("1 — Вивести всіх клієнтів");
            Console.WriteLine("2 — Додати клієнта");
            Console.WriteLine("3 — Пошук клієнта за ID");
            Console.WriteLine("4 — Видалити клієнта");
            Console.WriteLine("5 — Сортування (за алфавітом)");
            Console.WriteLine("6 — Бульбашкове сортування");
            Console.WriteLine("7 — Статистика клієнтів");
            Console.WriteLine("0 — Назад");

            Console.Write("Ваш вибір: ");
            int ch = SafeInput();

            switch (ch)
            {
                case 0: return;
                case 1: ShowClients(); break;
                case 2: AddClient(); break;
                case 3: FindClient(); break;
                case 4: DeleteClient(); break;
                case 5: SortClientsDefault(); break;
                case 6: BubbleSortClients(); break;
                case 7: ClientStats(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірний вибір!");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nНатисніть клавішу...");
            Console.ReadKey();
        }
    }
    static void ShowClients()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;   
        Console.WriteLine("=== Список клієнтів ===");
        Console.ResetColor();

        Console.WriteLine($"{"ID",-5} {"ПІБ",-25} {"Вік",-5} {"Телефон",-15}");
        Console.WriteLine(new string('-', 55));

        foreach (var c in clients)
        {
            Console.WriteLine($"{c.ID,-5} {c.Name,-25} {c.Age,-5} {c.Phone,-15}");
        }
    }
    static void AddClient()
    {
        Console.Clear();
        Console.WriteLine("=== Додавання нового клієнта ===");

        Console.Write("ID: ");
        int id = SafeInput();

        Console.Write("Імʼя: ");
        string name = Console.ReadLine();

        Console.Write("Вік: ");
        int age = SafeInput();

        Console.Write("Телефон: ");
        string phone = Console.ReadLine();

        clients.Add(new Client(id, name, age, phone));
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Клієнта додано!");
        Console.ResetColor();
    }

    
    static void FindClient()
    {
        Console.Clear();
        Console.Write("Введіть ID клієнта: ");
        int id = SafeInput();

        foreach (var c in clients)
        {
            if (c.ID == id)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Знайдено: {c.Name}, {c.Age} років, {c.Phone}");
                Console.ResetColor();
                return;
            }
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Клієнта не знайдено!");
        Console.ResetColor();
    }

    
    static void DeleteClient()
    {
        Console.Clear();
        Console.Write("Введіть ID клієнта для видалення: ");
        int id = SafeInput();

        for (int i = 0; i < clients.Count; i++)
        {
            if (clients[i].ID == id)
            {
                clients.RemoveAt(i);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Клієнта видалено!");
                Console.ResetColor();
                return;
            }
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Клієнта не знайдено!");
        Console.ResetColor();
    }
    
    static void SortClientsDefault()
    {
        clients.Sort((a, b) => a.Name.CompareTo(b.Name));
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Список відсортовано!");
        Console.ResetColor();
    }
    
    static void BubbleSortClients()
    {
        for (int i = 0; i < clients.Count - 1; i++)
        {
            for (int j = 0; j < clients.Count - i - 1; j++)
            {
                if (string.Compare(clients[j].Name, clients[j + 1].Name) > 0)
                {
                    var temp = clients[j];
                    clients[j] = clients[j + 1];
                    clients[j + 1] = temp;
                }
            }
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Бульбашкове сортування виконано!");
        Console.ResetColor();
    }
    static void ClientStats()
    {
        Console.Clear();
        Console.WriteLine("=== Статистика клієнтів ===");

        int count = clients.Count;
        int minAge = int.MaxValue;
        int maxAge = int.MinValue;
        double sumAge = 0;

        foreach (var c in clients)
        {
            sumAge += c.Age;
            if (c.Age < minAge) minAge = c.Age;
            if (c.Age > maxAge) maxAge = c.Age;
        }

        double avg = sumAge / count;

        Console.WriteLine($"Кількість клієнтів: {count}");
        Console.WriteLine($"Мінімальний вік: {minAge}");
        Console.WriteLine($"Максимальний вік: {maxAge}");
        Console.WriteLine($"Середній вік: {avg:F2}");
    }
}


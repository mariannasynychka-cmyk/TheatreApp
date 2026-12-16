using System.Data;
using System.Globalization;
using System.Text;

namespace Theatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true; // єдиний спосіб вийти з циклу меню

            // Сховище вистав: паралельні масиви, по одному на кожне поле запису.
            // Запис номер i — це значення з індексом i в усіх масивах.
            const int Capacity = 100;                      // місткість сховища, не змінюється
            int[] ids = new int[Capacity];                 // код вистави (призначає програма)
            string[] titles = new string[Capacity];        // назва
            int[] genreIds = new int[Capacity];            // код жанру (з довідника)
            string[] directors = new string[Capacity];     // режисер
            DateTime[] dates = new DateTime[Capacity];     // дата й час
            int[] durations = new int[Capacity];           // тривалість, хвилин
            double[] prices = new double[Capacity];        // ціна квитка
            int[] sold = new int[Capacity];                // продано квитків
            int count = 0;                                 // скільки місць зайнято
            int nextId = 1;                                // наступний код вистави

            // Довідник жанрів — друга сутність (cat — від category)
            const int CatCapacity = 20;
            int[] catIds = new int[CatCapacity];           // код жанру
            string[] catNames = new string[CatCapacity];   // назва жанру
            bool[] catActive = new bool[CatCapacity];      // чи активний
            int catCount = 0;                              // скільки позицій у довіднику
            int nextCatId = 1;                             // наступний код жанру

            // Користувачі — третя сутність
            const int UserCapacity = 20;
            int[] userIds = new int[UserCapacity];         // код користувача
            string[] logins = new string[UserCapacity];    // логін (унікальний)
            int[] hashes = new int[UserCapacity];          // відбиток пароля, а не сам пароль
            string[] fullNames = new string[UserCapacity]; // прізвище та ім'я
            string[] roles = new string[UserCapacity];     // роль: «адміністратор» або «користувач»
            bool[] userActive = new bool[UserCapacity];    // чи активний
            int userCount = 0;                             // скільки користувачів
            int nextUserId = 1;                            // наступний код користувача
            int currentUser = -1;                          // індекс того, хто увійшов; -1 — ніхто

            // Ознака «є незбережені зміни»: її ставлять методи, що правлять дані, а скидає збереження
            bool unsaved = false;

            // Куди підуть файли: вивести шлях хоч раз, щоб було видно, де їх шукати
            ShowFilePaths();

            // Автоматичне завантаження при запуску: спершу довідник, потім користувачі й записи
            LoadAll(ids, titles, genreIds, directors, dates, durations, prices, sold,
                    ref count, ref nextId, Capacity,
                    catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                    userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                    ref unsaved);

            // Якщо користувачів немає (перший запуск), потрібен перший адміністратор, інакше ніхто не увійде
            if (CreateFirstAdmin(userIds, logins, hashes, fullNames, roles, userActive,
                                 ref userCount, ref nextUserId))
            {
                unsaved = true; // його ще немає у файлі
            }
            Pause();

            while (running)
            {
                // До входу жодна дія меню не доступна: спершу екран входу
                if (currentUser == -1)
                {
                    currentUser = StartScreen(userIds, logins, hashes, fullNames, roles, userActive,
                                              ref userCount, ref nextUserId, UserCapacity, ref unsaved, out bool quit);
                    if (quit)
                    {
                        running = false;
                    }
                    continue;
                }

                string role = roles[currentUser];
                ShowMenu(logins[currentUser], role);
                string? choice = Console.ReadLine(); // string, щоб Enter чи літера не валили програму
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintPerformances(ids, titles, genreIds, directors, dates, durations, prices, sold, count,
                                          catIds, catNames, catCount);
                        Pause();
                        break;
                    case "2":
                        AddPerformance(ids, titles, genreIds, directors, dates, durations, prices, sold,
                                       ref count, ref nextId, Capacity, catIds, catNames, catActive, catCount,
                                       role, ref unsaved);
                        Pause();
                        break;
                    case "3":
                        FindPerformances(ids, titles, genreIds, directors, dates, durations, prices, sold, count,
                                         catIds, catNames, catCount);
                        Pause();
                        break;
                    case "4":
                        UpdatePerformance(ids, titles, genreIds, directors, dates, durations, prices, sold, count,
                                          catIds, catNames, catActive, catCount, role, ref unsaved);
                        Pause();
                        break;
                    case "5":
                        DeletePerformance(ids, titles, genreIds, directors, dates, durations, prices, sold,
                                          ref count, role, ref unsaved);
                        Pause();
                        break;
                    case "6":
                        ShowPivot(genreIds, dates, prices, sold, count, catIds, catNames, catCount);
                        Pause();
                        break;
                    case "7":
                        if (CheckAdmin(role))
                        {
                            SaveAll(ids, titles, genreIds, directors, dates, durations, prices, sold, count,
                                    catIds, catNames, catActive, catCount,
                                    userIds, logins, hashes, fullNames, roles, userActive, userCount,
                                    ref unsaved);
                        }
                        Pause();
                        break;
                    case "8":
                        if (CheckAdmin(role))
                        {
                            // Завантаження затре незбережені зміни, тому питаємо
                            if (!unsaved || AskYes("Незбережені зміни буде втрачено. Завантажити? (так/ні): "))
                            {
                                LoadAll(ids, titles, genreIds, directors, dates, durations, prices, sold,
                                        ref count, ref nextId, Capacity,
                                        catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                                        userIds, logins, hashes, fullNames, roles, userActive,
                                        ref userCount, ref nextUserId, UserCapacity, ref unsaved);
                                currentUser = -1; // список користувачів міг змінитися: входимо знову
                                Console.WriteLine("Дані завантажено. Увійдіть знову.");
                            }
                        }
                        Pause();
                        break;
                    case "9":
                        if (CheckAdmin(role))
                        {
                            CsvMenu(ids, titles, genreIds, directors, dates, durations, prices, sold,
                                    ref count, ref nextId, Capacity, catIds, catCount, ref unsaved);
                        }
                        else
                        {
                            Pause();
                        }
                        break;
                    case "10":
                        FillSampleData(ids, titles, genreIds, directors, dates, durations, prices, sold,
                                       ref count, ref nextId, Capacity,
                                       catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                                       role, ref unsaved);
                        Pause();
                        break;
                    case "11": ShowAbout(); Pause(); break;
                    case "12": ShowRevenueTable(); Pause(); break;
                    case "13": ShowGenreTable(); Pause(); break;
                    case "14": ShowSummary(ids, titles, prices, sold, count); Pause(); break;
                    case "15":
                        ManageCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                                         role, ref unsaved);
                        break;
                    case "16":
                        Console.Write("Введіть рядок: ");
                        ShowCharCodes(Console.ReadLine() ?? "");
                        Pause();
                        break;
                    case "17":
                        ChangePassword(hashes, currentUser, ref unsaved);
                        Pause();
                        break;
                    case "18":
                        currentUser = -1; // повертаємося на екран входу
                        Console.WriteLine("Ви вийшли з облікового запису.");
                        Pause();
                        break;
                    case "0":
                        running = false; // а не break: break завершив би лише case
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            // Єдине місце виходу з програми: тут питаємо про незбережені зміни
            if (unsaved && AskYes("Є незбережені зміни. Зберегти? (так/ні): "))
            {
                SaveAll(ids, titles, genreIds, directors, dates, durations, prices, sold, count,
                        catIds, catNames, catActive, catCount,
                        userIds, logins, hashes, fullNames, roles, userActive, userCount, ref unsaved);
            }
            Console.WriteLine("До побачення.");
        }

        // Виводить головне меню залежно від ролі: користувач бачить перегляд, пошук і звіти,
        // адміністратор — усе.
        static void ShowMenu(string login, string role)
        {
            bool admin = IsAdmin(role);

            Console.WriteLine("=== Театр ===");
            Console.WriteLine($"Користувач: {login} ({role})");
            Console.WriteLine("1 — показати всі вистави");
            if (admin)
            {
                Console.WriteLine("2 — додати виставу");
            }
            Console.WriteLine("3 — знайти за умовою");
            if (admin)
            {
                Console.WriteLine("4 — змінити виставу");
                Console.WriteLine("5 — видалити виставу");
            }
            Console.WriteLine("6 — зведена таблиця");
            if (admin)
            {
                Console.WriteLine("7 — зберегти у файл");
                Console.WriteLine("8 — завантажити з файлу");
                Console.WriteLine("9 — експорт та імпорт CSV");
                Console.WriteLine("10 — заповнити тестовими виставами");
            }
            Console.WriteLine("11 — довідка");
            Console.WriteLine("12 — таблиця виторгу залежно від ціни квитка");
            Console.WriteLine("13 — кількість вистав за жанрами і днями тижня");
            Console.WriteLine("14 — підсумки");
            if (admin)
            {
                Console.WriteLine("15 — довідник жанрів");
            }
            Console.WriteLine("16 — дослід: коди символів");
            Console.WriteLine("17 — змінити пароль");
            Console.WriteLine("18 — вийти з облікового запису");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза, щоб результат не зник відразу після дії
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Довідка: тема, сутність, поля з типами
        static void ShowAbout()
        {
            Console.WriteLine("Тема: Театр.");
            Console.WriteLine("Головна сутність: вистава. Полів: 8.");
            Console.WriteLine("Поля:");
            Console.WriteLine("  int      код");
            Console.WriteLine("  string   назва");
            Console.WriteLine("  int      код жанру (з довідника)");
            Console.WriteLine("  string   режисер");
            Console.WriteLine("  DateTime дата й час");
            Console.WriteLine("  int      тривалість");
            Console.WriteLine("  double   ціна квитка");
            Console.WriteLine("  int      продано квитків");
            Console.WriteLine("Підсумкова величина: найкасовіші вистави сезону.");
        }

        // Рахує виторг за ціною квитка й кількістю проданих. Нічого не виводить.
        static double CalculateRevenue(double price, int sold)
        {
            return price * sold;
        }

        // Умовна кількість вистав жанру genre у день day (реальних даних ще немає)
        static int GetPerformanceCount(int genre, int day)
        {
            return (genre * 3 + day * 2) % 5 + 1;
        }

        // Табулювання: виторг залежно від ціни квитка
        static void PrintRevenueTable(double from, double to, double step)
        {
            if (from > to)
            {
                Console.WriteLine("Початок більший за кінець — нема чого виводити.");
                return; // рання відмова: далі не йдемо
            }

            int sold = 120;         // скільки квитків продано (стала для таблиці)
            double discount = 0.10; // знижка 10%

            Console.WriteLine($"Виторг при {sold} проданих квитках");
            Console.WriteLine($"{"Ціна",8}{"Виторг",12}{"Зі знижкою",14}");

            // 1e-9 — запас, щоб остання стрічка не зникла через неточність дробових чисел
            for (double price = from; price <= to + 1e-9; price += step)
            {
                double revenue = CalculateRevenue(price, sold);
                double withDiscount = revenue * (1 - discount);
                Console.WriteLine($"{price,8:F2}{revenue,12:F2}{withDiscount,14:F2}");
            }
        }

        // питає розміри таблиці й віддає їх методу, що її будує
        static void ShowGenreTable()
        {
            const int GenreCount = 5; // Скільки жанрів і днів є в таблиці з двома  входами
            const int DayCount = 7;
            int rows = ReadInt("Скільки жанрів (рядків)", 1, GenreCount);
            int cols = ReadInt("Скільки днів (стовпців)", 1, DayCount);
            Console.WriteLine();
            PrintGenreTable(rows, cols);
        }

        // Таблиця з двома входами: рядки — жанри, стовпці — дні тижня
        static void PrintGenreTable(int rows, int cols)
        {
            string[] genres = { "Драма", "Комедія", "Мюзикл", "Трагедія", "Казка" };
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            // Шапка друкується до зовнішнього циклу
            Console.Write(new string(' ', 10)); // зсув на ширину стовпця з назвами
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{days[c],6}");
            }
            Console.WriteLine($"{"Разом",8}");

            int[] colTotals = new int[cols]; // підсумки по стовпцях
            int grandTotal = 0;              // загальний підсумок

            for (int r = 0; r < rows; r++)
            {
                int rowTotal = 0; // обнуляється для кожного рядка, тому оголошений тут
                Console.Write($"{genres[r],-10}");

                for (int c = 0; c < cols; c++)
                {
                    int value = GetPerformanceCount(r, c);
                    Console.Write($"{value,6}"); // Write, а не WriteLine
                    rowTotal += value;
                    colTotals[c] += value;
                }
                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,8}"); // перехід на новий рядок — після внутрішнього циклу
            }

            // Рядок підсумків під таблицею
            Console.Write($"{"Разом",-10}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],6}");
            }
            Console.WriteLine($"{grandTotal,8}");
        }

        // Читає ціле число в межах [min; max]. Питає знову, доки ввід не стане прийнятним.
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}–{max}): ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: це не ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }
                return value;
            }
        }

        // Читає дробове число в межах [min; max]. Питає знову, доки ввід не стане прийнятним.
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}–{max}): ");
                string? input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: це не число. Спробуйте ще раз.");
                    continue;
                }
                // Перевірка записана через заперечення, щоб відсіяти й NaN
                if (!(value >= min && value <= max))
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }
                return value;
            }

        }

        // питає межі й крок, далі віддає їх методу табулювання
        static void ShowRevenueTable()
        {
            double from = ReadDouble("Початкова ціна квитка", 1, 1000);
            double to = ReadDouble("Кінцева ціна квитка", 1, 1000);
            double step = ReadDouble("Крок ціни", 0.5, 500);
            Console.WriteLine();
            PrintRevenueTable(from, to, step);
        }

        // Читає дату й час у форматі дд.мм.рррр гг:хх. Питає знову, доки ввід не стане прийнятним.
        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }
                Console.WriteLine("Помилка: потрібен формат дд.мм.рррр гг:хх, наприклад 25.12.2026 19:00.");
            }
        }

        // Додає виставу в сховище. Усі поля спершу збираються в локальні змінні
        // й лише потім пишуться в масиви. Масиви йдуть без ref (вони посилальні),
        // лічильники count і nextId — з ref, щоб зміна була видна в Main.
        static void AddPerformance(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                   DateTime[] dates, int[] durations, double[] prices, int[] sold,
                                   ref int count, ref int nextId, int capacity, int[] catIds, string[] catNames, bool[] catActive, int catCount, string role, ref bool unsaved)
        {
            if (!CheckAdmin(role))
            {
                return; // метод сам відмовляє: сховати пункт меню замало
            }

            // Перевірка на заповненість — до того, як питати поля
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            // Без жодного активного жанру додати виставу не можна
            if (CountActive(catActive, catCount) == 0)
            {
                Console.WriteLine("У довіднику немає активних жанрів. Спершу додайте жанр (пункт 15).");
                return;
            }

            string title = ReadName("Назва: ", 60);
            int genreId = ReadCategoryId(catIds, catNames, catActive, catCount, 0); // 0 — поточного коду немає
            string director = ReadName("Режисер: ", 30);
            DateTime date = ReadDateTime("Дата й час (дд.мм.рррр гг:хх): ");
            int duration = ReadInt("Тривалість, хв", 1, 600);
            double price = ReadDouble("Ціна квитка", 0, 10000);
            int ticketsSold = ReadInt("Продано квитків", 0, 10000);

            // Усі масиви заповнюються в одному місці, під одним індексом count
            ids[count] = nextId;
            titles[count] = title;
            genreIds[count] = genreId;
            directors[count] = director;
            dates[count] = date;
            durations[count] = duration;
            prices[count] = price;
            sold[count] = ticketsSold;
            count++;  // лічильники збільшуємо після присвоєнь
            nextId++;

            Console.WriteLine($"Додано виставу №{ids[count - 1]}.");
            unsaved = true;
        }

        // Виводить перші count вистав таблицею й підсумки під нею. З клавіатури нічого не читає.
        static void PrintPerformances(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                      DateTime[] dates, int[] durations, double[] prices, int[] sold, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintPerformanceHeader(false);
            for (int i = 0; i < count; i++) // до count, а не до ids.Length
            {
                string genreName = CategoryName(catIds, catNames, catCount, genreIds[i]);
                PrintPerformanceRow(ids, titles, genreName, directors, dates, durations, prices, sold, i, "");
            }
            Console.WriteLine($"\nЗаписів: {count}.");

            // Підсумок теми: найкасовіші вистави сезону. Рахують окремі методи, друкуємо тут.
            double total = CalculateTotalRevenue(prices, sold, count);
            int top = FindTopRevenueIndex(prices, sold, count);
            Console.WriteLine($"Загальний виторг сезону: {total:F2}");
            Console.WriteLine($"Найкасовіша вистава: {titles[top]} ({CalculateRevenue(prices[top], sold[top]):F2})");
        }

        // Друкує шапку таблиці вистав. withMatch — додати стовпець «Збіг у» (для багатопольового пошуку)
        static void PrintPerformanceHeader(bool withMatch)
        {
            string line = $"{"№",4}{"Назва",-26}{"Жанр",-12}{"Режисер",-18}" +
                         $"{"Дата й час",-18}{"Хв",5}{"Ціна",10}{"Продано",9}";

            if (withMatch)
            {
                line += "  Збіг у";
            }
            Console.WriteLine(line);
        }

        // Друкує один рядок таблиці: виставу з індексом i. Текстові значення обрізає Fit, щоб стовпці трималися за будь-яких даних.
        // match — у яких полях знайдено запит (порожньо, якщо не пошук)
        static void PrintPerformanceRow(int[] ids, string[] titles, string genreName, string[] directors,
                                        DateTime[] dates, int[] durations, double[] prices, int[] sold, int i, string match)
        {
            string line = $"{ids[i],4}{Fit(titles[i], 25)} {Fit(genreName, 11)} {Fit(directors[i], 17)} " +
                          $"{dates[i],-18:dd.MM.yyyy HH:mm}{durations[i],5}{prices[i],10:F2}{sold[i],9}";

            if (match.Length > 0)
            {
                line += "  " + match;
            }
            Console.WriteLine(line);
        }

        // Лінійний пошук за номером: повертає індекс або -1, якщо такого номера немає.
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i; // знайшли — виходимо одразу
                }
            }
            return -1; // дійшли до кінця, нічого немає
        }

        // Заповнює сховище готовими виставами без запитань, щоб не вводити їх руками.
        static void FillSampleData(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                   DateTime[] dates, int[] durations, double[] prices, int[] sold,
                                   ref int count, ref int nextId, int capacity, int[] catIds, string[] catNames, bool[] catActive,
                                   ref int catCount, ref int nextCatId, int catCapacity, string role, ref bool unsaved)
        {

            if (!CheckAdmin(role))
            {
                return; // метод сам відмовляє: сховати пункт меню замало
            }

            string[] sampleTitles = { "Лісова пісня", "Мірандоліна", "Ніч перед Різдвом",
                                      "Едіп-цар", "Снігова королева", "Лис Микита", "Украдене щастя", "Сорочинський ярмарок" };
            string[] sampleGenreNames = { "Драма", "Комедія", "Мюзикл", "Трагедія",
                                          "Казка", "Казка", "Драма", "Мюзикл" };
            string[] sampleDirectors = { "Коваль І.", "Мельник О.", "Шевчук Л.",
                                         "Коваль І.", "Бондар Н.", "Бондар Н.", "Мельник О.", "Шевчук Л." };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 9, 15, 19, 0, 0),
                new DateTime(2026, 10, 16, 18, 30, 0),
                new DateTime(2026, 12, 19, 17, 0, 0),
                new DateTime(2026, 11, 21, 19, 0, 0),
                new DateTime(2026, 12, 26, 12, 0, 0),
                new DateTime(2027, 1, 10, 12, 0, 0),
                new DateTime(2026, 10, 14, 19, 0, 0),
                new DateTime(2026, 12, 5, 18, 0, 0)
            };
            int[] sampleDurations = { 130, 120, 150, 110, 90, 75, 120, 140 };
            double[] samplePrices = { 250, 200, 320, 280, 150, 120, 230, 300 };
            int[] sampleSold = { 87, 110, 140, 64, 180, 95, 75, 120 };

            int added = 0;
            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Сховище заповнене, решту не додано.");
                    break;
                }

                int genreId = FindOrAddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId,
                                               catCapacity, sampleGenreNames[i]);
                if (genreId == -1)
                {
                    Console.WriteLine("Довідник заповнений, виставу не додано.");
                    continue;
                }

                ids[count] = nextId;
                titles[count] = sampleTitles[i];
                genreIds[count] = genreId;
                directors[count] = sampleDirectors[i];
                dates[count] = sampleDates[i];
                durations[count] = sampleDurations[i];
                prices[count] = samplePrices[i];
                sold[count] = sampleSold[i];
                count++;
                nextId++;
                added++;
            }
            Console.WriteLine($"Додано тестових вистав: {added}. Жанрів у довіднику: {catCount}.");
            unsaved = true;
        }

        // Повертає загальний виторг: сума «ціна × продано» по перших count виставах.
        // Нічого не виводить. Для порожнього сховища повертає 0.
        static double CalculateTotalRevenue(double[] prices, int[] sold, int count)
        {
            double total = 0;
            for (int i = 0; i < count; i++)
            {
                total += CalculateRevenue(prices[i], sold[i]);
            }
            return total;
        }

        // Повертає індекс найкасовішої вистави. Нічого не виводить.
        // Для порожнього сховища повертає -1 (викликач це перевіряє окремо).
        static int FindTopRevenueIndex(double[] prices, int[] sold, int count)
        {
            if (count == 0)
            {
                return -1;
            }
            int best = 0;
            double bestRevenue = CalculateRevenue(prices[0], sold[0]);
            for (int i = 1; i < count; i++)
            {
                double revenue = CalculateRevenue(prices[i], sold[i]);
                if (revenue > bestRevenue)
                {
                    bestRevenue = revenue;
                    best = i;
                }
            }
            return best;
        }

        // Пошук за діапазоном ціни квитка: від і до, з перевіркою, що від не більше за до
        static void SearchByPriceRange(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                       DateTime[] dates, int[] durations, double[] prices, int[] sold, int count, int[] catIds, string[] catNames, int catCount)
        {
            double priceFrom = ReadDouble("Ціна від", 0, 10000);
            double priceTo = ReadDouble("Ціна до", 0, 10000);
            if (priceFrom > priceTo)
            {
                Console.WriteLine("Помилка: нижня межа більша за верхню.");
                return;
            }
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= priceFrom && prices[i] <= priceTo)
                {
                    if (found == 0)
                    {
                        PrintPerformanceHeader(false);
                    }
                    string genreName = CategoryName(catIds, catNames, catCount, genreIds[i]);
                    PrintPerformanceRow(ids, titles, genreName, directors, dates, durations, prices, sold, i, "");
                    found++;
                }
            }
            if (found == 0)
            {
                Console.WriteLine($"У діапазоні {priceFrom:F2}–{priceTo:F2} вистав немає.");
                return;
            }
            Console.WriteLine($"\nЗнайдено: {found}.");
        }

        // Пункт меню «знайти за умовою»: питає вид пошуку й викликає потрібний метод
        static void FindPerformances(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                     DateTime[] dates, int[] durations, double[] prices, int[] sold, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            Console.WriteLine("1 — за текстом (назва, режисер, жанр)");
            Console.WriteLine("2 — за діапазоном ціни квитка");
            int mode = ReadInt("Вид пошуку", 1, 2);
            if (mode == 1)
            {
                SearchByText(ids, titles, genreIds, directors, dates, durations, prices, sold, count, catIds, catNames, catCount);
            }
            else
            {
                SearchByPriceRange(ids, titles, genreIds, directors, dates, durations, prices, sold, count, catIds, catNames, catCount);
            }
        }

        // Читає ціле число; порожній Enter лишає поточне значення.
        static int ReadIntKeep(string prompt, int current, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}] ({min}–{max}): ");
                string? input = Console.ReadLine();
                string text = input == null ? "" : input.Trim();

                if (text.Length == 0)
                {
                    return current;
                }
                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: це не ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }
                return value;
            }
        }

        // Читає дробове число; порожній Enter лишає поточне значення.
        static double ReadDoubleKeep(string prompt, double current, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}] ({min}–{max}): ");
                string? input = Console.ReadLine();
                string text = input == null ? "" : input.Trim();

                if (text.Length == 0)
                {
                    return current;
                }
                if (!double.TryParse(text, out double value))
                {
                    Console.WriteLine("Помилка: це не число. Спробуйте ще раз.");
                    continue;
                }
                if (!(value >= min && value <= max)) // через заперечення, щоб відсіяти й NaN
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }
                return value;
            }
        }

        // Читає дату й час; порожній Enter лишає поточне значення
        static DateTime ReadDateTimeKeep(string prompt, DateTime current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current:dd.MM.yyyy HH:mm}] (дд.мм.рррр гг:хх): ");
                string? input = Console.ReadLine();
                string text = input == null ? "" : input.Trim();

                if (text.Length == 0)
                {
                    return current;
                }
                if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }
                Console.WriteLine("Помилка: потрібен формат дд.мм.рррр гг:хх, наприклад 25.12.2026 19:00.");
            }
        }

        // Зміна вистави за номером. Показує поточні значення в підказках, порожній Enter
        // лишає поле без змін. Номер вистави не редагується
        static void UpdatePerformance(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                      DateTime[] dates, int[] durations, double[] prices, int[] sold, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount, string role, ref bool unsaved)
        {
            if (!CheckAdmin(role))
            {
                return; // метод сам відмовляє: сховати пункт меню замало
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            int id = ReadInt("Номер вистави", 1, 1000000);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Вистави №{id} немає.");
                return;
            }

            Console.WriteLine($"Зміна вистави №{id}. Порожній Enter лишає поле без змін.");
            // Спершу збираємо нові значення в локальні змінні й лише потім пишемо в масиви
            string title = ReadNameKeep("Назва", titles[index], 60);
            int genreId = ReadCategoryId(catIds, catNames, catActive, catCount, genreIds[index]);
            string director = ReadNameKeep("Режисер", directors[index], 30);
            DateTime date = ReadDateTimeKeep("Дата й час", dates[index]);
            int duration = ReadIntKeep("Тривалість, хв", durations[index], 1, 600);
            double price = ReadDoubleKeep("Ціна квитка", prices[index], 0, 10000);
            int ticketsSold = ReadIntKeep("Продано квитків", sold[index], 0, 10000);

            titles[index] = title;
            genreIds[index] = genreId;
            directors[index] = director;
            dates[index] = date;
            durations[index] = duration;
            prices[index] = price;
            sold[index] = ticketsSold;
            Console.WriteLine($"Виставу №{id} змінено.");
            unsaved = true;
        }

        // Видалення вистави за номером зі зсувом усіх масивів, підтвердженням і зменшенням лічильника
        static void DeletePerformance(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                      DateTime[] dates, int[] durations, double[] prices, int[] sold,
                                      ref int count, string role, ref bool unsaved)
        {
            if (!CheckAdmin(role))
            {
                return; // метод сам відмовляє: сховати пункт меню замало
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            int id = ReadInt("Номер вистави", 1, 1000000);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Вистави №{id} немає.");
                return;
            }
            Console.Write($"Видалити виставу №{id} ({titles[index]})? (так/ні): ");
            string? answer = Console.ReadLine();
            if (answer == null || answer.Trim().ToLower() != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            // Усе після видаленого зсуваємо вліво; цикл до count - 1, усі масиви в одному циклі
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                genreIds[i] = genreIds[i + 1];
                directors[i] = directors[i + 1];
                dates[i] = dates[i + 1];
                durations[i] = durations[i + 1];
                prices[i] = prices[i + 1];
                sold[i] = sold[i + 1];
            }
            count--; // номери не перенумеровуються: nextId не чіпаємо
            Console.WriteLine($"Виставу №{id} видалено. Лишилося записів: {count}.");
            unsaved = true;
        }

        // Підсумки за один прохід масиву: сума виторгу, найкасовіша вистава (номер і виторг),
        // найбільша й найменша ціна квитка з номерами вистав, середня ціна
        // Кожна величина віддається через out. Нічого не виводить
        static void CalculateSummary(int[] ids, double[] prices, int[] sold, int count,
                                     out double totalRevenue, out int topId, out double topRevenue,
                                     out double maxPrice, out int maxPriceId,
                                     out double minPrice, out int minPriceId, out double averagePrice)
        {
            // out-параметри мають отримати значення на будь-якій гілці
            totalRevenue = 0;
            topId = 0;
            topRevenue = 0;
            maxPrice = 0;
            maxPriceId = 0;
            minPrice = 0;
            minPriceId = 0;
            averagePrice = 0;
            if (count == 0)
            {
                return; // порожнє сховище: звертатися до prices[0] не можна
            }

            // Екстремуми починаємо з першого елемента, а не з нуля
            topId = ids[0];
            topRevenue = CalculateRevenue(prices[0], sold[0]);
            maxPrice = prices[0];
            maxPriceId = ids[0];
            minPrice = prices[0];
            minPriceId = ids[0];
            double priceSum = 0;

            for (int i = 0; i < count; i++) // усе рахується в одному циклі
            {
                double revenue = CalculateRevenue(prices[i], sold[i]);
                totalRevenue += revenue;
                priceSum += prices[i];
                if (revenue > topRevenue)
                {
                    topRevenue = revenue;
                    topId = ids[i];
                }
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxPriceId = ids[i];
                }
                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minPriceId = ids[i];
                }
            }
            averagePrice = priceSum / count; // count > 0, тож ділення на нуль неможливе
        }

        // Пункт меню «підсумки»: викликає розрахунок і виводить результат
        static void ShowSummary(int[] ids, string[] titles, double[] prices, int[] sold, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, підсумків немає.");
                return;
            }
            CalculateSummary(ids, prices, sold, count,
                             out double totalRevenue, out int topId, out double topRevenue,
                             out double maxPrice, out int maxPriceId,
                             out double minPrice, out int minPriceId, out double averagePrice);
            int topIndex = FindIndexById(ids, count, topId);
            Console.WriteLine($"Записів: {count}");
            Console.WriteLine($"Загальний виторг сезону: {totalRevenue:F2}");
            Console.WriteLine($"Найкасовіша вистава: №{topId} {titles[topIndex]} ({topRevenue:F2})");
            Console.WriteLine($"Найдорожчий квиток: {maxPrice:F2} (вистава №{maxPriceId})");
            Console.WriteLine($"Найдешевший квиток: {minPrice:F2} (вистава №{minPriceId})");
            Console.WriteLine($"Середня ціна квитка: {averagePrice:F2}");
        }

        // Додає жанр у довідник. Назва унікальна: порівнюємо без урахування регістру.
        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive,
                                ref int catCount, ref int nextCatId, int catCapacity, ref bool unsaved)
        {
            if (catCount == catCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadName("Назва жанру: ", 20);

            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine("Такий жанр уже є.");
                    return;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;   // лічильники збільшуємо після присвоєнь
            nextCatId++;
            Console.WriteLine($"Додано жанр №{catIds[catCount - 1]}.");
            unsaved = true;
        }

        // Виводить усі позиції довідника з позначкою активності.
        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }
            Console.WriteLine($"{"Код",4}  {"Назва",-16}{"Стан",-10}");
            for (int i = 0; i < catCount; i++)
            {
                string state = catActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 15)} {state,-10}");
            }
            Console.WriteLine($"\nПозицій: {catCount}.");
        }

        // Підменю довідника: перегляд, додавання, вимкнення.
        static void ManageCategories(int[] catIds, string[] catNames, bool[] catActive,
                                     ref int catCount, ref int nextCatId, int catCapacity, string role, ref bool unsaved)
        {
            if (!CheckAdmin(role))
            {
                return; // метод сам відмовляє: сховати пункт меню замало
            }

            bool back = false;
            while (!back)
            {
                Console.WriteLine("=== Довідник жанрів ===");
                Console.WriteLine("1 — показати всі жанри");
                Console.WriteLine("2 — додати жанр");
                Console.WriteLine("3 — вимкнути жанр");
                Console.WriteLine("0 — назад");
                Console.Write("Ваш вибір: ");
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintCategories(catIds, catNames, catActive, catCount);
                        Pause();
                        break;
                    case "2":
                        AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity, ref unsaved);
                        Pause();
                        break;
                    case "3":
                        DisableCategory(catIds, catNames, catActive, catCount, ref unsaved);
                        Pause();
                        break;
                    case "0":
                        back = true;
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Вимикає позицію довідника замість видалення: нові записи її вже не отримають, а старі лишаються читабельними
        static void DisableCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount, ref bool unsaved)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }
            PrintCategories(catIds, catNames, catActive, catCount);
            Console.WriteLine();
            int id = ReadInt("Код жанру для вимкнення", 1, 1000000);
            int index = CategoryIndex(catIds, catCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Жанру з кодом {id} немає.");
                return;
            }
            if (!catActive[index])
            {
                Console.WriteLine($"Жанр «{catNames[index]}» уже вимкнено.");
                return;
            }
            catActive[index] = false; // не видаляємо
            Console.WriteLine($"Жанр «{catNames[index]}» вимкнено. У нових записах його вибрати не можна.");
            unsaved = true;
        }

        // Повертає індекс позиції довідника за кодом або -1, якщо такого коду немає
        static int CategoryIndex(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        // Перекладає код жанру в назву. Для коду, якого немає в довіднику, повертає "(невідома)"
        // замість падіння: у записі міг лишитися код неіснуючої позиції
        static string CategoryName(int[] catIds, string[] catNames, int catCount, int id)
        {
            int index = CategoryIndex(catIds, catCount, id);
            if (index == -1)
            {
                return "(невідома)";
            }
            return catNames[index];
        }

               // Обрізає задовге значення з «…» і доповнює закоротке пробілами: завжди рівно width символів,
        // тож стовпці таблиці не розсуваються. «…» займає одну позицію, тому беремо width - 1 символів.
        static string Fit(string value, int width)
        {
            if (value.Length <= width) // Substring довшої довжини кинув би виняток
            {
                return value.PadRight(width);
            }
            return value.Substring(0, width - 1) + "…";
        }

        // Скільки в довіднику активних (не вимкнених) позицій.
        static int CountActive(bool[] catActive, int catCount)
        {
            int active = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    active++;
                }
            }
            return active;
        }

        // Показує перелік активних жанрів і читає код із перевіркою: така позиція існує й не вимкнена.
        // currentId > 0 — зміна запису: порожній Enter лишає поточний код. 0 — поточного немає.
        static int ReadCategoryId(int[] catIds, string[] catNames, bool[] catActive, int catCount,
                                  int currentId)
        {
            Console.WriteLine("Жанри:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
                }
            }

            while (true)
            {
                if (currentId > 0)
                {
                    string currentName = CategoryName(catIds, catNames, catCount, currentId);
                    Console.Write($"Код жанру [{currentId} — {currentName}]: ");
                }
                else
                {
                    Console.Write("Код жанру: ");
                }
                string? input = Console.ReadLine();
                string text = input == null ? "" : input.Trim();

                if (text.Length == 0 && currentId > 0)
                {
                    return currentId; // порожній Enter — поле без змін
                }
                if (!int.TryParse(text, out int id))
                {
                    Console.WriteLine("Помилка: це не ціле число. Спробуйте ще раз.");
                    continue;
                }
                int index = CategoryIndex(catIds, catCount, id);
                if (index == -1)
                {
                    Console.WriteLine("Помилка: такого коду немає в довіднику. Спробуйте ще раз.");
                    continue;
                }
                if (!catActive[index])
                {
                    Console.WriteLine("Помилка: цей жанр вимкнено. Спробуйте ще раз.");
                    continue;
                }
                return id;
            }
        }

        // Додає жанр за готовою назвою без запитань. Повертає код жанру;
        // якщо такий уже є, то його код; якщо довідник заповнений, повертає -1.
        static int FindOrAddCategory(int[] catIds, string[] catNames, bool[] catActive,
                                     ref int catCount, ref int nextCatId, int catCapacity, string name)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower())
                {
                    return catIds[i];
                }
            }
            if (catCount == catCapacity)
            {
                return -1;
            }
            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;
            return catIds[catCount - 1];
        }

        // Будує зведену таблицю: рядки — позиції довідника, стовпці — місяці (12).
        // sumRevenue = false — у комірках кількість вистав, true — сума виторгу.
        // Нічого не виводить: тільки рахує й повертає сітку.
        static double[,] BuildGrid(int[] genreIds, DateTime[] dates, double[] prices, int[] sold, int count,
                                   int[] catIds, int catCount, bool sumRevenue)
        {
            double[,] grid = new double[catCount, 12]; // новий масив уже заповнений нулями

            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(catIds, catCount, genreIds[k]); // позиція жанру в довіднику
                int col = dates[k].Month - 1;                           // місяць 1..12 -> індекс 0..11

                if (row >= 0) // код неіснуючого жанру в таблицю не потрапляє
                {
                    if (sumRevenue)
                    {
                        grid[row, col] += CalculateRevenue(prices[k], sold[k]);
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }
            return grid;
        }

        // Виводить зведену таблицю з підсумками: стовпець «Разом» праворуч, рядок знизу і загальний
        // підсумок у куті. Наприкінці — перевірка: сума підсумків рядків має дорівнювати сумі стовпців
        static void PrintGrid(double[,] grid, string[] catNames)
        {
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
                                "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int rows = grid.GetLength(0); // а не grid.Length: це кількість усіх комірок
            int cols = grid.GetLength(1);

            // Заголовок таблиці друкується один раз зверху
            Console.Write($"{"Жанр",-12}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{months[j],7}");
            }
            Console.WriteLine($"{"Разом",9}");

            double[] colTotals = new double[cols]; // підсумки по стовпцях (через усю таблицю)
            double grandTotal = 0;                 // загальний підсумок (сума підсумків рядків)

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0; // свій для кожного рядка, тому оголошений тут
                Console.Write(Fit(catNames[i], 11) + " ");

                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{grid[i, j],7:F0}"); // Write, а не WriteLine
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }
                Console.WriteLine($"{rowTotal,9:F0}"); // сума рядка і перехід на новий рядок
                grandTotal += rowTotal;
            }

            // Рядок підсумків під таблицею
            Console.Write($"{"Разом",-12}");
            double colsSum = 0;
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j],7:F0}");
                colsSum += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,9:F0}");

            // Перевірка правильності: обидві суми рахують те саме іншим шляхом
            string verdict = Math.Abs(grandTotal - colsSum) < 0.005 ? "збігається" : "НЕ збігається";
            Console.WriteLine($"\nПеревірка: сума підсумків рядків = {grandTotal:F0}, " +
                              $"сума підсумків стовпців = {colsSum:F0} — {verdict}.");
        }

        // Пункт меню «зведена таблиця»: питає режим (кількість або виторг) і викликає один метод побудови.
        static void ShowPivot(int[] genreIds, DateTime[] dates, double[] prices, int[] sold, int count,
                              int[] catIds, string[] catNames, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній, зведену таблицю побудувати не можна.");
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає, зведену таблицю побудувати не можна.");
                return;
            }

            Console.WriteLine("1 — кількість вистав");
            Console.WriteLine("2 — сума виторгу, грн");
            int mode = ReadInt("Режим таблиці", 1, 2);
            bool sumRevenue = mode == 2;

            double[,] grid = BuildGrid(genreIds, dates, prices, sold, count, catIds, catCount, sumRevenue);
            Console.WriteLine();
            string title = "Кількість вистав за жанрами й місяцями";
            if (sumRevenue)
            {
                title = "Виторг за жанрами й місяцями, грн";
            }
            Console.WriteLine(title);
            PrintGrid(grid, catNames);
        }

        // Нормалізує введення: прибирає пробіли по краях і стискає повторювані пробіли всередині
        // Рядки незмінні, тому результат треба присвоювати: Trim() сам нічого не змінює
        static string Normalize(string? input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  ")) // кілька проходів: «а   б» -> «а  б» -> «а б»
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        // Чи схоже значення на назву або прізвище: літери, пробіли, дефіси, апострофи й крапка
        // (для ініціалів, як у «Коваль І.»), щонайменше дві літери. Цифри й службові символи не проходять.
        static bool LooksLikeName(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i]; // value[i] — це char, порівнюємо з одинарними лапками
                if (char.IsLetter(c))
                {
                    letters++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’' && c != 'ʼ' && c != '.')
                {
                    return false;
                }
            }
            return letters >= 2;
        }

        // Перевіряє назву чи прізвище за змістом і довжиною. Повертає текст помилки
        // або порожній рядок, якщо значення прийнятне. Нічого не друкує.
        static string CheckName(string value, int maxLength)
        {
            if (value.Length == 0)
            {
                return "значення не може бути порожнім.";
            }
            if (!LooksLikeName(value))
            {
                return "дозволені літери, пробіли, дефіси, апострофи й крапка (для ініціалів), " +
                       "щонайменше дві літери.";
            }
            if (value.Length > maxLength)
            {
                return $"не більше {maxLength} символів.";
            }
            return "";
        }

        // Читає назву чи прізвище: нормалізує, перевіряє за змістом і питає знову, доки ввід не стане прийнятним.
        static string ReadName(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                string error = CheckName(value, maxLength);
                if (error.Length > 0)
                {
                    Console.WriteLine($"Помилка: {error} Спробуйте ще раз.");
                    continue;
                }
                return value;
            }
        }

        // Читає назву чи прізвище при зміні запису: порожній Enter лишає поточне значення,
        // інакше значення нормалізується й перевіряється так само, як у ReadName.
        static string ReadNameKeep(string prompt, string current, int maxLength)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string value = Normalize(Console.ReadLine());

                if (value.Length == 0)
                {
                    return current; // порожній Enter — поле без змін
                }
                string error = CheckName(value, maxLength);
                if (error.Length > 0)
                {
                    Console.WriteLine($"Помилка: {error} Спробуйте ще раз.");
                    continue;
                }
                return value;
            }
        }

        // Чи містить значення запит: або будь-де в значенні, або тільки з початку (fromStart).
        // Регістр не враховується: IndexOf/StartsWith з OrdinalIgnoreCase не створюють нових рядків.
        static bool ContainsText(string value, string query, bool fromStart)
        {
            if (fromStart)
            {
                return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Додає назву поля до переліку збігів через кому: «назва, режисер».
        static string JoinMatch(string list, string field)
        {
            if (list.Length == 0)
            {
                return field;
            }
            return list + ", " + field;
        }

        // Пошук за одним запитом одразу в усіх текстових полях запису (назва, режисер, жанр).
        // Запит нормалізується так само, як збережені значення. Поруч із результатом — поле збігу.
        static void SearchByText(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                 DateTime[] dates, int[] durations, double[] prices, int[] sold, int count,
                                 int[] catIds, string[] catNames, int catCount)
        {
            Console.Write("Запит: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Нічого шукати.");
                return;
            }

            Console.WriteLine("1 — шукати будь-де в значенні");
            Console.WriteLine("2 — шукати тільки з початку значення");
            int mode = ReadInt("Режим пошуку", 1, 2);
            bool fromStart = mode == 2;

            int found = 0; // накопичувач оголошено до циклу
            for (int i = 0; i < count; i++)
            {
                string genreName = CategoryName(catIds, catNames, catCount, genreIds[i]);

                string match = ""; // у яких полях знайшлося
                if (ContainsText(titles[i], query, fromStart))
                {
                    match = JoinMatch(match, "назва");
                }
                if (ContainsText(directors[i], query, fromStart))
                {
                    match = JoinMatch(match, "режисер");
                }
                if (ContainsText(genreName, query, fromStart))
                {
                    match = JoinMatch(match, "жанр");
                }

                if (match.Length > 0)
                {
                    if (found == 0)
                    {
                        PrintPerformanceHeader(true); // шапка — перед першим збігом
                    }
                    PrintPerformanceRow(ids, titles, genreName, directors, dates, durations, prices, sold, i, match);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                return;
            }
            Console.WriteLine($"\nЗнайдено: {found}.");
        }

        // Дослід: для рядка виводить таблицю «символ — код — байтів у UTF-8» і підсумок
        // Емодзі в рядку — це дві одиниці char, тому беремо їх разом.
        static void ShowCharCodes(string text)
        {
            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній.");
                return;
            }

            Console.WriteLine($"{"Символ",-10}{"Код",10}{"Байтів UTF-8",14}");
            int symbols = 0;
            int bytes = 0;
            int i = 0;
            while (i < text.Length)
            {
                string symbol;
                int code;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);                 // емодзі: два char поспіль
                    code = char.ConvertToUtf32(text[i], text[i + 1]);
                    i += 2;
                }
                else
                {
                    symbol = text[i].ToString();
                    code = text[i];                                 // char — це число
                    i++;
                }

                int size = Encoding.UTF8.GetByteCount(symbol);      // скільки байтів займе цей символ
                string shown = symbol == " " ? "(пробіл)" : symbol;
                Console.WriteLine($"{shown,-10}{code,10}{size,14}");
                symbols++;
                bytes += size;
            }

            Console.WriteLine($"\nСимволів: {symbols}, байтів UTF-8: {bytes}.");
            Console.WriteLine($"Length = {text.Length}, GetByteCount = {Encoding.UTF8.GetByteCount(text)}.");
        }

        // Навчальний відбиток пароля на кодах символів. Множення на 31 робить так, що «абв» і «вба»
        // дають різні відбитки; переповнення int у C# просто «перекручується», без помилки.
        // Це не справжній захист, а принцип: пароль не зберігається, зберігається результат обчислення.
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Створює першого адміністратора, якщо користувачів ще немає. Інакше увійти було б неможливо.
        // Повертає true, якщо створила.
        static bool CreateFirstAdmin(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                                     string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount > 0)
            {
                return false;
            }

            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            hashes[userCount] = PasswordHash("admin123"); // у масиві лише відбиток
            fullNames[userCount] = "Адміністратор";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine("Створено першого адміністратора: логін admin, пароль admin123.");
            Console.WriteLine("Змініть пароль після входу.");
            return true;
        }

        // Читає пароль, не показуючи його: на екрані лише зірочки. Backspace стирає символ.
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true); // true — не показувати клавішу

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b"); // крок назад, пробіл поверх зірочки, ще крок назад
                    }
                    continue;
                }

                if (char.IsControl(key.KeyChar))
                {
                    continue; // Tab, Esc та інші службові клавіші не додаємо в пароль
                }

                password += key.KeyChar;
                Console.Write("*");
            }
        }

        // Перевіряє логін: від 3 до 20 символів, лише літери, цифри й підкреслення, без пробілів.
        // Повертає текст помилки або порожній рядок, якщо все гаразд.
        static string CheckLogin(string login)
        {
            if (login.Length < 3 || login.Length > 20)
            {
                return "логін має містити від 3 до 20 символів.";
            }
            for (int i = 0; i < login.Length; i++)
            {
                if (!(char.IsLetterOrDigit(login[i]) || login[i] == '_'))
                {
                    return "дозволені літери, цифри й підкреслення, без пробілів.";
                }
            }
            return "";
        }

        // Читає логін із перевіркою. Питає знову, доки ввід не стане прийнятним.
        static string ReadLogin(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string login = Normalize(Console.ReadLine());

                string error = CheckLogin(login);
                if (error.Length > 0)
                {
                    Console.WriteLine($"Помилка: {error} Спробуйте ще раз.");
                    continue;
                }
                return login;
            }
        }

        // Реєстрація: унікальний логін без урахування регістру, пароль не коротший за 4 символи.
        // Роль завжди «користувач»: якби її можна було вибрати, будь-хто зробив би себе адміністратором.
        static bool Register(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                             string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
                             int userCapacity, ref bool unsaved)
        {
            if (userCount == userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadLogin("Логін: ");

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль: ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий: щонайменше 4 символи.");
                return false;
            }

            string fullName = ReadName("Прізвище та ім'я: ", 40);

            // Усе зібрано й перевірено: тепер пишемо в масиви
            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine($"Користувача {login} створено.");
            unsaved = true;
            return true;
        }

        // Вхід: повертає індекс користувача або -1. Одне повідомлення на обидві помилки,
        // щоб стороння людина не з'ясувала, які логіни існують.
        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine());
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower() && hashes[i] == hash && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        // Екран до входу: увійти, зареєструватися або вийти. Повертає індекс користувача,
        // який увійшов; quit = true, якщо користувач вирішив вийти з програми.
        static int StartScreen(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                               string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
                               int userCapacity, ref bool unsaved, out bool quit)
        {
            quit = false;
            while (true)
            {
                Console.WriteLine("=== Театр ===");
                Console.WriteLine("1 — увійти");
                Console.WriteLine("2 — зареєструватися");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        int index = Login(logins, hashes, userActive, userCount);
                        if (index >= 0)
                        {
                            Console.Clear();
                            return index;
                        }
                        Pause();
                        break;
                    case "2":
                        Register(userIds, logins, hashes, fullNames, roles, userActive,
                                 ref userCount, ref nextUserId, userCapacity, ref unsaved);
                        Pause();
                        break;
                    case "0":
                        quit = true;
                        return -1;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Зміна пароля: поточний (перевіряється відбиток), потім двічі новий. Масив hashes
        // передається без ref, бо він посилальний: зміна елемента видна ззовні.
        static void ChangePassword(int[] hashes, int currentUser, ref bool unsaved)
        {
            if (currentUser < 0)
            {
                Console.WriteLine("Спершу увійдіть.");
                return;
            }

            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != hashes[currentUser])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string first = ReadPassword("Новий пароль: ");
            if (first.Length < 4)
            {
                Console.WriteLine("Пароль закороткий: щонайменше 4 символи.");
                return;
            }

            string second = ReadPassword("Повторіть новий пароль: ");
            if (first != second)
            {
                Console.WriteLine("Паролі не збігаються. Пароль не змінено.");
                return;
            }

            hashes[currentUser] = PasswordHash(first);
            Console.WriteLine("Пароль змінено.");
            unsaved = true;
        }

        // Чи є роль адміністратора
        static bool IsAdmin(string role)
        {
            return role == "адміністратор";
        }

        // Перевіряє, що дію виконує адміністратор. Для користувача друкує відмову й повертає false.
        static bool CheckAdmin(string role)
        {
            if (IsAdmin(role))
            {
                return true;
            }
            Console.WriteLine("Дія доступна лише адміністратору.");
            return false;
        }

        // Складає повний шлях до файлу в теці програми, а не поруч із кодом
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        // Друкує, куди підуть файли даних
        static void ShowFilePaths()
        {
            Console.WriteLine("Файли даних:");
            Console.WriteLine("  " + PathTo("records.txt"));
            Console.WriteLine("  " + PathTo("categories.txt"));
            Console.WriteLine("  " + PathTo("users.txt"));
            Console.WriteLine();
        }

        // Зберігає вистави: один рядок на запис. Дата з явним форматом, дробове з крапкою.
        // Масив рядків створюється розміром count, а не Capacity, інакше у файл потрапить сотня порожніх.
        static bool SaveRecords(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                DateTime[] dates, int[] durations, double[] prices, int[] sold, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                         + titles[i] + ";"
                         + genreIds[i] + ";"
                         + directors[i] + ";"
                         + dates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ";"
                         + durations[i] + ";"
                         + prices[i].ToString(CultureInfo.InvariantCulture) + ";"
                         + sold[i];
            }

            try
            {
                File.WriteAllLines(PathTo("records.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено вистав: {count}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти вистави: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Не вдалося зберегти вистави: {e.Message}");
                return false;
            }
        }

        // Зберігає довідник жанрів: код;назва;1 або 0 (активний чи ні)
        static bool SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i] + ";" + (catActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(PathTo("categories.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено жанрів: {catCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти жанри: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Не вдалося зберегти жанри: {e.Message}");
                return false;
            }
        }

        // Зберігає користувачів: код;логін;відбиток пароля;прізвище та ім'я;роль;1 або 0.
        // Пароль у файлі лише у вигляді відбитка, як і в пам'яті.
        static bool SaveUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                              string[] roles, bool[] userActive, int userCount)
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + logins[i] + ";" + hashes[i] + ";"
                         + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(PathTo("users.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        // Зберігає всі три сутності одним викликом. Ознаку незбережених змін скидає лише тоді, коли вдалося записати всі три файли.
        static void SaveAll(int[] ids, string[] titles, int[] genreIds, string[] directors,
                            DateTime[] dates, int[] durations, double[] prices, int[] sold, int count,
                            int[] catIds, string[] catNames, bool[] catActive, int catCount,
                            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                            string[] roles, bool[] userActive, int userCount, ref bool unsaved)
        {
            bool categoriesOk = SaveCategories(catIds, catNames, catActive, catCount);
            bool usersOk = SaveUsers(userIds, logins, hashes, fullNames, roles, userActive, userCount);
            bool recordsOk = SaveRecords(ids, titles, genreIds, directors, dates, durations, prices, sold, count);

            if (categoriesOk && usersOk && recordsOk)
            {
                unsaved = false;
            }
        }

        // Завантажує довідник. Файлу ще немає, не помилка
        static void LoadCategories(int[] catIds, string[] catNames, bool[] catActive,
                                   ref int catCount, ref int nextCatId, int catCapacity)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл categories.txt не знайдено, довідник лишається порожнім.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0; // обнуляємо, інакше завантаження додасть записи до наявних і подвоїть їх
            int skipped = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue; // порожні рядки (зокрема останній) пропускаємо
                }
                if (catCount == catCapacity)
                {
                    Console.WriteLine("У файлі жанрів більше, ніж вміщає довідник: решту пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    skipped++;
                    continue; // битий рядок — пропускаємо
                }
                if (!int.TryParse(parts[0], out int id) || id < 1 ||
                    CheckName(parts[1], 20).Length > 0 ||
                    (parts[2] != "0" && parts[2] != "1") ||
                    CategoryIndex(catIds, catCount, id) != -1)
                {
                    skipped++;
                    continue;
                }

                catIds[catCount] = id;
                catNames[catCount] = parts[1];
                catActive[catCount] = parts[2] == "1";
                catCount++;
                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextCatId = maxId + 1; // нові жанри не повторять збережені коди
            Console.WriteLine($"Завантажено жанрів: {catCount}.");
            if (skipped > 0)
            {
                Console.WriteLine($"Пропущено зіпсованих рядків у categories.txt: {skipped}.");
            }
        }

        // Завантажує користувачів із перевіркою кожного поля.
        static void LoadUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                              string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
                              int userCapacity)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено, користувачів поки немає.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;
            int skipped = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }
                if (userCount == userCapacity)
                {
                    Console.WriteLine("У файлі користувачів більше, ніж вміщає сховище: решту пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    skipped++;
                    continue;
                }
                if (!int.TryParse(parts[0], out int id) || id < 1 ||
                    CheckLogin(parts[1]).Length > 0 ||
                    !int.TryParse(parts[2], out int hash) ||
                    CheckName(parts[3], 40).Length > 0 ||
                    (parts[4] != "адміністратор" && parts[4] != "користувач") ||
                    (parts[5] != "0" && parts[5] != "1"))
                {
                    skipped++;
                    continue;
                }

                bool duplicate = false; // логін має бути унікальним і у файлі
                for (int k = 0; k < userCount; k++)
                {
                    if (logins[k].ToLower() == parts[1].ToLower() || userIds[k] == id)
                    {
                        duplicate = true;
                    }
                }
                if (duplicate)
                {
                    skipped++;
                    continue;
                }

                userIds[userCount] = id;
                logins[userCount] = parts[1];
                hashes[userCount] = hash;
                fullNames[userCount] = parts[3];
                roles[userCount] = parts[4];
                userActive[userCount] = parts[5] == "1";
                userCount++;
                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
            if (skipped > 0)
            {
                Console.WriteLine($"Пропущено зіпсованих рядків у users.txt: {skipped}.");
            }
        }

        // Завантажує вистави. Довідник уже має бути завантажений: інакше немає з чим звіряти коди жанрів.
        static void LoadRecords(int[] ids, string[] titles, int[] genreIds, string[] directors,
                                DateTime[] dates, int[] durations, double[] prices, int[] sold,
                                ref int count, ref int nextId, int capacity, int[] catIds, int catCount)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл records.txt не знайдено, вистав поки немає.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            int skipped = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }
                if (count == capacity)
                {
                    Console.WriteLine("У файлі вистав більше, ніж вміщає сховище: решту пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8)
                {
                    skipped++;
                    continue;
                }
                if (!int.TryParse(parts[0], out int id) || id < 1 ||
                    CheckName(parts[1], 60).Length > 0 ||
                    !int.TryParse(parts[2], out int genreId) ||
                    CheckName(parts[3], 30).Length > 0 ||
                    !DateTime.TryParseExact(parts[4], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime date) ||
                    !int.TryParse(parts[5], out int duration) || duration < 1 || duration > 600 ||
                    !double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture,
                                     out double price) || !(price >= 0 && price <= 10000) ||
                    !int.TryParse(parts[7], out int ticketsSold) || ticketsSold < 0 || ticketsSold > 10000 ||
                    CategoryIndex(catIds, catCount, genreId) == -1 ||
                    FindIndexById(ids, count, id) != -1)
                {
                    skipped++;
                    continue;
                }

                ids[count] = id;
                titles[count] = parts[1];
                genreIds[count] = genreId;
                directors[count] = parts[3];
                dates[count] = date;
                durations[count] = duration;
                prices[count] = price;
                sold[count] = ticketsSold;
                count++;
                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено вистав: {count}.");
            if (skipped > 0)
            {
                Console.WriteLine($"Пропущено зіпсованих рядків у records.txt: {skipped}.");
            }
        }

        // Завантажує всі три сутності в правильному порядку: довідник, користувачі, вистави.
        static void LoadAll(int[] ids, string[] titles, int[] genreIds, string[] directors,
                            DateTime[] dates, int[] durations, double[] prices, int[] sold,
                            ref int count, ref int nextId, int capacity,
                            int[] catIds, string[] catNames, bool[] catActive,
                            ref int catCount, ref int nextCatId, int catCapacity,
                            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
                            int userCapacity, ref bool unsaved)
        {
            LoadCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity);
            LoadUsers(userIds, logins, hashes, fullNames, roles, userActive,
                      ref userCount, ref nextUserId, userCapacity);
            LoadRecords(ids, titles, genreIds, directors, dates, durations, prices, sold,
                        ref count, ref nextId, capacity, catIds, catCount);
            unsaved = false; // у пам'яті те саме, що у файлах
        }

        // Ставить запитання «так/ні». Повертає true лише для відповіді «так» (без урахування регістру й пробілів)
        static bool AskYes(string prompt)
        {
            Console.Write(prompt);
            string? answer = Console.ReadLine();
            return answer != null && answer.Trim().ToLower() == "так";
        }

        // Роздільник полів CSV. Українські Excel і LibreOffice чекають «;», бо кома в них десятковий роздільник.
        const string Separator = ";";

        // Готує текстове значення для CSV. Значення з роздільником, лапками або переносом рядка
        // береться в лапки, а лапки всередині подвоюються(порядок важливий: спершу подвоюємо, потім огортаємо)
        static string Escape(string value)
        {
            if (value == null)
            {
                return "";
            }

            bool needQuotes = value.Contains(Separator)
                           || value.Contains("\"")
                           || value.Contains("\n");
            if (!needQuotes)
            {
                return value;
            }
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Вивантажує вистави у records.csv: заголовок, роздільник із константи, дата з явним форматом, дробове з крапкою.
        // Масив рядків на count + 1: один рядок під заголовок.
        static void ExportCsv(int[] ids, string[] titles, int[] genreIds, string[] directors,
                              DateTime[] dates, int[] durations, double[] prices, int[] sold, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Вистав поки немає, експортувати нічого.");
                return;
            }

            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(Separator,
                "Номер", "Назва", "Код жанру", "Режисер", "Дата й час", "Тривалість", "Ціна", "Продано");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(Separator,
                    ids[i].ToString(),
                    Escape(titles[i]),
                    genreIds[i].ToString(),
                    Escape(directors[i]),
                    dates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    durations[i].ToString(),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    sold[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено вистав: {count}.");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Теки для файлу не існує: {Path.GetDirectoryName(path)}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на запис: тека закрита або файл призначений лише для читання.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel: закрийте його й спробуйте ще раз.");
            }
        }

        // Перевіряє один рядок CSV. Повертає порожній рядок, якщо рядок прийнятний, інакше причину відмови.
        // Значення віддає через out. Нічого не друкує.
        // Усі числа й дата розбираються через TryParse: битий рядок у чужому файлі очікуваний, а не виняток.
        static string ParseCsvRow(string line, int[] catIds, int catCount,
                                  out int id, out string title, out int genreId, out string director,
                                  out DateTime date, out int duration, out double price, out int ticketsSold)
        {
            // out-параметри мають отримати значення на будь-якій гілці
            id = 0;
            title = "";
            genreId = 0;
            director = "";
            date = DateTime.MinValue;
            duration = 0;
            price = 0;
            ticketsSold = 0;

            string[] parts = line.Split(Separator);
            if (parts.Length != 8)
            {
                return $"полів {parts.Length} замість 8";
            }

            if (!int.TryParse(parts[0], out id))
            {
                return $"«{parts[0]}» не є числом";
            }
            if (id < 1)
            {
                return $"номер {id} має бути додатним";
            }

            title = Normalize(parts[1]);
            string error = CheckName(title, 60);
            if (error.Length > 0)
            {
                return $"назва: {error}";
            }

            if (!int.TryParse(parts[2], out genreId))
            {
                return $"«{parts[2]}» не є числом";
            }
            if (CategoryIndex(catIds, catCount, genreId) == -1)
            {
                return $"жанру з кодом {genreId} немає в довіднику";
            }

            director = Normalize(parts[3]);
            error = CheckName(director, 30);
            if (error.Length > 0)
            {
                return $"режисер: {error}";
            }

            if (!DateTime.TryParseExact(parts[4], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
            {
                return $"дата «{parts[4]}» не існує або не у форматі дд.мм.рррр гг:хх";
            }

            if (!int.TryParse(parts[5], out duration))
            {
                return $"«{parts[5]}» не є числом";
            }
            if (duration < 1 || duration > 600)
            {
                return $"тривалість {duration} поза межами 1–600";
            }

            if (!double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out price))
            {
                return $"«{parts[6]}» не є числом (дробове пишеться з крапкою)";
            }
            if (!(price >= 0 && price <= 10000)) // через заперечення, щоб відсіяти й NaN
            {
                return $"ціна {parts[6]} поза межами 0–10000";
            }

            if (!int.TryParse(parts[7], out ticketsSold))
            {
                return $"«{parts[7]}» не є числом";
            }
            if (ticketsSold < 0 || ticketsSold > 10000)
            {
                return $"кількість проданих {ticketsSold} поза межами 0–10000";
            }

            return "";
        }

        // Номер першого рядка з даними: порожні рядки на початку пропускаються, а перший непорожній
        // є заголовком, якщо його перше поле не число. Перевірка, а не наосліп пропущений рядок.
        static int FirstDataLine(string[] lines)
        {
            int start = 0;
            while (start < lines.Length && lines[start].Trim().Length == 0)
            {
                start++;
            }
            if (start < lines.Length)
            {
                string[] firstParts = lines[start].Split(Separator);
                if (!int.TryParse(firstParts[0], out _))
                {
                    start++; // перше поле не число: це заголовок
                }
            }
            return start;
        }

        // Читає всі рядки файлу CSV. Повертає null, якщо файл прочитати не вдалося:
        // причину метод уже сказав користувачу. Конкретні винятки йдуть раніше за загальний IOException:
        // FileNotFoundException і DirectoryNotFoundException його нащадки, і якби IOException стояв першим, їхні гілки ніколи б не спрацювали.
        static string[]? ReadCsvLines(string path)
        {
            try
            {
                return File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл не знайдено: {path}");
                Console.WriteLine("Спершу зробіть експорт (пункт 9, 1) або покладіть records.csv у цю теку.");
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Теки з файлом не існує: {Path.GetDirectoryName(path)}");
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на читання цього файлу.");
                return null;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel: закрийте його й спробуйте ще раз.");
                return null;
            }
        }

        // Питає, що робити з прочитаним: додати до наявних записів чи замінити ними все сховище.
        // Повертає true для «замінити».
        static bool AskReplaceMode()
        {
            Console.WriteLine("1 — додати прочитане до наявних записів");
            Console.WriteLine("2 — замінити ним усе сховище");
            return ReadInt("Режим імпорту", 1, 2) == 2;
        }

        // Імпорт вистав із records.csv. Спершу кожен рядок перевіряється й іде в тимчасові масиви
        // потім у сховище: якщо файл зіпсований повністю, режим «замінити» не знищить наявні дані.
        // Якщо прийнятих рядків більше, ніж вміщає сховище, береться скільки влізе, решту рахуємо й кажемо.
        static void ImportCsv(int[] ids, string[] titles, int[] genreIds, string[] directors,
                              DateTime[] dates, int[] durations, double[] prices, int[] sold,
                              ref int count, ref int nextId, int capacity, int[] catIds, int catCount,
                              ref bool unsaved)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній: немає з чим звіряти коди жанрів.");
                return;
            }

            bool replace = AskReplaceMode(); // вибір до початку, як вимагає завдання
            if (replace && count > 0 &&
                !AskYes($"Усі наявні вистави ({count}) буде замінено. Продовжити? (так/ні): "))
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            string[]? lines = ReadCsvLines(PathTo("records.csv"));
            if (lines == null)
            {
                return;
            }

            // Тимчасове сховище прийнятих рядків; розмір із запасом: рядків у файлі не більше за lines.Length
            int n = lines.Length;
            int[] tIds = new int[n];
            string[] tTitles = new string[n];
            int[] tGenreIds = new int[n];
            string[] tDirectors = new string[n];
            DateTime[] tDates = new DateTime[n];
            int[] tDurations = new int[n];
            double[] tPrices = new double[n];
            int[] tSold = new int[n];
            int tCount = 0;

            int read = 0;
            int badCount = 0;
            int[] badRows = new int[n];
            string[] badReasons = new string[n];

            for (int i = FirstDataLine(lines); i < n; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }
                read++;

                string reason = ParseCsvRow(lines[i], catIds, catCount,
                                            out int id, out string title, out int genreId, out string director,
                                            out DateTime date, out int duration, out double price,
                                            out int ticketsSold);
                if (reason.Length == 0 && FindIndexById(tIds, tCount, id) != -1)
                {
                    reason = $"номер {id} уже зустрівся у файлі вище";
                }
                if (reason.Length == 0 && !replace && FindIndexById(ids, count, id) != -1)
                {
                    reason = $"номер {id} уже є в сховищі"; // у режимі «замінити» наявні записи зникнуть, тож не заважають
                }

                if (reason.Length > 0)
                {
                    badRows[badCount] = i + 1;
                    badReasons[badCount] = reason;
                    badCount++;
                    continue;
                }

                tIds[tCount] = id;
                tTitles[tCount] = title;
                tGenreIds[tCount] = genreId;
                tDirectors[tCount] = director;
                tDates[tCount] = date;
                tDurations[tCount] = duration;
                tPrices[tCount] = price;
                tSold[tCount] = ticketsSold;
                tCount++;
            }

            int added = 0;
            int overflow = 0; // прийнято, але не влізло

            if (replace && tCount == 0)
            {
                Console.WriteLine("У файлі немає жодного придатного рядка, тому наявні вистави не замінено.");
            }
            else
            {
                if (replace)
                {
                    count = 0; // сховище очищається лише тепер, коли є чим його замінити
                    nextId = 1;
                }
                for (int k = 0; k < tCount; k++)
                {
                    if (count == capacity)
                    {
                        overflow++;
                        continue;
                    }
                    ids[count] = tIds[k];
                    titles[count] = tTitles[k];
                    genreIds[count] = tGenreIds[k];
                    directors[count] = tDirectors[k];
                    dates[count] = tDates[k];
                    durations[count] = tDurations[k];
                    prices[count] = tPrices[k];
                    sold[count] = tSold[k];
                    if (ids[count] >= nextId)
                    {
                        nextId = ids[count] + 1;
                    }
                    count++;
                    added++;
                }
                if (added > 0 || replace)
                {
                    unsaved = true;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Прочитано рядків: {read}");
            Console.WriteLine($"Прийнято: {added}");
            Console.WriteLine($"Відкинуто: {badCount}");
            for (int b = 0; b < badCount; b++)
            {
                Console.WriteLine($"  рядок {badRows[b]}: {badReasons[b]}");
            }
            if (overflow > 0)
            {
                Console.WriteLine($"Не вмістилося у сховище (місткість {capacity}): {overflow} — ці рядки лишилися поза межами.");
            }
        }

        // Підменю пункту 9: експорт та імпорт CSV. Параметрів багато, бо імпорт
        // змінює сховище вистав: масиви, лічильник, наступний номер і ознаку незбережених змін.
        static void CsvMenu(int[] ids, string[] titles, int[] genreIds, string[] directors,
                            DateTime[] dates, int[] durations, double[] prices, int[] sold,
                            ref int count, ref int nextId, int capacity, int[] catIds, int catCount,
                            ref bool unsaved)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("=== CSV ===");
                Console.WriteLine("1 — експорт у CSV");
                Console.WriteLine("2 — імпорт із CSV");
                Console.WriteLine("0 — назад");
                Console.Write("Ваш вибір: ");
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ExportCsv(ids, titles, genreIds, directors, dates, durations, prices, sold, count);
                        Pause();
                        break;
                    case "2":
                        ImportCsv(ids, titles, genreIds, directors, dates, durations, prices, sold,
                                  ref count, ref nextId, capacity, catIds, catCount, ref unsaved);
                        Pause();
                        break;
                    case "0":
                        back = true;
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }
    }
}

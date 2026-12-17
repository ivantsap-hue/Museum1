using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Museum
{
    internal class Program
    {
      
        const int Capacity = 100;
        const int SectionCapacity = 20;
        const int UserCapacity = 50;
        const int ConditionCount = 2;
        const int SampleCount = 8;
        const double RestorationFactor = 0.6;
        const int NameWidth = 22;
        const string FileName = "museum.txt";
        const string CsvFileName = "museum.csv";
        const string CsvSeparator = ";";

        // Експонати
        static int[] ids = new int[Capacity];
        static string[] names = new string[Capacity];
        static string[] authors = new string[Capacity];
        static int[] years = new int[Capacity];
        static int[] sectionCodes = new int[Capacity];
        static double[] values = new double[Capacity];
        static string[] conditions = new string[Capacity];
        static bool[] exhibited = new bool[Capacity];

        // Розділи
        static string[] sectionNames = new string[SectionCapacity];
        static bool[] sectionActive = new bool[SectionCapacity];
        static int sectionCount = 0;

        static string[] conditionNames = { "добрий", "реставрація" };

        static int[] sectionCounts = new int[SectionCapacity];
        static double[] sectionValues = new double[SectionCapacity];

        static int count = 0;
        static int nextId = 1;

        // Користувачі (лабораторна №14)
        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] hashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUserIndex = -1;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            InitSections();
            InitDefaultAdmin();

            bool appRunning = true;
            while (appRunning)
            {
                if (currentUserIndex == -1)
                {
                    appRunning = AuthMenu();
                }
                else
                {
                    ShowMenu();
                    string choice = Console.ReadLine();
                    HandleMenuChoice(choice);
                    Console.WriteLine();
                }
            }
        }

        // === АВТОРИЗАЦІЯ ТА КОРИСТУВАЧІ ===

        static void InitDefaultAdmin()
        {
            if (userCount == 0)
            {
                userIds[userCount] = nextUserId;
                logins[userCount] = "admin";
                hashes[userCount] = PasswordHash("admin123");
                fullNames[userCount] = "Головний Адміністратор";
                roles[userCount] = "адміністратор";
                userActive[userCount] = true;
                userCount++;
                nextUserId++;
                Console.WriteLine("Створено першого адміністратора (логін: admin, пароль: admin123).");
                Console.WriteLine();
            }
        }

        static bool AuthMenu()
        {
            Console.WriteLine("=== ВХІД У СИСТЕМУ «МУЗЕЙ» ===");
            Console.WriteLine("1 - увійти");
            Console.WriteLine("2 - зареєструватися");
            Console.WriteLine("3 - дослід із кодами символів (ASCII / Unicode / UTF-8)");
            Console.WriteLine("0 - вихід з програми");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {
                int idx = Login();
                if (idx != -1)
                {
                    currentUserIndex = idx;
                    Console.WriteLine($"Вітаємо, {fullNames[currentUserIndex]} ({roles[currentUserIndex]})!\n");
                }
            }
            else if (choice == "2")
            {
                Register();
            }
            else if (choice == "3")
            {
                RunEncodingExperiment();
            }
            else if (choice == "0")
            {
                return false;
            }
            else
            {
                Console.WriteLine("Невірний пункт меню.");
            }
            Console.WriteLine();
            return true;
        }

        static bool Register()
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін (3-20 символів): ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мін. 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач"; // роль при реєстрації завжди користувач
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine($"Користувача {login} створено з роллю «користувач».");
            return true;
        }

        static int Login()
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower()
                    && hashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword()
        {
            if (currentUserIndex == -1)
            {
                Console.WriteLine("Спочатку увійдіть у систему.");
                return;
            }

            string currentPass = ReadPassword("Поточний пароль: ");
            if (PasswordHash(currentPass) != hashes[currentUserIndex])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string newPass1 = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (newPass1.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2)
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }

            hashes[currentUserIndex] = PasswordHash(newPass1);
            Console.WriteLine("Пароль успішно змінено.");
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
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
                        Console.Write("\b \b");
                    }
                    continue;
                }
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static bool IsAdmin()
        {
            return currentUserIndex != -1 && roles[currentUserIndex] == "адміністратор";
        }

        static bool RequireAdmin()
        {
            if (!IsAdmin())
            {
                Console.WriteLine("Доступ заборонено. Ця дія доступна лише адміністратору.");
                return false;
            }
            return true;
        }

        // === ДОСЛІД ІЗ КОДАМИ СИМВОЛІВ ===

        static void RunEncodingExperiment()
        {
            Console.WriteLine("=== ДОСЛІД З КОДАМИ СИМВОЛІВ ===");
            string text = ReadText("Введіть рядок для аналізу: ");
            Console.WriteLine("Символ".PadRight(10) + "Код Unicode".PadLeft(14) + "Байтів UTF-8".PadLeft(15));
            Console.WriteLine(new string('-', 39));

            for (int i = 0; i < text.Length; i++)
            {
                string symbol;
                int codePoint;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }
                else
                {
                    symbol = text[i].ToString();
                    codePoint = (int)text[i];
                }

                int bytes = Encoding.UTF8.GetByteCount(symbol);
                string display = symbol == " " ? "' ' (пробіл)" : symbol;
                Console.WriteLine(display.PadRight(12)
                    + codePoint.ToString().PadLeft(12)
                    + bytes.ToString().PadLeft(15));
            }

            Console.WriteLine(new string('-', 39));
            Console.WriteLine("Довжина в char (text.Length): " + text.Length);
            Console.WriteLine("Розмір у байтах (UTF-8): " + Encoding.UTF8.GetByteCount(text));
        }

        // === ГОЛОВНЕ МЕНЮ ===

        static void ShowMenu()
        {
            Console.WriteLine($"=== МУЗЕЙ ({logins[currentUserIndex]} | {roles[currentUserIndex]}) ===");
            if (IsAdmin())
            {
                Console.WriteLine("1 - додати експонат");
            }
            Console.WriteLine("2 - показати всі експонати");
            Console.WriteLine("3 - пошук експонатів");
            if (IsAdmin())
            {
                Console.WriteLine("4 - видалити експонат");
                Console.WriteLine("5 - додати тестові дані");
            }
            Console.WriteLine("6 - про програму");
            Console.WriteLine("7 - таблиця експонатів");
            Console.WriteLine("8 - таблиця за розділами і станом");
            Console.WriteLine("9 - підсумки за розділами");
            if (IsAdmin())
            {
                Console.WriteLine("10 - довідник розділів");
                Console.WriteLine("11 - зберегти у файл");
                Console.WriteLine("12 - завантажити з файлу");
            }
            Console.WriteLine("13 - змінити пароль");
            Console.WriteLine("14 - дослід із кодами символів");
            Console.WriteLine("15 - експорт/імпорт CSV");
            Console.WriteLine("0 - вийти з облікового запису");
            Console.Write("Ваш вибір: ");
        }

        static void HandleMenuChoice(string choice)
        {
            if (choice == "1") AddExhibit();
            else if (choice == "2") ShowAllExhibits();
            else if (choice == "3") SearchMenu();
            else if (choice == "4") DeleteExhibit();
            else if (choice == "5") SeedExhibits();
            else if (choice == "6") ShowAbout();
            else if (choice == "7") ShowTable();
            else if (choice == "8") ShowGrid();
            else if (choice == "9") ShowTotals();
            else if (choice == "10") SectionMenu();
            else if (choice == "11") SaveToFile();
            else if (choice == "12") LoadFromFile();
            else if (choice == "13") ChangePassword();
            else if (choice == "14") RunEncodingExperiment();
            else if (choice == "15") CsvMenu();
            else if (choice == "0")
            {
                Console.WriteLine($"Користувач {logins[currentUserIndex]} вийшов із системи.");
                currentUserIndex = -1;
            }
            else Console.WriteLine("Невірний пункт меню.");
        }

        // === РОЗДІЛИ ===

        static void InitSections()
        {
            string[] start = { "Живопис", "Скульптура", "Зброя", "Монети", "Меблі" };
            for (int i = 0; i < start.Length; i++)
            {
                sectionNames[i] = start[i];
                sectionActive[i] = true;
            }
            sectionCount = start.Length;
        }

        static void SectionMenu()
        {
            if (!RequireAdmin()) return;

            Console.WriteLine("Довідник розділів: 1 - список, 2 - додати розділ, 3 - увімкнути або вимкнути, 0 - назад");
            string choice = ReadText("Ваш вибір: ");
            if (choice == "1") ShowSections();
            else if (choice == "2") AddSection();
            else if (choice == "3") ToggleSection();
            else if (choice == "0") return;
            else Console.WriteLine("Невірний пункт меню.");
        }

        static void ShowSections()
        {
            Console.WriteLine("Довідник розділів:");
            for (int i = 0; i < sectionCount; i++)
            {
                string state = sectionActive[i] ? "активний" : "неактивний";
                Console.WriteLine((i + 1) + " - " + sectionNames[i] + " (" + state + ")");
            }
        }

        static void AddSection()
        {
            if (!RequireAdmin()) return;

            if (sectionCount >= SectionCapacity)
            {
                Console.WriteLine("Довідник повний.");
                return;
            }
            string name = ReadText("Назва нового розділу: ");
            if (FindSectionByName(name) != -1)
            {
                Console.WriteLine("Такий розділ вже є.");
                return;
            }
            sectionNames[sectionCount] = name;
            sectionActive[sectionCount] = true;
            sectionCount++;
            Console.WriteLine("Розділ додано, код " + sectionCount + ".");
        }

        static int FindSectionByName(string name)
        {
            for (int i = 0; i < sectionCount; i++)
            {
                if (string.Equals(sectionNames[i], name, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        static void ToggleSection()
        {
            if (!RequireAdmin()) return;

            ShowSections();
            int code = ReadInt("Код розділу: ", 1, sectionCount);
            int s = code - 1;
            if (sectionActive[s])
            {
                if (ActiveSectionCount() == 1)
                {
                    Console.WriteLine("Не можна вимкнути останній активний розділ.");
                    return;
                }
                sectionActive[s] = false;
                Console.WriteLine("Розділ вимкнено. Експонати в ньому лишаються.");
            }
            else
            {
                sectionActive[s] = true;
                Console.WriteLine("Розділ увімкнено.");
            }
        }

        static int ActiveSectionCount()
        {
            int n = 0;
            for (int i = 0; i < sectionCount; i++)
            {
                if (sectionActive[i]) n++;
            }
            return n;
        }

        // === ПІДСУМКИ ТА ТАБЛИЦІ ===

        static void CalcTotals()
        {
            for (int s = 0; s < sectionCount; s++)
            {
                sectionCounts[s] = 0;
                sectionValues[s] = 0;
            }
            for (int i = 0; i < count; i++)
            {
                int s = sectionCodes[i] - 1;
                sectionCounts[s]++;
                sectionValues[s] += values[i];
            }
        }

        static int MostValuableSection()
        {
            int best = 0;
            for (int s = 1; s < sectionCount; s++)
            {
                if (sectionValues[s] > sectionValues[best]) best = s;
            }
            return best;
        }

        static void ShowTotals()
        {
            if (count == 0)
            {
                Console.WriteLine("Експонатів немає.");
                return;
            }
            CalcTotals();
            double totalValue = TotalValue();
            Console.WriteLine("Розділ".PadRight(14) + "Експонатів".PadLeft(12)
                + "Вартість".PadLeft(14) + "Частка".PadLeft(10));
            Console.WriteLine(new string('-', 50));
            int totalCount = 0;
            for (int s = 0; s < sectionCount; s++)
            {
                double share = totalValue > 0 ? sectionValues[s] / totalValue * 100 : 0;
                Console.WriteLine(sectionNames[s].PadRight(14)
                    + sectionCounts[s].ToString().PadLeft(12)
                    + sectionValues[s].ToString("F2").PadLeft(14)
                    + (share.ToString("F1") + "%").PadLeft(10));
                totalCount += sectionCounts[s];
            }
            Console.WriteLine(new string('-', 50));
            Console.WriteLine("Разом".PadRight(14)
                + totalCount.ToString().PadLeft(12)
                + totalValue.ToString("F2").PadLeft(14)
                + "100.0%".PadLeft(10));
            Console.WriteLine("Найдорожчий розділ: " + sectionNames[MostValuableSection()] + ".");
        }

        static double TotalValue()
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            return sum;
        }

        static double[,] BuildGrid()
        {
            double[,] grid = new double[SectionCapacity, ConditionCount];
            for (int i = 0; i < count; i++)
            {
                int section = sectionCodes[i] - 1;
                int condition = ConditionIndex(conditions[i]);
                grid[section, condition] += 1;
            }
            return grid;
        }

        static int ConditionIndex(string condition)
        {
            if (condition == "потребує реставрації") return 1;
            return 0;
        }

        static void ShowGrid()
        {
            if (count == 0)
            {
                Console.WriteLine("Експонатів немає.");
                return;
            }
            double[,] grid = BuildGrid();
            double[] colTotals = new double[ConditionCount];
            Console.WriteLine("Розділ".PadRight(14) + conditionNames[0].PadLeft(14)
                + conditionNames[1].PadLeft(14) + "Разом".PadLeft(14));
            Console.WriteLine(new string('-', 56));
            for (int s = 0; s < sectionCount; s++)
            {
                double rowTotal = 0;
                for (int c = 0; c < ConditionCount; c++)
                {
                    rowTotal += grid[s, c];
                    colTotals[c] += grid[s, c];
                }
                Console.WriteLine(sectionNames[s].PadRight(14)
                    + grid[s, 0].ToString("F0").PadLeft(14)
                    + grid[s, 1].ToString("F0").PadLeft(14)
                    + rowTotal.ToString("F0").PadLeft(14));
            }
            Console.WriteLine(new string('-', 56));
            double grandTotal = 0;
            for (int c = 0; c < ConditionCount; c++)
            {
                grandTotal += colTotals[c];
            }
            Console.WriteLine("Разом".PadRight(14)
                + colTotals[0].ToString("F0").PadLeft(14)
                + colTotals[1].ToString("F0").PadLeft(14)
                + grandTotal.ToString("F0").PadLeft(14));

            bool ok = Math.Abs(grandTotal - count) < 1e-6;
            Console.WriteLine("Перевірка: сума по таблиці " + (ok ? "збігається" : "НЕ збігається")
                + " з кількістю експонатів (" + count + ").");
        }

        static void ShowTable()
        {
            if (count == 0)
            {
                Console.WriteLine("Експонатів немає.");
                return;
            }
            Console.WriteLine("No  " + "Назва".PadRight(NameWidth) + "Розділ".PadRight(14)
                + "Вартість".PadLeft(10) + "  " + "З урах. стану".PadLeft(14));
            Console.WriteLine(new string('-', 4 + NameWidth + 14 + 10 + 2 + 14));
            for (int i = 0; i < count; i++)
            {
                string section = sectionNames[sectionCodes[i] - 1];
                Console.WriteLine(ids[i].ToString().PadRight(4)
                    + FitText(names[i], NameWidth)
                    + section.PadRight(14)
                    + values[i].ToString("F2").PadLeft(10)
                    + "  " + CalculateValue(values[i], conditions[i]).ToString("F2").PadLeft(14));
            }
            Console.WriteLine(new string('-', 4 + NameWidth + 14 + 10 + 2 + 14));
            Console.WriteLine("Разом з урахуванням стану: " + TotalCalculatedValue().ToString("F2"));
        }

        static string FitText(string text, int width)
        {
            if (text.Length <= width) return text.PadRight(width);
            return text.Substring(0, width - 1) + "…";
        }

        static double CalculateValue(double value, string condition)
        {
            if (condition == "потребує реставрації") return value * RestorationFactor;
            return value;
        }

        static double TotalCalculatedValue()
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += CalculateValue(values[i], conditions[i]);
            }
            return sum;
        }

        // === ОПЕРАЦІЇ З ЕКСПОНАТАМИ ===

        static void AddExhibit()
        {
            if (!RequireAdmin()) return;

            if (count >= Capacity)
            {
                Console.WriteLine("Сховище повне.");
                return;
            }
            string name = ReadText("Назва: ");
            string author = ReadText("Автор: ");
            int year = ReadInt("Рік створення: ", 1, 2026);
            int section = ReadSection();
            double value = ReadDouble("Оцінна вартість: ");
            string condition = ReadText("Стан: ");
            bool isExhibited = ReadYesNo("Виставлений? (y/n): ");

            StoreExhibit(name, author, year, section, value, condition, isExhibited);
            Console.WriteLine("Експонат додано, інвентарний номер " + ids[count - 1] + ".");
        }

        static void StoreExhibit(string name, string author, int year, int section,
                                 double value, string condition, bool isExhibited)
        {
            ids[count] = nextId;
            names[count] = name;
            authors[count] = author;
            years[count] = year;
            sectionCodes[count] = section;
            values[count] = value;
            conditions[count] = condition;
            exhibited[count] = isExhibited;
            count++;
            nextId++;
        }

        static int ReadSection()
        {
            Console.WriteLine("Активні розділи експозиції:");
            for (int i = 0; i < sectionCount; i++)
            {
                if (sectionActive[i]) Console.WriteLine((i + 1) + " - " + sectionNames[i]);
            }
            while (true)
            {
                int code = ReadInt("Оберіть розділ (код): ", 1, sectionCount);
                if (sectionActive[code - 1]) return code;
                Console.WriteLine("Цей розділ неактивний. Оберіть інший.");
            }
        }

        static void ShowAllExhibits()
        {
            if (count == 0)
            {
                Console.WriteLine("Експонатів немає.");
                return;
            }
            Console.WriteLine("№  Назва | Автор | Рік | Розділ | Вартість | Стан | Виставлений");
            for (int i = 0; i < count; i++)
            {
                PrintExhibit(i);
            }
        }

        static void SearchMenu()
        {
            Console.WriteLine("Пошук: 1 - назва, 2 - автор, 3 - розділ, 4 - рік, 5 - усі поля");
            string choice = ReadText("Ваш вибір: ");
            if (choice == "1") SearchByName();
            else if (choice == "2") SearchByAuthor();
            else if (choice == "3") SearchBySection();
            else if (choice == "4") SearchByYear();
            else if (choice == "5") SearchAllFields();
            else Console.WriteLine("Невірний пункт меню.");
        }

        static void SearchByName()
        {
            string part = ReadText("Введіть частину назви: ");
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (HasText(names[i], part))
                {
                    PrintExhibit(i);
                    found++;
                }
            }
            if (found == 0) Console.WriteLine("Нічого не знайдено.");
        }

        static void SearchByAuthor()
        {
            string part = ReadText("Введіть частину імені автора: ");
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (HasText(authors[i], part))
                {
                    PrintExhibit(i);
                    found++;
                }
            }
            if (found == 0) Console.WriteLine("Нічого не знайдено.");
        }

        static void SearchBySection()
        {
            int section = ReadSection();
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (sectionCodes[i] == section)
                {
                    PrintExhibit(i);
                    found++;
                }
            }
            if (found == 0) Console.WriteLine("У цьому розділі експонатів немає.");
        }

        static void SearchByYear()
        {
            int from = ReadInt("Рік від: ", 1, 2026);
            int to = ReadInt("Рік до: ", from, 2026);
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (years[i] >= from && years[i] <= to)
                {
                    PrintExhibit(i);
                    found++;
                }
            }
            if (found == 0) Console.WriteLine("Експонатів за цей період немає.");
        }

        static void SearchAllFields()
        {
            string part = ReadText("Введіть слово для пошуку в усіх полях: ");
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                bool match = HasText(names[i], part)
                    || HasText(authors[i], part)
                    || HasText(conditions[i], part)
                    || HasText(sectionNames[sectionCodes[i] - 1], part)
                    || HasText(years[i].ToString(), part);
                if (match)
                {
                    PrintExhibit(i);
                    found++;
                }
            }
            Console.WriteLine("Знайдено: " + found);
        }

        static bool HasText(string text, string part)
        {
            if (string.IsNullOrEmpty(part)) return false;
            return text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void PrintExhibit(int i)
        {
            string shown = exhibited[i] ? "так" : "ні";
            Console.WriteLine(ids[i] + "  " + names[i] + " | " + authors[i] + " | " + years[i]
                + " | " + sectionNames[sectionCodes[i] - 1] + " | " + values[i].ToString("F2")
                + " | " + conditions[i] + " | " + shown);
        }

        static int FindIndexById(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }
            return -1;
        }

        static void DeleteExhibit()
        {
            if (!RequireAdmin()) return;

            if (count == 0)
            {
                Console.WriteLine("Експонатів немає.");
                return;
            }
            int id = ReadInt("Введіть інвентарний номер: ", 1, 1000000);
            int index = FindIndexById(id);
            if (index == -1)
            {
                Console.WriteLine("Експонат з таким номером не знайдено.");
                return;
            }
            PrintExhibit(index);
            bool sure = ReadYesNo("Видалити цей експонат? (y/n): ");
            if (!sure)
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }
            RemoveAt(index);
            Console.WriteLine("Експонат видалено. Залишилось експонатів: " + count + ".");
        }

        static void RemoveAt(int index)
        {
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                names[i] = names[i + 1];
                authors[i] = authors[i + 1];
                years[i] = years[i + 1];
                sectionCodes[i] = sectionCodes[i + 1];
                values[i] = values[i + 1];
                conditions[i] = conditions[i + 1];
                exhibited[i] = exhibited[i + 1];
            }
            count--;
            ids[count] = 0;
            names[count] = null;
            authors[count] = null;
            years[count] = 0;
            sectionCodes[count] = 0;
            values[count] = 0;
            conditions[count] = null;
            exhibited[count] = false;
        }

        static void SeedExhibits()
        {
            if (!RequireAdmin()) return;

            if (count > 0)
            {
                bool sure = ReadYesNo("Музей не порожній. Додати тестові дані все одно? (y/n): ");
                if (!sure)
                {
                    Console.WriteLine("Додавання скасовано.");
                    return;
                }
            }
            if (count + SampleCount > Capacity)
            {
                Console.WriteLine("Немає місця для тестових даних.");
                return;
            }
            StoreExhibit("Лісовий ранок", "Олена Коваль", 1998, 1, 1500.00, "добрий", true);
            StoreExhibit("Козацька шабля", "невідомий майстер", 1750, 3, 8000.00, "потребує реставрації", false);
            StoreExhibit("Бронзовий кінь", "Андрій Гайдук", 1960, 2, 4200.00, "добрий", true);
            StoreExhibit("Срібний таллер", "невідомий карбувальник", 1620, 4, 650.00, "добрий", false);
            StoreExhibit("Старий комод", "столяр Іван Рей", 1890, 5, 2100.00, "потребує реставрації", true);
            StoreExhibit("Натюрморт з грушами", "Олена Коваль", 2005, 1, 3300.00, "добрий", true);
            StoreExhibit("Мідний шолом", "невідомий майстер", 1700, 3, 2900.00, "добрий", false);
            StoreExhibit("Мармурова голова", "Андрій Гайдук", 1975, 2, 9800.00, "добрий", true);
            Console.WriteLine("Додано тестових експонатів: " + SampleCount + ".");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== ПРО ПРОГРАМУ ===");
            Console.WriteLine("Назва: Музей (облік експонатів)");
            Console.WriteLine("Версія: 1.0");
            Console.WriteLine("Автор: Іван Цап");
            Console.WriteLine("Місткість: " + Capacity + " експонатів");
            Console.WriteLine("Зараз експонатів: " + count);
            Console.WriteLine("Розділів експозиції: " + sectionCount);
            Console.WriteLine("Зареєстрованих користувачів: " + userCount);
            Console.WriteLine("Сумарна оцінна вартість: " + TotalValue().ToString("F2"));
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("Натисніть Enter, щоб повернутися до меню.");
            Console.ReadLine();
        }

        // === ФАЙЛИ ===

        static void SaveToFile()
        {
            if (!RequireAdmin()) return;

            try
            {
                using (StreamWriter writer = new StreamWriter(FileName, false, Encoding.UTF8))
                {
                    writer.WriteLine("MUSEUM;" + nextId);
                    writer.WriteLine("SECTIONS;" + sectionCount);
                    for (int s = 0; s < sectionCount; s++)
                    {
                        writer.WriteLine(SafeText(sectionNames[s]) + "|" + (sectionActive[s] ? "1" : "0"));
                    }
                    writer.WriteLine("EXHIBITS;" + count);
                    for (int i = 0; i < count; i++)
                    {
                        writer.WriteLine(ids[i] + "|" + SafeText(names[i]) + "|" + SafeText(authors[i]) + "|"
                            + years[i] + "|" + sectionCodes[i] + "|"
                            + values[i].ToString("F2", CultureInfo.InvariantCulture) + "|"
                            + SafeText(conditions[i]) + "|" + (exhibited[i] ? "1" : "0"));
                    }
                }
                Console.WriteLine("Збережено експонатів: " + count + ", розділів: " + sectionCount + ".");
            }
            catch (IOException)
            {
                Console.WriteLine("Не вдалося записати файл.");
            }
        }

        static string SafeText(string text)
        {
            return text.Replace("|", "/");
        }

        static void LoadFromFile()
        {
            if (!RequireAdmin()) return;

            if (!File.Exists(FileName))
            {
                Console.WriteLine("Файл " + FileName + " не знайдено.");
                return;
            }
            string[] lines;
            try
            {
                lines = File.ReadAllLines(FileName, Encoding.UTF8);
            }
            catch (IOException)
            {
                Console.WriteLine("Не вдалося прочитати файл.");
                return;
            }
            try
            {
                int pos = 0;
                int newNextId = ParseHeader(lines[pos++], "MUSEUM");
                int newSectionCount = ParseHeader(lines[pos++], "SECTIONS");
                if (newSectionCount < 1 || newSectionCount > SectionCapacity) throw new FormatException();

                string[] newSectionNames = new string[SectionCapacity];
                bool[] newSectionActive = new bool[SectionCapacity];
                for (int s = 0; s < newSectionCount; s++)
                {
                    string[] parts = lines[pos++].Split('|');
                    if (parts.Length != 2 || parts[0].Length == 0) throw new FormatException();
                    newSectionNames[s] = parts[0];
                    newSectionActive[s] = parts[1] == "1";
                }

                int newCount = ParseHeader(lines[pos++], "EXHIBITS");
                if (newCount < 0 || newCount > Capacity) throw new FormatException();

                string[][] rows = new string[newCount][];
                for (int i = 0; i < newCount; i++)
                {
                    string[] parts = lines[pos++].Split('|');
                    if (!IsValidRow(parts, newSectionCount)) throw new FormatException();
                    rows[i] = parts;
                }

                sectionNames = newSectionNames;
                sectionActive = newSectionActive;
                sectionCount = newSectionCount;
                for (int i = 0; i < newCount; i++)
                {
                    string[] p = rows[i];
                    ids[i] = int.Parse(p[0], CultureInfo.InvariantCulture);
                    names[i] = p[1];
                    authors[i] = p[2];
                    years[i] = int.Parse(p[3], CultureInfo.InvariantCulture);
                    sectionCodes[i] = int.Parse(p[4], CultureInfo.InvariantCulture);
                    values[i] = double.Parse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture);
                    conditions[i] = p[6];
                    exhibited[i] = p[7] == "1";
                }
                count = newCount;
                nextId = newNextId;
                Console.WriteLine("Завантажено експонатів: " + count + ", розділів: " + sectionCount + ".");
            }
            catch (FormatException)
            {
                Console.WriteLine("Файл пошкоджено або має неправильний формат. Дані не змінено.");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Файл пошкоджено або має неправильний формат. Дані не змінено.");
            }
        }

        static int ParseHeader(string line, string tag)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 2 || parts[0] != tag) throw new FormatException();
            return int.Parse(parts[1], CultureInfo.InvariantCulture);
        }

        static bool IsValidRow(string[] p, int sections)
        {
            if (p.Length != 8) return false;
            int id;
            int year;
            int section;
            double value;
            if (!int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) return false;
            if (!int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out year)) return false;
            if (!int.TryParse(p[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out section)) return false;
            if (section < 1 || section > sections) return false;
            if (!double.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return false;
            if (value < 0) return false;
            return (p[7] == "1" || p[7] == "0") && p[1].Length > 0;
        }

        // === ДОПОМІЖНІ МЕТОДИ ВВЕДЕННЯ ===

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(text)) return text.Trim();
                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string text = ReadText(prompt);
                if (text.Length >= minLength && text.Length <= maxLength) return text;
                Console.WriteLine($"Введіть від {minLength} до {maxLength} символів.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                int number;
                if (int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max)
                {
                    return number;
                }
                Console.WriteLine("Введіть ціле число від " + min + " до " + max + ".");
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                double number;
                if (double.TryParse(Console.ReadLine(), out number) && number >= 0)
                {
                    return number;
                }
                Console.WriteLine("Введіть невід'ємне число.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                string answer = ReadText(prompt).ToLower();
                if (answer == "y") return true;
                if (answer == "n") return false;
                Console.WriteLine("Введіть y або n.");
            }
        }
        static void CsvMenu()
        {
            if (!RequireAdmin()) return;

            Console.WriteLine("=== CSV (обмін з Excel) ===");
            Console.WriteLine("1 - експортувати експонати у CSV");
            Console.WriteLine("2 - імпортувати експонати з CSV");
            Console.WriteLine("0 - назад");
            string choice = ReadText("Ваш вибір: ");
            if (choice == "1") ExportCsv();
            else if (choice == "2") ImportCsv();
            else if (choice == "0") return;
            else Console.WriteLine("Невірний пункт меню.");
        }
        static string[] SplitCsvLine(string line, string separator)
        {
            string[] temp = new string[32];
            int fieldCount = 0;
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;
            char sepChar = separator[0];

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == sepChar)
                    {
                        if (fieldCount < temp.Length) temp[fieldCount] = current.ToString();
                        fieldCount++;
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            if (fieldCount < temp.Length) temp[fieldCount] = current.ToString();
            fieldCount++;

            if (fieldCount > temp.Length) fieldCount = temp.Length;
            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++)
            {
                result[i] = temp[i];
            }
            return result;
        }
        static void ImportCsv()
        {
            if (!RequireAdmin()) return;

            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("1 - додати прочитане до наявних експонатів");
            Console.WriteLine("2 - замінити всі наявні експонати");
            Console.WriteLine("0 - скасувати");
            string mode = ReadText("Ваш вибір: ");
            if (mode == "0") return;
            if (mode != "1" && mode != "2")
            {
                Console.WriteLine("Невірний вибір.");
                return;
            }

            Console.Write($"Ім'я файлу (Enter для '{CsvFileName}'): ");
            string inputPath = Console.ReadLine();
            string path = string.IsNullOrWhiteSpace(inputPath) ? CsvFileName : inputPath.Trim();

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл «{path}» не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Вказану папку не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на читання цього файлу.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл порожній.");
                return;
            }

            if (mode == "2")
            {
                count = 0;
                nextId = 1;
            }

            int startIndex = 0;
            string[] firstParts = SplitCsvLine(lines[0], CsvSeparator);
            int dummyId;
            if (firstParts.Length > 0 && !int.TryParse(firstParts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out dummyId))
            {
                startIndex = 1;
            }

            int readRows = 0;
            int acceptedRows = 0;
            int rejectedRows = 0;
            int overflowRows = 0;

            string[] rejectReasons = new string[lines.Length];
            int rejectCount = 0;

            for (int i = startIndex; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                readRows++;

                if (count >= Capacity)
                {
                    overflowRows++;
                    rejectedRows++;
                    if (rejectCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectCount++] = $"рядок {lineNumber}: переповнення сховища (максимум {Capacity})";
                    }
                    continue;
                }

                string[] parts = SplitCsvLine(line, CsvSeparator);
                if (parts.Length != 8)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: полів {parts.Length} замість 8";
                    continue;
                }

                int id;
                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out id) || id < 1)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: «{parts[0]}» не є додатним числом (номер)";
                    continue;
                }

                string name = parts[1].Trim();
                if (name.Length == 0)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: порожня назва експоната";
                    continue;
                }

                string author = parts[2].Trim();
                if (author.Length == 0) author = "невідомий";

                int year;
                if (!int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out year) || year < 1 || year > 2026)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректний рік «{parts[3]}»";
                    continue;
                }

                int sectionCode;
                if (!int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out sectionCode)
                    || sectionCode < 1 || sectionCode > sectionCount)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: неіснуючий код розділу «{parts[4]}»";
                    continue;
                }

                double value;
                if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out value) || value < 0)
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректна вартість «{parts[5]}»";
                    continue;
                }

                string condition = parts[6].Trim();
                if (condition.Length == 0) condition = "добрий";

                string shownRaw = parts[7].Trim().ToLower();
                bool isExhibited;
                if (shownRaw == "1" || shownRaw == "так" || shownRaw == "true") isExhibited = true;
                else if (shownRaw == "0" || shownRaw == "ні" || shownRaw == "false") isExhibited = false;
                else
                {
                    rejectedRows++;
                    rejectReasons[rejectCount++] = $"рядок {lineNumber}: некоректна ознака «виставлений» ({parts[7]})";
                    continue;
                }

                ids[count] = id;
                names[count] = name;
                authors[count] = author;
                years[count] = year;
                sectionCodes[count] = sectionCode;
                values[count] = value;
                conditions[count] = condition;
                exhibited[count] = isExhibited;
                count++;
                if (id >= nextId) nextId = id + 1;
                acceptedRows++;
            }

            Console.WriteLine();
            Console.WriteLine("=== ЗВІТ ПРО ІМПОРТ CSV ===");
            Console.WriteLine($"Прочитано рядків: {readRows}");
            Console.WriteLine($"Прийнято: {acceptedRows}");
            Console.WriteLine($"Відкинуто: {rejectedRows}");
            if (overflowRows > 0)
            {
                Console.WriteLine($"Лишилося поза межами сховища через переповнення: {overflowRows}");
            }
            for (int r = 0; r < rejectCount; r++)
            {
                Console.WriteLine("  " + rejectReasons[r]);
            }
        }

        static string EscapeCsv(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");
            if (!needQuotes) return value;
            // Спочатку подвоюємо внутрішні лапки, потім огортаємо все в лапки
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void ExportCsv()
        {
            if (!RequireAdmin()) return;

            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Номер", "Назва", "Автор", "Рік", "Код розділу", "Вартість", "Стан", "Виставлений");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(names[i]),
                    EscapeCsv(authors[i]),
                    years[i].ToString(CultureInfo.InvariantCulture),
                    sectionCodes[i].ToString(CultureInfo.InvariantCulture),
                    values[i].ToString("F2", CultureInfo.InvariantCulture),
                    EscapeCsv(conditions[i]),
                    exhibited[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(CsvFileName, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {Path.GetFullPath(CsvFileName)}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Не вдалося зберегти: папку не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Не вдалося зберегти: немає прав на запис у цей файл.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
            }
            static int ConditionIndex(string condition)
            {
                if (condition != null &&
                    string.Equals(condition.Trim(), "потребує реставрації", StringComparison.OrdinalIgnoreCase))
                {
                    return 1;
                }
                return 0;
            }

            static double CalculateValue(double value, string condition)
            {
                if (condition != null &&
                    string.Equals(condition.Trim(), "потребує реставрації", StringComparison.OrdinalIgnoreCase))
                {
                    return value * RestorationFactor;
                }
                return value;
            }
        }
    }
}
using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Pharmacy
{
    internal class Program
    {
        const string CsvSeparator = ";";
        const int MaxRejectLog = 200;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] values = new double[Capacity];
            int count = 0;

            int[] medIds = new int[Capacity];
            string[] medNames = new string[Capacity];
            string[] medManufacturers = new string[Capacity];
            int[] medFormIds = new int[Capacity];
            int[] medQuantities = new int[Capacity];
            double[] medPrices = new double[Capacity];
            int[] medShelfLifeDays = new int[Capacity];
            bool[] medIsPrescription = new bool[Capacity];
            DateTime[] medCreatedDates = new DateTime[Capacity];

            int medCount = 0;
            int medNextId = 1;

            const int FormCapacity = 20;
            int[] formIds = new int[FormCapacity];
            string[] formNames = new string[FormCapacity];
            bool[] formActive = new bool[FormCapacity];
            int formCount = 0;
            int formNextId = 1;

            const int UserCapacity = 50;
            int[] userIds = new int[UserCapacity];
            string[] userLogins = new string[UserCapacity];
            int[] userPasswordHashes = new int[UserCapacity];
            string[] userFullNames = new string[UserCapacity];
            string[] userRoles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int userNextId = 1;

            EnsureDefaultAdmin(
                userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive,
                ref userCount, ref userNextId, UserCapacity
            );

            string formsPath = PathTo("forms.txt");
            string usersPath = PathTo("users.txt");
            string medsPath = PathTo("medicines.txt");
            string csvPath = PathTo("medicines.csv");
            bool hasUnsavedChanges = false;

            Console.WriteLine("Повні шляхи до файлів даних:");
            Console.WriteLine($"  Довідник форм випуску: {formsPath}");
            Console.WriteLine($"  Користувачі:            {usersPath}");
            Console.WriteLine($"  Лікарські засоби:       {medsPath}");
            Console.WriteLine($"  Експорт/імпорт CSV:     {csvPath}");
            Console.WriteLine();

            LoadAllData(
                formsPath, formIds, formNames, formActive, ref formCount, ref formNextId, FormCapacity,
                usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive,
                ref userCount, ref userNextId, UserCapacity,
                medsPath, medIds, medNames, medManufacturers, medFormIds,
                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                ref medCount, ref medNextId, Capacity,
                ref hasUnsavedChanges
            );
            Console.WriteLine();

            bool appRunning = true;

            while (appRunning)
            {
                int currentUserIndex = -1;

                while (currentUserIndex < 0 && appRunning)
                {
                    ShowAuthMenu();
                    string authChoice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (authChoice)
                    {
                        case "1":
                            currentUserIndex = LoginUserFlow(userLogins, userPasswordHashes, userActive, userCount);
                            if (currentUserIndex >= 0)
                            {
                                Console.WriteLine(
                                    $"Вхід виконано. Вітаємо, {userFullNames[currentUserIndex]} ({userLogins[currentUserIndex]}, роль: {userRoles[currentUserIndex]})!"
                                );
                            }
                            Pause();
                            break;

                        case "2":
                            RegisterUserFlow(
                                userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive,
                                ref userCount, ref userNextId, UserCapacity, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "0":
                            PromptSaveIfNeeded(
                                hasUnsavedChanges,
                                formsPath, formIds, formNames, formActive, formCount,
                                usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive, userCount,
                                medsPath, medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount,
                                ref hasUnsavedChanges
                            );
                            appRunning = false;
                            Console.WriteLine("Роботу завершено. До побачення!");
                            break;

                        default:
                            Console.WriteLine("Помилка: оберіть 1 (увійти), 2 (зареєструватися) або 0 (вихід).");
                            Pause();
                            break;
                    }
                }

                if (!appRunning)
                {
                    break;
                }

                string currentRole = userRoles[currentUserIndex];
                bool running = true;

                while (running)
                {
                    ShowMenuForRole(userLogins[currentUserIndex], currentRole, hasUnsavedChanges);
                    string choice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ShowAbout(currentRole);
                            Pause();
                            break;

                        case "2":
                            RunPriceTabulation(currentRole);
                            Pause();
                            break;

                        case "3":
                            RunSalesTable(currentRole);
                            Pause();
                            break;

                        case "4":
                            AddItemFlow(values, ref count, Capacity, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "5":
                            PrintValuesTable(values, count, currentRole);
                            Pause();
                            break;

                        case "6":
                            ShowPivotTableFlow(
                                medFormIds, medQuantities, medPrices, medIsPrescription, medCount,
                                formIds, formNames, formActive, formCount, currentRole
                            );
                            Pause();
                            break;

                        case "7":
                            SaveAllDataFlow(
                                formsPath, formIds, formNames, formActive, formCount,
                                usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive, userCount,
                                medsPath, medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount,
                                currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "8":
                            LoadAllDataFlow(
                                formsPath, formIds, formNames, formActive, ref formCount, ref formNextId, FormCapacity,
                                usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive,
                                ref userCount, ref userNextId, UserCapacity,
                                medsPath, medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                ref medCount, ref medNextId, Capacity,
                                currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "9":
                            CsvExchangeFlow(
                                csvPath,
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                ref medCount, ref medNextId, Capacity,
                                formIds, formNames, formActive, ref formCount, ref formNextId, FormCapacity,
                                currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "10":
                            AddMedicineFlow(
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                ref medCount, ref medNextId, Capacity,
                                formIds, formNames, formActive, formCount, currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "11":
                            SeedMedicines(
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                ref medCount, ref medNextId, Capacity,
                                formIds, formNames, formActive, ref formCount, ref formNextId, FormCapacity,
                                currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "12":
                            SearchMedicinesByName(
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                medCount,
                                formIds, formNames, formCount, currentRole
                            );
                            Pause();
                            break;

                        case "13":
                            SearchMedicinesByPriceRange(
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                medCount,
                                formIds, formNames, formCount, currentRole
                            );
                            Pause();
                            break;

                        case "14":
                            EditMedicineFlow(
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                medCount,
                                formIds, formNames, formActive, formCount, currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "15":
                            DeleteMedicineFlow(
                                medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                                ref medCount,
                                formIds, formNames, formCount, currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "16":
                            ShowMedicinesSummaryFlow(medIds, medPrices, medShelfLifeDays, medCount, currentRole);
                            Pause();
                            break;

                        case "17":
                            ManageFormsMenuFlow(
                                formIds, formNames, formActive, ref formCount, ref formNextId, FormCapacity,
                                medFormIds, medCount, currentRole, ref hasUnsavedChanges
                            );
                            Pause();
                            break;

                        case "18":
                            RunCharCodeResearch(currentRole);
                            Pause();
                            break;

                        case "19":
                            ChangePasswordFlow(userLogins, userPasswordHashes, currentUserIndex, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "20":
                            RemoveValueAtFlow(values, ref count, Capacity, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "21":
                            ShowStatisticsFlow(values, count, currentRole);
                            Pause();
                            break;

                        case "99":
                            PromptSaveIfNeeded(
                                hasUnsavedChanges,
                                formsPath, formIds, formNames, formActive, formCount,
                                usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive, userCount,
                                medsPath, medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount,
                                ref hasUnsavedChanges
                            );
                            running = false;
                            Console.WriteLine("Ви вийшли з облікового запису.");
                            Pause();
                            break;

                        case "0":
                            PromptSaveIfNeeded(
                                hasUnsavedChanges,
                                formsPath, formIds, formNames, formActive, formCount,
                                usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive, userCount,
                                medsPath, medIds, medNames, medManufacturers, medFormIds,
                                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount,
                                ref hasUnsavedChanges
                            );
                            running = false;
                            appRunning = false;
                            Console.WriteLine("Роботу завершено. До побачення!");
                            break;

                        default:
                            Console.WriteLine("Помилка: немає такого пункту меню. Введіть номер зі списку.");
                            Pause();
                            break;
                    }
                }
            }
        }

        static bool RemoveValueAt(double[] values, ref int count, int index, int capacity)
        {
            if (values == null || count <= 0 || index < 0 || index >= count || values.Length < capacity || count > capacity)
            {
                return false;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0.0;
            count--;
            return true;
        }

        static void RemoveValueAtFlow(double[] values, ref int count, int capacity, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "видалення значення з масиву за індексом"))
            {
                return;
            }

            if (values == null || count <= 0)
            {
                Console.WriteLine("Масив порожній — видаляти нічого.");
                return;
            }

            PrintValuesTable(values, count, currentRole);
            int number = ReadInt($"Введіть номер позиції для видалення (1..{count}): ", 1, count);
            int index = number - 1;

            double removedValue = values[index];
            if (RemoveValueAt(values, ref count, index, capacity))
            {
                hasUnsavedChanges = true;
                Console.WriteLine($"Видалено позицію №{number} зі значенням {removedValue:F2}. Залишилось елементів: {count}.");
            }
            else
            {
                Console.WriteLine("Помилка: не вдалося видалити елемент за вказаним індексом.");
            }
        }

        static string EscapeCsv(string? value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            bool needQuotes = value.Contains(CsvSeparator) ||
                              value.Contains("\"") ||
                              value.Contains("\n") ||
                              value.Contains("\r");

            if (!needQuotes)
            {
                return value;
            }
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static bool TrySplitCsvLine(string line, string separator, out string[] fields)
        {
            char sepChar = separator.Length > 0 ? separator[0] : ';';
            string[] temp = new string[32];
            int fieldCount = 0;

            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];

                if (inQuotes)
                {
                    if (ch == '"')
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
                        current.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        if (current.Length == 0)
                        {
                            inQuotes = true;
                        }
                        else
                        {
                            current.Append(ch);
                        }
                    }
                    else if (ch == sepChar)
                    {
                        if (fieldCount >= temp.Length)
                        {
                            fields = Array.Empty<string>();
                            return false;
                        }
                        temp[fieldCount++] = current.ToString();
                        current.Clear();
                    }
                    else
                    {
                        current.Append(ch);
                    }
                }
            }

            if (inQuotes)
            {
                fields = Array.Empty<string>();
                return false;
            }

            if (fieldCount >= temp.Length)
            {
                fields = Array.Empty<string>();
                return false;
            }

            temp[fieldCount++] = current.ToString();

            fields = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++)
            {
                fields[i] = temp[i];
            }

            return true;
        }

        static void CsvExchangeFlow(
            string path,
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            ref int count,
            ref int nextId,
            int capacity,
            int[] dirFormIds,
            string[] dirFormNames,
            bool[] dirFormActive,
            ref int dirFormCount,
            ref int dirFormNextId,
            int dirFormCapacity,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "експорт та імпорт CSV"))
            {
                return;
            }

            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.WriteLine("1 — експортувати записи у CSV");
            Console.WriteLine("2 — імпортувати записи з CSV (з вибором режиму та звітом)");
            Console.WriteLine("0 — скасувати");
            int action = ReadInt("Ваш вибір: ", 0, 2);
            Console.WriteLine();

            if (action == 1)
            {
                ExportMedicinesCsvFlow(
                    path, ids, names, manufacturers, formIds,
                    quantities, prices, shelfLifeDays, isPrescription, createdDates, count,
                    dirFormIds, dirFormNames, dirFormCount, currentRole
                );
            }
            else if (action == 2)
            {
                Console.WriteLine("Оберіть поведінку імпорту перед початком:");
                Console.WriteLine("  1 — додати прочитане до наявних записів");
                Console.WriteLine("  2 — замінити прочитаним усе сховище");
                int modeChoice = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
                bool replaceExisting = (modeChoice == 2);
                Console.WriteLine();

                ImportMedicinesCsvFlow(
                    path, ids, names, manufacturers, formIds,
                    quantities, prices, shelfLifeDays, isPrescription, createdDates,
                    ref count, ref nextId, capacity,
                    dirFormIds, dirFormNames, dirFormActive, ref dirFormCount, ref dirFormNextId, dirFormCapacity,
                    replaceExisting, currentRole, ref hasUnsavedChanges
                );
            }
        }

        static void ExportMedicinesCsvFlow(
            string path,
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            int count,
            int[] dirFormIds,
            string[] dirFormNames,
            int dirFormCount,
            string currentRole)
        {
            if (!RequireAdmin(currentRole, "експорт даних у CSV"))
            {
                return;
            }

            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Код",
                "Назва",
                "Виробник",
                "КодФорми",
                "ФормаВипуску",
                "Кількість",
                "Ціна",
                "ТермінПридатностіДнів",
                "ЗаРецептом",
                "ДатаОбліку"
            );

            for (int i = 0; i < count; i++)
            {
                string formName = GetFormNameById(dirFormIds, dirFormNames, dirFormCount, formIds[i]);
                DateTime dateValue = createdDates[i] == default ? DateTime.Today : createdDates[i];

                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(names[i]),
                    EscapeCsv(manufacturers[i]),
                    formIds[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(formName),
                    quantities[i].ToString(CultureInfo.InvariantCulture),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    shelfLifeDays[i].ToString(CultureInfo.InvariantCulture),
                    isPrescription[i] ? "1" : "0",
                    dateValue.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
                );
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів у CSV: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка запису CSV: цільова папка не існує.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка запису CSV: недостатньо прав на запис у файл або папку.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося записати CSV: {ex.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або LibreOffice.");
            }
        }

        static void AddRejectReason(int[] rejectLines, string[] rejectReasons, ref int rejectCount, int lineNumber, string reason)
        {
            if (rejectCount < MaxRejectLog)
            {
                rejectLines[rejectCount] = lineNumber;
                rejectReasons[rejectCount] = reason;
            }
            rejectCount++;
        }

        static void ImportMedicinesCsvFlow(
            string path,
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            ref int count,
            ref int nextId,
            int capacity,
            int[] dirFormIds,
            string[] dirFormNames,
            bool[] dirFormActive,
            ref int dirFormCount,
            ref int dirFormNextId,
            int dirFormCapacity,
            bool replaceExisting,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "імпорт даних із CSV"))
            {
                return;
            }

            Console.WriteLine($"Читання CSV-файлу: {path}");

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Помилка імпорту: CSV-файл не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка імпорту: папку для CSV-файлу не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка імпорту: немає прав доступу для читання або запису CSV-файлу.");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка імпорту: файл зайнятий іншою програмою (наприклад, Excel) або недоступний ({ex.Message}).");
                return;
            }

            int[] tempIds = new int[capacity];
            string[] tempNames = new string[capacity];
            string[] tempManufacturers = new string[capacity];
            int[] tempFormIds = new int[capacity];
            int[] tempQuantities = new int[capacity];
            double[] tempPrices = new double[capacity];
            int[] tempShelfLifeDays = new int[capacity];
            bool[] tempIsPrescription = new bool[capacity];
            DateTime[] tempCreatedDates = new DateTime[capacity];
            int tempCount = 0;

            int[] rejectLineNumbers = new int[MaxRejectLog];
            string[] rejectReasons = new string[MaxRejectLog];
            int rejectCount = 0;

            int readDataLines = 0;
            int acceptedCount = 0;
            int overflowLinesCount = 0;
            int maxImportedId = 0;

            int startIndex = 0;
            if (lines.Length > 0)
            {
                string firstRaw = lines[0].TrimStart('\uFEFF');
                if (TrySplitCsvLine(firstRaw, CsvSeparator, out string[] firstParts) && firstParts.Length > 0)
                {
                    string firstCol = firstParts[0].Trim();
                    if (!int.TryParse(firstCol, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                    {
                        startIndex = 1;
                    }
                }
            }

            for (int i = startIndex; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string rawLine = lines[i].TrimStart('\uFEFF');

                if (rawLine.Trim().Length == 0)
                {
                    continue;
                }

                readDataLines++;

                if (!TrySplitCsvLine(rawLine, CsvSeparator, out string[] parts))
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, "некоректні лапки у рядку CSV");
                    continue;
                }

                if (parts.Length != 10 && parts.Length != 9)
                {
                    AddRejectReason(
                        rejectLineNumbers,
                        rejectReasons,
                        ref rejectCount,
                        lineNumber,
                        $"полів {parts.Length} замість 10"
                    );
                    continue;
                }

                string idRaw = parts[0].Trim();
                if (!int.TryParse(idRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"«{idRaw}» не є коректним кодом");
                    continue;
                }

                string name = Normalize(parts[1]);
                if (name.Length < 2 || name.Length > 60)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, "некоректна назва препарату");
                    continue;
                }

                string manufacturer = Normalize(parts[2]);
                if (manufacturer.Length < 2 || manufacturer.Length > 40)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, "некоректний виробник");
                    continue;
                }

                string formIdRaw = parts[3].Trim();
                if (!int.TryParse(formIdRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int formId) || formId <= 0)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"«{formIdRaw}» не є кодом форми");
                    continue;
                }

                int formIdx = FindFormIndexById(dirFormIds, dirFormCount, formId);
                if (formIdx < 0)
                {
                    string formNameCandidate = Normalize(parts[4]);
                    if (formNameCandidate.Length >= 2 &&
                        !IsFormNameDuplicate(dirFormNames, dirFormCount, formNameCandidate) &&
                        dirFormCount < dirFormCapacity)
                    {
                        dirFormIds[dirFormCount] = formId;
                        dirFormNames[dirFormCount] = formNameCandidate;
                        dirFormActive[dirFormCount] = true;
                        dirFormCount++;
                        if (formId >= dirFormNextId)
                        {
                            dirFormNextId = formId + 1;
                        }
                        formIdx = dirFormCount - 1;
                    }
                    else
                    {
                        AddRejectReason(
                            rejectLineNumbers,
                            rejectReasons,
                            ref rejectCount,
                            lineNumber,
                            $"код форми {formId} відсутній у довіднику"
                        );
                        continue;
                    }
                }

                string qtyRaw = parts[5].Trim();
                if (!int.TryParse(qtyRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity) ||
                    quantity < 0 || quantity > 100000)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"«{qtyRaw}» не є коректною кількістю");
                    continue;
                }

                string priceRaw = parts[6].Trim().Replace(',', '.');
                if (!double.TryParse(priceRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double price) ||
                    double.IsNaN(price) || double.IsInfinity(price) || price < 0.0 || price > 1000000.0)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"«{parts[6].Trim()}» не є коректною ціною");
                    continue;
                }

                string shelfRaw = parts[7].Trim();
                if (!int.TryParse(shelfRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int shelfLife) ||
                    shelfLife < 0 || shelfLife > 3650)
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"«{shelfRaw}» не є коректним терміном придатності");
                    continue;
                }

                string rxRaw = parts[8].Trim().ToLowerInvariant();
                bool isRx;
                if (rxRaw == "1" || rxRaw == "так" || rxRaw == "true")
                {
                    isRx = true;
                }
                else if (rxRaw == "0" || rxRaw == "ні" || rxRaw == "false")
                {
                    isRx = false;
                }
                else
                {
                    AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"«{parts[8].Trim()}» не є ознакою рецептурності (0/1)");
                    continue;
                }

                DateTime dateValue = DateTime.Today;
                if (parts.Length == 10)
                {
                    string dateRaw = parts[9].Trim();
                    if (!DateTime.TryParseExact(
                            dateRaw,
                            "dd.MM.yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out dateValue))
                    {
                        AddRejectReason(rejectLineNumbers, rejectReasons, ref rejectCount, lineNumber, $"дата «{dateRaw}» не існує або має невірний формат");
                        continue;
                    }
                }

                int availableSlots = replaceExisting ? (capacity - tempCount) : (capacity - (count + tempCount));
                if (availableSlots <= 0)
                {
                    overflowLinesCount++;
                    AddRejectReason(
                        rejectLineNumbers,
                        rejectReasons,
                        ref rejectCount,
                        lineNumber,
                        $"перевищено місткість сховища ({capacity})"
                    );
                    continue;
                }

                tempIds[tempCount] = id;
                tempNames[tempCount] = name;
                tempManufacturers[tempCount] = manufacturer;
                tempFormIds[tempCount] = formId;
                tempQuantities[tempCount] = quantity;
                tempPrices[tempCount] = price;
                tempShelfLifeDays[tempCount] = shelfLife;
                tempIsPrescription[tempCount] = isRx;
                tempCreatedDates[tempCount] = dateValue;

                tempCount++;
                acceptedCount++;

                if (id > maxImportedId)
                {
                    maxImportedId = id;
                }
            }

            if (replaceExisting)
            {
                count = 0;
            }

            for (int k = 0; k < tempCount && count < capacity; k++)
            {
                ids[count] = tempIds[k];
                names[count] = tempNames[k];
                manufacturers[count] = tempManufacturers[k];
                formIds[count] = tempFormIds[k];
                quantities[count] = tempQuantities[k];
                prices[count] = tempPrices[k];
                shelfLifeDays[count] = tempShelfLifeDays[k];
                isPrescription[count] = tempIsPrescription[k];
                createdDates[count] = tempCreatedDates[k];
                count++;
            }

            if (maxImportedId >= nextId)
            {
                nextId = maxImportedId + 1;
            }

            if (acceptedCount > 0 || replaceExisting)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine("=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Режим:            {(replaceExisting ? "заміна сховища" : "додавання до наявних")}");
            Console.WriteLine($"Прочитано рядків: {readDataLines}");
            Console.WriteLine($"Прийнято:         {acceptedCount}");
            Console.WriteLine($"Відкинуто:        {rejectCount}");

            if (overflowLinesCount > 0)
            {
                Console.WriteLine(
                    $"Увага: сховище вміщує максимум {capacity} записів. Завантажено скільки влізло; поза межами сховища залишилося рядків: {overflowLinesCount}."
                );
            }

            int shownRejects = rejectCount < MaxRejectLog ? rejectCount : MaxRejectLog;
            for (int r = 0; r < shownRejects; r++)
            {
                Console.WriteLine($"  рядок {rejectLineNumbers[r]}: {rejectReasons[r]}");
            }

            if (rejectCount > MaxRejectLog)
            {
                Console.WriteLine($"  ... ще відкинуто рядків: {rejectCount - MaxRejectLog}");
            }
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void PromptSaveIfNeeded(
            bool unsaved,
            string formsPath, int[] formIds, string[] formNames, bool[] formActive, int formCount,
            string usersPath, int[] userIds, string[] userLogins, int[] userPasswordHashes, string[] userFullNames,
            string[] userRoles, bool[] userActive, int userCount,
            string medsPath, int[] medIds, string[] medNames, string[] medManufacturers, int[] medFormIds,
            int[] medQuantities, double[] medPrices, int[] medShelfLifeDays, bool[] medIsPrescription, DateTime[] medCreatedDates, int medCount,
            ref bool hasUnsavedChanges)
        {
            if (!unsaved)
            {
                return;
            }

            Console.Write("У вас є незбережені зміни. Зберегти дані у файли перед виходом? (так/ні): ");
            string answer = Normalize(Console.ReadLine()).ToLowerInvariant();
            if (answer == "так")
            {
                SaveAllData(
                    formsPath, formIds, formNames, formActive, formCount,
                    usersPath, userIds, userLogins, userPasswordHashes, userFullNames,
                    userRoles, userActive, userCount,
                    medsPath, medIds, medNames, medManufacturers, medFormIds,
                    medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount,
                    ref hasUnsavedChanges
                );
            }
        }

        static void SaveForms(string path, int[] ids, string[] names, bool[] active, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = string.Join(";",
                    ids[i],
                    Normalize(names[i]).Replace(";", ","),
                    active[i] ? "1" : "0");
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        static void LoadForms(
            string path,
            int[] ids,
            string[] names,
            bool[] active,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл довідника форм випуску не знайдено — починаємо з порожнього довідника.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == capacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    continue;
                }

                string name = Normalize(parts[1]);
                if (name.Length < 2 || IsFormNameDuplicate(names, count, name))
                {
                    continue;
                }

                string activeRaw = parts[2].Trim().ToLowerInvariant();
                bool isActive;
                if (activeRaw == "1" || activeRaw == "так" || activeRaw == "true")
                {
                    isActive = true;
                }
                else if (activeRaw == "0" || activeRaw == "ні" || activeRaw == "false")
                {
                    isActive = false;
                }
                else
                {
                    continue;
                }

                ids[count] = id;
                names[count] = name;
                active[count] = isActive;
                count++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            if (maxId >= nextId)
            {
                nextId = maxId + 1;
            }

            Console.WriteLine($"Завантажено форм випуску: {count}.");
        }

        static void SaveUsers(
            string path,
            int[] ids,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] active,
            int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = string.Join(";",
                    ids[i],
                    Normalize(logins[i]).Replace(";", ""),
                    passwordHashes[i],
                    Normalize(fullNames[i]).Replace(";", ","),
                    Normalize(roles[i]).Replace(";", ""),
                    active[i] ? "1" : "0");
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        static void LoadUsers(
            string path,
            int[] ids,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] active,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів не знайдено — використовується стандартний адміністратор.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int loadedCount = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (loadedCount == capacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    continue;
                }

                string login = parts[1].Trim();
                if (login.Length < 3 || login.Length > 20 || login.Contains(" "))
                {
                    continue;
                }

                bool duplicateLogin = false;
                for (int k = 0; k < loadedCount; k++)
                {
                    if (logins[k] != null && logins[k].ToLowerInvariant() == login.ToLowerInvariant())
                    {
                        duplicateLogin = true;
                        break;
                    }
                }
                if (duplicateLogin)
                {
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int hash))
                {
                    continue;
                }

                string fullName = Normalize(parts[3]);
                if (fullName.Length < 2)
                {
                    continue;
                }

                string role = Normalize(parts[4]).ToLowerInvariant();
                if (role != "адміністратор" && role != "користувач")
                {
                    continue;
                }

                string activeRaw = parts[5].Trim().ToLowerInvariant();
                bool isActive;
                if (activeRaw == "1" || activeRaw == "так" || activeRaw == "true")
                {
                    isActive = true;
                }
                else if (activeRaw == "0" || activeRaw == "ні" || activeRaw == "false")
                {
                    isActive = false;
                }
                else
                {
                    continue;
                }

                ids[loadedCount] = id;
                logins[loadedCount] = login;
                passwordHashes[loadedCount] = hash;
                fullNames[loadedCount] = fullName;
                roles[loadedCount] = role;
                active[loadedCount] = isActive;
                loadedCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            if (loadedCount > 0)
            {
                count = loadedCount;
                if (maxId >= nextId)
                {
                    nextId = maxId + 1;
                }
            }

            Console.WriteLine($"Завантажено користувачів: {count}.");
        }

        static string MedicineToLine(
            int id,
            string name,
            string manufacturer,
            int formId,
            int quantity,
            double price,
            int shelfLifeDays,
            bool isPrescription,
            DateTime createdDate)
        {
            return id + ";" +
                   Normalize(name).Replace(";", ",") + ";" +
                   Normalize(manufacturer).Replace(";", ",") + ";" +
                   formId + ";" +
                   quantity + ";" +
                   price.ToString("F2", CultureInfo.InvariantCulture) + ";" +
                   shelfLifeDays + ";" +
                   (isPrescription ? "1" : "0") + ";" +
                   createdDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        static void SaveMedicines(
            string path,
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                DateTime dateValue = createdDates[i] == default ? DateTime.Today : createdDates[i];
                lines[i] = MedicineToLine(
                    ids[i], names[i], manufacturers[i], formIds[i],
                    quantities[i], prices[i], shelfLifeDays[i], isPrescription[i], dateValue
                );
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        static void LoadMedicines(
            string path,
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            ref int count,
            ref int nextId,
            int capacity,
            int[] dirFormIds,
            int dirFormCount)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл даних лікарських засобів не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == capacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8 && parts.Length != 9)
                {
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    continue;
                }

                string name = Normalize(parts[1]);
                string manufacturer = Normalize(parts[2]);
                if (name.Length < 2 || manufacturer.Length < 2)
                {
                    continue;
                }

                if (!int.TryParse(parts[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int formId) ||
                    FindFormIndexById(dirFormIds, dirFormCount, formId) < 0)
                {
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity) ||
                    quantity < 0 || quantity > 100000)
                {
                    continue;
                }

                if (!double.TryParse(parts[5].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price) ||
                    double.IsNaN(price) || double.IsInfinity(price) || price < 0.0 || price > 1000000.0)
                {
                    continue;
                }

                if (!int.TryParse(parts[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int shelfLife) ||
                    shelfLife < 0 || shelfLife > 3650)
                {
                    continue;
                }

                string rxRaw = parts[7].Trim().ToLowerInvariant();
                bool isRx;
                if (rxRaw == "1" || rxRaw == "так" || rxRaw == "true")
                {
                    isRx = true;
                }
                else if (rxRaw == "0" || rxRaw == "ні" || rxRaw == "false")
                {
                    isRx = false;
                }
                else
                {
                    continue;
                }

                DateTime dateValue = DateTime.Today;
                if (parts.Length == 9 && parts[8].Trim().Length > 0)
                {
                    if (!DateTime.TryParseExact(
                            parts[8].Trim(),
                            "dd.MM.yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out dateValue))
                    {
                        continue;
                    }
                }

                ids[count] = id;
                names[count] = name;
                manufacturers[count] = manufacturer;
                formIds[count] = formId;
                quantities[count] = quantity;
                prices[count] = price;
                shelfLifeDays[count] = shelfLife;
                isPrescription[count] = isRx;
                createdDates[count] = dateValue;
                count++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            if (maxId >= nextId)
            {
                nextId = maxId + 1;
            }

            Console.WriteLine($"Завантажено лікарських засобів: {count}.");
        }

        static void SaveAllData(
            string formsPath, int[] formIds, string[] formNames, bool[] formActive, int formCount,
            string usersPath, int[] userIds, string[] userLogins, int[] userPasswordHashes, string[] userFullNames,
            string[] userRoles, bool[] userActive, int userCount,
            string medsPath, int[] medIds, string[] medNames, string[] medManufacturers, int[] medFormIds,
            int[] medQuantities, double[] medPrices, int[] medShelfLifeDays, bool[] medIsPrescription, DateTime[] medCreatedDates, int medCount,
            ref bool hasUnsavedChanges)
        {
            try
            {
                SaveForms(formsPath, formIds, formNames, formActive, formCount);
                SaveUsers(
                    usersPath, userIds, userLogins, userPasswordHashes, userFullNames,
                    userRoles, userActive, userCount
                );
                SaveMedicines(
                    medsPath, medIds, medNames, medManufacturers, medFormIds,
                    medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount
                );

                hasUnsavedChanges = false;
                Console.WriteLine("Збережено всі три сутності: довідник форм випуску, користувачів та лікарські засоби.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Не вдалося зберегти: цільову папку не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Не вдалося зберегти: недостатньо прав доступу до файлів або папки.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти: {ex.Message}");
            }
        }

        static void LoadAllData(
            string formsPath, int[] formIds, string[] formNames, bool[] formActive, ref int formCount, ref int formNextId, int formCapacity,
            string usersPath, int[] userIds, string[] userLogins, int[] userPasswordHashes, string[] userFullNames,
            string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId, int userCapacity,
            string medsPath, int[] medIds, string[] medNames, string[] medManufacturers, int[] medFormIds,
            int[] medQuantities, double[] medPrices, int[] medShelfLifeDays, bool[] medIsPrescription, DateTime[] medCreatedDates,
            ref int medCount, ref int medNextId, int medCapacity,
            ref bool hasUnsavedChanges)
        {
            try
            {
                LoadForms(formsPath, formIds, formNames, formActive, ref formCount, ref formNextId, formCapacity);
                LoadUsers(usersPath, userIds, userLogins, userPasswordHashes, userFullNames, userRoles, userActive, ref userCount, ref userNextId, userCapacity);
                LoadMedicines(
                    medsPath, medIds, medNames, medManufacturers, medFormIds,
                    medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                    ref medCount, ref medNextId, medCapacity,
                    formIds, formCount
                );

                hasUnsavedChanges = false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка читання файлу: папку не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка читання файлу: недостатньо прав доступу.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу: {ex.Message}");
            }
        }

        static void SaveAllDataFlow(
            string formsPath, int[] formIds, string[] formNames, bool[] formActive, int formCount,
            string usersPath, int[] userIds, string[] userLogins, int[] userPasswordHashes, string[] userFullNames,
            string[] userRoles, bool[] userActive, int userCount,
            string medsPath, int[] medIds, string[] medNames, string[] medManufacturers, int[] medFormIds,
            int[] medQuantities, double[] medPrices, int[] medShelfLifeDays, bool[] medIsPrescription, DateTime[] medCreatedDates, int medCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "збереження даних у файл"))
            {
                return;
            }

            SaveAllData(
                formsPath, formIds, formNames, formActive, formCount,
                usersPath, userIds, userLogins, userPasswordHashes, userFullNames,
                userRoles, userActive, userCount,
                medsPath, medIds, medNames, medManufacturers, medFormIds,
                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates, medCount,
                ref hasUnsavedChanges
            );
        }

        static void LoadAllDataFlow(
            string formsPath, int[] formIds, string[] formNames, bool[] formActive, ref int formCount, ref int formNextId, int formCapacity,
            string usersPath, int[] userIds, string[] userLogins, int[] userPasswordHashes, string[] userFullNames,
            string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId, int userCapacity,
            string medsPath, int[] medIds, string[] medNames, string[] medManufacturers, int[] medFormIds,
            int[] medQuantities, double[] medPrices, int[] medShelfLifeDays, bool[] medIsPrescription, DateTime[] medCreatedDates,
            ref int medCount, ref int medNextId, int medCapacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "завантаження даних із файлу"))
            {
                return;
            }

            LoadAllData(
                formsPath, formIds, formNames, formActive, ref formCount, ref formNextId, formCapacity,
                usersPath, userIds, userLogins, userPasswordHashes, userFullNames,
                userRoles, userActive, ref userCount, ref userNextId, userCapacity,
                medsPath, medIds, medNames, medManufacturers, medFormIds,
                medQuantities, medPrices, medShelfLifeDays, medIsPrescription, medCreatedDates,
                ref medCount, ref medNextId, medCapacity,
                ref hasUnsavedChanges
            );
        }

        static void ShowAuthMenu()
        {
            Console.WriteLine("=== Аптека — Вхід у систему ===");
            Console.WriteLine("1 — увійти");
            Console.WriteLine("2 — зареєструватися");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static bool IsAdminRole(string? role)
        {
            return !string.IsNullOrWhiteSpace(role) &&
                   Normalize(role).ToLowerInvariant() == "адміністратор";
        }

        static bool HasAuthenticatedRole(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return false;
            }

            string normalized = Normalize(role).ToLowerInvariant();
            return normalized == "користувач" || normalized == "адміністратор";
        }

        static bool RequireAuthenticated(string? role)
        {
            if (!HasAuthenticatedRole(role))
            {
                Console.WriteLine("Доступ заборонено: спочатку увійдіть у систему.");
                return false;
            }

            return true;
        }

        static bool RequireAdmin(string? role, string actionDescription)
        {
            if (!RequireAuthenticated(role))
            {
                return false;
            }

            if (!IsAdminRole(role))
            {
                Console.WriteLine($"Відмова у доступі: дія «{actionDescription}» доступна лише адміністратору.");
                return false;
            }

            return true;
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
            string password = string.Empty;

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

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static void EnsureDefaultAdmin(
            int[] userIds,
            string[] userLogins,
            int[] userPasswordHashes,
            string[] userFullNames,
            string[] userRoles,
            bool[] userActive,
            ref int userCount,
            ref int userNextId,
            int userCapacity)
        {
            if (userCount > 0 || userCapacity <= 0)
            {
                return;
            }

            userIds[userCount] = userNextId;
            userLogins[userCount] = "admin";
            userPasswordHashes[userCount] = PasswordHash("admin123");
            userFullNames[userCount] = "Адміністратор Системи";
            userRoles[userCount] = "адміністратор";
            userActive[userCount] = true;

            userCount++;
            userNextId++;
        }

        static bool RegisterUserFlow(
            int[] userIds,
            string[] userLogins,
            int[] userPasswordHashes,
            string[] userFullNames,
            string[] userRoles,
            bool[] userActive,
            ref int userCount,
            ref int userNextId,
            int userCapacity,
            ref bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Реєстрація користувача ===");
            if (userCount >= userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login;
            while (true)
            {
                Console.Write("Логін (3–20 символів, без пробілів): ");
                string rawLogin = (Console.ReadLine() ?? string.Empty).Trim();

                if (rawLogin.Length < 3 || rawLogin.Length > 20 || rawLogin.Contains(" "))
                {
                    Console.WriteLine("Помилка: логін має містити від 3 до 20 символів без пробілів.");
                    continue;
                }

                bool exists = false;
                for (int i = 0; i < userCount; i++)
                {
                    if (userLogins[i] != null && userLogins[i].ToLowerInvariant() == rawLogin.ToLowerInvariant())
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    continue;
                }

                login = rawLogin;
                break;
            }

            string password = ReadPassword("Пароль (не коротший за 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadValidatedName("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = userNextId;
            userLogins[userCount] = login;
            userPasswordHashes[userCount] = PasswordHash(password);
            userFullNames[userCount] = fullName;
            userRoles[userCount] = "користувач";
            userActive[userCount] = true;

            userCount++;
            userNextId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача {login} створено.");
            return true;
        }

        static int LoginUserFlow(
            string[] userLogins,
            int[] userPasswordHashes,
            bool[] userActive,
            int userCount)
        {
            Console.WriteLine("=== Вхід ===");
            Console.Write("Логін: ");
            string login = (Console.ReadLine() ?? string.Empty).Trim();

            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (userLogins[i] != null &&
                    userLogins[i].ToLowerInvariant() == login.ToLowerInvariant() &&
                    userPasswordHashes[i] == hash &&
                    userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePasswordFlow(
            string[] userLogins,
            int[] userPasswordHashes,
            int currentUserIndex,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Зміна пароля ===");
            if (currentUserIndex < 0 || userPasswordHashes == null || currentUserIndex >= userPasswordHashes.Length)
            {
                Console.WriteLine("Помилка: не вдалося визначити активного користувача.");
                return;
            }

            string currentPassword = ReadPassword("Введіть поточний пароль: ");
            if (PasswordHash(currentPassword) != userPasswordHashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: поточний пароль неправильний.");
                return;
            }

            string newPassword1 = ReadPassword("Введіть новий пароль (не коротший за 4 символи): ");
            if (newPassword1.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль закороткий (мінімум 4 символи).");
                return;
            }

            string newPassword2 = ReadPassword("Повторіть новий пароль: ");
            if (newPassword1 != newPassword2)
            {
                Console.WriteLine("Помилка: паролі не збігаються.");
                return;
            }

            userPasswordHashes[currentUserIndex] = PasswordHash(newPassword1);
            hasUnsavedChanges = true;
            Console.WriteLine($"Пароль для користувача {userLogins[currentUserIndex]} успішно змінено.");
        }

        static void RunCharCodeResearch(string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Дослідження кодів символів та обсягу в UTF-8 ===");
            Console.Write("Введіть рядок для аналізу: ");
            string text = Console.ReadLine() ?? string.Empty;

            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній: 0 символів, 0 байтів у UTF-8.");
                return;
            }

            Console.WriteLine($"{"Символ",8} {"Код (int)",12} {"Байтів UTF-8",14}");
            Console.WriteLine(new string('-', 36));

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                int code = (int)ch;
                int charBytes = Encoding.UTF8.GetByteCount(new char[] { ch });
                string displayChar = char.IsControl(ch) ? $"[ctrl {(int)ch}]" : ch.ToString();
                Console.WriteLine($"{displayChar,8} {code,12} {charBytes,14}");
            }

            int totalChars = text.Length;
            int totalUtf8Bytes = Encoding.UTF8.GetByteCount(text);

            Console.WriteLine(new string('-', 36));
            Console.WriteLine($"Підсумок: символів (Length) = {totalChars}, байтів у UTF-8 = {totalUtf8Bytes}.");
        }

        static string Normalize(string? input)
        {
            if (input == null)
            {
                return string.Empty;
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }

            return result;
        }

        static bool LooksLikeName(string? value)
        {
            string normalized = Normalize(value);
            if (normalized.Length < 2)
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < normalized.Length; i++)
            {
                char c = normalized[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static string Fit(string? value, int width)
        {
            if (width <= 0)
            {
                return string.Empty;
            }

            string safeValue = Normalize(value);
            if (safeValue.Length <= width)
            {
                return safeValue.PadRight(width);
            }

            if (width == 1)
            {
                return "…";
            }

            return safeValue.Substring(0, width - 1) + "…";
        }

        static string ReadValidatedName(string prompt, int minLength = 2, int maxLength = 60)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: введіть щонайменше {minLength} символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: введіть не більше {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Помилка: допускаються лише літери, пробіли, дефіси та апострофи (мінімум 2 літери).");
                    continue;
                }

                return value;
            }
        }

        static string ReadOptionalValidatedNameWithDefault(string prompt, string currentValue, int minLength = 2, int maxLength = 60)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string rawInput = Console.ReadLine() ?? string.Empty;

                if (Normalize(rawInput).Length == 0)
                {
                    return Normalize(currentValue);
                }

                string value = Normalize(rawInput);

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: введіть щонайменше {minLength} символи або натисніть Enter.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: введіть не більше {maxLength} символів або натисніть Enter.");
                    continue;
                }

                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Помилка: допускаються лише літери, пробіли, дефіси та апострофи (мінімум 2 літери).");
                    continue;
                }

                return value;
            }
        }

        static void ShowMenuForRole(string currentLogin, string currentRole, bool hasUnsavedChanges)
        {
            bool isAdmin = IsAdminRole(currentRole);
            string unsavedMark = hasUnsavedChanges ? " [є незбережені зміни]" : string.Empty;

            Console.WriteLine($"=== Аптека === ({currentLogin} | роль: {currentRole}){unsavedMark}");
            Console.WriteLine("1  — довідка про тему та сутність");

            if (isAdmin)
            {
                Console.WriteLine("2  — табулювання вартості за кількістю/обсягом");
                Console.WriteLine("3  — таблиця продажів/видач");
                Console.WriteLine("4  — додати значення в масив");
            }

            Console.WriteLine("5  — показати всі значення таблицею");
            Console.WriteLine("6  — зведена таблиця (форми випуску × рецепт)");

            if (isAdmin)
            {
                Console.WriteLine("7  — зберегти у файл");
                Console.WriteLine("8  — завантажити з файлу");
                Console.WriteLine("9  — експорт / імпорт CSV");
                Console.WriteLine("10 — додати лікарський засіб");
                Console.WriteLine("11 — заповнити тестовими даними (довідник і ліки)");
            }

            Console.WriteLine("12 — пошук ліків за текстовими полями");
            Console.WriteLine("13 — пошук ліків за діапазоном ціни");

            if (isAdmin)
            {
                Console.WriteLine("14 — змінити лікарський засіб за кодом");
                Console.WriteLine("15 — видалити лікарський засіб за кодом");
            }

            Console.WriteLine("16 — підсумки по лікарських засобах");

            if (isAdmin)
            {
                Console.WriteLine("17 — довідник «Форма випуску»");
            }

            Console.WriteLine("18 — дослід із кодами символів та UTF-8");
            Console.WriteLine("19 — змінити пароль");

            if (isAdmin)
            {
                Console.WriteLine("20 — видалити значення з масиву за номером");
                Console.WriteLine("21 — статистика значень масиву");
            }

            Console.WriteLine("99 — вийти з облікового запису");
            Console.WriteLine("0  — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб продовжити...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout(string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Довідка: Варіант 10 — Аптека ===");
            Console.WriteLine("Головна сутність: Лікарський засіб");
            Console.WriteLine("Довідник: Форма випуску (код, назва, чи активний)");
            Console.WriteLine("Додаткова сутність наскрізного проєкту: Користувач");
            Console.WriteLine();
            Console.WriteLine("Поля головної сутності «Лікарський засіб»:");
            Console.WriteLine("  1. код                  — int");
            Console.WriteLine("  2. назва                — string");
            Console.WriteLine("  3. виробник             — string");
            Console.WriteLine("  4. код форми випуску    — int");
            Console.WriteLine("  5. кількість            — int");
            Console.WriteLine("  6. ціна                 — double");
            Console.WriteLine("  7. термін придатності    — int");
            Console.WriteLine("  8. чи за рецептом       — bool");
            Console.WriteLine("  9. дата обліку          — DateTime");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина теми: ліки, у яких термін придатності спливає за 30 днів.");
        }

        static int FindFormIndexById(int[] formIds, int formCount, int id)
        {
            if (formIds == null || formCount <= 0)
            {
                return -1;
            }

            for (int i = 0; i < formCount; i++)
            {
                if (formIds[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        static string GetFormNameById(int[] formIds, string[] formNames, int formCount, int id)
        {
            int index = FindFormIndexById(formIds, formCount, id);
            if (index >= 0 && formNames != null)
            {
                return formNames[index];
            }

            return "(невідома)";
        }

        static bool IsFormNameDuplicate(string[] formNames, int formCount, string candidateName)
        {
            if (formNames == null || formCount <= 0)
            {
                return false;
            }

            string normalizedCandidate = Normalize(candidateName).ToLowerInvariant();
            for (int i = 0; i < formCount; i++)
            {
                if (formNames[i] != null && Normalize(formNames[i]).ToLowerInvariant() == normalizedCandidate)
                {
                    return true;
                }
            }

            return false;
        }

        static int CountActiveForms(bool[] formActive, int formCount)
        {
            if (formActive == null || formCount <= 0)
            {
                return 0;
            }

            int active = 0;
            for (int i = 0; i < formCount; i++)
            {
                if (formActive[i])
                {
                    active++;
                }
            }

            return active;
        }

        static void PrintFormsTable(int[] formIds, string[] formNames, bool[] formActive, int formCount, bool onlyActive = false)
        {
            Console.WriteLine(onlyActive ? "=== Активні форми випуску ===" : "=== Довідник форм випуску ===");
            if (formIds == null || formCount <= 0)
            {
                Console.WriteLine("Довідник форм випуску порожній.");
                return;
            }

            Console.WriteLine($"{"Код",5} {Fit("Назва форми випуску", 26)} {Fit("Статус", 12)}");
            Console.WriteLine(new string('-', 45));

            int shown = 0;
            for (int i = 0; i < formCount; i++)
            {
                if (onlyActive && !formActive[i])
                {
                    continue;
                }

                string statusText = formActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{formIds[i],5} {Fit(formNames[i], 26)} {Fit(statusText, 12)}");
                shown++;
            }

            if (shown == 0)
            {
                Console.WriteLine("Немає позицій, які відповідають умові.");
            }
            Console.WriteLine(new string('-', 45));
            Console.WriteLine($"Показано позицій: {shown} із {formCount}.");
        }

        static void AddFormFlow(
            int[] formIds,
            string[] formNames,
            bool[] formActive,
            ref int formCount,
            ref int formNextId,
            int formCapacity,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "додавання форми випуску"))
            {
                return;
            }

            if (formCount >= formCapacity)
            {
                Console.WriteLine("Довідник форм випуску заповнений (досягнуто ліміту).");
                return;
            }

            string name = ReadValidatedName("Введіть назву форми випуску: ", 2, 26);
            if (IsFormNameDuplicate(formNames, formCount, name))
            {
                Console.WriteLine($"Помилка: форма випуску «{name}» уже існує в довіднику (без урахування регістру).");
                return;
            }

            formIds[formCount] = formNextId;
            formNames[formCount] = name;
            formActive[formCount] = true;

            formCount++;
            formNextId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано форму випуску №{formIds[formCount - 1]} («{name}»). Позицій у довіднику: {formCount}.");
        }

        static void ToggleFormActiveFlow(
            int[] formIds,
            string[] formNames,
            bool[] formActive,
            int formCount,
            int[] medFormIds,
            int medCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "зміна статусу форми випуску"))
            {
                return;
            }

            if (formCount <= 0)
            {
                Console.WriteLine("Довідник порожній — змінювати нічого.");
                return;
            }

            PrintFormsTable(formIds, formNames, formActive, formCount, onlyActive: false);
            int targetId = ReadInt("Введіть код форми випуску для перемикання активності: ", 1, int.MaxValue);
            int index = FindFormIndexById(formIds, formCount, targetId);

            if (index == -1)
            {
                Console.WriteLine($"Форму випуску з кодом №{targetId} не знайдено.");
                return;
            }

            int linkedMeds = 0;
            for (int i = 0; i < medCount; i++)
            {
                if (medFormIds[i] == targetId)
                {
                    linkedMeds++;
                }
            }

            formActive[index] = !formActive[index];
            hasUnsavedChanges = true;
            string newState = formActive[index] ? "АКТИВНА" : "ВИМКНЕНА";
            Console.WriteLine($"Позиція №{formIds[index]} («{formNames[index]}») тепер {newState}.");

            if (!formActive[index] && linkedMeds > 0)
            {
                Console.WriteLine($"Примітка: на цю позицію посилаються {linkedMeds} запис(и) у реєстрі — назва у старих записах зберігається, але для нових вона не пропонуватиметься.");
            }
        }

        static void ManageFormsMenuFlow(
            int[] formIds,
            string[] formNames,
            bool[] formActive,
            ref int formCount,
            ref int formNextId,
            int formCapacity,
            int[] medFormIds,
            int medCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "керування довідником форм випуску"))
            {
                return;
            }

            while (true)
            {
                Console.WriteLine("=== Довідник: Форма випуску ===");
                Console.WriteLine("1 — переглянути всі форми випуску");
                Console.WriteLine("2 — додати нову форму випуску");
                Console.WriteLine("3 — увімкнути / вимкнути форму випуску");
                Console.WriteLine("0 — повернутися до головного меню");
                Console.Write("Ваш вибір: ");

                string subChoice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (subChoice)
                {
                    case "1":
                        PrintFormsTable(formIds, formNames, formActive, formCount, onlyActive: false);
                        break;
                    case "2":
                        AddFormFlow(
                            formIds, formNames, formActive, ref formCount, ref formNextId, formCapacity,
                            currentRole, ref hasUnsavedChanges
                        );
                        break;
                    case "3":
                        ToggleFormActiveFlow(
                            formIds, formNames, formActive, formCount, medFormIds, medCount,
                            currentRole, ref hasUnsavedChanges
                        );
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Помилка: оберіть пункт від 0 до 3.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static int SelectActiveFormId(int[] formIds, string[] formNames, bool[] formActive, int formCount, int currentFormId = -1)
        {
            PrintFormsTable(formIds, formNames, formActive, formCount, onlyActive: true);

            while (true)
            {
                string prompt = currentFormId > 0
                    ? $"Оберіть код активної форми випуску [{currentFormId}]: "
                    : "Оберіть код активної форми випуску: ";
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (currentFormId > 0 && input.Length == 0)
                {
                    int currentIdx = FindFormIndexById(formIds, formCount, currentFormId);
                    if (currentIdx >= 0 && formActive[currentIdx])
                    {
                        return currentFormId;
                    }
                    Console.WriteLine("Поточна форма випуску вимкнена — оберіть іншу активну позицію.");
                    continue;
                }

                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int chosenId))
                {
                    Console.WriteLine("Помилка: введіть цілий числовий код зі списку.");
                    continue;
                }

                int idx = FindFormIndexById(formIds, formCount, chosenId);
                if (idx == -1)
                {
                    Console.WriteLine("Помилка: форми випуску з таким кодом не існує.");
                    continue;
                }

                if (!formActive[idx])
                {
                    Console.WriteLine("Помилка: ця форма випуску вимкнена. Оберіть активну позицію.");
                    continue;
                }

                return chosenId;
            }
        }

        static double[,] BuildFormPrescriptionGrid(
            int[] medFormIds,
            int[] medQuantities,
            double[] medPrices,
            bool[] medIsPrescription,
            int medCount,
            int[] formIds,
            int formCount,
            bool sumByAmount)
        {
            int rows = formCount;
            int cols = 2;
            double[,] grid = new double[rows, cols];

            if (rows <= 0 || medCount <= 0)
            {
                return grid;
            }

            for (int k = 0; k < medCount; k++)
            {
                int row = FindFormIndexById(formIds, formCount, medFormIds[k]);
                if (row < 0 || row >= rows)
                {
                    continue;
                }

                int col = medIsPrescription[k] ? 1 : 0;
                double delta = sumByAmount ? (medPrices[k] * medQuantities[k]) : 1.0;
                grid[row, col] += delta;
            }

            return grid;
        }

        static void PrintPivotTableWithTotals(
            double[,] grid,
            int[] formIds,
            string[] formNames,
            bool[] formActive,
            int formCount,
            bool sumByAmount)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            if (rows == 0)
            {
                Console.WriteLine("Довідник форм випуску порожній — зведену таблицю побудувати неможливо.");
                return;
            }

            Console.WriteLine(sumByAmount
                ? "=== Зведена таблиця: сума вартості (ціна × к-сть), грн ==="
                : "=== Зведена таблиця: кількість позицій (записів) ===");

            string[] colHeaders = { "Без рецепта", "За рецептом" };
            int lineWidth = 4 + 1 + 22 + 1 + cols * 15 + 16;

            Console.Write($"{"Код",4} {Fit("Форма випуску", 22)}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colHeaders[j],15}");
            }
            Console.WriteLine($"{"Разом по рядку",16}");
            Console.WriteLine(new string('-', lineWidth));

            double[] colTotals = new double[cols];
            double rowTotalsSum = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                string statusMark = formActive[i] ? "" : " (вимк.)";
                string label = Normalize(formNames[i]) + statusMark;

                Console.Write($"{formIds[i],4} {Fit(label, 22)}");

                for (int j = 0; j < cols; j++)
                {
                    double cell = grid[i, j];
                    rowTotal += cell;
                    colTotals[j] += cell;

                    if (sumByAmount)
                    {
                        Console.Write($"{cell,15:F2}");
                    }
                    else
                    {
                        Console.Write($"{(int)Math.Round(cell),15}");
                    }
                }

                rowTotalsSum += rowTotal;

                if (sumByAmount)
                {
                    Console.WriteLine($"{rowTotal,16:F2}");
                }
                else
                {
                    Console.WriteLine($"{(int)Math.Round(rowTotal),16}");
                }
            }

            Console.WriteLine(new string('-', lineWidth));
            Console.Write($"{"",4} {Fit("Разом по стовпцю", 22)}");

            double colTotalsSum = 0;
            for (int j = 0; j < cols; j++)
            {
                colTotalsSum += colTotals[j];
                if (sumByAmount)
                {
                    Console.Write($"{colTotals[j],15:F2}");
                }
                else
                {
                    Console.Write($"{(int)Math.Round(colTotals[j]),15}");
                }
            }

            double grandTotal = rowTotalsSum;
            if (sumByAmount)
            {
                Console.WriteLine($"{grandTotal,16:F2}");
                Console.WriteLine();
                Console.WriteLine($"Перевірка: сума підсумків рядків = {rowTotalsSum:F2}, сума підсумків стовпців = {colTotalsSum:F2}.");
                Console.WriteLine(Math.Abs(rowTotalsSum - colTotalsSum) < 1e-6
                    ? "Суми збігаються (зведена таблиця порахована коректно)."
                    : "Увага: суми не збігаються!");
            }
            else
            {
                Console.WriteLine($"{(int)Math.Round(grandTotal),16}");
                Console.WriteLine();
                Console.WriteLine($"Перевірка: сума підсумків рядків = {(int)Math.Round(rowTotalsSum)}, сума підсумків стовпців = {(int)Math.Round(colTotalsSum)}.");
                Console.WriteLine(Math.Abs(rowTotalsSum - colTotalsSum) < 1e-6
                    ? "Суми збігаються (зведена таблиця порахована коректно)."
                    : "Увага: суми не збігаються!");
            }
        }

        static void ShowPivotTableFlow(
            int[] medFormIds,
            int[] medQuantities,
            double[] medPrices,
            bool[] medIsPrescription,
            int medCount,
            int[] formIds,
            string[] formNames,
            bool[] formActive,
            int formCount,
            string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            if (formCount <= 0)
            {
                Console.WriteLine("Довідник форм випуску порожній. Спочатку додайте хоча б одну форму випуску (пункт 17 або 11).");
                return;
            }

            if (medCount <= 0)
            {
                Console.WriteLine("Сховище лікарських засобів порожнє — у таблиці будуть нульові значення.");
            }

            Console.WriteLine("Оберіть режим зведення:");
            Console.WriteLine("  1 — кількість позицій (записів)");
            Console.WriteLine("  2 — сума вартості (ціна × кількість, грн)");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool sumByAmount = (mode == 2);

            Console.WriteLine();
            double[,] grid = BuildFormPrescriptionGrid(
                medFormIds, medQuantities, medPrices, medIsPrescription, medCount,
                formIds, formCount, sumByAmount
            );

            PrintPivotTableWithTotals(grid, formIds, formNames, formActive, formCount, sumByAmount);
        }

        static void PrintMedicinesHeader()
        {
            Console.WriteLine(
                $"{"Код",4} {Fit("Назва", 20)} {Fit("Виробник", 14)} {Fit("Форма випуску", 16)} {"К-сть",6} {"Ціна",9} {"Термін(дн)",11} {"Рецепт",7} {"Дата",10}"
            );
            Console.WriteLine(new string('-', 105));
        }

        static void PrintMedicineRow(
            int id, string name, string manufacturer, string formName,
            int quantity, double price, int shelfLifeDays, bool isPrescription, DateTime createdDate)
        {
            string rxText = isPrescription ? "так" : "ні";
            string dateText = (createdDate == default ? DateTime.Today : createdDate).ToString("dd.MM.yyyy");
            Console.WriteLine(
                $"{id,4} {Fit(name, 20)} {Fit(manufacturer, 14)} {Fit(formName, 16)} {quantity,6} {price,9:F2} {shelfLifeDays,11} {Fit(rxText, 7)} {dateText,10}"
            );
        }

        static int FindMedicineIndexById(int[] ids, int count, int targetId)
        {
            if (ids == null || count <= 0)
            {
                return -1;
            }

            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId)
                {
                    return i;
                }
            }

            return -1;
        }

        static DateTime ReadDate(string prompt, DateTime? defaultValue = null)
        {
            while (true)
            {
                Console.Write(defaultValue.HasValue
                    ? $"{prompt} [{defaultValue.Value:dd.MM.yyyy}]: "
                    : prompt);
                string input = Normalize(Console.ReadLine());

                if (defaultValue.HasValue && input.Length == 0)
                {
                    return defaultValue.Value;
                }

                if (DateTime.TryParseExact(
                        input,
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsed))
                {
                    return parsed;
                }

                Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр (наприклад, 28.10.2026).");
            }
        }

        static void AddMedicineFlow(
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            ref int count,
            ref int nextId,
            int capacity,
            int[] dirFormIds,
            string[] dirFormNames,
            bool[] dirFormActive,
            int dirFormCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "додавання лікарського засобу"))
            {
                return;
            }

            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто Capacity). Новий запис додати неможливо.");
                return;
            }

            if (CountActiveForms(dirFormActive, dirFormCount) == 0)
            {
                Console.WriteLine("У довіднику немає активних форм випуску. Спочатку додайте форму випуску в пункті меню 17.");
                return;
            }

            string name = ReadValidatedName("Введіть назву препарату: ", 2, 60);
            string manufacturer = ReadValidatedName("Введіть виробника: ", 2, 40);
            int formId = SelectActiveFormId(dirFormIds, dirFormNames, dirFormActive, dirFormCount);
            int quantity = ReadInt("Введіть кількість на складі: ", 0, 100000);
            double price = ReadDouble("Введіть ціну (грн): ", 0.0, 1000000.0);
            int shelfLife = ReadInt("Введіть термін придатності (днів): ", 0, 3650);
            bool prescription = ReadBool("Чи за рецептом (так/ні): ");
            DateTime createdDate = ReadDate("Введіть дату обліку (дд.мм.рррр) [Enter — сьогодні]: ", DateTime.Today);

            ids[count] = nextId;
            names[count] = name;
            manufacturers[count] = manufacturer;
            formIds[count] = formId;
            quantities[count] = quantity;
            prices[count] = price;
            shelfLifeDays[count] = shelfLife;
            isPrescription[count] = prescription;
            createdDates[count] = createdDate;

            count++;
            nextId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано лікарський засіб №{ids[count - 1]}. Усього записів: {count}.");
        }

        static void PrintMedicinesTable(
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            int count,
            int[] dirFormIds,
            string[] dirFormNames,
            int dirFormCount,
            string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Реєстр лікарських засобів ===");
            if (ids == null || count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintMedicinesHeader();

            for (int i = 0; i < count; i++)
            {
                string formName = GetFormNameById(dirFormIds, dirFormNames, dirFormCount, formIds[i]);
                PrintMedicineRow(
                    ids[i], names[i], manufacturers[i], formName,
                    quantities[i], prices[i], shelfLifeDays[i], isPrescription[i], createdDates[i]
                );
            }

            Console.WriteLine(new string('-', 105));
            int expiringCount = CountExpiringWithinDays(shelfLifeDays, count, 30);
            Console.WriteLine($"Записів: {count}. Ліків із терміном придатності до 30 днів: {expiringCount}.");
        }

        static int CountExpiringWithinDays(int[] shelfLifeDays, int count, int maxDays)
        {
            if (shelfLifeDays == null || count <= 0)
            {
                return 0;
            }

            int result = 0;
            for (int i = 0; i < count; i++)
            {
                if (shelfLifeDays[i] >= 0 && shelfLifeDays[i] <= maxDays)
                {
                    result++;
                }
            }

            return result;
        }

        static void SeedMedicines(
            int[] ids,
            string[] names,
            string[] manufacturers,
            int[] formIds,
            int[] quantities,
            double[] prices,
            int[] shelfLifeDays,
            bool[] isPrescription,
            DateTime[] createdDates,
            ref int count,
            ref int nextId,
            int capacity,
            int[] dirFormIds,
            string[] dirFormNames,
            bool[] dirFormActive,
            ref int dirFormCount,
            ref int dirFormNextId,
            int dirFormCapacity,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "заповнення тестовими даними"))
            {
                return;
            }

            string[] initialForms = { "Таблетки", "Капсули", "Сироп", "Краплі", "Мазь" };
            int addedForms = 0;
            for (int i = 0; i < initialForms.Length && dirFormCount < dirFormCapacity; i++)
            {
                string normForm = Normalize(initialForms[i]);
                if (!IsFormNameDuplicate(dirFormNames, dirFormCount, normForm))
                {
                    dirFormIds[dirFormCount] = dirFormNextId++;
                    dirFormNames[dirFormCount] = normForm;
                    dirFormActive[dirFormCount] = true;
                    dirFormCount++;
                    addedForms++;
                }
            }

            int tabletId = dirFormCount >= 1 ? dirFormIds[0] : 1;
            int capsuleId = dirFormCount >= 2 ? dirFormIds[1] : tabletId;
            int syrupId = dirFormCount >= 3 ? dirFormIds[2] : tabletId;
            int dropsId = dirFormCount >= 4 ? dirFormIds[3] : tabletId;

            string[] sampleNames = { "Парацетамол", "Ібупрофен", "Но-шпа", "Активоване вугілля", "Амоксицилін", "Корвалол" };
            string[] sampleManufacturers = { "Дарниця", "Фармак", "Sanofi", "Лубнифарм", "Артеріум", "Фармак" };
            int[] sampleFormIds = { tabletId, tabletId, tabletId, capsuleId, syrupId, dropsId };
            int[] sampleQuantities = { 50, 35, 20, 120, 15, 40 };
            double[] samplePrices = { 45.50, 92.00, 148.30, 24.00, 185.00, 63.40 };
            int[] sampleShelfLife = { 18, 180, 365, 730, 12, 25 };
            bool[] sampleRx = { false, false, false, false, true, false };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 10, 15),
                new DateTime(2026, 10, 18),
                new DateTime(2026, 10, 20),
                new DateTime(2026, 10, 22),
                new DateTime(2026, 10, 25),
                new DateTime(2026, 10, 28)
            };

            int added = 0;
            for (int i = 0; i < sampleNames.Length; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine("Сховище досягло максимальної місткості (Capacity).");
                    break;
                }

                ids[count] = nextId;
                names[count] = Normalize(sampleNames[i]);
                manufacturers[count] = Normalize(sampleManufacturers[i]);
                formIds[count] = sampleFormIds[i];
                quantities[count] = sampleQuantities[i];
                prices[count] = samplePrices[i];
                shelfLifeDays[count] = sampleShelfLife[i];
                isPrescription[count] = sampleRx[i];
                createdDates[count] = sampleDates[i];

                count++;
                nextId++;
                added++;
            }

            if (addedForms > 0 || added > 0)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine($"Додано позицій у довідник: {addedForms}. Додано тестових записів: {added}. Усього записів: {count}.");
        }

        static bool MatchesSearchQuery(string? fieldValue, string query, bool startsWithOnly)
        {
            string normalizedField = Normalize(fieldValue);
            if (normalizedField.Length == 0 || query.Length == 0)
            {
                return false;
            }

            if (startsWithOnly)
            {
                return normalizedField.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return normalizedField.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchMedicinesByName(
            int[] ids, string[] names, string[] manufacturers, int[] formIds,
            int[] quantities, double[] prices, int[] shelfLifeDays, bool[] isPrescription, DateTime[] createdDates,
            int count,
            int[] dirFormIds, string[] dirFormNames, int dirFormCount,
            string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Пошук ліків за текстовими полями ===");
            if (count <= 0)
            {
                Console.WriteLine("Сховище лікарських засобів порожнє.");
                return;
            }

            Console.WriteLine("Оберіть режим пошуку:");
            Console.WriteLine("  1 — будь-де в рядку");
            Console.WriteLine("  2 — лише з початку значення");
            int modeChoice = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            bool startsWithOnly = (modeChoice == 2);

            Console.Write("Введіть пошуковий запит (назва, виробник або форма випуску): ");
            string query = Normalize(Console.ReadLine());

            if (query.Length == 0)
            {
                Console.WriteLine("Помилка: рядок пошуку не може бути порожнім.");
                return;
            }

            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                string formName = GetFormNameById(dirFormIds, dirFormNames, dirFormCount, formIds[i]);

                bool matchName = MatchesSearchQuery(names[i], query, startsWithOnly);
                bool matchManufacturer = MatchesSearchQuery(manufacturers[i], query, startsWithOnly);
                bool matchForm = MatchesSearchQuery(formName, query, startsWithOnly);

                if (matchName || matchManufacturer || matchForm)
                {
                    string matchedFields = string.Empty;
                    if (matchName)
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : string.Empty) + "назва";
                    }
                    if (matchManufacturer)
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : string.Empty) + "виробник";
                    }
                    if (matchForm)
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : string.Empty) + "форма випуску";
                    }

                    Console.WriteLine($"Збіг у полі: [{matchedFields}]");
                    PrintMedicinesHeader();
                    PrintMedicineRow(
                        ids[i], names[i], manufacturers[i], formName,
                        quantities[i], prices[i], shelfLifeDays[i], isPrescription[i], createdDates[i]
                    );
                    Console.WriteLine();
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void SearchMedicinesByPriceRange(
            int[] ids, string[] names, string[] manufacturers, int[] formIds,
            int[] quantities, double[] prices, int[] shelfLifeDays, bool[] isPrescription, DateTime[] createdDates,
            int count,
            int[] dirFormIds, string[] dirFormNames, int dirFormCount,
            string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Пошук ліків за діапазоном ціни ===");
            if (count <= 0)
            {
                Console.WriteLine("Сховище лікарських засобів порожнє.");
                return;
            }

            double from = ReadDouble("Введіть нижню межу ціни (від): ", 0.0, 1000000.0);
            double to = ReadDouble("Введіть верхню межу ціни (до): ", 0.0, 1000000.0);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int foundCount = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (!headerPrinted)
                    {
                        PrintMedicinesHeader();
                        headerPrinted = true;
                    }

                    string formName = GetFormNameById(dirFormIds, dirFormNames, dirFormCount, formIds[i]);
                    PrintMedicineRow(
                        ids[i], names[i], manufacturers[i], formName,
                        quantities[i], prices[i], shelfLifeDays[i], isPrescription[i], createdDates[i]
                    );
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"Записів у діапазоні цін від {from:F2} до {to:F2} грн не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 105));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static int ReadOptionalIntWithDefault(string prompt, int currentValue, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                {
                    return currentValue;
                }

                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) ||
                    value < min || value > max)
                {
                    Console.WriteLine($"Помилка: введіть ціле число від {min} до {max} або натисніть Enter.");
                    continue;
                }

                return value;
            }
        }

        static double ReadOptionalDoubleWithDefault(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:F2}]: ");
                string input = Normalize(Console.ReadLine()).Replace(',', '.');

                if (input.Length == 0)
                {
                    return currentValue;
                }

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value) || value < min || value > max)
                {
                    Console.WriteLine($"Помилка: введіть число від {min} до {max} або натисніть Enter.");
                    continue;
                }

                return value;
            }
        }

        static bool ReadOptionalBoolWithDefault(string prompt, bool currentValue)
        {
            string currentText = currentValue ? "так" : "ні";
            while (true)
            {
                Console.Write($"{prompt} [{currentText}]: ");
                string input = Normalize(Console.ReadLine()).ToLowerInvariant();

                if (input.Length == 0)
                {
                    return currentValue;
                }

                if (input == "так")
                {
                    return true;
                }

                if (input == "ні")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так», «ні» або натисніть Enter.");
            }
        }

        static void EditMedicineFlow(
            int[] ids, string[] names, string[] manufacturers, int[] formIds,
            int[] quantities, double[] prices, int[] shelfLifeDays, bool[] isPrescription, DateTime[] createdDates,
            int count,
            int[] dirFormIds, string[] dirFormNames, bool[] dirFormActive, int dirFormCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "зміна лікарського засобу"))
            {
                return;
            }

            Console.WriteLine("=== Зміна лікарського засобу ===");
            if (count <= 0)
            {
                Console.WriteLine("Сховище лікарських засобів порожнє.");
                return;
            }

            int targetId = ReadInt("Введіть код запису для зміни: ", 1, int.MaxValue);
            int index = FindMedicineIndexById(ids, count, targetId);

            if (index == -1)
            {
                Console.WriteLine($"Запису з кодом №{targetId} не знайдено.");
                return;
            }

            Console.WriteLine($"Редагування запису №{ids[index]} (порожній Enter залишає поточне значення):");

            names[index] = ReadOptionalValidatedNameWithDefault("Назва", names[index], 2, 60);
            manufacturers[index] = ReadOptionalValidatedNameWithDefault("Виробник", manufacturers[index], 2, 40);

            if (CountActiveForms(dirFormActive, dirFormCount) > 0)
            {
                formIds[index] = SelectActiveFormId(dirFormIds, dirFormNames, dirFormActive, dirFormCount, formIds[index]);
            }

            quantities[index] = ReadOptionalIntWithDefault("Кількість на складі", quantities[index], 0, 100000);
            prices[index] = ReadOptionalDoubleWithDefault("Ціна (грн)", prices[index], 0.0, 1000000.0);
            shelfLifeDays[index] = ReadOptionalIntWithDefault("Термін придатності (днів)", shelfLifeDays[index], 0, 3650);
            isPrescription[index] = ReadOptionalBoolWithDefault("Чи за рецептом (так/ні)", isPrescription[index]);
            DateTime currentDate = createdDates[index] == default ? DateTime.Today : createdDates[index];
            createdDates[index] = ReadDate("Дата обліку (дд.мм.рррр)", currentDate);

            hasUnsavedChanges = true;
            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        static void DeleteMedicineFlow(
            int[] ids, string[] names, string[] manufacturers, int[] formIds,
            int[] quantities, double[] prices, int[] shelfLifeDays, bool[] isPrescription, DateTime[] createdDates,
            ref int count,
            int[] dirFormIds, string[] dirFormNames, int dirFormCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "видалення лікарського засобу"))
            {
                return;
            }

            Console.WriteLine("=== Видалення лікарського засобу ===");
            if (count <= 0)
            {
                Console.WriteLine("Сховище лікарських засобів порожнє — видаляти нічого.");
                return;
            }

            int targetId = ReadInt("Введіть код запису для видалення: ", 1, int.MaxValue);
            int index = FindMedicineIndexById(ids, count, targetId);

            if (index == -1)
            {
                Console.WriteLine($"Запису з кодом №{targetId} не знайдено.");
                return;
            }

            Console.Write($"Справді видалити запис №{ids[index]} («{names[index]}»)? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLowerInvariant();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                names[i] = names[i + 1];
                manufacturers[i] = manufacturers[i + 1];
                formIds[i] = formIds[i + 1];
                quantities[i] = quantities[i + 1];
                prices[i] = prices[i + 1];
                shelfLifeDays[i] = shelfLifeDays[i + 1];
                isPrescription[i] = isPrescription[i + 1];
                createdDates[i] = createdDates[i + 1];
            }

            count--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Запис №{targetId} видалено. Залишилось записів: {count}.");
        }

        static void CalculateMedicinesSummary(
            int[] ids,
            double[] prices,
            int[] shelfLifeDays,
            int count,
            out int totalCount,
            out int expiringIn30DaysCount,
            out double minPrice,
            out int minPriceId,
            out double maxPrice,
            out int maxPriceId,
            out double averagePrice)
        {
            totalCount = 0;
            expiringIn30DaysCount = 0;
            minPrice = 0;
            minPriceId = -1;
            maxPrice = 0;
            maxPriceId = -1;
            averagePrice = 0;

            if (ids == null || prices == null || shelfLifeDays == null || count <= 0)
            {
                return;
            }

            totalCount = count;
            double sum = 0;

            minPrice = prices[0];
            minPriceId = ids[0];
            maxPrice = prices[0];
            maxPriceId = ids[0];

            for (int i = 0; i < count; i++)
            {
                sum += prices[i];

                if (shelfLifeDays[i] >= 0 && shelfLifeDays[i] <= 30)
                {
                    expiringIn30DaysCount++;
                }

                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minPriceId = ids[i];
                }

                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxPriceId = ids[i];
                }
            }

            averagePrice = sum / count;
        }

        static void ShowMedicinesSummaryFlow(int[] ids, double[] prices, int[] shelfLifeDays, int count, string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Підсумки по лікарських засобах ===");
            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє — підсумки обчислити неможливо.");
                return;
            }

            CalculateMedicinesSummary(
                ids, prices, shelfLifeDays, count,
                out int totalCount,
                out int expiringCount,
                out double minPrice,
                out int minPriceId,
                out double maxPrice,
                out int maxPriceId,
                out double averagePrice
            );

            Console.WriteLine($"Кількість записів: {totalCount}");
            Console.WriteLine($"Ліків, у яких термін придатності спливає за 30 днів: {expiringCount}");
            Console.WriteLine($"Найменша ціна: {minPrice:F2} грн (запис №{minPriceId})");
            Console.WriteLine($"Найбільша ціна: {maxPrice:F2} грн (запис №{maxPriceId})");
            Console.WriteLine($"Середня ціна: {averagePrice:F2} грн");
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine()).ToLowerInvariant();

                if (input == "так")
                {
                    return true;
                }

                if (input == "ні")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void AddItemFlow(double[] values, ref int count, int capacity, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "додавання значення в масив"))
            {
                return;
            }

            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто Capacity). Новий запис додати неможливо.");
                return;
            }

            double newValue = ReadDouble("Введіть значення: ", 0.0, 1000000.0);
            bool added = AddValue(values, ref count, newValue, capacity);

            if (added)
            {
                hasUnsavedChanges = true;
                Console.WriteLine($"Додано позицію №{count}. Поточна кількість елементів: {count}.");
            }
        }

        static bool AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (values == null || count < 0 || count >= capacity || values.Length < capacity)
            {
                Console.WriteLine("Помилка: неможливо додати значення.");
                return false;
            }

            values[count] = newValue;
            count++;
            return true;
        }

        static void PrintValuesTable(double[] values, int count, string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Список значень ===");
            if (values == null || count <= 0)
            {
                Console.WriteLine("Масив порожній. Елементів для виведення немає.");
                return;
            }

            Console.WriteLine($"{"№",5} {"Значення",16}");
            Console.WriteLine("---------------------");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5} {values[i],16:F2}");
            }
            Console.WriteLine("---------------------");
            Console.WriteLine($"Усього елементів: {count}");
        }

        static void ShowStatisticsFlow(double[] values, int count, string currentRole)
        {
            if (!RequireAuthenticated(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Статистика значень ===");
            if (values == null || count <= 0)
            {
                Console.WriteLine("Набір даних порожній — статистику не сформовано.");
                return;
            }

            FindMaxValue(values, count, out double maxVal, out int maxNum);
            CalculateStats(values, count, out double sum, out double avg);

            Console.WriteLine($"Кількість елементів: {count}");
            Console.WriteLine($"Найбільше значення: {maxVal:F2} (позиція №{maxNum})");
            Console.WriteLine($"Сума: {sum:F2}");
            Console.WriteLine($"Середнє арифметичне: {avg:F2}");
        }

        static void FindMaxValue(double[] values, int count, out double maxValue, out int maxNumber)
        {
            if (values == null || count <= 0)
            {
                maxValue = 0;
                maxNumber = -1;
                return;
            }

            maxValue = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        static void CalculateStats(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static double CalculateBatchCost(int quantity, double unitPrice)
        {
            return quantity * unitPrice;
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value))
                {
                    Console.WriteLine("Помилка: введіть коректне ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine()).Replace(',', '.');

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне дійсне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static void RunPriceTabulation(string currentRole)
        {
            if (!RequireAdmin(currentRole, "табулювання вартості"))
            {
                return;
            }

            Console.WriteLine("=== Табулювання вартості за кількістю упаковок ===");
            double unitPrice = 120.0;
            Console.WriteLine($"Базова ціна 1 упаковки: {unitPrice:F2} грн.");
            Console.WriteLine();

            double from = ReadDouble("Введіть початкову кількість упаковок: ", 0.0, 100000.0);
            double to = ReadDouble("Введіть кінцеву кількість упаковок: ", from, 100000.0);
            double step = ReadDouble("Введіть крок зміни кількості: ", 0.01, 10000.0);

            Console.WriteLine();
            PrintPriceTabulation(from, to, step, unitPrice);

            int sampleQty = ReadInt("Введіть цілу кількість упаковок для прикладу розрахунку партії: ", 1, 100000);
            double batchCost = CalculateBatchCost(sampleQty, unitPrice);
            Console.WriteLine($"Вартість партії ({sampleQty} шт. по {unitPrice:F2} грн): {batchCost:F2} грн.");
        }

        static void PrintPriceTabulation(double from, double to, double step, double unitPrice)
        {
            if (step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути додатним числом.");
                return;
            }

            if (from > to)
            {
                Console.WriteLine("Помилка: початкове значення не може перевищувати кінцеве.");
                return;
            }

            Console.WriteLine($"{"Кількість",10} {"Ціна од., грн",16} {"Сума, грн",14}");
            Console.WriteLine("------------------------------------------");

            for (double qty = from; qty <= to + 1e-9; qty += step)
            {
                double total = qty * unitPrice;
                Console.WriteLine($"{qty,10:F2} {unitPrice,16:F2} {total,14:F2}");
            }
        }

        static void RunSalesTable(string currentRole)
        {
            if (!RequireAdmin(currentRole, "таблиця продажів/видач"))
            {
                return;
            }

            Console.WriteLine("=== Таблиця продажів/видач ===");
            int rows = ReadInt("Введіть кількість рядків: ", 1, 100);
            int cols = ReadInt("Введіть кількість стовпців: ", 1, 20);

            Console.WriteLine();
            PrintSalesTable(rows, cols);
        }

        static void PrintSalesTable(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків і стовпців має бути додатною.");
                return;
            }

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Рядок",10}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"Зміна {col}",10}");
            }
            Console.WriteLine($"{"Разом",10}");

            int lineWidth = 10 * (cols + 2);
            Console.WriteLine(new string('-', lineWidth));

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{$"День {row}",10}");

                for (int col = 1; col <= cols; col++)
                {
                    int value = row * 5 + col * 3;
                    rowTotal += value;
                    colTotals[col - 1] += value;
                    Console.Write($"{value,10}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.WriteLine(new string('-', lineWidth));
            Console.Write($"{"Разом",10}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],10}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}
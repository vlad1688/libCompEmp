using libCompEmp;

namespace CEConsole;

public static class Menu
{
    private static Repository _repo = null!;
    private static CEFactory _factory = null!;

    public static void Run(ApplicationContext context, Repository repo, CEFactory factory)
    {
        _repo = repo;
        _factory = factory;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Главное меню ---");
            Console.WriteLine("1. Компании");
            Console.WriteLine("2. Сотрудники");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистить все данные");
            Console.WriteLine("0. Выход");

            var choice = ConsoleInput.ReadLine("Выберите пункт: ").Trim();

            switch (choice)
            {
                case "1": CompanyMenu(); break;
                case "2": EmployeeMenu(); break;
                case "3": ViewData(); break;
                case "4": ClearAll(); break;
                case "0": return;
                default:
                    Console.Clear();
                    Console.WriteLine("Неизвестный пункт меню. Нажмите любую клавишу для возврата...");
                    Console.ReadKey(true);
                    break;
            }
        }
    }

    private static void CompanyMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Компании ---");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать все");
            Console.WriteLine("3. Найти по ID");
            Console.WriteLine("4. Обновить");
            Console.WriteLine("5. Удалить");
            Console.WriteLine("0. Назад");

            var choice = ConsoleInput.ReadLine("Выберите пункт: ").Trim();

            switch (choice)
            {
                case "1": AddCompany(); break;
                case "2": ShowAllCompanies(); break;
                case "3": FindCompany(); break;
                case "4": UpdateCompany(); break;
                case "5": RemoveCompany(); break;
                case "0": return;
                default:
                    Console.Clear();
                    Console.WriteLine("Неизвестный пункт. Нажмите любую клавишу для возврата...");
                    Console.ReadKey(true);
                    break;
            }
        }
    }

    private static void EmployeeMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- Сотрудники ---");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать всех сотрудников компании");
            Console.WriteLine("3. Найти сотрудника по ID");
            Console.WriteLine("4. Обновить");
            Console.WriteLine("5. Удалить");
            Console.WriteLine("0. Назад");

            var choice = ConsoleInput.ReadLine("Выберите пункт: ").Trim();

            switch (choice)
            {
                case "1": AddEmployee(); break;
                case "2": ListEmployees(); break;
                case "3": FindEmployee(); break;
                case "4": UpdateEmployee(); break;
                case "5": RemoveEmployee(); break;
                case "0": return;
                default:
                    Console.Clear();
                    Console.WriteLine("Неизвестный пункт. Нажмите любую клавишу для возврата...");
                    Console.ReadKey(true);
                    break;
            }
        }
    }

    private static void ViewData()
    {
        Console.Clear();
        Console.WriteLine("--- Все компании и сотрудники ---");
        foreach (var c in _repo.GetCompanies())
        {
            ViewUtils.PrintCompany(c);
            ViewUtils.PrintEmployees(_repo.GetEmployees(c));
        }
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void ClearAll()
    {
        Console.Clear();
        if (!ConsoleInput.Confirm("Удалить все данные?"))
        {
            Console.WriteLine("Отменено.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        foreach (var c in _repo.GetCompanies().ToList())
            _repo.RemoveCompany(c);

        Console.WriteLine("Все данные очищены.");
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    // --- Компании: операции ---

    private static void AddCompany()
    {
        Console.Clear();
        var name = ConsoleInput.ReadLine("Название компании: ").Trim();
        try
        {
            var c = _repo.AddCompany(name);
            if (c is null)
            {
                Console.WriteLine("Не удалось создать компанию (фабрика не зарегистрирована?).");
            }
            else
            {
                Console.WriteLine($"Создана: [{c.Id}] {c.Name}");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void ShowAllCompanies()
    {
        Console.Clear();
        var list = _repo.GetCompanies().ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Нет компаний.");
        }
        else
        {
            foreach (var c in list)
                ViewUtils.PrintCompany(c);
        }
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void FindCompany()
    {
        Console.Clear();
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id is null)
        {
            Console.WriteLine("Некорректный ID.");
        }
        else
        {
            var c = _repo.GetCompany(id.Value);
            if (c is null)
            {
                Console.WriteLine("Компания не найдена.");
            }
            else
            {
                ViewUtils.PrintCompany(c);
            }
        }
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void UpdateCompany()
    {
        Console.Clear();
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id is null)
        {
            Console.WriteLine("Некорректный ID.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }
        var existing = _repo.GetCompany(id.Value);
        if (existing is null)
        {
            Console.WriteLine("Компания не найдена.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        Console.WriteLine($"Текущее название: {existing.Name}");
        var newName = ConsoleInput.ReadLine("Новое название: ").Trim();
        var updated = new Company(newName, existing.Id);
        try
        {
            var result = _repo.UpdateCompany(updated);
            if (result is null)
            {
                Console.WriteLine("Не удалось обновить.");
            }
            else
            {
                Console.WriteLine($"Обновлено: [{result.Id}] {result.Name}");
            }
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentNullException)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void RemoveCompany()
    {
        Console.Clear();
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id is null)
        {
            Console.WriteLine("Некорректный ID.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }
        var c = _repo.GetCompany(id.Value);
        if (c is null)
        {
            Console.WriteLine("Компания не найдена.");
            Console.WriteLine("Нажми любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        _repo.RemoveCompany(c);
        Console.WriteLine("Компания удалена.");
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    // --- Сотрудники: операции ---

    private static void AddEmployee()
    {
        Console.Clear();
        var name = ConsoleInput.ReadLine("Имя сотрудника: ").Trim();
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        if (companyId is null)
        {
            Console.WriteLine("Некорректный ID компании.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        try
        {
            var e = _repo.AddEmployee(name, companyId.Value);
            if (e is null)
            {
                Console.WriteLine("Не удалось создать сотрудника (компания не найдена или имя некорректно).");
            }
            else
            {
                Console.WriteLine($"Создан: [{e.Id}] {e.Name} (company {e.CompanyId})");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void ListEmployees()
    {
        Console.Clear();
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        if (companyId is null)
        {
            Console.WriteLine("Некорректный ID.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }
        var c = _repo.GetCompany(companyId.Value);
        if (c is null)
        {
            Console.WriteLine("Компания не найдена.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        var list = _repo.GetEmployees(c).ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Нет сотрудников.");
        }
        else
        {
            foreach (var e in list)
                ViewUtils.PrintEmployee(e);
        }
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void FindEmployee()
    {
        Console.Clear();
        var empId = ConsoleInput.ReadInt("ID сотрудника: ");
        var compId = ConsoleInput.ReadInt("ID компании: ");
        if (empId is null || compId is null)
        {
            Console.WriteLine("Некорректные ID.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        var e = _repo.GetEmployee(empId.Value, compId.Value);
        if (e is null)
        {
            Console.WriteLine("Сотрудник не найден.");
        }
        else
        {
            ViewUtils.PrintEmployee(e);
        }
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void UpdateEmployee()
    {
        Console.Clear();
        var compId = ConsoleInput.ReadInt("ID компании: ");
        if (compId is null)
        {
            Console.WriteLine("Некорректный ID компании.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }
        var c = _repo.GetCompany(compId.Value);
        if (c is null)
        {
            Console.WriteLine("Компания не найдена.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        var empId = ConsoleInput.ReadInt("ID сотрудника: ");
        if (empId is null)
        {
            Console.WriteLine("Некорректный ID сотрудника.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }
        var existing = _repo.GetEmployee(empId.Value, c.Id);
        if (existing is null)
        {
            Console.WriteLine("Сотрудник не найден.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        Console.WriteLine($"Текущее имя: {existing.Name}");
        var newName = ConsoleInput.ReadLine("Новое имя: ").Trim();
        var updated = new Employee(newName, existing.Id, c);
        try
        {
            var result = _repo.UpdateEmployee(updated, c);
            if (result is null)
            {
                Console.WriteLine("Не удалось обновить.");
            }
            else
            {
                Console.WriteLine($"Обновлено: [{result.Id}] {result.Name}");
            }
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentNullException)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }

    private static void RemoveEmployee()
    {
        Console.Clear();
        var compId = ConsoleInput.ReadInt("ID компании: ");
        if (compId is null)
        {
            Console.WriteLine("Некорректный ID компании.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }
        var c = _repo.GetCompany(compId.Value);
        if (c is null)
        {
            Console.WriteLine("Компания не найдена.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        var empId = ConsoleInput.ReadInt("ID сотрудника: ");
        if (empId is null)
        {
            Console.WriteLine("Некорректный ID сотрудника.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
       }
        var e = _repo.GetEmployee(empId.Value, c.Id);
        if (e is null)
        {
            Console.WriteLine("Сотрудник не найден.");
            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey(true);
            return;
        }

        _repo.RemoveEmployee(e, c);
        Console.WriteLine("Сотрудник удалён.");
        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey(true);
    }
}

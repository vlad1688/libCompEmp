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
            Console.WriteLine();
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
                default: ViewUtils.Error("Неизвестный пункт меню."); break;
            }
        }
    }

    private static void CompanyMenu()
    {
        while (true)
        {
            Console.WriteLine();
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
                case "2": ViewUtils.PrintCompanies(_repo.GetCompanies()); break;
                case "3": FindCompany(); break;
                case "4": UpdateCompany(); break;
                case "5": RemoveCompany(); break;
                case "0": return;
                default: ViewUtils.Error("Неизвестный пункт."); break;
            }
        }
    }

    private static void EmployeeMenu()
    {
        while (true)
        {
            Console.WriteLine();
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
                default: ViewUtils.Error("Неизвестный пункт."); break;
            }
        }
    }

    private static void ViewData()
    {
        Console.WriteLine();
        Console.WriteLine("--- Все компании и сотрудники ---");
        foreach (var c in _repo.GetCompanies())
        {
            ViewUtils.PrintCompany(c);
            ViewUtils.PrintEmployees(_repo.GetEmployees(c));
        }
    }

    private static void ClearAll()
    {
        if (!ConsoleInput.Confirm("Удалить все данные?"))
        {
            Console.WriteLine("Отменено.");
            return;
        }

        foreach (var c in _repo.GetCompanies().ToList())
            _repo.RemoveCompany(c);

        Console.WriteLine("Все данные очищены.");
    }

    private static void AddCompany()
    {
        var name = ConsoleInput.ReadLine("Название компании: ").Trim();
        try
        {
            var c = _repo.AddCompany(name);
            if (c is null)
            {
                ViewUtils.Error("Не удалось создать компанию (фабрика не зарегистрирована?).");
                return;
            }
            Console.WriteLine($"Создана: [{c.Id}] {c.Name}");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.Error(ex.Message);
        }
    }

    private static void FindCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id is null) { ViewUtils.Error("Некорректный ID."); return; }
        var c = _repo.GetCompany(id.Value);
        if (c is null) { ViewUtils.Error("Компания не найдена."); return; }
        ViewUtils.PrintCompany(c);
    }

    private static void UpdateCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id is null) { ViewUtils.Error("Некорректный ID."); return; }
        var existing = _repo.GetCompany(id.Value);
        if (existing is null) { ViewUtils.Error("Компания не найдена."); return; }

        var newName = ConsoleInput.ReadLine("Новое название: ").Trim();
        var updated = new Company(newName, existing.Id);
        try
        {
            var result = _repo.UpdateCompany(updated);
            if (result is null) { ViewUtils.Error("Не удалось обновить."); return; }
            Console.WriteLine($"Обновлено: [{result.Id}] {result.Name}");
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentNullException)
        {
            ViewUtils.Error(ex.Message);
        }
    }

    private static void RemoveCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id is null) { ViewUtils.Error("Некорректный ID."); return; }
        var c = _repo.GetCompany(id.Value);
        if (c is null) { ViewUtils.Error("Компания не найдена."); return; }

        _repo.RemoveCompany(c);
        Console.WriteLine("Компания удалена.");
    }

    private static void AddEmployee()
    {
        var name = ConsoleInput.ReadLine("Имя сотрудника: ").Trim();
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        if (companyId is null) { ViewUtils.Error("Некорректный ID компании."); return; }

        try
        {
            var e = _repo.AddEmployee(name, companyId.Value);
            if (e is null)
            {
                ViewUtils.Error("Не удалось создать сотрудника (компания не найдена или имя некорректно).");
                return;
            }
            Console.WriteLine($"Создан: [{e.Id}] {e.Name} (company {e.CompanyId})");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.Error(ex.Message);
        }
    }

    private static void ListEmployees()
    {
        var companyId = ConsoleInput.ReadInt("ID компании: ");
        if (companyId is null) { ViewUtils.Error("Некорректный ID."); return; }
        var c = _repo.GetCompany(companyId.Value);
        if (c is null) { ViewUtils.Error("Компания не найдена."); return; }
        ViewUtils.PrintEmployees(_repo.GetEmployees(c));
    }

    private static void FindEmployee()
    {
        var empId = ConsoleInput.ReadInt("ID сотрудника: ");
        var compId = ConsoleInput.ReadInt("ID компании: ");
        if (empId is null || compId is null) { ViewUtils.Error("Некорректные ID."); return; }

        var e = _repo.GetEmployee(empId.Value, compId.Value);
        if (e is null) { ViewUtils.Error("Сотрудник не найден."); return; }
        ViewUtils.PrintEmployee(e);
    }

    private static void UpdateEmployee()
    {
        var compId = ConsoleInput.ReadInt("ID компании: ");
        if (compId is null) { ViewUtils.Error("Некорректный ID компании."); return; }
        var c = _repo.GetCompany(compId.Value);
        if (c is null) { ViewUtils.Error("Компания не найдена."); return; }

        var empId = ConsoleInput.ReadInt("ID сотрудника: ");
        if (empId is null) { ViewUtils.Error("Некорректный ID сотрудника."); return; }
        var existing = _repo.GetEmployee(empId.Value, c.Id);
        if (existing is null) { ViewUtils.Error("Сотрудник не найден."); return; }

        var newName = ConsoleInput.ReadLine("Новое имя: ").Trim();
        var updated = new Employee(newName, existing.Id, c);
        try
        {
            var result = _repo.UpdateEmployee(updated, c);
            if (result is null) { ViewUtils.Error("Не удалось обновить."); return; }
            Console.WriteLine($"Обновлено: [{result.Id}] {result.Name}");
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentNullException)
        {
            ViewUtils.Error(ex.Message);
        }
    }

    private static void RemoveEmployee()
    {
        var compId = ConsoleInput.ReadInt("ID компании: ");
        if (compId is null) { ViewUtils.Error("Некорректный ID компании."); return; }
        var c = _repo.GetCompany(compId.Value);
        if (c is null) { ViewUtils.Error("Компания не найдена."); return; }

        var empId = ConsoleInput.ReadInt("ID сотрудника: ");
        if (empId is null) { ViewUtils.Error("Некорректный ID сотрудника."); return; }
        var e = _repo.GetEmployee(empId.Value, c.Id);
        if (e is null) { ViewUtils.Error("Сотрудник не найден."); return; }

        _repo.RemoveEmployee(e, c);
        Console.WriteLine("Сотрудник удалён.");
    }
}

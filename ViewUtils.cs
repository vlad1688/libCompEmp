using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompany(Company c)
    {
        Console.WriteLine($"[{c.Id}] {c.Name}");
    }

    public static void PrintEmployee(Employee e)
    {
        Console.WriteLine($"  - [{e.Id}] {e.Name} (company {e.CompanyId})");
    }

    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        var list = companies.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Нет компаний.");
            return;
        }
        foreach (var c in list)
            PrintCompany(c);
    }

    public static void PrintEmployees(IEnumerable<Employee> employees)
    {
        var list = employees.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Нет сотрудников.");
            return;
        }
        foreach (var e in list)
            PrintEmployee(e);
    }

    public static void Error(string message)
    {
        Console.WriteLine("Ошибка: " + message);
    }
}

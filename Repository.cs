namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context;
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory is null) return null;
        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        ArgumentNullException.ThrowIfNull(companieslist);

        Context.Companies.Clear();
        foreach (var c in companieslist)
            Context.Companies.Add(c);
        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);
        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(company));

        var existing = GetCompany(company.Id);
        if (existing is null) return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null) return;

        foreach (var employee in company.Employees)
            employee.Company = null;
        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToList();
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0) return null;
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory is null) return null;
        if (company is null) return null;
        if (string.IsNullOrWhiteSpace(employeeName)) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory is null) return null;
        var company = GetCompany(companyId);
        if (company is null) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);

        company.Employees.Clear();
        foreach (var e in emplist)
            company.Employees.Add(e);
        return emplist.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null) return null;

        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (company is null) return;
        if (employee is null) return;

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is not null)
        {
            existing.Company = null;
            company.Employees.Remove(existing);
        }
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company is null) return Enumerable.Empty<Employee>();
        return company.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0) return null;

        var company = GetCompany(companyId);
        if (company is null) return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}

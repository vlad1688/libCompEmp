using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test", 1);
        context.Companies.Add(company);

        var result = repo.AddEmployee("Emp", company);
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");

        var result = repo.AddEmployee("Emp", company);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(company.Id, result.CompanyId);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");

        var result = repo.AddEmployee("Emp", company.Id);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(company.Id, result.CompanyId);
    }

    [Fact]
    public void AddEmployees_Multiple_EmployeeIdsUniqueWithinCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");

        var e1 = repo.AddEmployee("A", company);
        var e2 = repo.AddEmployee("B", company);
        var e3 = repo.AddEmployee("C", company);

        Assert.NotNull(e1); Assert.NotNull(e2); Assert.NotNull(e3);
        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
        Assert.Equal(3, e3.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsAllCompanyEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");
        repo.AddEmployee("A", company);
        repo.AddEmployee("B", company);

        var list = repo.GetEmployees(company).ToList();

        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetEmployee_ByIds_ReturnsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("Emp", company);

        var result = repo.GetEmployee(emp.Id, company.Id);

        Assert.NotNull(result);
        Assert.Equal(emp.Id, result.Id);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int empId, int compId)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result = repo.GetEmployee(empId, compId);
        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ChangesName_KeepsId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("Old", company);
        var updated = new Employee("New", emp.Id, company);

        var result = repo.UpdateEmployee(updated, company);

        Assert.NotNull(result);
        Assert.Equal("New", result.Name);
        Assert.Equal(emp.Id, result.Id);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompanyCollection()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("ToDelete", company);

        repo.RemoveEmployee(emp, company);

        Assert.Null(repo.GetEmployee(emp.Id, company.Id));
        Assert.DoesNotContain(emp, company.Employees);
    }
}

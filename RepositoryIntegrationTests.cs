using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullFlow_CompanyAndEmployee_ContextConsistent()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("ACME");
        var emp1 = repo.AddEmployee("Alice", company);
        var emp2 = repo.AddEmployee("Bob", company.Id);
        var allCompanies = repo.GetCompanies().ToList();
        var allEmployees = repo.GetEmployees(company).ToList();

        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Contains(company, context.Companies);

        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
        Assert.Equal(1, emp1.Id);
        Assert.Equal(2, emp2.Id);
        Assert.Equal(company.Id, emp1.CompanyId);
        Assert.Equal(company.Id, emp2.CompanyId);

        Assert.Single(allCompanies);
        Assert.Equal(2, allEmployees.Count);

        var byId = repo.GetEmployee(1, company.Id);
        Assert.Same(byId, company.Employees.First(e => e.Id == 1));
    }

    [Fact]
    public void RemoveCompany_WithEmployees_BreaksLinksAndNullsGetters()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("ToDelete");
        var emp = repo.AddEmployee("Alice", company);

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp.Id, company.Id));
        Assert.Null(emp.Company);
        Assert.DoesNotContain(company, context.Companies);
    }
}

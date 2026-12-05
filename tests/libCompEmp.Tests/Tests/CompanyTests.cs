using Xunit;
using libCompEmp;

namespace libCompEmp.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result = repo.AddCompany("Test");
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithId1()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var result = repo.AddCompany("Test");

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Contains(result, context.Companies);
    }

    [Fact]
    public void AddCompanies_MultipleCompanies_IdsAre123()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c1 = repo.AddCompany("A");
        var c2 = repo.AddCompany("B");
        var c3 = repo.AddCompany("C");

        Assert.NotNull(c1); Assert.NotNull(c2); Assert.NotNull(c3);
        Assert.Equal(1, c1.Id);
        Assert.Equal(2, c2.Id);
        Assert.Equal(3, c3.Id);
    }

    [Fact]
    public void GetCompanies_AfterAdding_ReturnsNonEmptyCollection()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("A");
        repo.AddCompany("B");

        var all = repo.GetCompanies().ToList();

        Assert.NotEmpty(all);
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public void GetCompany_ById_ReturnsSameCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var created = repo.AddCompany("Test");

        var result = repo.GetCompany(created.Id);

        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Test", result.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_InvalidId_ReturnsNull(int id)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result = repo.GetCompany(id);
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesName_KeepsId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Old");
        var updated = new Company("New", company.Id);

        var result = repo.UpdateCompany(updated);

        Assert.NotNull(result);
        Assert.Equal("New", result.Name);
        Assert.Equal(company.Id, result.Id);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("ToDelete");

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.DoesNotContain(company, context.Companies);
    }
}

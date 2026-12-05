using libCompEmp;

namespace CEConsole;

public static class AppContextInitializer
{
    public static (ApplicationContext Context, Repository Repo, CEFactory Factory) Init()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (context, repo, factory);
    }
}

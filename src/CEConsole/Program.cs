using libCompEmp;

namespace CEConsole;

public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            var (context, repo, factory) = AppContextInitializer.Init();
            using (factory)
            using (context)
            {
                Menu.Run(context, repo, factory);
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Необработанная ошибка: " + ex.Message);
            return 1;
        }
    }
}

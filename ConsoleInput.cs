namespace CEConsole;

public static class ConsoleInput
{
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static int? ReadInt(string prompt)
    {
        var raw = ReadLine(prompt);
        if (int.TryParse(raw, out var value))
            return value;
        return null;
    }

    public static bool Confirm(string prompt)
    {
        var raw = ReadLine(prompt + " (y/n): ").Trim().ToLowerInvariant();
        return raw == "y" || raw == "yes";
    }
}

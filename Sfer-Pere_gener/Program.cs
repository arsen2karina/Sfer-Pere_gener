using System;

public class Program
{
    public static void Main(string[] args)
    {
        AppConfig config = ConfigManager.LoadConfig();
        InterfaceManager interfaceManager = new InterfaceManager(config);
        interfaceManager.Run();
    }
}
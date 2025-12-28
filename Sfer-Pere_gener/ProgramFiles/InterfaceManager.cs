// InterfaceManager.cs
using System;

public class InterfaceManager
{
    private readonly AppConfig _config;
    private readonly CommandProcessor _commandProcessor;
    private readonly NumericMenu _numericMenu;

    public InterfaceManager(AppConfig config)
    {
        _config = config;
        _commandProcessor = new CommandProcessor(config);
        _numericMenu = new NumericMenu(config);
    }

    public void Run()
    {
        Console.WriteLine(_config.IsEnglish ? "Type /help for available commands" : "Введите /help для списка команд");

        while (true)
        {
            if (_config.IsNumericInterface)
            {
                _numericMenu.Show();
            }
            else
            {
                ShowCommandInterface();
            }
        }
    }

    private void ShowCommandInterface()
    {
        Console.Write(_config.IsEnglish ? "> " : "> ");
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
            return;

        _commandProcessor.ProcessCommand(input);
    }
}
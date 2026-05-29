using System;
using System.Threading;

namespace SafeGuardBot
{
  // colours, borders, ASCII art etc.
  class ConsoleUI
  {
    //  logo when the app launches
    public static void DisplayLogo()
    {
      Console.ForegroundColor = ConsoleColor.Cyan;
      Console.WriteLine(@"
  ██████  ▄▄▄        █████▒▓█████  ▄████ █    ██  ▄▄▄       ██▀███  ▓█████▄ 
▒██    ▒ ▒████▄    ▓██   ▒ ▓█   ▀ ██▒ ▀█▒██  ▓██▒▒████▄    ▓██ ▒ ██▒▒██▀ ██▌
░ ▓██▄   ▒██  ▀█▄  ▒████ ░ ▒███  ▒██░▄▄▄▓██  ▒██░▒██  ▀█▄  ▓██ ░▄█ ▒░██   █▌
  ▒   ██▒░██▄▄▄▄██ ░▓█▒  ░ ▒▓█  ▄░▓█  ██▓▓█  ░██░░██▄▄▄▄██ ▒██▀▀█▄  ░▓█▄   ▌
▒██████▒▒ ▓█   ▓██▒░▒█░    ░▒████▒░▒▓███▀▒▒█████▓  ▓█   ▓██▒░██▓ ▒██▒░▒████▓ 
▒ ▒▓▒ ▒ ░ ▒▒   ▓▒█░ ▒ ░    ░░ ▒░ ░ ░▒   ▒ ▒▓▒ ▒ ░  ▒▒   ▓▒█░░ ▒▓ ░▒▓░ ▒▒▓  ▒ 
░ ░▒  ░ ░  ▒   ▒▒ ░ ░       ░ ░  ░  ░   ░ ░▒  ░ ░   ▒   ▒▒ ░  ░▒ ░ ▒░ ░ ▒  ▒ 
░  ░  ░    ░   ▒    ░ ░        ░   ░ ░   ░ ░  ░  ░   ░   ▒     ░░   ░  ░ ░  ░ 
      ░        ░  ░            ░  ░      ░       ░       ░  ░   ░        ░     
                                                                       ░       
");
      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine("          [ Cybersecurity Awareness Bot | Protecting South Africans Online ]");
      PrintDivider();
      Console.ResetColor();
    }

    //  divider line
    public static void PrintDivider()
    {
      Console.ForegroundColor = ConsoleColor.DarkCyan;
      Console.WriteLine("  " + new string('=', 72));
      Console.ResetColor();
    }

    //  short divider
    public static void PrintThinDivider()
    {
      Console.ForegroundColor = ConsoleColor.DarkGray;
      Console.WriteLine("  " + new string('-', 72));
      Console.ResetColor();
    }

    //  typing effectl
    public static void TypeWrite(string message, ConsoleColor color = ConsoleColor.White, int delay = 18)
    {
      Console.ForegroundColor = color;
      foreach (char c in message)
      {
        Console.Write(c);
        Thread.Sleep(delay);
      }
      Console.WriteLine();
      Console.ResetColor();
    }

    // Bot speaking 
    public static void BotSay(string message)
    {
      Console.ForegroundColor = ConsoleColor.Green;
      Console.Write("\n  [SafeGuard] ");
      Console.ResetColor();
      TypeWrite(message, ConsoleColor.White);
    }

    // Shows the user input prompt
    public static string GetUserInput(string userName)
    {
      Console.ForegroundColor = ConsoleColor.Yellow;
      Console.Write($"\n  [{userName}] > ");
      Console.ForegroundColor = ConsoleColor.White;
      string input = Console.ReadLine();
      Console.ResetColor();
      return input;
    }

    // Shows a welcome banner with the user's name after they enter it
    public static void ShowWelcomeBanner(string name)
    {
      PrintDivider();
      Console.ForegroundColor = ConsoleColor.Cyan;
      Console.WriteLine($"\n  Welcome, {name}! I'm SafeGuard, your Cybersecurity Awareness Assistant.");
      Console.WriteLine("  I'm here to help you stay safe in the digital world.\n");
      Console.ForegroundColor = ConsoleColor.DarkYellow;
      Console.WriteLine("  You can ask me about:");
      Console.WriteLine("    >> Password safety");
      Console.WriteLine("    >> Phishing scams");
      Console.WriteLine("    >> Safe browsing habits");
      Console.WriteLine("    >> Social engineering");
      Console.WriteLine("    >> Privacy tips");
      Console.ForegroundColor = ConsoleColor.DarkGray;
      Console.WriteLine("\n  Type 'quit' or 'exit' to leave the chat.\n");
      Console.ResetColor();
      PrintDivider();
    }
    public static void ShowError(string msg)
    {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"\n  [!] {msg}");
      Console.ResetColor();
    }
  }
}
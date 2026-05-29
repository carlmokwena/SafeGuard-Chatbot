using System;
using System.Media;
using System.IO;
using System.Threading;

namespace SafeGuardBot
{
  // Main chatbot class 
  class ChatBot
  {
    private ResponseEngine engine = new ResponseEngine();

    // This method kicks everything off
    public void Start()
    {
      Console.Title = "SafeGuard - Cybersecurity Awareness Bot";
      Console.OutputEncoding = System.Text.Encoding.UTF8;

      // Play the voice greeting first and show the ASCII logo
      PlayVoiceGreeting();
      ConsoleUI.DisplayLogo();
      Thread.Sleep(800);

      // Ask for the user's name
      string userName = GetUserName();
      engine.UserName = userName;

      ConsoleUI.ShowWelcomeBanner(userName);

      // Start the main chat loop
      RunChatLoop(userName);
    }

    // Plays the greeting file
    private void PlayVoiceGreeting()
    {
      try
      {
        // Btw File should be in the same folder
        string audioPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

        if (File.Exists(audioPath))
        {
          SoundPlayer player = new SoundPlayer(audioPath);
          player.Play(); // Non-blocking so the console still loads
        }
        else
        {
          // if no file , dont crash
          Console.ForegroundColor = ConsoleColor.DarkYellow;
          Console.WriteLine("  [Note] Voice greeting file not found. Continuing without audio.");
          Console.ResetColor();
        }
      }
      catch (Exception ex)
      {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"  [Audio Error] Could not play greeting: {ex.Message}");
        Console.ResetColor();
      }
    }

    // Asks the user for their name
    private string GetUserName()
    {
      string name = "";

      ConsoleUI.TypeWrite("\n  Before we begin, what's your name?", ConsoleColor.Cyan);

      while (true)
      {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("  >> ");
        Console.ForegroundColor = ConsoleColor.White;
        name = Console.ReadLine();
        Console.ResetColor();

        // Validate 
        if (string.IsNullOrWhiteSpace(name))
        {
          ConsoleUI.ShowError("Please enter your name to continue.");
          continue;
        }

        // check not numbers only
        bool hasLetter = false;
        foreach (char c in name)
        {
          if (char.IsLetter(c))
          {
            hasLetter = true;
            break;
          }
        }

        if (!hasLetter)
        {
          ConsoleUI.ShowError("That doesn't look like a name. Please enter your actual name.");
          continue;
        }

        name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
        break;
      }

      return name;
    }

    // The main loop where the conversation happens
    private void RunChatLoop(string userName)
    {
      ConsoleUI.BotSay($"Hello {userName}! I'm ready to help. What would you like to know about cybersecurity?");

      while (true)
      {
        string userInput = ConsoleUI.GetUserInput(userName);
        string response = engine.GetResponse(userInput);

        //if user wants to exit
        if (response == "EXIT")
        {
          ConsoleUI.PrintDivider();
          ConsoleUI.BotSay($"Stay safe out there, {userName}! Remember - cybersecurity is everyone's responsibility. Goodbye!");
          ConsoleUI.PrintDivider();
          Thread.Sleep(1500);
          break;
        }

        // response
        ConsoleUI.BotSay(response);
        ConsoleUI.PrintThinDivider();
      }
    }
  }
}
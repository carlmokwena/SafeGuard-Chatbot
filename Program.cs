using System;

namespace SafeGuardBot
{
  class Program
  {
    static void Main(string[] args)
    {
      // Start the chatbot - all logic is handled in ChatBot class
      ChatBot bot = new ChatBot();
      bot.Start();
    }
  }
}
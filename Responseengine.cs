using System;
using System.Collections.Generic;

namespace SafeGuardBot
{
  // This class handles all the chatbot responses and keyword matching
  class ResponseEngine
  {
    private Random random = new Random();

    // Stores the user's name so we can personalise responses
    public string UserName { get; set; }

    // Stores the last topic we talked about - used for follow-up questions
    private string lastTopic = "";

    // Multiple responses for phishing so it doesn't feel repetitive
    private List<string> phishingTips = new List<string>()
        {
            "Be careful of emails asking you to click a link and log in. Always go directly to the website instead.",
            "Scammers often pretend to be your bank or SARS. Always double-check the sender's email address.",
            "If an email sounds too urgent or threatening, that's a red flag. Real companies don't pressure you like that.",
            "Never enter your personal details on a website you reached through an email link. Type the address yourself.",
            "Look out for spelling mistakes in emails - phishing messages often have obvious errors."
        };

    private List<string> passwordTips = new List<string>()
        {
            "Use at least 12 characters in your password. Mix uppercase, lowercase, numbers and symbols.",
            "Never use the same password for more than one account. If one gets hacked, the rest stay safe.",
            "Avoid using your name, birthday or phone number in passwords - those are easy to guess.",
            "Consider using a password manager like Bitwarden to keep track of your passwords securely.",
            "Enable two-factor authentication wherever possible - it adds an extra layer of protection."
        };

    private List<string> browsingTips = new List<string>()
        {
            "Always check for the padlock icon and 'https' in the URL before entering any personal information.",
            "Avoid using public Wi-Fi for banking or anything sensitive. If you have to, use a VPN.",
            "Keep your browser updated - updates often patch security vulnerabilities.",
            "Be careful what you download. Only download software from official or trusted sources.",
            "Clear your cookies and browsing data regularly, especially on shared computers."
        };

    // Main method 
    public string GetResponse(string input)
    {
      if (string.IsNullOrWhiteSpace(input))
      {
        return "It looks like you didn't type anything. Go ahead, ask me something!";
      }

      // Convert to lc
      string lowerInput = input.ToLower().Trim();
      if (lowerInput == "quit" || lowerInput == "exit" || lowerInput == "bye")
      {
        return "EXIT";
      }

      //incase follow-up questions about the same topic
      if (lowerInput.Contains("tell me more") || lowerInput.Contains("explain more") ||
          lowerInput.Contains("give me another") || lowerInput.Contains("more tips") ||
          lowerInput.Contains("another tip"))
      {
        return HandleFollowUp();
      }

      // Greeting responses
      if (lowerInput.Contains("hello") || lowerInput.Contains("hi") || lowerInput == "hey")
      {
        return $"Hey {UserName}! Good to hear from you. What cybersecurity topic can I help you with today?";
      }

      if (lowerInput.Contains("how are you"))
      {
        lastTopic = "";
        return "I'm running at full capacity and staying vigilant against cyber threats! How can I help you stay safe today?";
      }

      if (lowerInput.Contains("what is your purpose") || lowerInput.Contains("what do you do") ||
          lowerInput.Contains("your purpose"))
      {
        lastTopic = "";
        return "I'm SafeGuard - a cybersecurity awareness assistant. My job is to educate South Africans about online threats like phishing, unsafe passwords, and social engineering. Ask me anything!";
      }

      if (lowerInput.Contains("what can i ask") || lowerInput.Contains("what can you help") ||
          lowerInput.Contains("topics"))
      {
        lastTopic = "";
        return "You can ask me about: password safety, phishing scams, safe browsing, social engineering, privacy, and general online safety tips. What interests you?";
      }

      // Cybersecurity topics
      if (lowerInput.Contains("password") || lowerInput.Contains("passwords"))
      {
        lastTopic = "password";
        return passwordTips[random.Next(passwordTips.Count)];
      }

      if (lowerInput.Contains("phishing") || lowerInput.Contains("phish") ||
          lowerInput.Contains("scam") || lowerInput.Contains("fake email"))
      {
        lastTopic = "phishing";
        return phishingTips[random.Next(phishingTips.Count)];
      }

      if (lowerInput.Contains("browsing") || lowerInput.Contains("safe browsing") ||
          lowerInput.Contains("internet") || lowerInput.Contains("website"))
      {
        lastTopic = "browsing";
        return browsingTips[random.Next(browsingTips.Count)];
      }

      if (lowerInput.Contains("privacy") || lowerInput.Contains("private"))
      {
        lastTopic = "privacy";
        return "Protecting your privacy online is really important. Review the privacy settings on your social media accounts, avoid sharing personal details publicly, and be mindful of what apps have access to your data.";
      }

      if (lowerInput.Contains("social engineering") || lowerInput.Contains("manipulation"))
      {
        lastTopic = "social engineering";
        return "Social engineering is when someone tricks you into giving up sensitive information by pretending to be trustworthy. Common examples include fake tech support calls and pretexting. Always verify who you're speaking to before sharing anything.";
      }

      if (lowerInput.Contains("malware") || lowerInput.Contains("virus") || lowerInput.Contains("ransomware"))
      {
        lastTopic = "malware";
        return "Malware is malicious software designed to damage or gain unauthorised access to your device. Keep your antivirus updated, don't click suspicious links, and avoid downloading software from unknown sources.";
      }

      if (lowerInput.Contains("two factor") || lowerInput.Contains("2fa") || lowerInput.Contains("authentication"))
      {
        lastTopic = "2fa";
        return "Two-factor authentication (2FA) adds a second step when you log in - usually a code sent to your phone. Even if someone has your password, they still can't get in. Enable it on every account that supports it.";
      }

      if (lowerInput.Contains("vpn"))
      {
        lastTopic = "vpn";
        return "A VPN (Virtual Private Network) encrypts your internet traffic, making it harder for hackers to intercept your data - especially useful on public Wi-Fi. Just make sure you use a reputable VPN provider.";
      }

      if (lowerInput.Contains("thank") || lowerInput.Contains("thanks"))
      {
        return $"No problem, {UserName}! Staying safe online is a team effort. Feel free to ask me anything else.";
      }


      lastTopic = "";
      return "I didn't quite understand that. Could you try rephrasing? You can ask me about passwords, phishing, safe browsing, privacy, or social engineering.";
    }

    // Handles follow up questions 
    private string HandleFollowUp()
    {
      if (lastTopic == "phishing")
      {
        return "Sure! Here's another phishing tip: " + phishingTips[random.Next(phishingTips.Count)];
      }
      else if (lastTopic == "password")
      {
        return "Here's another password tip: " + passwordTips[random.Next(passwordTips.Count)];
      }
      else if (lastTopic == "browsing")
      {
        return "Here's another browsing tip: " + browsingTips[random.Next(browsingTips.Count)];
      }
      else
      {
        return "I'd love to tell you more! Could you let me know which topic you want more info on? (e.g. phishing, passwords, browsing)";
      }
    }
  }
}
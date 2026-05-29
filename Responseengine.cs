using System;
using System.Collections.Generic;

namespace SafeGuardGUI
{
    class ResponseEngine
    {
        private Random random = new Random();
        private SentimentDetector sentimentDetector = new SentimentDetector();

        public string? UserName { get; set; }

        private string lastTopic = "";

        private Dictionary<string, string> userMemory = new Dictionary<string, string>();

        private List<string> phishingTips = new List<string>()
        {
            "Be careful of emails asking you to click a link and log in. Always go directly to the website instead.",
            "Scammers often pretend to be your bank or SARS. Always double check the senders email address.",
            "If an email sounds too urgent or threatening that is a red flag. Real companies do not pressure you like that.",
            "Never enter your personal details on a website you reached through an email link. Type the address yourself.",
            "Look out for spelling mistakes in emails. Phishing messages often have obvious errors."
        };

        private List<string> passwordTips = new List<string>()
        {
            "Use at least 12 characters in your password. Mix uppercase, lowercase, numbers and symbols.",
            "Never use the same password for more than one account. If one gets hacked the rest stay safe.",
            "Avoid using your name, birthday or phone number in passwords. Those are easy to guess.",
            "Consider using a password manager like Bitwarden to keep track of your passwords securely.",
            "Enable two-factor authentication wherever possible. It adds an extra layer of protection."
        };

        private List<string> browsingTips = new List<string>()
        {
            "Always check for the padlock icon and https in the URL before entering any personal information.",
            "Avoid using public Wi-Fi for banking or anything sensitive. If you have to use a VPN.",
            "Keep your browser updated. Updates often patch security vulnerabilities.",
            "Be careful what you download. Only download software from official or trusted sources.",
            "Clear your cookies and browsing data regularly especially on shared computers."
        };

        public string GetResponse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "It looks like you did not type anything. Go ahead and ask me something!";

            string lowerInput = input.ToLower().Trim();

            if (lowerInput == "quit" || lowerInput == "exit" || lowerInput == "bye")
                return "EXIT";

            string sentiment = sentimentDetector.DetectSentiment(lowerInput);
            string sentimentPrefix = sentimentDetector.GetSentimentResponse(sentiment);

            if (lowerInput.Contains("i am interested in") || lowerInput.Contains("i like") || lowerInput.Contains("i love"))
            {
                foreach (var topic in new[] { "phishing", "passwords", "privacy", "browsing", "malware" })
                {
                    if (lowerInput.Contains(topic))
                    {
                        userMemory["interest"] = topic;
                        return $"Great! I will remember that you are interested in {topic}. It is a very important part of staying safe online.";
                    }
                }
            }

            if (lowerInput.Contains("tell me more") || lowerInput.Contains("explain more") ||
                lowerInput.Contains("give me another") || lowerInput.Contains("more tips") ||
                lowerInput.Contains("another tip"))
            {
                return sentimentPrefix + HandleFollowUp();
            }

            if (lowerInput.Contains("hello") || lowerInput.Contains("hi") || lowerInput == "hey")
                return $"Hey {UserName}! Good to hear from you. What cybersecurity topic can I help you with today?";

            if (lowerInput.Contains("how are you"))
                return "I am running at full capacity and staying vigilant against cyber threats! How can I help you stay safe today?";

            if (lowerInput.Contains("what is your purpose") || lowerInput.Contains("what do you do"))
                return "I am SafeGuard, your Cybersecurity Awareness Assistant. Ask me anything about staying safe online!";

            if (lowerInput.Contains("what can i ask") || lowerInput.Contains("topics") || lowerInput.Contains("help"))
                return "You can ask me about: password safety, phishing scams, safe browsing, social engineering, privacy and 2FA.";

            if (lowerInput.Contains("password"))
            {
                lastTopic = "password";
                string memory = userMemory.ContainsKey("interest") && userMemory["interest"] == "passwords"
                    ? "Since you mentioned you are interested in passwords, here is a tip especially for you. "
                    : "";
                return sentimentPrefix + memory + passwordTips[random.Next(passwordTips.Count)];
            }

            if (lowerInput.Contains("phishing") || lowerInput.Contains("scam") || lowerInput.Contains("fake email"))
            {
                lastTopic = "phishing";
                string memory = userMemory.ContainsKey("interest") && userMemory["interest"] == "phishing"
                    ? "Since you are interested in phishing, here is something important. "
                    : "";
                return sentimentPrefix + memory + phishingTips[random.Next(phishingTips.Count)];
            }

            if (lowerInput.Contains("browsing") || lowerInput.Contains("internet") || lowerInput.Contains("website"))
            {
                lastTopic = "browsing";
                return sentimentPrefix + browsingTips[random.Next(browsingTips.Count)];
            }

            if (lowerInput.Contains("privacy") || lowerInput.Contains("private"))
            {
                lastTopic = "privacy";
                string memory = userMemory.ContainsKey("interest") && userMemory["interest"] == "privacy"
                    ? "As someone interested in privacy, here is something worth knowing. "
                    : "";
                return sentimentPrefix + memory + "Protecting your privacy online is really important. Review the privacy settings on your social media accounts and be mindful of what apps have access to your data.";
            }

            if (lowerInput.Contains("social engineering") || lowerInput.Contains("manipulation"))
            {
                lastTopic = "social engineering";
                return sentimentPrefix + "Social engineering is when someone tricks you into giving up sensitive information. Always verify who you are speaking to before sharing anything.";
            }

            if (lowerInput.Contains("malware") || lowerInput.Contains("virus") || lowerInput.Contains("ransomware"))
            {
                lastTopic = "malware";
                return sentimentPrefix + "Malware is malicious software designed to damage or gain unauthorised access to your device. Keep your antivirus updated and avoid downloading software from unknown sources.";
            }

            if (lowerInput.Contains("2fa") || lowerInput.Contains("two factor") || lowerInput.Contains("authentication"))
            {
                lastTopic = "2fa";
                return sentimentPrefix + "Two-factor authentication adds a second step when you log in. Even if someone has your password they still cannot get in without the second factor.";
            }

            if (lowerInput.Contains("vpn"))
            {
                lastTopic = "vpn";
                return sentimentPrefix + "A VPN encrypts your internet traffic making it harder for hackers to intercept your data. Especially useful on public Wi-Fi.";
            }

            if (lowerInput.Contains("thank"))
                return $"No problem {UserName}! Staying safe online is a team effort. Feel free to ask me anything else.";

            if (userMemory.ContainsKey("interest"))
                return $"I did not quite understand that. As someone interested in {userMemory["interest"]}, maybe try asking me something specific about it?";

            lastTopic = "";
            return "I did not quite understand that. Could you try rephrasing? You can ask me about passwords, phishing, safe browsing, privacy or social engineering.";
        }

        private string HandleFollowUp()
        {
            if (lastTopic == "phishing")
                return "Here is another phishing tip: " + phishingTips[random.Next(phishingTips.Count)];
            else if (lastTopic == "password")
                return "Here is another password tip: " + passwordTips[random.Next(passwordTips.Count)];
            else if (lastTopic == "browsing")
                return "Here is another browsing tip: " + browsingTips[random.Next(browsingTips.Count)];
            else
                return "I would love to tell you more! Could you let me know which topic you want more info on?";
        }
    }
}
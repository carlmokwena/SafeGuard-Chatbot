# SafeGuard - Cybersecurity Awareness Chatbot

### PROG6221 | Programming 2A | Part 1

---

## Overview

SafeGuard is a console-based cybersecurity awareness chatbot built in C# (.NET). It educates South African users about online threats like phishing, weak passwords, unsafe browsing, and social engineering through a conversational interface.

---

Features

- Voice greeting on launch (WAV audio via `System.Media.SoundPlayer`)
- ASCII art logo displayed as a header
- Personalised conversation using the user's name
- Responses to cybersecurity topics: passwords, phishing, browsing, privacy, malware, 2FA, VPNs
- Random tip selection so conversations feel varied
- Follow-up question handling ("tell me more", "give me another tip")
- Input validation with friendly error messages
- Coloured console UI with typing effect and dividers
- Clean code structure across 4 separate class files

---

Project Structure

```
SafeGuard/
│
├── Program.cs          # Entry point - launches the chatbot
├── ChatBot.cs          # Main conversation loop and voice greeting
├── ResponseEngine.cs   # Keyword matching and response logic
├── ConsoleUI.cs        # All visual output - colours, ASCII, typing effect
├── greeting.wav        # Voice greeting audio file
└── README.md
```

---

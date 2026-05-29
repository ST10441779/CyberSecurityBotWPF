using System;
using System.Collections.Generic;

namespace CyberSecurityBotWPF.Classes
{
    public class ResponseManager
    {
        private Random random = new Random();

        public Dictionary<string, List<string>> Responses =
            new Dictionary<string, List<string>>()
        {
            {
                "password",
                new List<string>()
                {
                    "Use strong passwords with symbols and numbers.",
                    "Never reuse passwords across multiple accounts.",
                    "Consider using a password manager."
                }
            },

            {
                "privacy",
                new List<string>()
                {
                    "Review your privacy settings regularly.",
                    "Avoid sharing personal information publicly.",
                    "Use two-factor authentication for better privacy."
                }
            },

            {
                "scam",
                new List<string>()
                {
                    "Be cautious of suspicious emails.",
                    "Never click unknown links.",
                    "Scammers often pretend to be trusted organisations."
                }
            },

            {
                "phishing",
                new List<string>()
                {
                    "Phishing attacks try to steal your information.",
                    "Always verify the sender before opening links.",
                    "Avoid downloading suspicious attachments."
                }
            }
        };

        public string GetRandomResponse(string keyword)
        {
            List<string> list = Responses[keyword];

            int index = random.Next(list.Count);

            return list[index];
        }
    }
}
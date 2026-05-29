using System;
using System.Collections.Generic;

namespace CyberSecurityBotWPF.Classes
{
    public class Chatbot
    {
        private ResponseManager responseManager;
        private MemoryManager memory;
        private SentimentAnalyzer sentimentAnalyzer;

        private bool nameCaptured = false;
        private string lastTopic = "";

        // Delegate
        public delegate string ResponseDelegate(string input);

        public Chatbot()
        {
            responseManager = new ResponseManager();
            memory = new MemoryManager();
            sentimentAnalyzer = new SentimentAnalyzer();
        }

        public string GetResponse(string input)
        {
            input = input.ToLower();

            // Capture name
            if (!nameCaptured)
            {
                memory.UserName = input;
                nameCaptured = true;

                return $"Nice to meet you, {memory.UserName}! " +
                       "You can ask me about passwords, scams, or privacy.";
            }

            // Sentiment Detection
            string sentiment = sentimentAnalyzer.DetectSentiment(input);

            if (sentiment == "worried")
            {
                return "It's understandable to feel worried about online threats. " +
                       "Always verify suspicious links and messages.";
            }

            if (sentiment == "frustrated")
            {
                return "Cybersecurity can feel overwhelming sometimes, " +
                       "but learning small safety habits helps a lot.";
            }

            if (sentiment == "curious")
            {
                return "Curiosity is great! Learning about cybersecurity " +
                       "helps you stay protected online.";
            }

            // Memory
            if (input.Contains("i like privacy"))
            {
                memory.FavouriteTopic = "privacy";

                return "Great! I'll remember that you're interested in privacy.";
            }

            // Follow-up flow
            if (input.Contains("tell me more") ||
                input.Contains("another tip") ||
                input.Contains("explain more"))
            {
                if (!string.IsNullOrEmpty(lastTopic))
                {
                    return responseManager.GetRandomResponse(lastTopic);
                }
            }

            // Keyword Recognition
            foreach (string keyword in responseManager.Responses.Keys)
            {
                if (input.Contains(keyword))
                {
                    lastTopic = keyword;

                    return responseManager.GetRandomResponse(keyword);
                }
            }

            // Recall memory
            if (input.Contains("what do i like"))
            {
                return $"You told me you're interested in " +
                       $"{memory.FavouriteTopic}.";
            }

            return "I'm not sure I understand. Can you try rephrasing?";
        }
    }
}
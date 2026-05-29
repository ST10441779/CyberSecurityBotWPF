using System.Windows;
using CyberSecurityBotWPF.Classes;
using System.Speech.Synthesis;

namespace CyberSecurityBotWPF
{
    public partial class MainWindow : Window
    {
        private Chatbot chatbot;

        public MainWindow()
        {
            InitializeComponent();

            chatbot = new Chatbot();

            VoiceAssistant.Speak(
                "Hello! Welcome to the Cybersecurity Awareness Bot.");

            ChatDisplay.Text +=
                "Bot: Hello! What is your name?\n\n";
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string input = UserInput.Text;

            if (string.IsNullOrWhiteSpace(input))
            {
                ChatDisplay.Text +=
                    "Bot: Please enter a message.\n\n";

                return;
            }

            ChatDisplay.Text +=
                $"You: {input}\n";

            string response = chatbot.GetResponse(input);

            ChatDisplay.Text +=
                $"Bot: {response}\n\n";

            VoiceAssistant.Speak(response);

            UserInput.Clear();
        }
    }
}
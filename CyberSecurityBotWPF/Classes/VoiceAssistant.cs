using System.Speech.Synthesis;

namespace CyberSecurityBotWPF.Classes
{
    public static class VoiceAssistant
    {
        public static void Speak(string message)
        {
            SpeechSynthesizer synth =
                new SpeechSynthesizer();

            synth.Volume = 100;
            synth.Rate = 0;

            synth.SpeakAsync(message);
        }
    }
}
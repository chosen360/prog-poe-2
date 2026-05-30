// MainWindow.xaml.cs
using System;
using System.Speech.Synthesis;
using System.Windows;

namespace CyberChatbot
{
    public partial class MainWindow : Window
    {
        private SpeechSynthesizer synth = new SpeechSynthesizer();

        public MainWindow()
        {
            InitializeComponent();
            ChatOutput.Text = "Welcome to Cybersecurity Awareness Bot!\n";
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string userInput = UserInput.Text;
            string response = Chatbot.GetResponse(userInput);
            ChatOutput.Text += $"You: {userInput}\nBot: {response}\n";
            synth.SpeakAsync(response);
            UserInput.Clear();
        }
    }
}

public static class SentimentAnalyzer
{
    public static string CheckSentiment(string input)
    {
        if (input.ToLower().Contains("worried"))
            return "It's understandable to feel worried. Scammers can be convincing. Always verify senders.";
        if (input.ToLower().Contains("curious"))
            return "Curiosity is good! Let me explain more about this topic.";
        if (input.ToLower().Contains("frustrated"))
            return "I get that frustration. Cybersecurity can be tricky, but small steps help a lot.";
        
        return "I'm not sure I understand. Can you try rephrasing?";
    }
}

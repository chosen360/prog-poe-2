public static class Chatbot
{
    private static Dictionary<string, Func<string>> keywordActions = new Dictionary<string, Func<string>>
    {
        {"phishing", () => "Be cautious of emails asking for personal info."},
        {"password", () => "Use strong, unique passwords for each account."},
        {"privacy", () => "Review your account security settings regularly."}
    };

    public static string GetResponse(string input)
    {
        foreach (var keyword in keywordActions.Keys)
        {
            if (input.ToLower().Contains(keyword))
                return keywordActions[keyword]();
        }
        return SentimentAnalyzer.CheckSentiment(input);
    }
}

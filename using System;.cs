using System;
using System.Collections.Generic;

public class CyberTips
{
    // Store tips in a list
    private static readonly List<string> tips = new List<string>
    {
        "Never share your OTP with anyone.",
        "Enable two-factor authentication on accounts.",
        "Update your software regularly to patch vulnerabilities."
    };

    // Random generator (only created once)
    private static readonly Random rand = new Random();

    // Method to get a random tip
    public static string GetTip()
    {
        int index = rand.Next(tips.Count);
        return tips[index];
    }
}

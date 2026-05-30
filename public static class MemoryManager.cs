public static class MemoryManager
{
    private static Dictionary<string, string> memory = new Dictionary<string, string>();

    public static void Remember(string key, string value)
    {
        memory[key] = value;
    }

    public static string Recall(string key)
    {
        return memory.ContainsKey(key) ? memory[key] : null;
    }
}

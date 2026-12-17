public static class Exercise04
{
    public static void Run()
    {
        using MemoryStream memory = new MemoryStream();

        using (StreamWriter writer = new StreamWriter(memory, leaveOpen: true))
        {
            writer.WriteLine("Reja");
            writer.WriteLine("Kitob o‘qish");
            writer.WriteLine("Mashq ishlash");
        }

        memory.Position = 0;
        using (StreamReader reader = new StreamReader(memory))
        {
            Console.Write(reader.ReadToEnd());
            Console.WriteLine($"Hajmi: {memory.Length} bayt");
        }
    }
}

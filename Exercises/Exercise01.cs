public static class Exercise01
{
    public static void Run()
    {
        Console.Write("Ismingizni kiriting: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Ali";
        }

        using (StreamWriter writer = new StreamWriter("data/notes.txt"))
        {
            writer.WriteLine(name);
            writer.WriteLine("StreamWriter va StreamReader bilan ishlash");
            writer.WriteLine("Fayl oxiriga yetganda ReadLine() nima qaytaradi?");
        }

        using (StreamReader reader = new StreamReader("data/notes.txt"))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }
}

public static class Exercise05
{
    public static void Run()
    {
        if (!File.Exists("data/app.log"))
        {
            Exercise03.CreateLog();
        }

        int lineCount = 0;
        int errorCount = 0;

        using (StreamReader reader = new StreamReader("data/app.log"))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lineCount++;
                if (line.Contains("ERROR"))
                {
                    errorCount++;
                }
            }
        }

        using MemoryStream memory = new MemoryStream();
        using (StreamWriter writer = new StreamWriter(memory, leaveOpen: true))
        {
            writer.WriteLine($"Jami qator: {lineCount}");
            writer.WriteLine($"ERROR qatorlari: {errorCount}");
        }

        memory.Position = 0;
        using (StreamReader reader = new StreamReader(memory))
        using (StreamWriter writer = new StreamWriter("data/report.txt"))
        {
            writer.Write(reader.ReadToEnd());
        }
    }
}

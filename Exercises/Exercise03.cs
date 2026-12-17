public static class Exercise03
{
    public static void Run()
    {
        CreateLog();
        int errorCount = 0;

        using (StreamReader reader = new StreamReader("data/app.log"))
        using (StreamWriter writer = new StreamWriter("data/errors.txt"))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains("ERROR"))
                {
                    writer.WriteLine(line);
                    errorCount++;
                }
            }
        }

        Console.WriteLine($"Xatolar soni: {errorCount}");
    }

    public static void CreateLog()
    {
        using (StreamWriter writer = new StreamWriter("data/app.log"))
        {
            writer.WriteLine("INFO | Dastur ishga tushdi");
            writer.WriteLine("ERROR | Fayl topilmadi");
            writer.WriteLine("INFO | Foydalanuvchi qayta urinmoqda");
            writer.WriteLine("WARNING | Ikkinchi urinish");
            writer.WriteLine("ERROR | Faylni o‘qib bo‘lmadi");
        }
    }
}

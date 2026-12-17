using System.Text;

public static class Exercise02
{
    public static void Run()
    {
        string text = "Birinchi fayl. Nusxalashni sinayman.";
        byte[] bytes = Encoding.UTF8.GetBytes(text);

        using (FileStream source = new FileStream("data/source.bin", FileMode.Create, FileAccess.Write))
        {
            source.Write(bytes, 0, bytes.Length);
        }

        using (FileStream source = new FileStream("data/source.bin", FileMode.Open, FileAccess.Read))
        using (FileStream copy = new FileStream("data/copy.bin", FileMode.Create, FileAccess.Write))
        {
            byte[] buffer = new byte[4];
            int bytesRead;

            while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                copy.Write(buffer, 0, bytesRead);
            }
        }

        Console.WriteLine(File.ReadAllText("data/copy.bin"));
    }
}

using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Directory.CreateDirectory("data");

        // Eski yozuvlar o'rniga ism, mavzu va savol yoziladi.
        Exercise01.Run();

        // Ikkala fayl ham 36 bayt bo'ladi.
        Exercise02.Run();

        // errors.txt fayliga faqat ikkita xato yoziladi.
        Exercise03.Run();

        // Reja uch qatorda chiqadi. Windowsda hajmi 37 bayt bo'ladi.
        Exercise04.Run();

        // Hisobotda jami 5 ta qator va 2 ta xato ko'rsatiladi.
        Exercise05.Run();
    }
}

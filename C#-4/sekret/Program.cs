using System.Diagnostics;
Console.WriteLine();
string archivePath = "secret_file.7z";
string outputPath = "секретные файлы";
Directory.CreateDirectory(outputPath);
string sevenZipPath = @"C:\Program Files\7-Zip\7z.exe";
for (int password = 0; password <= 9999; password++)
{
    string pass = password.ToString("D4");
    ProcessStartInfo psi = new ProcessStartInfo
    {
        FileName = sevenZipPath,
        Arguments = $"x \"{archivePath}\" -o\"{outputPath}\" -p{pass} -y",
        RedirectStandardError = true,
        RedirectStandardOutput = true,
    };
    using (Process process = Process.Start(psi))
    {
        process.WaitForExit();
        string output = process.StandardOutput.ReadToEnd();

        if (output.Contains("Everything is Ok"))
        {
            Console.WriteLine($"пароль найден: {pass}");
            Console.WriteLine("файл успешно извлечён!");
            return;
        }
        else
        {
            Console.WriteLine($"пароль {pass} не подошел");
        }
    }
}
Console.WriteLine("не удалось найти пароль.");
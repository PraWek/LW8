using System;
using System.IO;
using System.IO.Compression;

namespace FileFinderApp
{
    /// <summary>
    /// приложение для поиска, чтения и сжатия файлов
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// точка входа программы
        /// </summary>
        /// <param name="args">аргументы командной строки (не используются)</param>
        public static void Main(string[] args)
        {
            Console.Write("Введите путь для поиска: ");
            string? rootPath = Console.ReadLine();

            Console.Write("Введите имя файла (например, readme.txt): ");
            string? fileName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(rootPath) || string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Ошибка: путь и имя файла не могут быть пустыми");
                return;
            }

            try
            {
                string? foundFile = FindFile(rootPath, fileName);
                if (foundFile == null)
                {
                    Console.WriteLine("Файл не найден");
                    return;
                }

                Console.WriteLine($"\nФайл найден: {foundFile}\n");
                Console.WriteLine("Содержимое файла:\n");
                DisplayFileContent(foundFile);

                Console.Write("\nСжать найденный файл? (y/n): ");
                string? answer = Console.ReadLine();
                if (answer?.Trim().ToLower() == "y")
                {
                    string compressedPath = CompressFile(foundFile);
                    Console.WriteLine($"Файл успешно сжат: {compressedPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// выполняет рекурсивный поиск файла по имени во всех поддиректориях
        /// </summary>
        /// <param name="rootPath">начальный путь поиска</param>
        /// <param name="fileName">имя файла для поиска</param>
        /// <returns>путь к найденному файлу или null</returns>
        private static string? FindFile(string rootPath, string fileName)
        {
            foreach (var file in Directory.EnumerateFiles(rootPath, fileName, SearchOption.AllDirectories))
                return file;

            return null;
        }

        /// <summary>
        /// выводит содержимое файла на консоль с использованием FileStream
        /// </summary>
        /// <param name="filePath">путь к файлу</param>
        private static void DisplayFileContent(string filePath)
        {
            using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            using StreamReader reader = new StreamReader(fs);
            string? line;
            while ((line = reader.ReadLine()) != null)
                Console.WriteLine(line);
        }

        /// <summary>
        /// сжимает указанный файл средствами GZipStream
        /// </summary>
        /// <param name="filePath">путь к файлу</param>
        /// <returns>путь к сжатому файлу</returns>
        private static string CompressFile(string filePath)
        {
            string compressedPath = filePath + ".gz";
            using FileStream sourceStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            using FileStream compressedStream = new FileStream(compressedPath, FileMode.Create);
            using GZipStream gzip = new GZipStream(compressedStream, CompressionMode.Compress);
            sourceStream.CopyTo(gzip);
            return compressedPath;
        }
    }
}

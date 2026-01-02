using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

class Program
{

    private static List<FileWrapper> openedFiles = new List<FileWrapper>();

    static void Main(string[] args)
    {

        Console.WriteLine("===/Программа работы с файлами текста/===");

        while (true)
        {

            ShowMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {

                case "1":
                    OpenFile();
                    break;

                case "2":
                    ShowCountsOfWords();
                    break;

                case "4":
                    ShowFilesContents();
                    break;

                case "5":
                    Console.WriteLine("Закрытие всех файлов...");
                    CloseAllFiles();
                    Console.WriteLine("Все файлы очищены");
                    return;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова");
                    return;

            }

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
            Console.Clear();

        }

    }

    static void OpenFile()
    {

        try
        {

            Console.Write("Введите путь к файлу:");
            string? path = Console.ReadLine();
            path = "C:\\Users\\meffistoped\\source\\repos\\PR3\\" + path;

            if (string.IsNullOrEmpty(path))
            {
                Console.WriteLine("Путь не может быть пустым");
                return;
            }

            Console.WriteLine("Выберите режим записи");
            Console.WriteLine("1.Только чтение(рекомендуемо)");
            Console.WriteLine("2.Чтение и запись(Вниамание: содержимое файла будет удалено)");
            Console.Write("->|");

            string? input = Console.ReadLine();
            bool readOnly = true;

            switch (input)
            {

                case "1":

                    readOnly = true;
                    break;

                case "2":

                    Console.WriteLine("Вниание: При открытии файла, содержимое будет очищено");
                    Console.Write("Вы уверены (y/n):");
                    string? confirm = Console.ReadLine();
                    if (confirm?.ToLower() == "n") {
                        Console.WriteLine("Отмена пользователем");
                        return;
                    }
                    readOnly = false;
                    break;

            }

            FileWrapper openFile = new FileWrapper(path, readOnly);
            openedFiles.Add(openFile);

            string mode = readOnly ? "только чтение" : "чтение и запись";
            Console.WriteLine($"Файл {path} успешно открыт в режиме: {mode}");
            
            if (!readOnly)
            {

                Console.WriteLine("Записать текст в файл(y/n)?");
                string? writeChoice = Console.ReadLine();

                if(writeChoice?.ToLower() == "y")
                {
                    WriteTextToFile(openFile);
                }
                else
                {
                    int wordsCount = openFile.GetWordsCount();
                    Console.WriteLine($"Количество слов в файле: {wordsCount}");
                }

            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    static void WriteTextToFile(FileWrapper file)
    {

        try
        {

            Console.Write("Введите текст: ");
            string? text = Console.ReadLine();

            if(string.IsNullOrEmpty(text))
            {
                Console.WriteLine("Пустой текст не может быть записан в файл");
                return;
            }

            file.WriteText(text);

            Console.WriteLine($"Текст успешно записан в файл:{file.FilePath}");
            Console.Write("Содержимое файла после записи: ");
            string[] words = file.getAllWords();
            foreach(string word in words)
                Console.Write($"{word} ");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при записи текста: {ex.Message}");
        }
        
    }

    static void ShowFilesContents()
    {

        if(openedFiles.Count == 0)
        {
            Console.WriteLine("Нет открытых файлов");
            return;
        }

        Console.WriteLine("===/Содержимое файлов/===");

        for (int i = 0;  i < openedFiles.Count; i++)
        {
            try
            {

                if (openedFiles[i].GetWordsCount() == 0)
                {
                    Console.WriteLine($"===/{i+1} файл пуст/===");
                }

                var filePath = openedFiles[i].FilePath;
                string mode = openedFiles[i].IsReadOnly ? "только чтение" : "чтение и запись";

                Console.WriteLine($"===/{i + 1}. файл: {filePath} : {mode}/===");
                string[] words = openedFiles[i].getAllWords();

                for (int j = 0; j < words.Length; j++)
                {
                    Console.WriteLine($"{j+1}. {words[j]}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения данных файла: {ex.Message}");
            }
        }

    }

    static void CloseAllFiles()
    {

        if (openedFiles.Count == 0)
        {
            Console.WriteLine("Все файлы уже закрыты");
            return;
        }

        foreach(var file in openedFiles)
        {
            try
            {
                file.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка закрытия файла:{ex.Message}");
            }
        }

        openedFiles.Clear();

    }

    static void ShowCountsOfWords()
    {

        if(openedFiles.Count == 0)
        {
            Console.WriteLine("Нет открытых файлов");
            return;
        }

        Console.WriteLine("===/Количество слов в файлах/===");

        for (int i = 0; i < openedFiles.Count; i++)
        {
            try
            {

                int count = openedFiles[i].GetWordsCount();
                string mode = openedFiles[i].IsReadOnly ? "только чтение" : "чтение и запись";
                Console.WriteLine($"{i+1} file: {count} слов(а) ({mode})");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка - {ex.Message}");
            }
        }

    }

    static void ShowMenu()
    {
        Console.WriteLine("=== МЕНЮ ===");
        Console.WriteLine("1. Открыть файл");
        Console.WriteLine("2. Показать количество слов в файлах");
        Console.WriteLine("3. Обработать файлы (уникальные слова + сортировка)");
        Console.WriteLine("4. Показать содержимое файлов");
        Console.WriteLine("5. Выход");
        Console.Write("->|");
    }

}
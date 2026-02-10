using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Channels;

class Program
{
    private static List<FileWrapper> openedFiles = new List<FileWrapper>();

    static void Main(string[] args)
    {
        Console.WriteLine("Программа для работы с файлами слов");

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
                    ShowWordCounts();
                    break;
                case "3":
                    ProcessFilesOptimized();
                    break;
                case "4":
                    ShowFileContents();
                    break;
                case "5":
                    ProcessDeliteInFiles();
                    break;
                case "0":
                    CloseAllFiles();
                    Console.WriteLine("Выход из программы");
                    return;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    // Вывод меню
    static void ShowMenu()
    {
        Console.WriteLine("=== МЕНЮ ===");
        Console.WriteLine("1. Открыть файл");
        Console.WriteLine("2. Показать количество слов в файлах");
        Console.WriteLine("3. Обработать файлы (уникальные слова + сортировка)");
        Console.WriteLine("4. Показать содержимое файлов");
        Console.WriteLine("5. Удалить из первого файла слова нечетной длины, а из второго - четной(файлы на выбор)");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    // Начальное условие
    static void InitialState()
    {
        if (openedFiles.Count == 0)
        {
            Console.WriteLine("Нет открытых файлов.");
            return;
        }
    }

    // Метод для открытия файла
    static void OpenFile()
    {
        try
        {
            Console.Write("Введите путь к файлу: ");
            string? path = Console.ReadLine();

            if (string.IsNullOrEmpty(path))
            {
                Console.WriteLine("Путь не может быть пустым.");
                return;
            }

            Console.WriteLine("Выберите режим открытия:");
            Console.WriteLine("1 - Только чтение (рекомендуется)");
            Console.WriteLine("2 - Чтение и запись (ОПАСНО - содержимое будет удалено!)");
            Console.Write("Ваш выбор: ");

            string? input = Console.ReadLine();
            bool readOnly;

            switch (input)
            {
                case "1":
                    readOnly = true;
                    break;
                case "2":
                    Console.WriteLine("\n Внимание: При открытии в этом режиме файл будет очищен!");
                    Console.Write("Вы уверены? (y/n): ");
                    string? confirm = Console.ReadLine();
                    if (confirm?.ToLower() != "y")
                    {
                        Console.WriteLine("Отменено пользователем.");
                        return;
                    }
                    readOnly = false;
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Используйте 1 или 2.");
                    return;
            }

            FileWrapper fileWrapper = new FileWrapper(path, readOnly);
            openedFiles.Add(fileWrapper);

            string mode = readOnly ? "только чтение" : "чтение и запись";
            Console.WriteLine($"Файл '{path}' успешно открыт. Режим: {mode}");

            if (!readOnly)
            {
                Console.WriteLine("\nФайл был очищен. Хотите записать в него текст? (y/n): ");
                string? writeChoice = Console.ReadLine();

                if (writeChoice?.ToLower() == "y")
                {
                    WriteTextToFile(fileWrapper);
                }
                else
                {
                    int wordCount = fileWrapper.GetWordCount();
                    Console.WriteLine($"Файл очищен. Слов в файле: {wordCount}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при открытии файла: {ex.Message}");
        }
    }

    // Запись текста в файл
    static void WriteTextToFile(FileWrapper file)
    {
        try
        {
            Console.Write("Введите текст для записи в файл: ");
            string? text = Console.ReadLine();

            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine("Текст не может быть пустым.");
                return;
            }

            file.WriteText(text);
            Console.WriteLine($"Текст успешно записан в файл '{file.FilePath}'");

            Console.WriteLine("\nСодержимое файла после записи:");
            string[] words = file.GetAllWords();
            for (int i = 0; i < words.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {words[i]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при записи в файл: {ex.Message}");
        }
    }

    // Вывод кол-ва слов во всех файлах
    static void ShowWordCounts()
    {
        InitialState();

        Console.WriteLine("Количество слов в файлах:");
        for (int i = 0; i < openedFiles.Count; i++)
        {
            try
            {
                int count = openedFiles[i].GetWordCount();
                string mode = openedFiles[i].IsReadOnly ? "чтение" : "чтение/запись";
                Console.WriteLine($"{i + 1}. {openedFiles[i].FilePath} [{mode}]: {count} слов");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{i + 1}. {openedFiles[i].FilePath}: ошибка - {ex.Message}");
            }
        }
    }

    // Метод для записи слов в виде: слово + число повторений слова в файле
    static void ProcessFilesOptimized()
    {
        InitialState();

        var filesWithData = openedFiles.Where(f => f.GetWordCount() > 0).ToList();
        if (filesWithData.Count == 0)
        {
            Console.WriteLine("Нет файлов с данными для обработки.");
            Console.WriteLine("Все открытые файлы пусты.");

            var writableFiles = openedFiles.Where(f => !f.IsReadOnly).ToList();
            if (writableFiles.Count > 0)
            {
                Console.WriteLine("\nХотите записать текст в один из файлов? (y/n): ");
                string? choice = Console.ReadLine();
                if (choice?.ToLower() == "y")
                {
                    Console.WriteLine("Выберите файл для записи:");
                    for (int i = 0; i < writableFiles.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {writableFiles[i].FilePath}");
                    }

                    if (int.TryParse(Console.ReadLine(), out int fileIndex) && fileIndex >= 1 && fileIndex <= writableFiles.Count)
                    {
                        WriteTextToFile(writableFiles[fileIndex - 1]);
                    }
                }
            }
            return;
        }

        var filesToProcess = filesWithData.ToList();

        foreach (var file in filesToProcess)
        {
            try
            {
                Console.WriteLine($"\n=== Обработка файла: {file.FilePath} ===");

                ProcessFileOptimized(file);

                Console.WriteLine($"Файл '{file.FilePath}' успешно обработан.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке файла '{file.FilePath}': {ex.Message}");
            }
        }
    }

    // Обработка и запись в файл результата
    static void ProcessFileOptimized(FileWrapper currentFile)
    {
        string filePath = currentFile.FilePath;

        string[] allWords;
        using (FileWrapper readFile = new FileWrapper(filePath, true))
        {
            allWords = readFile.GetAllWords();
        }

        Console.WriteLine($"Исходное количество слов: {allWords.Length}");

        if (allWords.Length == 0)
        {
            Console.WriteLine("Файл пуст. Нечего обрабатывать.");
            return;
        }

        var wordGroups = allWords
            .Where(word => !string.IsNullOrEmpty(word))
            .GroupBy(word => word)
            .OrderBy(group => group.Key)
            .Select(group => new
            {
                Word = group.Key,
                Count = group.Count()
            })
            .ToList();

        string newContent = string.Join(" ",
            wordGroups.Select(g => $"{g.Word} {g.Count}"));

        using (FileWrapper writeFile = new FileWrapper(filePath, false))
        {
            writeFile.WriteText(newContent);
        }

        Console.WriteLine($"Обработано уникальных слов: {wordGroups.Count}");
        Console.WriteLine($"Результат: {newContent}");

        int fileIndex = openedFiles.IndexOf(currentFile);
        currentFile.Dispose();

        FileWrapper updatedFile = new FileWrapper(filePath, true);
        openedFiles[fileIndex] = updatedFile;

        Console.WriteLine("\nФинальное содержимое файла:");
        string[] finalWords = updatedFile.GetAllWords();
        for (int i = 0; i < finalWords.Length; i++)
        {
            Console.WriteLine($"{i + 1}: {finalWords[i]}");
        }
    }

    // Удаление из первого файла слов с нечетной длино, из второго - с четной
    static void ProcessDeliteInFiles()
    {
        if (openedFiles.Count < 2)
        {
            Console.WriteLine("Кол-во открытых файлов меньше требуемого.");
            Console.WriteLine("Должно быть открыто, как минимум, 2 файла");
            return;
        }

        var editFiles = GetEditFiles();

        // Проверка на пустоту
        foreach (var fileIndex in editFiles)
        {
            if (openedFiles[fileIndex].GetWordCount() == 0)
            {
                Console.WriteLine($"{fileIndex+1} пустой, нечего обрабатывать");
                Console.WriteLine("Заполните все файлы");
                return;
            }
        }

        ProcessDeliteInFile(openedFiles[editFiles[0]], openedFiles[editFiles[1]]);

    }

    static int[] GetEditFiles()
    {
        int[] files = new int[2];
        Dictionary<int, string> filesPaths = new Dictionary<int, string>();

        for (int i = 0; i < openedFiles.Count; i++)
        {
            filesPaths.Add(i + 1, openedFiles[i].FilePath);
        }

        // Выбор индексов обрабатываемых файлов
        Console.WriteLine("===/Выбор файлов/===");
        foreach (var f in filesPaths)
        {
            Console.WriteLine($"{f.Key}. {f.Value}");
        }
        Console.WriteLine("===/Первый файл(удаление слов нечетной длины)/===");
        Console.Write("->|");
        string? input1 = Console.ReadLine();
        Console.WriteLine("===/Второй файл(удаление слов четной длины)/===");
        Console.Write("->|");
        string? input2 = Console.ReadLine();
        while (string.IsNullOrEmpty(input1) || string.IsNullOrEmpty(input2) || input1 == input2)
        {
            Console.WriteLine("Значения не могут быть пустыми или схожими");
            Console.WriteLine("===/Первый файл(удаление слов нечетной длины)/===");
            Console.Write("->|");
            input1 = Console.ReadLine();
            Console.WriteLine("===/Второй файл(удаление слов четной длины)/===");
            Console.Write("->|");
            input2 = Console.ReadLine();
        }

        files[0] = int.Parse(input1) - 1;
        files[1] = int.Parse(input2) - 1;

        return files;
    }

    // Процесс обработки удаления
    static void ProcessDeliteInFile(FileWrapper firstCurrentFile, FileWrapper secondCurrentFile)
    {

        string firstFilePath = firstCurrentFile.FilePath;
        string secondFilePath = secondCurrentFile.FilePath;

        string[] allWordsInFirstFile;
        string[] allWordsInSecondFile;

        // Обработка первого файла(удаление слов нечетной длины)
        using (FileWrapper readFirstFile = new FileWrapper(firstFilePath, true))
        {
            allWordsInFirstFile = readFirstFile.GetAllWords();
        }

        Console.WriteLine($"Исходное кол-во слов в первом файле: {allWordsInFirstFile.Length}");

        var firstWordsFilter = allWordsInFirstFile.Where(word => word.Length % 2 == 0).ToList();
        string newContentOfFirstFile = string.Join(" ", firstWordsFilter);
        Console.WriteLine($"Кол-во слов в первом файл после удаления: {firstWordsFilter.Count}");

        using (FileWrapper writeFirstFile = new FileWrapper(firstFilePath, false))
        {
            writeFirstFile.WriteText(newContentOfFirstFile);
        }

        int firstFileIndex = openedFiles.IndexOf(firstCurrentFile);
        firstCurrentFile.Dispose();

        FileWrapper firstUpdatedFile = new FileWrapper(firstFilePath, true);
        openedFiles[firstFileIndex] = firstUpdatedFile;

        string[] finalFirstFileWords = firstUpdatedFile.GetAllWords();
        Console.WriteLine("===/Финальное содержимео первого файла/===");
        for(int i = 0; i < finalFirstFileWords.Length; i++)
        {
            Console.WriteLine($"{i+1}. {finalFirstFileWords[i]}");
        }

        // Обработка второго файла(удаление слов четной длины)
        using (FileWrapper readSecondFile = new FileWrapper(secondFilePath, true))
        {
            allWordsInSecondFile = readSecondFile.GetAllWords();
        }

        Console.WriteLine($"Изначальное кол-во слов во втором файле: {allWordsInSecondFile.Length}");

        var secondFileFilter = allWordsInSecondFile.Where(word => word.Length % 2 != 0).ToList();
        string newSecondFileContent = string.Join(" ", secondFileFilter);
        Console.WriteLine($"Кол-во слов во втором файле после удаления: {secondFileFilter.Count}");

        using (FileWrapper writeSecondFile = new FileWrapper(secondFilePath, false))
        {
            writeSecondFile.WriteText(newSecondFileContent);
        }

        int secondFileIndex = openedFiles.IndexOf(secondCurrentFile);
        secondCurrentFile.Dispose();

        FileWrapper secondUpdatedFile = new FileWrapper(secondFilePath, true);
        openedFiles[secondFileIndex] = secondUpdatedFile;

        var finalSecondFileWords = secondUpdatedFile.GetAllWords();

        Console.WriteLine("===/Финальное содержимое второго файла/===");
        for(int i = 0; i < finalSecondFileWords.Length; i++)
        {
            Console.WriteLine($"{i+1}. {finalSecondFileWords[i]}");
        }

    }

    // Отображение содержимого всех файлов
    static void ShowFileContents()
    {
        InitialState();

        for (int i = 0; i < openedFiles.Count; i++)
        {
            try
            {
                string mode = openedFiles[i].IsReadOnly ? "только чтение" : "чтение и запись";
                Console.WriteLine($"\n=== Содержимое файла: {openedFiles[i].FilePath} [{mode}] ===");
                string[] words = openedFiles[i].GetAllWords();

                if (words.Length == 0)
                {
                    Console.WriteLine("Файл пуст.");
                    continue;
                }

                for (int j = 0; j < words.Length; j++)
                {
                    Console.WriteLine($"{j + 1}: {words[j]}");
                }

                Console.WriteLine($"Всего слов: {words.Length}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла '{openedFiles[i].FilePath}': {ex.Message}");
            }
        }
    }

    // Закрытие всех файлов и очистка мусора
    static void CloseAllFiles()
    {
        foreach (var file in openedFiles)
        {
            try
            {
                file.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при закрытии файла '{file.FilePath}': {ex.Message}");
            }
        }
        openedFiles.Clear();
        Console.WriteLine("Все файлы закрыты.");
    }
}
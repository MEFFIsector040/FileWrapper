using System;
using System.Runtime.InteropServices;
using System.Text;

public class FileWrapper : IDisposable
{
    [DllImport("file64.dll")]
    private static extern IntPtr open(string path, bool read);

    [DllImport("file64.dll")]
    private static extern void close(IntPtr file);

    [DllImport("file64.dll")]
    private static extern bool read(IntPtr file, int num, StringBuilder word);

    [DllImport("file64.dll")]
    private static extern void write(IntPtr file, string text);

    [DllImport("file64.dll")]
    private static extern int length(IntPtr file);

    private IntPtr _fileHandle;
    private bool _disposed = false;
    private readonly string _filePath;
    private readonly bool _readOnly;

    public FileWrapper(string path, bool readOnly)
    {
        _fileHandle = open(path, readOnly);
        if (_fileHandle == IntPtr.Zero)
        {
            throw new Exception($"Не удалось открыть файл '{path}'");
        }
        _filePath = path;
        _readOnly = readOnly;
    }

    // Метод для чтения слов из файла
    public string ReadWord(int wordNumber)
    {
        if (_disposed)
            throw new ObjectDisposedException("FileWrapper", "Файл уже закрыт");

        StringBuilder word = new StringBuilder(255);
        bool success = read(_fileHandle, wordNumber, word);

        if (!success)
            throw new ArgumentException($"Неверный номер слова: {wordNumber}");

        return word.ToString();
    }

    // Метод для записи текста в файл(только для readOnly = false)
    public void WriteText(string text)
    {
        if (_disposed)
            throw new ObjectDisposedException("FileWrapper", "Файл уже закрыт");

        if (_readOnly)
            throw new InvalidOperationException("Файл открыт только для чтения");

        write(_fileHandle, text);
    }

    // Метод, возвращающий кол-во слов
    public int GetWordCount()
    {
        if (_disposed)
            throw new ObjectDisposedException("FileWrapper", "Файл уже закрыт");

        return length(_fileHandle);
    }

    // Метод, возвращающий все слова
    public string[] GetAllWords()
    {
        if (_disposed)
            throw new ObjectDisposedException("FileWrapper", "Файл уже закрыт");

        int wordCount = GetWordCount();
        if (wordCount == 0)
            return new string[0];

        string[] words = new string[wordCount];

        for (int i = 1; i <= wordCount; i++)
        {
            words[i - 1] = ReadWord(i);
        }

        return words;
    }

    // Очищение памяти
    public void Dispose()
    {
        if (!_disposed && _fileHandle != IntPtr.Zero)
        {
            close(_fileHandle);
            _fileHandle = IntPtr.Zero;
            _disposed = true;
        }
    }

    // Деструктор
    ~FileWrapper()
    {
        Dispose();
    }
    
    // Методы, возвращающие значения переменных _filePath _readOnly _disposed
    public string FilePath => _filePath;
    public bool IsReadOnly => _readOnly;
    public bool IsDisposed => _disposed;
}
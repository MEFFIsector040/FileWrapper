using System.Runtime.InteropServices;
using System.Text;

class FileWrapper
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
    private bool _disposed;
    private readonly string _filePath;
    private readonly bool _readOnly;

    public FileWrapper(string path, bool readOnly)
    {

        _fileHandle = open(path, readOnly);
        if (_fileHandle == IntPtr.Zero)
            throw new Exception($"Не удалось открыть файл '{path}'");

        _filePath = path;
        _readOnly = readOnly;

    }

    public string ReadWord(int wordNumber)
    {

        StringBuilder word = new StringBuilder(255);
        bool success = read(_fileHandle, wordNumber, word);

        if (!success)
            throw new ArgumentException("Неверный номер слова");

        return word.ToString();

    }

    public string[] getAllWords()
    {

        if (_disposed)
            throw new ObjectDisposedException("Файл уже закрыт");

        int wordsCount = GetWordsCount();
        if (wordsCount == 0)
            return new string[0];

        string[] words = new string[wordsCount];

        for (int i = 1; i <= wordsCount; i++)
        {
            words[i - 1] = ReadWord(i);
        }

        return words;
    }

    public void WriteText(string text)
    {

        if (_disposed)
            throw new ObjectDisposedException("FileWrapper: файл уже очищен");
        if (_readOnly)
            throw new InvalidOperationException("Файл открыт только для чтения");

        write(_fileHandle, text);

    }

    public int GetWordsCount()
    {

        if (_disposed)
            throw new ObjectDisposedException("Файл уже закрыт");

        return length(_fileHandle);

    }

    public void Dispose()
    {

        if(!_disposed && _fileHandle != IntPtr.Zero)
        {

            close(_fileHandle);
            _fileHandle = IntPtr.Zero;
            _disposed = true;

        }

    }

    ~FileWrapper()
    {
        Dispose();
    }

    public string FilePath => _filePath;
    public bool IsReadOnly => _readOnly;
    public bool IsDisposed => _disposed;
}

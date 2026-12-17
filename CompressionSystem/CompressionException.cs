namespace CompressionSystem;

/// <summary>Ошибка сжатия или распаковки данных (обёртка над исключениями библиотек).</summary>
public class CompressionException : Exception
{
    /// <summary>Создаёт исключение без сообщения.</summary>
    public CompressionException()
    {
    }

    /// <summary>Создаёт исключение с сообщением.</summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public CompressionException(string message)
        : base(message)
    {
    }

    /// <summary>Создаёт исключение с сообщением и исходной причиной.</summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Исходное исключение.</param>
    public CompressionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

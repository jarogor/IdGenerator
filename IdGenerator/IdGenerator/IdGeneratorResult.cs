namespace IdGenerator.IdGenerator;

/// <summary>
/// Результат генерации идентификатора
/// </summary>
public sealed class IdGeneratorResult
{
    /// <summary> Признак ошибки </summary>
    public bool Error { get; init; }

    /// <summary> Идентификатор </summary>
    public uint Id { get; set; }

    /// <summary> Год </summary>
    public int Year { get; set; }

    /// <summary> Месяц </summary>
    public int Month { get; set; }

    /// <summary> День </summary>
    public int Day { get; set; }

    /// <summary> Час </summary>
    public int Hour { get; set; }

    /// <summary> Минута </summary>
    public int Minute { get; set; }

    /// <summary> Секунда </summary>
    public int Second { get; set; }

    public static IdGeneratorResult CreateError()
        => new() { Error = true };

    public static IdGeneratorResult CreateSuccess(uint id, DateTime dateTime)
        => new()
        {
            Id = id,
            Year = dateTime.Year,
            Month = dateTime.Month,
            Day = dateTime.Day,
            Hour = dateTime.Hour,
            Minute = dateTime.Minute,
            Second = dateTime.Second,
        };
}
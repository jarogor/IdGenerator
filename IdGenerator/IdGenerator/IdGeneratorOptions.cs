namespace IdGenerator.IdGenerator;

/// <summary>
/// Опции для генератора идентификаторов
/// </summary>
public sealed class IdGeneratorOptions
{
    /// <summary>
    /// Максимальное значение счетчика
    /// </summary>
    public uint IdLimit { get; init; } = 9999;
}
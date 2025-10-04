namespace IdGenerator.IdGenerator;

/// <summary>
/// Сервис для генерации идентификаторов
/// </summary>
public static class IdGeneratorService
{
    private static uint _counter = 0;
    private static long _state = 0;

    private static readonly object Lock = new();

    /// <summary>
    /// Генерация идентификатора
    /// </summary>
    /// <param name="idLimit"> Максимальное значение идентификатора </param>
    public static IdGeneratorResult GenerateId(uint idLimit)
    {
        lock (Lock)
        {
            var partDatetime = DateTime.Now;

            if (ActualizeState(partDatetime))
            {
                _counter = 0;
            }
            else if (_counter >= idLimit)
            {
                return IdGeneratorResult.CreateError();
            }

            var id = _counter;

            _counter++;

            return IdGeneratorResult.CreateSuccess(id, partDatetime);
        }
    }

    /// <summary> Актуализация состояния </summary>
    private static bool ActualizeState(DateTime newState)
    {
        var truncatedNow = TruncateToSeconds(newState).Ticks;

        if (_state == truncatedNow)
        {
            return false;
        }

        _state = truncatedNow;

        return true;
    }

    /// <summary> Обрезка даты с точностью до секунд </summary>
    private static DateTime TruncateToSeconds(DateTime dt)
        => new(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
}
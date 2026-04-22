namespace IdGenerator.IdGenerator;

/// <summary> Сервис для генерации идентификаторов </summary>
public static class IdGeneratorService
{
    private static uint s_counter;
    private static long s_state;

    private static readonly object Lock = new();

    /// <summary> Генерация идентификатора </summary>
    /// <param name="idLimit"> Максимальное значение идентификатора </param>
    public static IdGeneratorResult GenerateId(uint idLimit)
    {
        lock (Lock) {
            var partDatetime = DateTime.Now;

            if (ActualizeState(partDatetime)) {
                s_counter = 0;
            } else if (s_counter >= idLimit) {
                return IdGeneratorResult.CreateError();
            }

            var id = s_counter;

            s_counter++;

            return IdGeneratorResult.CreateSuccess(id, partDatetime);
        }
    }

    /// <summary> Актуализация состояния </summary>
    private static bool ActualizeState(DateTime newState)
    {
        var truncatedNow = TruncateToSeconds(newState).Ticks;

        if (s_state == truncatedNow) {
            return false;
        }

        s_state = truncatedNow;

        return true;
    }

    /// <summary> Обрезка даты с точностью до секунд </summary>
    private static DateTime TruncateToSeconds(DateTime dt)
        => new(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
}

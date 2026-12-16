public sealed class InvalidPeriodException : Exception
{
    public InvalidPeriodException(DateOnly start, DateOnly end)
        : base($"Дата начала {start:dd.MM.yyyy} позже даты окончания {end:dd.MM.yyyy}.")
    {
    }
}
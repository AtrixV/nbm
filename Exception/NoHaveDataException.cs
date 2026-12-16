public sealed class NoHaveDataException : Exception
{
  public NoHaveDataException(DateOnly date)
      : base($"{date} - нет данных")
  {
  }
}
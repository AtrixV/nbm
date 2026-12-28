public class DatabaseConfigerationTests
{
  [Fact]
  public void CreateOptions_WhenSQLiteSelected_UsesSQLite()
  {
    // Arrange — подготавливаем входные данные
    var provider = DatabaseProvider.SQLite;
    var connectionString = "Data Source=test.db";

    // Act — вызываем твой метод
    var options = DatabaseConfigeration.CreateOptions(
        provider,
        connectionString);

    using var context = new ApplicationContext(options);

    // Assert — проверяем результат
    Assert.Equal(
        "Microsoft.EntityFrameworkCore.Sqlite",
        context.Database.ProviderName);
  }

  [Fact]
  public void CreateOptions_WhenProviderIsUnknown_ThrowsException()
  {
    // В enum нет значения 999
    var provider = (DatabaseProvider)999;
    var connectionString = "Data Source=test.db";

    Assert.Throws<NotSupportedException>(() =>
        DatabaseConfigeration.CreateOptions(
            provider,
            connectionString));
  }

  [Fact]
  public void CheckUrl_WhenCultureIsRu_ISOFormat()
  {
    
  }
}
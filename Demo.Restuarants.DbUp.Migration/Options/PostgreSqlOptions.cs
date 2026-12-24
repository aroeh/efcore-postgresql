namespace Demo.Restuarants.DbUp.Migration.Options;

public record PostgreSqlOptions
{
    public const string ConfigKey = "Api:Settings:PostgreSql";

    public string? ConnectionString { get; set; }
}

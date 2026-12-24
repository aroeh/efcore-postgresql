namespace Demo.Restuarants.Infrastructure.PostgreSQL.Options;

public record PostgreSqlOptions
{
    public const string ConfigKey = "Api:Settings:PostgreSql";

    public string? ConnectionString { get; set; }
}

namespace Demo.Restuarants.Shared.Utils;

public static class StringHelpers
{
    public const string DefaultILikeEscape = "\\";

    /// <summary>
    /// Adds escape characters to the string for PostgreSQL ILike operations.
    /// </summary>
    /// <param name="value">String value to be formatted for PostgreSQL ILike Operations.</param>
    /// <param name="escape">Escape string sequence to use when formatting the string.  If not provided defaults to "\\".</param>
    /// <returns>String with escape character formatting on wildcard characters.</returns>
    public static string AddEscapeForILike(string value, string escape = "\\")
    {
        return value
            .Replace("\\", $"{escape}\\")
            .Replace("%", $"{escape}%")
            .Replace("_", $"{escape}_");
    }

    /// <summary>
    /// Formats the string to be used in PostgreSQL ILike operations.
    /// </summary>
    /// <param name="value">String value to be formatted for PostgreSQL ILike Operations.</param>
    /// <returns>String with escape characters formatted with "%" wildcards wrapping the value.  ex:  "%myvalue%"</returns>
    public static string FormatForILike(string value)
    {
        return $"%{AddEscapeForILike(value)}%";
    }
}

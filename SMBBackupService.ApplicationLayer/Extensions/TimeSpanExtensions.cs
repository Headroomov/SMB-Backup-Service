using System.Globalization;

namespace SMBBackupService.ApplicationLayer.Extensions;

public static class TimeSpanExtensions
{
    private const string DurationFormat = @"d\d\ h\h\ m\m\ s\s";

    public static bool TryParseDuration(string? input, out TimeSpan result, IFormatProvider? formatProvider = null, TimeSpanStyles styles = TimeSpanStyles.None)
    {
        result = default;

        if (string.IsNullOrWhiteSpace(input) == true)
            return false;

        formatProvider ??= CultureInfo.InvariantCulture;

        return TimeSpan.TryParseExact(input: input,
                                      format: DurationFormat,
                                      formatProvider: formatProvider,
                                      styles: styles,
                                      result: out result);
    }

    public static TimeSpan ParseDuration(string? input, IFormatProvider? formatProvider = null, TimeSpanStyles styles = TimeSpanStyles.None)
    {
        if (input is null)
            throw new ArgumentNullException(nameof(input));

        if (TryParseDuration(input, out TimeSpan result, formatProvider, styles) == false)
            throw new FormatException($"Cannot parse duration from value '{input}'.");

        return result;
    }

    public static string ToDurationString(this TimeSpan value, IFormatProvider? formatProvider = null)
    {
        formatProvider ??= CultureInfo.InvariantCulture;

        return value.ToString(DurationFormat, formatProvider);
    }
}
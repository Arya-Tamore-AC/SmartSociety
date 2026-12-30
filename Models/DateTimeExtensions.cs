using System;
using System.Globalization;

namespace SmartSociety.Models;

public static class DateTimeExtensions
{
    private static readonly TimeSpan IndiaOffset = TimeSpan.FromMinutes(330);

    public static string Ist(this DateTime value)
    {
        // This project writes UTC. MySQL DATETIME can return it as Unspecified.
        DateTime utc = value.Kind == DateTimeKind.Local
            ? value.ToUniversalTime()
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        return new DateTimeOffset(utc).ToOffset(IndiaOffset)
            .ToString("dd-MM-yyyy hh:mm tt", CultureInfo.InvariantCulture);
    }

    public static string Ist(this DateTime? value) =>
        value.HasValue ? value.Value.Ist() : "-";
}

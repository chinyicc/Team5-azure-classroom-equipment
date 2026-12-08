using System.Globalization;

namespace Team5.Mvc.Helpers
{
    // The API stores times in UTC; the website shows them in Toronto time.
    public static class CampusTime
    {
        private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

        public static DateTime ToCampus(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

        public static string Format(DateTime utc) =>
            ToCampus(utc).ToString("MMM d, yyyy h:mm tt", CultureInfo.InvariantCulture);

        public static string FormatTime(DateTime utc) =>
            ToCampus(utc).ToString("h:mm tt", CultureInfo.InvariantCulture);
    }
}
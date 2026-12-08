using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Team5.Api.Tests.Integration
{
    public static class TestHelpers
    {
        public const string Password = "Team5Pass!";
        public const string Student = "emma.wilson@example.com";      
        public const string OtherStudent = "liam.martin@example.com"; 
        public const string Admin = "alex.morgan@example.com";   

        public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public static async Task<HttpClient> LoginAsync(Team5ApiFactory factory, string email)
        {
            HttpClient client = factory.CreateClient();
            HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return client;
        }

        public static (DateTimeOffset Start, DateTimeOffset End) Slot(int daysFromNow, int startHour, int hours)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");
            var date = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone).Date.AddDays(daysFromNow);
            while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                date = date.AddDays(1);
            }

            var localStart = date.AddHours(startHour);
            var start = new DateTimeOffset(localStart, zone.GetUtcOffset(localStart)).ToUniversalTime();
            return (start, start.AddHours(hours));
        }

        public static Task<HttpResponseMessage> BookAsync(HttpClient client, int resourceId, DateTimeOffset start, DateTimeOffset end)
        {
            return client.PostAsJsonAsync("/api/reservations", new { resourceId, startTime = start, endTime = end });
        }

        public static async Task<T> ReadAsync<T>(HttpResponseMessage response)
        {
            return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
    }
}
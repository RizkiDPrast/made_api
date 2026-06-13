using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace made_api.Classes
{
    public static class Extensions
    {
        public static String SafePath(this String path)
        {
            if (String.IsNullOrWhiteSpace(path)) return Guid.NewGuid().ToString();

            var regex = new Regex(@"[!@#$%^&*\(\)/?<>,\\:;{}\[\]']", RegexOptions.IgnoreCase);
            path = regex.Replace(path, "_");
            return path.Replace(" ", "_");

        }

        public static String ToLocalString(this DateTime date, bool withDays = true)
        {
            var format = (withDays ? "dddd, " : "") + " dd MMMM yyyy";
            return date.ToString(format, new CultureInfo("id-ID"));
        }

        public static bool IsWithinNext(this DateTime d, int days)
        {
            d = d.ToLocalTime();
            var m1 = DateTime.Now;
            var m2 = m1.AddDays(days);

            return d > m1 && d < m2;
        }

        public static bool IsDateEqualsWith(this DateTime d, DateTime d2)
        {
            d = d.ToLocalTime();
            d2 = d2.ToLocalTime();

            return d.Year == d2.Year && d.Month == d2.Month && d.Day == d2.Month;
        }

        public static void UseGlobalExceptionHandler(this IApplicationBuilder app, ILogger logger)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Use(async (context, next) =>
                {
                    await next.Invoke();
                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature != null)
                    {
                        logger.LogError($"[GlobalErrorhandler] Something went wrong: {contextFeature.Error}");
                    }
                });
            });
        }

    }
}
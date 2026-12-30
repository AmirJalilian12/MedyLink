using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace MedyLink.Models;

public static class Display
{
    public static string Title(this Enum value) =>
        value.GetType().GetField(value.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();

    public static string Fa(this string value) =>
        string.Concat(value.Select(character => char.IsAsciiDigit(character) ? "۰۱۲۳۴۵۶۷۸۹"[character - '0'] : character));

    public static string Money(this long amount) =>
        amount.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '٬').Fa();

    public static string Date(DateTime? date) => date.HasValue
        ? DateTime.SpecifyKind(date.Value, DateTimeKind.Utc).AddMinutes(210)
            .ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-IR")).Fa()
        : "بدون اشتراک";
}

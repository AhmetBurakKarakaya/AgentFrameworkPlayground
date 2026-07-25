using System.Globalization;

namespace ActionItemAgent.ActionItems;

/// <summary>
/// Toplantı notlarındaki göreli tarih ifadelerini ("yarın", "cuma", "ay sonu") gerçek takvim
/// tarihine çevirir. Durum tutmaz; sonuç yalnızca parametrelere bağlıdır.
/// </summary>
internal static class DueDateResolver
{
    /// <summary>Küçük harfe çevirmenin Türkçe kurallarına (I→ı, İ→i) uymasını sağlayan kültür.</summary>
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>
    /// Gün adları. Sıralama önemlidir: önek eşleşmesi kullanıldığı için "cumartesi" ve "pazartesi",
    /// kendilerini önekleyen "cuma" ve "pazar"dan önce gelmek zorundadır.
    /// </summary>
    private static readonly (string Name, DayOfWeek Day)[] WeekDays =
    [
        ("cumartesi", DayOfWeek.Saturday),
        ("pazartesi", DayOfWeek.Monday),
        ("çarşamba", DayOfWeek.Wednesday),
        ("perşembe", DayOfWeek.Thursday),
        ("salı", DayOfWeek.Tuesday),
        ("cuma", DayOfWeek.Friday),
        ("pazar", DayOfWeek.Sunday)
    ];

    /// <summary>
    /// Göreli tarih ifadesini toplantı tarihine göre çözer; ifade tanınmazsa <see langword="null"/>
    /// döner. Referans tarih sistem saatinden okunmaz, parametre olarak alınır: not toplantıdan
    /// günler sonra işlenebilir ve gizli bir saat bağımlılığı fonksiyonu test edilemez kılardı.
    /// </summary>
    /// <param name="expression">Nottaki ifade (ör. "cumaya kadar", "yarın", "ay sonu").</param>
    /// <param name="meetingDate">İfadenin göreli olduğu toplantı tarihi.</param>
    public static DateOnly? Resolve(string expression, DateOnly meetingDate)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return null;
        }

        // "Cuma'ya kadar" gibi ekli yazımları da yakalayabilmek için önek eşleşmesi kullanılıyor.
        var normalized = expression.Trim().ToLower(Turkish);

        if (normalized.StartsWith("bugün", StringComparison.Ordinal))
        {
            return meetingDate;
        }

        if (normalized.StartsWith("yarın", StringComparison.Ordinal))
        {
            return meetingDate.AddDays(1);
        }

        if (normalized.StartsWith("öbür gün", StringComparison.Ordinal))
        {
            return meetingDate.AddDays(2);
        }

        if (normalized.StartsWith("haftaya", StringComparison.Ordinal) ||
            normalized.StartsWith("gelecek hafta", StringComparison.Ordinal))
        {
            return meetingDate.AddDays(7);
        }

        if (normalized.StartsWith("ay sonu", StringComparison.Ordinal))
        {
            return LastDayOfMonth(meetingDate);
        }

        foreach (var (name, day) in WeekDays)
        {
            if (normalized.StartsWith(name, StringComparison.Ordinal))
            {
                return NextOccurrence(meetingDate, day);
            }
        }

        return null;
    }

    /// <summary>
    /// Verilen tarihten sonraki ilk <paramref name="target"/> gününü döner. Toplantı zaten o güne
    /// denk geliyorsa bir sonraki hafta alınır: cuma günü "cumaya kadar" denmesi, aynı günü değil
    /// gelecek cumayı kasteder.
    /// </summary>
    private static DateOnly NextOccurrence(DateOnly from, DayOfWeek target)
    {
        var daysAhead = ((int)target - (int)from.DayOfWeek + 7) % 7;

        return from.AddDays(daysAhead == 0 ? 7 : daysAhead);
    }

    /// <summary>Verilen tarihin içinde bulunduğu ayın son gününü döner.</summary>
    private static DateOnly LastDayOfMonth(DateOnly date)
        => new(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
}

using ActionItemAgent.ActionItems;
using System.Text.Json;

namespace ActionItemAgent.Agent;

/// <summary>
/// Agent'ın metin cevabını <see cref="ActionItem"/> listesine çevirir. Format prompt ile
/// istendiği için garanti değildir; bu sınıf modelin sapabileceği yerleri tolere eder.
/// </summary>
internal static class ActionItemParser
{
    /// <summary>Web varsayılanları camelCase alan adlarını ve büyük/küçük harf duyarsız eşleşmeyi getirir.</summary>
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>Cevabı ayrıştırır; metin boşsa boş liste döner.</summary>
    /// <exception cref="JsonException">Cevap geçerli JSON değilse.</exception>
    public static IReadOnlyList<ActionItem> Parse(string? responseText)
    {
        if (string.IsNullOrWhiteSpace(responseText))
        {
            return [];
        }

        var json = StripCodeFence(responseText.Trim());

        return JsonSerializer.Deserialize<ActionItem[]>(json, Options) ?? [];
    }

    /// <summary>
    /// Cevap markdown kod bloğuna sarılmışsa (```json ... ```) içindeki metni çıkarır.
    /// Talimatta yasaklanmış olsa da modeller zaman zaman bu alışkanlığa döner.
    /// </summary>
    private static string StripCodeFence(string text)
    {
        if (!text.StartsWith("```", StringComparison.Ordinal))
        {
            return text;
        }

        var firstLineBreak = text.IndexOf('\n');

        if (firstLineBreak < 0)
        {
            return text;
        }

        var withoutOpeningFence = text[(firstLineBreak + 1)..];
        var closingFence = withoutOpeningFence.LastIndexOf("```", StringComparison.Ordinal);

        return closingFence < 0 ? withoutOpeningFence : withoutOpeningFence[..closingFence];
    }
}

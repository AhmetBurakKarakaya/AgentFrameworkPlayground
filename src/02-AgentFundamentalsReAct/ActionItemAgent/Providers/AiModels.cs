namespace ActionItemAgent.Providers;

/// <summary>
/// Kullanılacak model isimleri. Ortama göre değişmedikleri için ortam değişkeni değil sabittirler;
/// Azure üzerinde bu değer deployment adına karşılık gelir.
/// </summary>
internal static class AiModels
{
    public const string Chat = "gpt-5-mini";
}

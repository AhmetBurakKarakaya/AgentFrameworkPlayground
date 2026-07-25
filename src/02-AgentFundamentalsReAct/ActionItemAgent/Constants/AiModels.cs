namespace ActionItemAgent.Constants;

/// <summary>
/// Kullanılacak model isimleri. <see cref="EnvVarNames"/>'in aksine bunlar ortama göre değişmeyen,
/// projeye özgü tasarım kararlarıdır — bu yüzden ortam değişkeni değil, <c>const</c> olarak tutulur.
/// Ayırt edici soru şudur: "bu değer makineden makineye değişir mi?"
/// <para>
/// OpenAI protokolünde bu alanın adı <c>model</c>'dir. Azure üzerinde çalışırken buraya modelin
/// kendi adı değil, kaynakta açılan <i>deployment</i> adı yazılır (bu projede ikisi aynı tutuldu).
/// </para>
/// </summary>
internal static class AiModels
{
    public const string Chat = "gpt-5-mini";
}

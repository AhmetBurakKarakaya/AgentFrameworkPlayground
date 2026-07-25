namespace ActionItemAgent.Constants;

/// <summary>
/// AI sağlayıcısına bağlanmak için okunan ortam değişkenlerinin isimleri.
/// Bu değerler makineden makineye değiştiği (herkesin kendi endpoint'i vardır) ve API anahtarı bir
/// sır olduğu (koda yazılırsa git geçmişine sızar) için sabit değil, ortam değişkeni olarak okunur.
/// <para>
/// İsimlerde sağlayıcı adı bilinçli olarak geçmez: hangi sağlayıcıya bağlanıldığı bilgisi kodda
/// değil, değişkenin <i>değerinde</i> durur.
/// </para>
/// </summary>
internal static class EnvVarNames
{
    public const string Endpoint = "AI_ENDPOINT";
    public const string ApiKey = "AI_API_KEY";
}

namespace ActionItemAgent.Providers;

/// <summary>
/// Bağlantı bilgilerinin okunduğu ortam değişkenlerinin isimleri. Sağlayıcı adı bilinçli olarak
/// geçmez: hangi sağlayıcı olduğu kodda değil, değişkenin değerinde durur.
/// </summary>
internal static class EnvVarNames
{
    public const string Endpoint = "AI_ENDPOINT";
    public const string ApiKey = "AI_API_KEY";
}

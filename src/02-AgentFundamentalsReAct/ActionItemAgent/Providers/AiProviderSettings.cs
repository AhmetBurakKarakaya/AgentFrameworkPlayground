using System.Text;

namespace ActionItemAgent.Providers;

/// <summary>AI istemcisini kurmak için gereken, ortamdan okunmuş ve doğrulanmış ayarlar.</summary>
/// <param name="Endpoint">Sağlayıcının OpenAI uyumlu taban adresi — kaynağın kökü değil, tam adres (Azure için <c>.../openai/v1/</c>); kök verilirse HTTP 404 alınır.</param>
/// <param name="ApiKey">Sağlayıcının API anahtarı; sırdır, çıktıya basılmaz (bkz. <see cref="PrintMembers"/>).</param>
/// <param name="ChatModel">Chat istekleri için kullanılacak model adı (Azure'da deployment adı).</param>
internal sealed record AiProviderSettings(Uri Endpoint, string ApiKey, string ChatModel)
{
    /// <summary><c>ToString()</c> çıktısını sır olmayan alanlarla sınırlar; aksi hâlde <see cref="ApiKey"/> loga/konsola sızardı.</summary>
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"Endpoint = {Endpoint}, ChatModel = {ChatModel}");
        return true;
    }

    /// <summary>Ortam değişkenini okur; tanımsız veya boşsa anlaşılır bir mesajla hemen durdurur (fail fast).</summary>
    /// <exception cref="InvalidOperationException">Değişken tanımlı değilse veya boşsa.</exception>
    private static string RequireEnv(string variableName)
    {
        var value = Environment.GetEnvironmentVariable(variableName);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"'{variableName}' ortam değişkeni tanımlı değil. Lütfen tanımlayıp IDE'yi yeniden başlat.");
        }

        return value;
    }

    /// <summary>Ortam değişkenlerinden ve <see cref="AiModels"/> sabitlerinden kullanıma hazır bir ayar örneği oluşturur.</summary>
    /// <exception cref="InvalidOperationException">Gerekli ortam değişkenlerinden biri eksikse.</exception>
    public static AiProviderSettings FromEnvironment()
    {
        var endpoint = RequireEnv(EnvVarNames.Endpoint);
        var apiKey = RequireEnv(EnvVarNames.ApiKey);

        return new AiProviderSettings(
            Endpoint: new Uri(endpoint.TrimEnd('/') + "/"),
            ApiKey: apiKey,
            ChatModel: AiModels.Chat
        );
    }
}

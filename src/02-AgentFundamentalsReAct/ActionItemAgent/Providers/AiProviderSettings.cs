using ActionItemAgent.Constants;
using System.Text;

namespace ActionItemAgent.Providers;

/// <summary>
/// AI istemcisini kurmak için gereken ayarları bir arada tutan immutable tip.
/// Değerlerin nereden okunduğu (ortam değişkeni, sabit) bu tipin içinde kalır; tüketiciler
/// <see cref="FromEnvironment"/> ile hazır ve doğrulanmış bir örnek alır.
/// <para>
/// Hangi sağlayıcıya bağlanıldığı bilgisi bu tipte hiç geçmez; yalnızca <see cref="Endpoint"/>'in
/// değerinde durur. Böylece sağlayıcı değiştirmek kod değil, konfigürasyon değişikliğidir.
/// </para>
/// </summary>
/// <param name="Endpoint">
/// Sağlayıcının OpenAI uyumlu taban adresi — kaynağın kökü değil, istemcinin doğrudan
/// kullanabileceği tam adres. Azure için <c>https://&lt;kaynak&gt;.services.ai.azure.com/openai/v1/</c>,
/// Ollama için <c>http://localhost:11434/v1/</c> gibi. Kökün verilmesi çalışma zamanında HTTP 404
/// ile sonuçlanır, çünkü istemci adrese yalnızca <c>chat/completions</c> gibi son eki ekler.
/// </param>
/// <param name="ApiKey">Sağlayıcının API anahtarı. Sırdır; bkz. <see cref="PrintMembers"/>.</param>
/// <param name="ChatModel">
/// Chat istekleri için kullanılacak model adı. OpenAI protokolünde bu alanın adı <c>model</c>'dir;
/// Azure üzerinde çalışırken buraya kaynakta açılan deployment adı yazılır.
/// </param>
internal sealed record AiProviderSettings(Uri Endpoint, string ApiKey, string ChatModel)
{
    /// <summary>
    /// Record'un otomatik <c>ToString()</c> çıktısını daraltır: varsayılan davranış tüm
    /// property'leri bastığı için <see cref="ApiKey"/> loga/konsola sızardı. Bu tanımla
    /// çıktıya yalnızca sır olmayan alanlar girer.
    /// </summary>
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"Endpoint = {Endpoint}, ChatModel = {ChatModel}");
        return true;
    }

    /// <summary>
    /// Verilen ortam değişkenini okur; tanımsız veya boşsa uygulamayı anlaşılır bir mesajla
    /// hemen durdurur (fail fast). Böylece eksik yapılandırma, ilerideki kriptik bir HTTP
    /// hatası yerine daha başlangıçta fark edilir.
    /// </summary>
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

    /// <summary>
    /// Ortam değişkenlerinden (endpoint, API key) ve <see cref="AiModels"/>
    /// sabitlerinden kullanıma hazır bir ayar örneği oluşturur.
    /// </summary>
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

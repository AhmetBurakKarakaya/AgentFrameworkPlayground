using System.Text;

namespace ContentAnalysisKit.Providers;

/// <summary>
/// Azure OpenAI bağlantısı için gereken ortam değişkenlerinin isimlerini merkezi olarak tutar.
/// Bu değerler ortama göre değiştiği (her geliştiricinin/ortamın kendi endpoint+key'i olduğu) için
/// koddan sabit (const) olarak değil, environment variable olarak okunur — bkz. <see cref="AzureOpenAiSettings.RequireEnv"/>.
/// </summary>
internal static class EnvVarNames
{
    public const string AzureOpenAiEndpoint = "AZURE_OPENAI_ENDPOINT";
    public const string AzureOpenAiApiKey = "AZURE_OPENAI_API_KEY";
}

/// <summary>
/// Azure OpenAI üzerinde kullanılacak deployment (dağıtım) isimlerini tutar.
/// <see cref="EnvVarNames"/>'in aksine bunlar ortamdan bağımsız, projeye özgü sabit değerler
/// olduğu için environment variable değil, const olarak tanımlandı — gereksiz env okuması yapılmaz.
/// </summary>
internal static class AzureOpenAiDeployments
{
    public const string Chat = "gpt-5-mini";
    public const string Embedding = "text-embedding-3-small";
}

/// <summary>
/// Azure OpenAI istemcisini kurmak için gereken tüm ayarları bir arada tutan immutable (record) tip.
/// <see cref="FromEnvironment"/> factory metodu ile ortam değişkenlerinden ve <see cref="AzureOpenAiDeployments"/>
/// sabitlerinden oluşturulur; böylece <see cref="AiClientFactory"/> gibi tüketiciler ortam değişkeni
/// okuma detayıyla hiç ilgilenmez, hazır ve doğrulanmış bir <see cref="AzureOpenAiSettings"/> alır.
/// </summary>
/// <param name="Endpoint">Azure OpenAI kaynağının endpoint URI'si.</param>
/// <param name="ApiKey">
/// Azure OpenAI kaynağının API anahtarı. Asla loglanmamalı/console'a yazdırılmamalıdır — bu kural
/// yoruma bırakılmayıp <see cref="PrintMembers"/> ile tip tarafından zorunlu kılınmıştır.
/// </param>
/// <param name="ChatDeployment">Chat işlemleri için kullanılacak deployment adı.</param>
/// <param name="EmbeddingDeployment">Embedding işlemleri için kullanılacak deployment adı.</param>
public sealed record AzureOpenAiSettings(
    Uri Endpoint,
    string ApiKey,
    string ChatDeployment,
    string EmbeddingDeployment)
{
    /// <summary>
    /// Record'un otomatik ürettiği <see cref="ToString"/> çıktısını daraltır. Varsayılan davranış
    /// TÜM public property'leri bastığı için <c>Console.WriteLine(settings)</c> gibi masum görünen
    /// bir satır <see cref="ApiKey"/>'i düz metin olarak ekrana/loga düşürürdü. Bu tanım sayesinde
    /// sır olan alan çıktıya hiçbir zaman dahil edilmez.
    /// <para>
    /// Bu record <c>sealed</c> olduğu için derleyici <c>PrintMembers</c>'ı sanal (virtual) değil
    /// <c>private</c> üretir — kalıtım söz konusu olmadığından sanal olmasına gerek yoktur. Bu yüzden
    /// burada <c>protected override</c> değil, aynı imzayla <c>private</c> bir tanım yapılır; aksi
    /// hâlde derleyici CS8879 ("must be private") hatası verir.
    /// </para>
    /// </summary>
    /// <param name="builder">Record'un <see cref="ToString"/> implementasyonunun sağladığı tampon.</param>
    /// <returns>Tampona en az bir üye yazıldığını belirtmek için daima <see langword="true"/>.</returns>
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"Endpoint = {Endpoint}, ChatDeployment = {ChatDeployment}, EmbeddingDeployment = {EmbeddingDeployment}");
        return true;
    }

    /// <summary>
    /// Belirtilen ortam değişkenini okur; tanımlı değilse veya boşsa uygulamayı erken ve anlaşılır
    /// bir hatayla durdurur (fail fast). <see cref="InvalidOperationException"/> kullanılır çünkü
    /// sorun çağıranın verdiği bir parametreden değil, dış ortamın (environment) yanlış/eksik
    /// yapılandırılmış olmasından kaynaklanıyor.
    /// </summary>
    /// <param name="variableName">Okunacak ortam değişkeninin adı (bkz. <see cref="EnvVarNames"/>).</param>
    /// <returns>Ortam değişkeninin değeri.</returns>
    /// <exception cref="InvalidOperationException">
    /// Değişken tanımlı değilse veya sadece boşluk karakterlerinden oluşuyorsa fırlatılır.
    /// </exception>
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
    /// Ortam değişkenlerinden (endpoint, api key) ve <see cref="AzureOpenAiDeployments"/> sabitlerinden
    /// tam ve doğrulanmış bir <see cref="AzureOpenAiSettings"/> örneği oluşturur.
    /// </summary>
    /// <returns>Kullanıma hazır <see cref="AzureOpenAiSettings"/> örneği.</returns>
    /// <exception cref="InvalidOperationException">
    /// Gerekli ortam değişkenlerinden biri eksikse fırlatılır (bkz. <see cref="RequireEnv"/>).
    /// </exception>
    public static AzureOpenAiSettings FromEnvironment()
    {
        var endpoint = RequireEnv(EnvVarNames.AzureOpenAiEndpoint);
        var apiKey = RequireEnv(EnvVarNames.AzureOpenAiApiKey);

        return new AzureOpenAiSettings(
            Endpoint: new Uri(endpoint),
            ApiKey: apiKey,
            ChatDeployment: AzureOpenAiDeployments.Chat,
            EmbeddingDeployment: AzureOpenAiDeployments.Embedding);
    }
}

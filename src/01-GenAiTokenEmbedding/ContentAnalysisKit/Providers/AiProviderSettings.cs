using System.Text;

namespace ContentAnalysisKit.Providers;

/// <summary>
/// AI sağlayıcısına bağlanmak için gereken ortam değişkenlerinin isimlerini merkezi olarak tutar.
/// Bu değerler ortama göre değiştiği (her geliştiricinin/ortamın kendi endpoint+key'i olduğu) için
/// koddan sabit (const) olarak değil, environment variable olarak okunur — bkz.
/// <see cref="AiProviderSettings.RequireEnv"/>.
/// <para>
/// İsimler bilinçli olarak sağlayıcıdan bağımsız: hangi sağlayıcıya bağlanıldığı bilgisi kodda
/// değil, değişkenin <i>değerinde</i> durur. Böylece Azure'dan OpenAI'ye ya da yerel bir modele
/// (Ollama, vLLM) geçmek tek satır kod değiştirmeyi değil, yalnızca ortam değişkenini
/// güncellemeyi gerektirir.
/// </para>
/// </summary>
internal static class EnvVarNames
{
    public const string Endpoint = "AI_ENDPOINT";
    public const string ApiKey = "AI_API_KEY";
}

/// <summary>
/// Kullanılacak model isimlerini tutar. <see cref="EnvVarNames"/>'in aksine bunlar ortamdan
/// bağımsız, projeye özgü sabit değerler olduğu için environment variable değil, const olarak
/// tanımlandı — gereksiz env okuması yapılmaz.
/// <para>
/// OpenAI protokolünde bu alanın adı <c>model</c>'dir. Azure üzerinde çalışırken buraya modelin
/// kendi adı değil, kaynak üzerinde açılan <i>deployment</i> adı yazılır (bu projede ikisi aynı
/// tutuldu); doğrudan OpenAI'de ise model kimliği (ör. <c>gpt-4o-mini</c>) yazılır.
/// </para>
/// </summary>
internal static class AiModels
{
    public const string Chat = "gpt-5-mini";
    public const string Embedding = "text-embedding-3-small";
}

/// <summary>
/// AI istemcisini kurmak için gereken tüm ayarları bir arada tutan immutable (record) tip.
/// <see cref="FromEnvironment"/> factory metodu ile ortam değişkenlerinden ve <see cref="AiModels"/>
/// sabitlerinden oluşturulur; böylece <see cref="AiClientFactory"/> gibi tüketiciler ortam değişkeni
/// okuma detayıyla hiç ilgilenmez, hazır ve doğrulanmış bir <see cref="AiProviderSettings"/> alır.
/// </summary>
/// <param name="Endpoint">
/// Sağlayıcının OpenAI uyumlu taban adresi — yani istemcinin doğrudan kullanabileceği tam adres,
/// çevrilmesi gereken bir kök değil. Azure için <c>https://&lt;kaynak&gt;.services.ai.azure.com/openai/v1/</c>,
/// Ollama için <c>http://localhost:11434/v1/</c> gibi. Bu ayrımın koda değil ortam değişkeninin
/// değerine bırakılması, sağlayıcı değişikliğini kod değişikliği olmaktan çıkarır.
/// </param>
/// <param name="ApiKey">
/// Sağlayıcının API anahtarı. Asla loglanmamalı/console'a yazdırılmamalıdır — bu kural yoruma
/// bırakılmayıp <see cref="PrintMembers"/> ile tip tarafından zorunlu kılınmıştır.
/// </param>
/// <param name="ChatModel">Chat işlemleri için kullanılacak model/deployment adı.</param>
/// <param name="EmbeddingModel">Embedding işlemleri için kullanılacak model/deployment adı.</param>
public sealed record AiProviderSettings(
    Uri Endpoint,
    string ApiKey,
    string ChatModel,
    string EmbeddingModel)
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
        builder.Append($"Endpoint = {Endpoint}, ChatModel = {ChatModel}, EmbeddingModel = {EmbeddingModel}");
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
    /// Ortam değişkenlerinden (endpoint, api key) ve <see cref="AiModels"/> sabitlerinden
    /// tam ve doğrulanmış bir <see cref="AiProviderSettings"/> örneği oluşturur.
    /// </summary>
    /// <returns>Kullanıma hazır <see cref="AiProviderSettings"/> örneği.</returns>
    /// <exception cref="InvalidOperationException">
    /// Gerekli ortam değişkenlerinden biri eksikse fırlatılır (bkz. <see cref="RequireEnv"/>).
    /// </exception>
    public static AiProviderSettings FromEnvironment()
    {
        var endpoint = RequireEnv(EnvVarNames.Endpoint);
        var apiKey = RequireEnv(EnvVarNames.ApiKey);

        return new AiProviderSettings(
            // Sondaki '/' garanti altına alınıyor: bazı istemciler taban adresi göreli yollarla
            // birleştirdiği için '/' ile bitmeyen bir adres son yol parçasını kaybettirebilir.
            Endpoint: new Uri(endpoint.TrimEnd('/') + "/"),
            ApiKey: apiKey,
            ChatModel: AiModels.Chat,
            EmbeddingModel: AiModels.Embedding);
    }
}

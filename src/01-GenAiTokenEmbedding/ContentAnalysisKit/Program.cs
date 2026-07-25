// ContentAnalysisKit — Ders 1 (Token, Cost, Embedding) demo giriş noktası.
// Bu dosya, üç modülü (TokenCost, Providers, Similarity) tek bir konsol akışında sırayla çalıştırır.
// Ayarlar (AzureOpenAiSettings) ve factory (AiClientFactory) burada bir kez oluşturulur,
// tüm demo metotlarına parametre olarak geçirilir — her demo kendi client'ını kurmaz.

using ContentAnalysisKit.Providers;
using ContentAnalysisKit.Similarity;
using ContentAnalysisKit.TokenCost;
using Microsoft.Extensions.AI;

var settings = AzureOpenAiSettings.FromEnvironment();
var factory = new AiClientFactory(settings);


RunTokenCostDemo();
await RunChatDemo(factory);
await RunEmbeddingDemo(factory);
await RunSimilarityDemo(factory);

#region Helpers

/// <summary>
/// DEMO 1: gpt-4o ve gpt-4o-mini için örnek bir metnin token sayısını ve tahmini USD maliyetini
/// hesaplayıp konsola yazar. Ağ çağrısı gerektirmez (tokenizer tamamen lokal çalışır).
/// </summary>
static void RunTokenCostDemo()
{
    Console.WriteLine("────────────────────────────────");
    Console.WriteLine("DEMO 1: Token Counting and Cost Estimation");
    Console.WriteLine("────────────────────────────────");

    const string sampleText = "Lorem Ipsum is simply dummy text of the printing";
    var models = new[] { "gpt-4o", "gpt-4o-mini" };

    foreach (var model in models)
    {
        var tokenCount = TokenCounter.CountTokens(model, sampleText);
        var estimatedCost = CostEstimator.EstimateCost(model, tokenCount);

        Console.WriteLine($"{model,-14} | {tokenCount,5} token | tahmini maliyet: ${estimatedCost:F6}");
    }
}

/// <summary>
/// DEMO 2: Azure OpenAI chat deployment'ına basit bir mesaj gönderip yanıtı konsola yazar.
/// Provider-agnostic <see cref="IChatClient"/> soyutlaması üzerinden çalışır.
/// </summary>
/// <param name="factory">Chat client'ı oluşturmak için kullanılan factory.</param>
static async Task RunChatDemo(AiClientFactory factory)
{
    Console.WriteLine("────────────────────────────────");
    Console.WriteLine("DEMO 2: Azure OpenAI Chat");
    Console.WriteLine("────────────────────────────────");

    var chatClient = factory.CreateChatClient();
    var response = await chatClient.GetResponseAsync("Merhaba, çalışıyor musun?");
    Console.WriteLine(response.Text);
}

/// <summary>
/// DEMO 3: Örnek bir metni embed edip dönen vektörün boyutunu (dimension) konsola yazar.
/// text-embedding-3-small için beklenen boyut 1536'dır.
/// </summary>
/// <param name="factory">Embedding üreticiyi oluşturmak için kullanılan factory.</param>
static async Task RunEmbeddingDemo(AiClientFactory factory)
{
    Console.WriteLine("────────────────────────────────");
    Console.WriteLine("DEMO 3: Azure OpenAI Embedding");
    Console.WriteLine("────────────────────────────────");

    var embeddingGenerator = factory.CreateEmbeddingGenerator();
    var result = await embeddingGenerator.GenerateAsync(["test metni"]);
    var embedding = result[0];
    Console.WriteLine($"Embedding boyutu: {embedding.Vector.Length}");
}

/// <summary>
/// DEMO 4: <see cref="ArchiveSimilaritySearch"/> kullanarak sabit bir arşivi embed eder, bir taslak
/// metinle karşılaştırır ve en benzer 3 arşiv metnini skorlarıyla birlikte konsola yazar.
/// Arşiv kasıtlı olarak farklı konularda metinler içerir (uzaktan çalışma, AI/agent, kahve demleme,
/// hibrit çalışma) — amaç, alakasız içeriğin düşük skor alıp elenmesini doğrulamak.
/// </summary>
/// <param name="factory">Embedding üreticiyi oluşturmak için kullanılan factory.</param>
static async Task RunSimilarityDemo(AiClientFactory factory)
{
    Console.WriteLine("────────────────────────────────");
    Console.WriteLine("DEMO 4: Archive Similarity Search");
    Console.WriteLine("────────────────────────────────");

    var archiveTexts = new[]
    {
        "Uzaktan çalışan ekipler için en büyük zorluk, senkron olmayan iletişimi doğru yönetmek. Günlük stand-up toplantıları yerine yazılı, asenkron güncellemeler genellikle daha az kesinti yaratır ve farklı saat dilimlerindeki ekip üyelerinin kendi hızlarında katkı sağlamasına imkan tanır.",
        "Büyük dil modelleri artık sadece metin üretmiyor, tool calling sayesinde harici sistemlere de erişebiliyor — bir hava durumu API'sini çağırabiliyor, bir veritabanında arama yapabiliyor. Bu, ajan (agent) mimarilerinin temelini oluşturuyor: model karar veriyor, araçlar işi yapıyor.",
        "Filtre kahve demlerken suyun sıcaklığı kritik önemde — 92-96°C arası ideal aralık kabul edilir. Çok sıcak su aşırı ekstraksiyona, çok soğuk su ise yetersiz ekstraksiyona ve sulu bir tada yol açar.",
        "Hibrit çalışma modelinde takımların en çok şikayet ettiği konu, ofiste olanlarla evden bağlananlar arasındaki bilgi asimetrisi. Toplantı notlarını herkesin erişebileceği ortak bir yere yazmak, bu asimetriyi büyük ölçüde azaltıyor."
    };

    const string draftText = "Dağıtık ekiplerde toplantıları herkesin katılabileceği şekilde kayıt altına almak ve yazılı özetlemek, zaman dilimi farkından kaynaklanan kopukluğu azaltmanın en etkili yollarından biri.";

    var search = new ArchiveSimilaritySearch(factory.CreateEmbeddingGenerator());
    var archive = await search.EmbedArchiveAsync(archiveTexts);
    var results = await search.FindMostSimilarAsync(draftText, archive, topN: 3);

    foreach (var result in results)
    {
        Console.WriteLine($"{result.Score:F4} | {result.Text}");
    }
}

#endregion

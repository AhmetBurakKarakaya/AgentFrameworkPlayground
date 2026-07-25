using Microsoft.Extensions.AI;

namespace ContentAnalysisKit.Similarity;

/// <summary>
/// Bir taslak (draft) metni, önceden embed edilmiş bir arşivle karşılaştırıp en benzer içerikleri
/// bulan servis. Embedding üretimi için somut bir sağlayıcıya değil, <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/>
/// soyutlamasına bağımlı (constructor injection) — böylece bu sınıf Azure OpenAI'a değil, herhangi
/// bir embedding sağlayıcısına karşı çalışabilir.
/// </summary>
public sealed class ArchiveSimilaritySearch
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;

    /// <summary>
    /// Kullanılacak embedding üretici enjekte edilerek servis kurulur.
    /// </summary>
    /// <param name="embeddingGenerator">Metinleri embedding vektörüne çevirmek için kullanılacak üretici.</param>
    public ArchiveSimilaritySearch(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
    {
        _embeddingGenerator = embeddingGenerator;
    }

    /// <summary>
    /// Verilen taslak metni embed eder, arşivdeki her kayıtla cosine similarity skorunu hesaplar
    /// ve en benzer <paramref name="topN"/> sonucu, skora göre büyükten küçüğe sıralı döner.
    /// </summary>
    /// <param name="draftText">Arşivle karşılaştırılacak taslak metin.</param>
    /// <param name="archive">Önceden embed edilmiş arşiv kayıtları (bkz. <see cref="EmbedArchiveAsync"/>).</param>
    /// <param name="topN">Döndürülecek en benzer sonuç sayısı.</param>
    /// <returns>Skora göre azalan sırada, en fazla <paramref name="topN"/> adet <see cref="SimilarityResult"/>.</returns>
    public async Task<IReadOnlyList<SimilarityResult>> FindMostSimilarAsync(
        string draftText,
        IReadOnlyList<ArchiveEntry> archive,
        int topN)
    {
        // 1. draftText için embedding oluştur

        var draftResult = await _embeddingGenerator.GenerateAsync([draftText]);
        var draftEmbedding = draftResult[0].Vector;

        // 2. archive'deki her entry için cosine similarity score'u hesapla

        var results = new List<SimilarityResult>();

        foreach (var entry in archive)
        {
            var score = CosineSimilarity.Calculate(draftEmbedding, entry.Embedding);
            results.Add(new SimilarityResult(entry.Text, score));
        }

        // 3. Score'a göre büyükten küçüğe sırala, ilk topN taneyi dön

        return results
            .OrderByDescending(r => r.Score)
            .Take(topN)
            .ToList();
    }

    /// <summary>
    /// Verilen metin listesini tek bir toplu (batch) çağrıyla embed edip <see cref="ArchiveEntry"/>
    /// listesine dönüştürür. Metin başına ayrı bir <c>GenerateAsync</c> çağrısı yapmak yerine tüm
    /// listeyi tek seferde göndermek, gereksiz ağ round-trip'lerini önler ve daha verimlidir.
    /// </summary>
    /// <param name="texts">Embed edilecek arşiv metinleri.</param>
    /// <returns>Her metnin orijinal haliyle embedding'ini eşleştiren <see cref="ArchiveEntry"/> listesi.</returns>
    public async Task<IReadOnlyList<ArchiveEntry>> EmbedArchiveAsync(IReadOnlyList<string> texts)
    {
        var embeddings = await _embeddingGenerator.GenerateAsync(texts);

        var entries = new List<ArchiveEntry>();
        for (var i = 0; i < texts.Count; i++)
        {
            entries.Add(new ArchiveEntry(texts[i], embeddings[i].Vector));
        }

        return entries;
    }
}

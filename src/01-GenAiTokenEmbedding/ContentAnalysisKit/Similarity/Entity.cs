namespace ContentAnalysisKit.Similarity;

/// <summary>
/// Arşivdeki bir metni ve bu metnin önceden hesaplanmış embedding vektörünü bir arada tutan immutable tip.
/// Embedding'in önceden hesaplanıp saklanması, her benzerlik aramasında arşivi yeniden embed etmeyi
/// önler (embedding çağrıları hem yavaş hem maliyetlidir).
/// </summary>
/// <param name="Text">Arşivdeki orijinal metin.</param>
/// <param name="Embedding">Metnin embedding vektörü.</param>
public sealed record ArchiveEntry(string Text, ReadOnlyMemory<float> Embedding);

/// <summary>
/// Bir benzerlik arama sonucunu temsil eder: arşivdeki bir metin ve bu metnin arama metnine
/// (draft) olan cosine similarity skoru.
/// </summary>
/// <param name="Text">Arşivdeki metin.</param>
/// <param name="Score">
/// Cosine similarity skoru; -1 ile 1 arasında, 1'e yaklaştıkça metinler anlamsal olarak daha benzer.
/// </param>
public sealed record SimilarityResult(string Text, double Score);

namespace ContentAnalysisKit.Similarity;

/// <summary>
/// İki embedding vektörü arasındaki anlamsal benzerliği cosine similarity formülüyle hesaplayan
/// stateless yardımcı sınıf. Formül: dot(a,b) / (||a|| * ||b||) — yani vektörlerin nokta çarpımının,
/// büyüklüklerinin (norm) çarpımına bölümü.
/// </summary>
public static class CosineSimilarity
{
    /// <summary>
    /// İki vektörün nokta çarpımını (dot product) hesaplar: elemanların ikili çarpımlarının toplamı.
    /// </summary>
    /// <param name="a">Birinci vektör.</param>
    /// <param name="b">İkinci vektör; <paramref name="a"/> ile aynı uzunlukta olmalıdır.</param>
    /// <returns>Nokta çarpım sonucu.</returns>
    // İki vektörün eleman eleman çarpımlarının toplamı (dot product).
    // ReadOnlySpan<float> parametre aldı çünkü bu private, kısa ömürlü, tamamen
    // senkron bir yardımcı metot — Span burada en hızlı seçenek, kopyalama yok.
    private static double Dot(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        double sum = 0;
        for (var i = 0; i < a.Length; i++)
        {
            sum += a[i] * b[i];
        }
        return sum;
    }

    /// <summary>
    /// İki embedding vektörü arasındaki cosine similarity skorunu hesaplar.
    /// </summary>
    /// <param name="a">Birinci embedding vektörü.</param>
    /// <param name="b">İkinci embedding vektörü.</param>
    /// <returns>
    /// -1 ile 1 arasında bir benzerlik skoru; 1'e yaklaştıkça vektörler yönsel olarak daha benzer,
    /// yani metinler anlamsal olarak daha yakın kabul edilir.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="a"/> ve <paramref name="b"/> farklı uzunluktaysa fırlatılır.
    /// </exception>
    // Dışa açık metot Memory alıyor çünkü çağıran taraf (Embedding<float>.Vector)
    // sana Memory olarak veriyor — sen burada onu Span'a çevirip kullanacaksın.
    public static double Calculate(ReadOnlyMemory<float> a, ReadOnlyMemory<float> b)
    {
        // Farklı boyuttaki vektörleri karşılaştırmak matematiksel olarak anlamsız —
        // sessizce yanlış bir sonuç üretmek yerine hemen (fail fast) durduruyoruz.
        if (a.Length != b.Length)
        {
            throw new ArgumentException(
                $"Vektör boyutları eşleşmiyor: a.Length={a.Length}, b.Length={b.Length}.");
        }

        // .Span: Memory'i, indeksleyip döngüde kullanabileceğin bir Span'a çevirir.
        // Bu bir kopyalama DEĞİL, aynı belleğe bakan farklı bir "görünüm".
        var spanA = a.Span;
        var spanB = b.Span;

        var dotProduct = Dot(spanA, spanB);

        // norm(x) = x'in kendisiyle dot product'ının karekökü — Dot metodunu
        // tekrar kullanıyoruz, üçüncü kez ayrı bir döngü yazmıyoruz.
        var normA = Math.Sqrt(Dot(spanA, spanA));
        var normB = Math.Sqrt(Dot(spanB, spanB));

        return dotProduct / (normA * normB);
    }
}

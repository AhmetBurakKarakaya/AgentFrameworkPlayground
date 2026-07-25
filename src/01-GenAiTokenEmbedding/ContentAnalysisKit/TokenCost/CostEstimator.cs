namespace ContentAnalysisKit.TokenCost;

/// <summary>
/// Token sayısından USD cinsinden tahmini maliyet hesaplayan yardımcı sınıf.
/// Fiyatlar, milyon token başına USD olarak sabit bir sözlükte tutulur (bkz. <see cref="PricePerMillionTokensUsd"/>).
/// Stateless olduğu için static olarak tasarlandı — <see cref="TokenCounter"/> ile aynı gerekçe.
/// </summary>
public static class CostEstimator
{
    /// <summary>
    /// Model başına milyon token fiyatı (USD). Değerler <c>m</c> suffix'i ile decimal literal
    /// olarak yazılır — <c>(decimal)4.00</c> gibi double'dan cast etmek yerine, çünkü double→decimal
    /// cast'i olası hassasiyet (precision) kaybına yol açabilir.
    /// </summary>
    private static readonly Dictionary<string, decimal> PricePerMillionTokensUsd = new()
    {
        ["gpt-4o"] = 4.00m,
        ["gpt-4o-mini"] = 0.24m
    };

    /// <summary>
    /// Verilen model ve token sayısına göre tahmini USD maliyeti hesaplar.
    /// </summary>
    /// <param name="modelName">Fiyat sözlüğünde tanımlı olması gereken model adı.</param>
    /// <param name="tokenCount">Maliyeti hesaplanacak token sayısı.</param>
    /// <returns>Tahmini maliyet (USD).</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="modelName"/> için fiyat bilgisi tanımlı değilse fırlatılır.
    /// </exception>
    public static decimal EstimateCost(string modelName, int tokenCount)
    {
        if (!PricePerMillionTokensUsd.TryGetValue(modelName, out var pricePerMillion))
            throw new ArgumentException($"'{modelName}' için fiyat bilgisi tanımlı değil. Bilinen modeller: {string.Join(", ", PricePerMillionTokensUsd.Keys)}", nameof(modelName));

        return tokenCount * (pricePerMillion / 1_000_000);
    }
}

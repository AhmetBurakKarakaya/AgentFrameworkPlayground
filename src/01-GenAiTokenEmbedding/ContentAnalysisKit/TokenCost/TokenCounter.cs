using Microsoft.ML.Tokenizers;

namespace ContentAnalysisKit.TokenCost;

/// <summary>
/// Verilen bir model için metnin kaç token'a karşılık geldiğini hesaplayan yardımcı sınıf.
/// Stateless (durum tutmayan) bir helper olduğu için static olarak tasarlandı.
/// </summary>
public static class TokenCounter
{
    /// <summary>
    /// Belirtilen modelin tokenizer'ını kullanarak <paramref name="text"/> içindeki token sayısını döner.
    /// </summary>
    /// <param name="modelName">
    /// Tokenizer'ı belirlemek için kullanılan model adı (ör. "gpt-4o", "gpt-4o-mini").
    /// <see cref="TiktokenTokenizer.CreateForModel"/> bu isme göre doğru tokenizer'ı (ör. o200k_base) seçer.
    /// </param>
    /// <param name="text">Token sayısı hesaplanacak metin.</param>
    /// <returns><paramref name="text"/>'in <paramref name="modelName"/> tokenizer'ına göre token sayısı.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="modelName"/> veya <paramref name="text"/> null ise fırlatılır.
    /// </exception>
    public static int CountTokens(string modelName, string text)
    {
        ArgumentNullException.ThrowIfNull(modelName);
        ArgumentNullException.ThrowIfNull(text);

        var model = TiktokenTokenizer.CreateForModel(modelName);
        return model.CountTokens(text);
    }
}

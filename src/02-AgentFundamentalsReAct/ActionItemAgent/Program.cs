// ActionItemAgent — Ders 2 (Agent'ın 3 sütunu, ReAct, prompt teknikleri) giriş noktası.
//
// Checkpoint 1 (smoke test): Henüz agent yok. Bu aşamanın tek amacı, agent katmanını kurmadan
// önce ALTTAKİ katmanın (sağlayıcı bağlantısı + IChatClient) ayakta olduğunu doğrulamak.
// Böylece sonraki adımda bir hata çıkarsa şüpheli tek bir yerde kalır: agent tarafı.

using ActionItemAgent.Providers;
using Microsoft.Extensions.AI;

try
{
    var settings = AiProviderSettings.FromEnvironment();
    var factory = new ChatClientFactory(settings);
    var chatClient = factory.CreateChatClient();

    Console.WriteLine($"Bağlantı kuruluyor -> {settings}");

    var response = await chatClient.GetResponseAsync("Tek cümleyle kendini tanıt.");

    Console.WriteLine(response.Text);
}
catch (InvalidOperationException ex)
{
    // Yapılandırma hatası (eksik ortam değişkeni). İstisna bilgi kaynağında (RequireEnv)
    // fırlatılıyor, ne yapılacağına karar verebilen yerde — yani burada — yakalanıyor:
    // bir konsol uygulamasında doğru tepki, anlaşılır bir mesaj basıp sessizce çıkmak.
    Console.WriteLine($"Yapılandırma hatası: {ex.Message}");
}

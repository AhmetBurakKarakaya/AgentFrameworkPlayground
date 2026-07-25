// ActionItemAgent — Ders 2 (Agent'ın 3 sütunu, ReAct, prompt teknikleri) giriş noktası.
//
// Burası composition root: parçalar (ayarlar, sohbet istemcisi, ekip dizini, agent) burada
// bir araya getirilir. Sınıfların hiçbiri kendi bağımlılığını kendisi kurmaz.

using ActionItemAgent.ActionItems;
using ActionItemAgent.Agent;
using ActionItemAgent.Providers;
using System.Text.Json;

const string meetingNote =
    """
    Sprint planlama toplantısı

    - Ayşe API testlerini cumaya kadar tamamlayacak.
    - Mehmet login ekranındaki doğrulama hatalarını düzeltecek, acelesi yok.
    - Burak deployment pipeline'ını haftaya kadar yenileyecek.
    - Zeynep ay sonuna kadar müşteri geri bildirimlerini derleyip özet çıkaracak.
    - Kerem'den yeni logo tasarımını yarına kadar istememiz gerekiyor.
    """;

var meetingDate = new DateOnly(2026, 7, 22); // Çarşamba

try
{
    var settings = AiProviderSettings.FromEnvironment();
    var chatClient = new ChatClientFactory(settings).CreateChatClient();
    var directory = new TeamDirectory();

    var agent = ActionItemAgentFactory.Create(chatClient, directory, meetingDate);

    Console.WriteLine($"Toplantı tarihi: {meetingDate:yyyy-MM-dd dddd}");
    Console.WriteLine("Agent çalışıyor...\n");

    var response = await agent.RunAsync(meetingNote);

    Console.WriteLine("--- HAM ÇIKTI ---");
    Console.WriteLine(response.Text);

    var actionItems = ActionItemParser.Parse(response.Text);

    Console.WriteLine($"\n--- AKSİYON MADDELERİ ({actionItems.Count}) ---");

    foreach (var item in actionItems)
    {
        var dueDate = item.DueDate?.ToString("yyyy-MM-dd") ?? "tarih yok";

        Console.WriteLine($"{item.Assignee,-16} | {dueDate,-10} | {item.Description}");
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Yapılandırma hatası: {ex.Message}");
}
catch (JsonException ex)
{
    // Format prompt ile isteniyor, garanti edilmiyor: model bazen şemadan sapabilir.
    // Ham çıktı yukarıda basıldığı için nerede saptığı gözle görülebilir.
    Console.WriteLine($"\nCevap beklenen JSON biçiminde değil: {ex.Message}");
}

Console.ReadKey();

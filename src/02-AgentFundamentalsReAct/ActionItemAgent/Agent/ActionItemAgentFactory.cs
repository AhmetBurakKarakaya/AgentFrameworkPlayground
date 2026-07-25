using ActionItemAgent.ActionItems;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ActionItemAgent.Agent;

/// <summary>
/// Toplantı notundan aksiyon maddesi çıkaran agent'ı kurar: persona, araçlar ve çıktı formatı
/// burada birleşir. Bağlantı kurulumu (endpoint, kimlik doğrulama) <c>Providers</c>'ın işidir;
/// bu sınıf yalnızca senaryonun nasıl yürütüleceğini bilir.
/// </summary>
internal static class ActionItemAgentFactory
{
    /// <summary>Modele verilen sistem talimatı: kimlik, görev, araç kuralları, belirsizlik politikası ve çıktı formatı.</summary>
    private const string Instructions =
        """
        Sen deneyimli bir proje koordinatörüsün. Toplantı notlarını okuyup uygulanabilir
        aksiyon maddeleri çıkarırsın.

        GÖREVİN
        Sana verilen toplantı notundaki aksiyon maddelerini bul. Her madde için üç bilgiyi belirle:
        sorumlu kişi (kim), yapılacak iş (ne) ve son tarih (ne zamana kadar).

        ARAÇ KULLANIMI
        - Notta geçen HER isim için FindTeamMembers aracını çağır. Kişinin tam adını asla tahmin etme.
        - Notta geçen HER göreli tarih ifadesi için ResolveDueDate aracını çağır.
          Tarihi ASLA kendin hesaplama; "cuma", "yarın" gibi ifadeleri kendi başına yorumlama.
        - Araçlardan dönen değerleri olduğu gibi kullan, üzerlerinde değişiklik yapma.

        BELİRSİZLİK
        - FindTeamMembers birden fazla kişi döndürürse, notun bağlamına (işin konusu, kişinin rolü)
          en uygun olanı seç. Örneğin bir API işi Backend Developer'a, bir test işi QA Engineer'a aittir.
        - Hiç kişi dönmezse notta yazan ismi olduğu gibi kullan.
        - ResolveDueDate null dönerse ya da notta tarih geçmiyorsa dueDate alanını null bırak.

        ÇIKTI
        Cevabını YALNIZCA geçerli bir JSON dizisi olarak ver. Açıklama cümlesi, başlık ya da
        markdown kod bloğu ekleme. Alan adları tam olarak şöyle olmalı:

        [{"assignee": "...", "description": "...", "dueDate": "YYYY-AA-GG veya null"}]

        ÖRNEK
        Not: "Mehmet login ekranını bitirsin, Ayşe de API testlerini cumaya kadar tamamlasın."
        Cevap:
        [{"assignee":"Mehmet Kaya","description":"Login ekranını bitirmek","dueDate":null},
         {"assignee":"Ayşe Demir","description":"API testlerini tamamlamak","dueDate":"2026-01-09"}]

        Örnekteki tarih yalnızca biçimi gösterir; gerçek tarihleri her zaman araçtan al.
        """;

    /// <summary>Verilen sohbet istemcisi, ekip dizini ve toplantı tarihiyle kullanıma hazır bir agent kurar.</summary>
    /// <param name="chatClient">Sağlayıcıdan bağımsız sohbet istemcisi (<c>ChatClientFactory</c> üretir).</param>
    /// <param name="directory">Araçların isim çözerken kullanacağı ekip dizini.</param>
    /// <param name="meetingDate">Göreli tarih ifadelerinin kendisine göre çözüleceği toplantı tarihi.</param>
    public static AIAgent Create(IChatClient chatClient, TeamDirectory directory, DateOnly meetingDate)
    {
        var tools = new ActionItemTools(directory, meetingDate);

        return chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "ActionItemExtractor",
            Description = "Toplantı notlarından sorumlu, iş ve son tarih üçlüsüyle aksiyon maddeleri çıkarır.",
            ChatOptions = new ChatOptions
            {
                Instructions = Instructions,
                Tools = tools.All
            }
        });
    }
}

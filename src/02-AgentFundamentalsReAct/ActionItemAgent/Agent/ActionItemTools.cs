using ActionItemAgent.ActionItems;
using Microsoft.Extensions.AI;
using System.ComponentModel;

namespace ActionItemAgent.Agent;

/// <summary>
/// Yerel sınıfların yeteneklerini LLM'in çağırabileceği araçlara dönüştüren sarmalayıcı.
/// Attribute'lardaki metinler modele gönderilen şemanın parçasıdır, yani yorum değil talimattır.
/// </summary>
internal sealed class ActionItemTools(TeamDirectory directory, DateOnly meetingDate)
{
    private IList<AITool>? _tools;

    /// <summary>
    /// Metotların şemaya çevrilmiş hali; şema üretimi maliyetli olduğu için bir kez kurulup saklanır.
    /// Değiştirilebilir <c>IList</c> dönmesi bilinçlidir: <c>ChatOptions.Tools</c> bu tipi bekliyor.
    /// </summary>
    public IList<AITool> All => _tools ??=
    [
        AIFunctionFactory.Create(FindTeamMembers),
        AIFunctionFactory.Create(ResolveDueDate)
    ];

    [Description("Toplantı notunda geçen kısmi veya tam bir isimle ekip dizininde arama yapar. " +
                 "Aynı ada sahip birden fazla kişi olabileceği için birden çok sonuç dönebilir; " +
                 "hiç eşleşme yoksa boş liste döner.")]
    public IReadOnlyList<TeamMember> FindTeamMembers(
        [Description("Notta yazdığı haliyle kişi adı, ör. \"Ayşe\" veya \"Mehmet Kaya\".")]
        string partialName)
        => directory.Search(partialName);

    [Description("Toplantı notundaki göreli tarih ifadesini gerçek takvim tarihine çevirir. " +
                 "Tarih hesabını her zaman bu araçla yap, kendin hesaplama. " +
                 "İfade anlaşılamazsa null döner; bu, maddenin son tarihi olmadığı anlamına gelir.")]
    public DateOnly? ResolveDueDate(
        [Description("Nottaki göreli tarih ifadesi, ör. \"cuma\", \"yarın\", \"haftaya\", \"ay sonu\".")]
        string expression)
        => DueDateResolver.Resolve(expression, meetingDate);
}

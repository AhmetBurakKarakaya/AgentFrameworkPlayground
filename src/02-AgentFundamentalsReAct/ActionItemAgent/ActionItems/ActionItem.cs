namespace ActionItemAgent.ActionItems;

/// <summary>Toplantı notundan çıkarılan tek bir aksiyon maddesi: kim, ne, ne zamana kadar.</summary>
/// <param name="Assignee">Maddenin sorumlusu; ekip dizininden çözülmüş tam isim beklenir.</param>
/// <param name="Description">Yapılacak iş (<c>Task</c> adı <c>System.Threading.Tasks.Task</c>'ı gölgelediği için kullanılmadı).</param>
/// <param name="DueDate">Son tarih; tarihi olmayan maddelerde <see langword="null"/>. Saat bileşeni anlamsız olduğu için <c>DateOnly</c>.</param>
internal sealed record ActionItem(
    string Assignee,
    string Description,
    DateOnly? DueDate);

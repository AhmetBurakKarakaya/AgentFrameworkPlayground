using System.Globalization;

namespace ActionItemAgent.ActionItems;

/// <summary>
/// Ekip dizini. Veri şimdilik koda gömülü sahte bir listedir; gerçek bir kurulumda yerini
/// Entra ID, LDAP ya da bir veritabanı alır.
/// </summary>
internal sealed class TeamDirectory
{
    /// <summary>Aramanın Türkçe harf kurallarına (I/ı, İ/i) göre yapılmasını sağlayan kültür.</summary>
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    private readonly TeamMember[] _members =
    [
        new("Ayşe Yılmaz", "ayse.yilmaz@sirket.com", "Backend Developer"),
        new("Ayşe Demir", "ayse.demir@sirket.com", "QA Engineer"),
        new("Mehmet Kaya", "mehmet.kaya@sirket.com", "Frontend Developer"),
        new("Zeynep Arslan", "zeynep.arslan@sirket.com", "Product Owner"),
        new("Burak Şahin", "burak.sahin@sirket.com", "DevOps Engineer"),
        new("Elif Öztürk", "elif.ozturk@sirket.com", "UI/UX Designer"),
        new("Işıl Korkmaz", "isil.korkmaz@sirket.com", "Data Analyst")
    ];

    /// <summary>
    /// Adı verilen metni içeren kişileri döndürür; eşleşme yoksa boş liste. Belirsizliği (aynı ada
    /// sahip birden fazla kişi) çözmek çağıranın işi olduğu için tekil sonuç değil liste dönülür.
    /// </summary>
    /// <param name="partialName">Toplantı notunda geçen kısmi ya da tam isim (ör. "Ayşe").</param>
    public IReadOnlyList<TeamMember> Search(string partialName)
    {
        if (string.IsNullOrWhiteSpace(partialName))
        {
            return [];
        }

        var needle = partialName.Trim();

        return _members
            .Where(member => Turkish.CompareInfo.IndexOf(member.FullName, needle, CompareOptions.IgnoreCase) >= 0)
            .ToArray();
    }
}

namespace ActionItemAgent.ActionItems;

/// <summary>Ekip dizinindeki bir kişi.</summary>
/// <param name="FullName">Kişinin tam adı; aksiyon maddelerinde sorumlu olarak bu yazılır.</param>
/// <param name="Email">Kurumsal e-posta adresi.</param>
/// <param name="Role">Görev/unvan; aynı isimde birden fazla kişi olduğunda ayırt edici bilgi.</param>
internal sealed record TeamMember(
    string FullName,
    string Email,
    string Role);

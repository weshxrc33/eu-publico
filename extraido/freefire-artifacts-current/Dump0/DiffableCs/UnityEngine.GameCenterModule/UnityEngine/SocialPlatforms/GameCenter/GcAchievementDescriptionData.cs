// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.GameCenter
[RequiredByNativeCode]
internal struct GcAchievementDescriptionData // TypeDefIndex: 44314
{

	// Fields
	public string m_Identifier; // 0x0
	public string m_Title; // 0x8
	public Texture2D m_Image; // 0x10
	public string m_AchievedDescription; // 0x18
	public string m_UnachievedDescription; // 0x20
	public int m_Hidden; // 0x28
	public int m_Points; // 0x2C

	// Methods

	// RVA: 0x8DD2398 Offset: 0x8DD2398 VA: 0x8DD2398
	public AchievementDescription ToAchievementDescription() { }
}

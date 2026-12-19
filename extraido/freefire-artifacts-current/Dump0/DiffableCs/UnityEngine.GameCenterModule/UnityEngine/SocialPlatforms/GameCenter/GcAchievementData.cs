// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.GameCenter
[RequiredByNativeCode]
internal struct GcAchievementData // TypeDefIndex: 44315
{

	// Fields
	public string m_Identifier; // 0x0
	public double m_PercentCompleted; // 0x8
	public int m_Completed; // 0x10
	public int m_Hidden; // 0x14
	public int m_LastReportedDate; // 0x18

	// Methods

	// RVA: 0x8DD2540 Offset: 0x8DD2540 VA: 0x8DD2540
	public Achievement ToAchievement() { }
}

// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.GameCenter
[RequiredByNativeCode]
internal struct GcScoreData // TypeDefIndex: 44316
{

	// Fields
	public string m_Category; // 0x0
	public uint m_ValueLow; // 0x8
	public int m_ValueHigh; // 0xC
	public int m_Date; // 0x10
	public string m_FormattedValue; // 0x18
	public string m_PlayerID; // 0x20
	public int m_Rank; // 0x28

	// Methods

	// RVA: 0x8DD27B0 Offset: 0x8DD27B0 VA: 0x8DD27B0
	public Score ToScore() { }
}

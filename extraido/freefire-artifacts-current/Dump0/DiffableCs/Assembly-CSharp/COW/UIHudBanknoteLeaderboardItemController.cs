// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBanknoteLeaderboardItemController : UIBaseController // TypeDefIndex: 21124
{

	// Fields
	private UIHudControlLeaderboardItemView m_View; // 0xB0
	private Dictionary<int, UILabel> m_Type2Label; // 0xB8
	private LeaderboardData m_DataInfo; // 0xC0

	// Properties
	public LeaderboardData DataInfo { get; }

	// Methods

	// RVA: 0x33FEE70 Offset: 0x33FEE70 VA: 0x33FEE70
	public LeaderboardData get_DataInfo() { }

	// RVA: 0x33FEED0 Offset: 0x33FEED0 VA: 0x33FEED0
	public static ResourceID GetResourceID() { }

	// RVA: 0x33FEF7C Offset: 0x33FEF7C VA: 0x33FEF7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33FF340 Offset: 0x33FF340 VA: 0x33FF340
	public void SetTypes(EMatchResultPlayerInfoType type1, EMatchResultPlayerInfoType type2, EMatchResultPlayerInfoType type3) { }

	// RVA: 0x33FF260 Offset: 0x33FF260 VA: 0x33FF260
	public void SetDetailData(EMatchResultPlayerInfoType type, string text) { }

	// RVA: 0x33FF450 Offset: 0x33FF450 VA: 0x33FF450
	public void SetRankInfo(int rankLevel) { }

	// RVA: 0x33FF58C Offset: 0x33FF58C VA: 0x33FF58C
	public void SetDataInfo(LeaderboardData dataInfo) { }

	// RVA: 0x33FF1C8 Offset: 0x33FF1C8 VA: 0x33FF1C8
	private void SetBackground(bool isLocalPlayer) { }

	// RVA: 0x33FF68C Offset: 0x33FF68C VA: 0x33FF68C
	public void SetKillCount(int k) { }

	// RVA: 0x33FF754 Offset: 0x33FF754 VA: 0x33FF754
	public void SetDMG(int k) { }

	// RVA: 0x33FF81C Offset: 0x33FF81C VA: 0x33FF81C
	public void SetCapePointCount(int a) { }

	// RVA: 0x33FF8E4 Offset: 0x33FF8E4 VA: 0x33FF8E4
	public void .ctor() { }

	// RVA: 0x33FF99C Offset: 0x33FF99C VA: 0x33FF99C
	public void <>iFixBaseProxy_OnUIInit() { }
}

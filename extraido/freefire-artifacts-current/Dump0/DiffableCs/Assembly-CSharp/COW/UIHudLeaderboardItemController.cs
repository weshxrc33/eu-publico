// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLeaderboardItemController : UIBaseController // TypeDefIndex: 16298
{

	// Fields
	private UIHudLeaderboardItemView m_View; // 0xB0
	private LeaderboardData m_DataInfo; // 0xB8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xC0

	// Properties
	public LeaderboardData DataInfo { get; }

	// Methods

	// RVA: 0x1D10304 Offset: 0x1D10304 VA: 0x1D10304
	public LeaderboardData get_DataInfo() { }

	// RVA: 0x1D1035C Offset: 0x1D1035C VA: 0x1D1035C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D10400 Offset: 0x1D10400 VA: 0x1D10400 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D0EEEC Offset: 0x1D0EEEC VA: 0x1D0EEEC
	public void SetRankInfo(int rankLevel, int peakRankPos) { }

	// RVA: 0x1D0F050 Offset: 0x1D0F050 VA: 0x1D0F050
	public void SetRole(BadgeInfoInGame badgeInfoInGame) { }

	// RVA: 0x1D10680 Offset: 0x1D10680 VA: 0x1D10680
	private void UpdateHeadIcon() { }

	// RVA: 0x1D0EDF4 Offset: 0x1D0EDF4 VA: 0x1D0EDF4
	public void SetDataInfo(LeaderboardData dataInfo) { }

	// RVA: 0x1D105F0 Offset: 0x1D105F0 VA: 0x1D105F0
	private void SetBackground(bool isLocalPlayer) { }

	// RVA: 0x1D0F48C Offset: 0x1D0F48C VA: 0x1D0F48C
	public void SetKillCount(int k) { }

	// RVA: 0x1D0F6A0 Offset: 0x1D0F6A0 VA: 0x1D0F6A0
	public void SetDeadCount(int d) { }

	// RVA: 0x1D0F8B4 Offset: 0x1D0F8B4 VA: 0x1D0F8B4
	public void SetAssistCount(int a) { }

	// RVA: 0x1D0FAC8 Offset: 0x1D0FAC8 VA: 0x1D0FAC8
	public void SetTotalDamage(int dmg) { }

	// RVA: 0x1D107A8 Offset: 0x1D107A8 VA: 0x1D107A8
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x1D10B30 Offset: 0x1D10B30 VA: 0x1D10B30
	public void .ctor() { }

	// RVA: 0x1D10BB8 Offset: 0x1D10BB8 VA: 0x1D10BB8
	public void <>iFixBaseProxy_OnUIInit() { }
}

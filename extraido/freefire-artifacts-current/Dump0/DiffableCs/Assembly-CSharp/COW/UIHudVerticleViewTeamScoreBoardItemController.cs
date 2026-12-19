// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudVerticleViewTeamScoreBoardItemController : UIBaseController // TypeDefIndex: 23957
{

	// Fields
	private UIHudVerticleViewTeamScoreBoardItemView m_View; // 0xB0
	private Player m_Player; // 0xB8
	private bool hasReported; // 0xC0
	private bool m_IsSelf; // 0xC1
	private KOLJMDNLMBI m_Game; // 0xC8

	// Methods

	// RVA: 0x4203374 Offset: 0x4203374 VA: 0x4203374
	public static ResourceID GetResourceID() { }

	// RVA: 0x4203428 Offset: 0x4203428 VA: 0x4203428 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4203888 Offset: 0x4203888 VA: 0x4203888
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x4203984 Offset: 0x4203984 VA: 0x4203984 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x42018CC Offset: 0x42018CC VA: 0x42018CC
	public void ShowReportButton(bool show) { }

	// RVA: 0x42021E4 Offset: 0x42021E4 VA: 0x42021E4
	public void InitData(Player player, bool isLocalSelf) { }

	// RVA: 0x4202D30 Offset: 0x4202D30 VA: 0x4202D30
	public void RefreshHeadPic(int roleId) { }

	// RVA: 0x4202AB0 Offset: 0x4202AB0 VA: 0x4202AB0
	public int GetPlayerTeamIndex() { }

	// RVA: 0x4202850 Offset: 0x4202850 VA: 0x4202850
	public void ShowSelf(bool isShow) { }

	// RVA: 0x42030F8 Offset: 0x42030F8 VA: 0x42030F8
	public void RefreshData(VerticleViewPlayer player) { }

	// RVA: 0x4203AA4 Offset: 0x4203AA4 VA: 0x4203AA4
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x4203BAC Offset: 0x4203BAC VA: 0x4203BAC
	private void SetDeadBG(bool isDead) { }

	// RVA: 0x4203C28 Offset: 0x4203C28 VA: 0x4203C28
	public void UpdatePlayerData(Player player) { }

	// RVA: 0x4204204 Offset: 0x4204204 VA: 0x4204204
	private void UpdateTeamIndex(Player player) { }

	// RVA: 0x42043F8 Offset: 0x42043F8 VA: 0x42043F8
	private void OnPlayerAliveStateChanged(uint data) { }

	// RVA: 0x42045B4 Offset: 0x42045B4 VA: 0x42045B4
	private void OnClickReportBtn() { }

	// RVA: 0x4204760 Offset: 0x4204760 VA: 0x4204760
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x4204964 Offset: 0x4204964 VA: 0x4204964
	public void .ctor() { }

	// RVA: 0x42049EC Offset: 0x42049EC VA: 0x42049EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42049F4 Offset: 0x42049F4 VA: 0x42049F4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

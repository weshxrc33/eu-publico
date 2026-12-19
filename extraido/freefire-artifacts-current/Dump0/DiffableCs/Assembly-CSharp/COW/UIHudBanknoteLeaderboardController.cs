// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBanknoteLeaderboardController : UIBaseController // TypeDefIndex: 27780
{

	// Fields
	private UIHudControlLeaderboardView m_View; // 0xB0
	private Dictionary<HMGPJFPFGNN, LeaderboardData> m_ItemsBe4LocalPlayer; // 0xB8
	private Dictionary<HMGPJFPFGNN, UIHudBanknoteLeaderboardItemController> m_ItemControllers; // 0xC0
	private bool m_LocalPlayerAdded; // 0xC8
	private int m_LocalPlayerTeamId; // 0xCC
	private bool m_IsSPFactionUpdated; // 0xD0
	private EMatchResultPlayerInfoType m_MatchResultPlayerInfoType1; // 0xD4
	private EMatchResultPlayerInfoType m_MatchResultPlayerInfoType2; // 0xD8
	private EMatchResultPlayerInfoType m_MatchResultPlayerInfoType3; // 0xDC

	// Methods

	// RVA: 0x4F65244 Offset: 0x4F65244 VA: 0x4F65244
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F652F0 Offset: 0x4F652F0 VA: 0x4F652F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F65890 Offset: 0x4F65890 VA: 0x4F65890 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x4F65970 Offset: 0x4F65970 VA: 0x4F65970 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4F65D58 Offset: 0x4F65D58 VA: 0x4F65D58
	private void OnBtnCloseClick() { }

	// RVA: 0x4F65DCC Offset: 0x4F65DCC VA: 0x4F65DCC
	public void SetTitle(EMatchResultPlayerInfoType type1, EMatchResultPlayerInfoType type2, EMatchResultPlayerInfoType type3) { }

	// RVA: 0x4F65EE0 Offset: 0x4F65EE0 VA: 0x4F65EE0
	private void OnAddPlayer(GEvent param) { }

	// RVA: 0x4F66844 Offset: 0x4F66844 VA: 0x4F66844
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x4F66538 Offset: 0x4F66538 VA: 0x4F66538
	private void AddItemController(HMGPJFPFGNN pId, LeaderboardData dataInfo) { }

	// RVA: 0x4F66C28 Offset: 0x4F66C28 VA: 0x4F66C28
	private void OnKillCountChanged(uint playerID, int value) { }

	// RVA: 0x4F66D4C Offset: 0x4F66D4C VA: 0x4F66D4C
	private void OnDMGChanged(uint playerID, int value) { }

	// RVA: 0x4F66E70 Offset: 0x4F66E70 VA: 0x4F66E70
	private void OnSyncLeaderBoard(UiControlSyncLeaderboardContext ctx) { }

	// RVA: 0x4F67028 Offset: 0x4F67028 VA: 0x4F67028
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	[IDTag(1)]
	// RVA: 0x4F66AF0 Offset: 0x4F66AF0 VA: 0x4F66AF0
	private void UpdateFactionInfo() { }

	[IDTag(0)]
	// RVA: 0x4F669D0 Offset: 0x4F669D0 VA: 0x4F669D0
	private void UpdateFactionInfo(int localFactionID) { }

	// RVA: 0x4F67120 Offset: 0x4F67120 VA: 0x4F67120
	private void OnToggleRoundInfo() { }

	// RVA: 0x4F671DC Offset: 0x4F671DC VA: 0x4F671DC
	public void .ctor() { }

	// RVA: 0x4F672E8 Offset: 0x4F672E8 VA: 0x4F672E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F672F0 Offset: 0x4F672F0 VA: 0x4F672F0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x4F672F8 Offset: 0x4F672F8 VA: 0x4F672F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

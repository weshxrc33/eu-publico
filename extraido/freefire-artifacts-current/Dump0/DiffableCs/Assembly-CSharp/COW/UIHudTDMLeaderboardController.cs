// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTDMLeaderboardController : UIHUDTeamBattleScoreBoardController<UIHudCSLeaderboardItemController> // TypeDefIndex: 22111
{

	// Methods

	// RVA: 0x392F270 Offset: 0x392F270 VA: 0x392F270
	public static ResourceID GetResourceID() { }

	// RVA: 0x392F31C Offset: 0x392F31C VA: 0x392F31C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x392F404 Offset: 0x392F404 VA: 0x392F404 Slot: 56
	protected override void SetInfoType() { }

	// RVA: 0x392F658 Offset: 0x392F658 VA: 0x392F658 Slot: 58
	public override void RegisterUIEvent() { }

	// RVA: 0x392FA0C Offset: 0x392FA0C VA: 0x392FA0C Slot: 59
	public override void UnRegisterUIEvent() { }

	// RVA: 0x392FDC0 Offset: 0x392FDC0 VA: 0x392FDC0 Slot: 62
	protected override bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x392FF4C Offset: 0x392FF4C VA: 0x392FF4C Slot: 64
	protected override int SortPlayerData(Transform item2, Transform item1) { }

	// RVA: 0x3930170 Offset: 0x3930170 VA: 0x3930170
	private void Sort(HMGPJFPFGNN pId) { }

	// RVA: 0x3930278 Offset: 0x3930278 VA: 0x3930278 Slot: 69
	protected override void OnKillCountChanged(uint playerID, int value) { }

	// RVA: 0x3930398 Offset: 0x3930398 VA: 0x3930398 Slot: 70
	protected override void OnDeadCountChanged(uint playerID, int value) { }

	// RVA: 0x39304B8 Offset: 0x39304B8 VA: 0x39304B8 Slot: 71
	protected override void OnTotalDamageChanged(uint playerID, int value) { }

	// RVA: 0x39305D8 Offset: 0x39305D8 VA: 0x39305D8
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x39306D0 Offset: 0x39306D0 VA: 0x39306D0
	private void OnToggleRoundInfo() { }

	// RVA: 0x393078C Offset: 0x393078C VA: 0x393078C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3930894 Offset: 0x3930894 VA: 0x3930894
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x3930904 Offset: 0x3930904 VA: 0x3930904
	private void UpdateTeamScore(int teamIndex, int score) { }

	// RVA: 0x39309F0 Offset: 0x39309F0 VA: 0x39309F0
	public void .ctor() { }

	// RVA: 0x3930A48 Offset: 0x3930A48 VA: 0x3930A48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3930A4C Offset: 0x3930A4C VA: 0x3930A4C
	public void <>iFixBaseProxy_SetInfoType() { }

	// RVA: 0x3930A50 Offset: 0x3930A50 VA: 0x3930A50
	public void <>iFixBaseProxy_RegisterUIEvent() { }

	// RVA: 0x3930A54 Offset: 0x3930A54 VA: 0x3930A54
	public void <>iFixBaseProxy_UnRegisterUIEvent() { }

	// RVA: 0x3930A58 Offset: 0x3930A58 VA: 0x3930A58
	public bool <>iFixBaseProxy_IsTeamOnLeft(HMGPJFPFGNN P0) { }

	// RVA: 0x3930A88 Offset: 0x3930A88 VA: 0x3930A88
	public int <>iFixBaseProxy_SortPlayerData(Transform P0, Transform P1) { }

	// RVA: 0x3930A8C Offset: 0x3930A8C VA: 0x3930A8C
	public void <>iFixBaseProxy_OnKillCountChanged(uint P0, int P1) { }

	// RVA: 0x3930A90 Offset: 0x3930A90 VA: 0x3930A90
	public void <>iFixBaseProxy_OnDeadCountChanged(uint P0, int P1) { }

	// RVA: 0x3930A94 Offset: 0x3930A94 VA: 0x3930A94
	public void <>iFixBaseProxy_OnTotalDamageChanged(uint P0, int P1) { }

	// RVA: 0x3930A98 Offset: 0x3930A98 VA: 0x3930A98
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGiantTeamScoreController : UIHUDTeamBattleScoreBoardController<UIHudADSTeamScoreItemController> // TypeDefIndex: 16786
{

	// Methods

	// RVA: 0x1F312AC Offset: 0x1F312AC VA: 0x1F312AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F31358 Offset: 0x1F31358 VA: 0x1F31358 Slot: 58
	public override void RegisterUIEvent() { }

	// RVA: 0x1F317B0 Offset: 0x1F317B0 VA: 0x1F317B0 Slot: 59
	public override void UnRegisterUIEvent() { }

	// RVA: 0x1F31C08 Offset: 0x1F31C08 VA: 0x1F31C08 Slot: 57
	protected override ResourceID GetTitileResourceID() { }

	// RVA: 0x1F31CBC Offset: 0x1F31CBC VA: 0x1F31CBC Slot: 72
	protected virtual void OnEscotTimeChanged(uint id, ushort value1) { }

	// RVA: 0x1F31DBC Offset: 0x1F31DBC VA: 0x1F31DBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F31E9C Offset: 0x1F31E9C VA: 0x1F31E9C Slot: 56
	protected override void SetInfoType() { }

	// RVA: 0x1F320F0 Offset: 0x1F320F0 VA: 0x1F320F0
	protected void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x1F321F0 Offset: 0x1F321F0 VA: 0x1F321F0
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x1F3232C Offset: 0x1F3232C VA: 0x1F3232C
	private void OnCurrentMoveDistanceChanged(uint id) { }

	// RVA: 0x1F324D4 Offset: 0x1F324D4 VA: 0x1F324D4
	private void OnLastTeamScoreChanged(uint id) { }

	// RVA: 0x1F32260 Offset: 0x1F32260 VA: 0x1F32260
	private void UpdateTeamScore(int teamIndex, int score) { }

	// RVA: 0x1F3267C Offset: 0x1F3267C VA: 0x1F3267C
	private void Refresh1v1PlayerWin(object[] param) { }

	// RVA: 0x1F32834 Offset: 0x1F32834 VA: 0x1F32834
	public void .ctor() { }

	// RVA: 0x1F3288C Offset: 0x1F3288C VA: 0x1F3288C
	public void <>iFixBaseProxy_RegisterUIEvent() { }

	// RVA: 0x1F32890 Offset: 0x1F32890 VA: 0x1F32890
	public void <>iFixBaseProxy_UnRegisterUIEvent() { }

	// RVA: 0x1F32894 Offset: 0x1F32894 VA: 0x1F32894
	public ResourceID <>iFixBaseProxy_GetTitileResourceID() { }

	// RVA: 0x1F32898 Offset: 0x1F32898 VA: 0x1F32898
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F3289C Offset: 0x1F3289C VA: 0x1F3289C
	public void <>iFixBaseProxy_SetInfoType() { }
}

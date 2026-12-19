// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudADSTeamScoreController : UIHUDTeamBattleScoreBoardController<UIHudADSTeamScoreItemController> // TypeDefIndex: 15833
{

	// Methods

	// RVA: 0x1AFEFC0 Offset: 0x1AFEFC0 VA: 0x1AFEFC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AFF064 Offset: 0x1AFF064 VA: 0x1AFF064 Slot: 58
	public override void RegisterUIEvent() { }

	// RVA: 0x1AFF408 Offset: 0x1AFF408 VA: 0x1AFF408 Slot: 59
	public override void UnRegisterUIEvent() { }

	// RVA: 0x1AFF7AC Offset: 0x1AFF7AC VA: 0x1AFF7AC Slot: 57
	protected override ResourceID GetTitileResourceID() { }

	// RVA: 0x1AFF858 Offset: 0x1AFF858 VA: 0x1AFF858 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AFF930 Offset: 0x1AFF930 VA: 0x1AFF930 Slot: 56
	protected override void SetInfoType() { }

	// RVA: 0x1AFFB7C Offset: 0x1AFFB7C VA: 0x1AFFB7C
	protected void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x1AFFC74 Offset: 0x1AFFC74 VA: 0x1AFFC74
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x1AFFCDC Offset: 0x1AFFCDC VA: 0x1AFFCDC
	private void UpdateTeamScore(int teamIndex, int score) { }

	// RVA: 0x1AFFDA0 Offset: 0x1AFFDA0 VA: 0x1AFFDA0
	private void Refresh1v1PlayerWin(UiAds1v1PlayerWinContext ctx) { }

	// RVA: 0x1AFFFB4 Offset: 0x1AFFFB4 VA: 0x1AFFFB4
	public void .ctor() { }

	// RVA: 0x1B0000C Offset: 0x1B0000C VA: 0x1B0000C
	public void <>iFixBaseProxy_RegisterUIEvent() { }

	// RVA: 0x1B00010 Offset: 0x1B00010 VA: 0x1B00010
	public void <>iFixBaseProxy_UnRegisterUIEvent() { }

	// RVA: 0x1B00014 Offset: 0x1B00014 VA: 0x1B00014
	public ResourceID <>iFixBaseProxy_GetTitileResourceID() { }

	// RVA: 0x1B00018 Offset: 0x1B00018 VA: 0x1B00018
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B0001C Offset: 0x1B0001C VA: 0x1B0001C
	public void <>iFixBaseProxy_SetInfoType() { }
}

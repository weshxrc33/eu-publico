// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTokenLeaderboardController : UIHUDTeamBattleScoreBoardController<UIHUDTeamBattleScoreBoardItemController> // TypeDefIndex: 19303
{

	// Methods

	// RVA: 0x2B3E2D4 Offset: 0x2B3E2D4 VA: 0x2B3E2D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B3E380 Offset: 0x2B3E380 VA: 0x2B3E380 Slot: 58
	public override void RegisterUIEvent() { }

	// RVA: 0x2B3E5FC Offset: 0x2B3E5FC VA: 0x2B3E5FC Slot: 59
	public override void UnRegisterUIEvent() { }

	// RVA: 0x2B3E878 Offset: 0x2B3E878 VA: 0x2B3E878 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B3E958 Offset: 0x2B3E958 VA: 0x2B3E958 Slot: 56
	protected override void SetInfoType() { }

	// RVA: 0x2B3EBAC Offset: 0x2B3EBAC VA: 0x2B3EBAC
	private void OnTokenPlayerInfoChanged(UiHudTokenPlayerInfoChangedContext param) { }

	// RVA: 0x2B3ECF8 Offset: 0x2B3ECF8 VA: 0x2B3ECF8
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x2B3ED68 Offset: 0x2B3ED68 VA: 0x2B3ED68
	private void UpdateTeamScore(int teamIndex, int score) { }

	// RVA: 0x2B3EE34 Offset: 0x2B3EE34 VA: 0x2B3EE34
	public void .ctor() { }

	// RVA: 0x2B3EE8C Offset: 0x2B3EE8C VA: 0x2B3EE8C
	public void <>iFixBaseProxy_RegisterUIEvent() { }

	// RVA: 0x2B3EE90 Offset: 0x2B3EE90 VA: 0x2B3EE90
	public void <>iFixBaseProxy_UnRegisterUIEvent() { }

	// RVA: 0x2B3EE94 Offset: 0x2B3EE94 VA: 0x2B3EE94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B3EE98 Offset: 0x2B3EE98 VA: 0x2B3EE98
	public void <>iFixBaseProxy_SetInfoType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InfoType // TypeDefIndex: 19302
{

	// Fields
	public int value__; // 0x0
	public const UIHudTokenLeaderboardController.InfoType TokenCount = 0;
	public const UIHudTokenLeaderboardController.InfoType TotalScore = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudFootballGameRoundTransitionController : UIBaseController // TypeDefIndex: 14508
{

	// Fields
	private UIHudFootBallGameRoundTransitionView m_View; // 0xB0
	private string m_EntityID; // 0xB8
	private int m_MyScoreCached; // 0xC0
	private int m_OppoScoreCached; // 0xC4
	private float m_Time; // 0xC8
	private bool m_ScoreAnimTick; // 0xCC
	private List<GameObject> m_IncomeItemList; // 0xD0
	private UILabel m_WinTitle; // 0xD8
	private UILabel m_LoseTitle; // 0xE0
	private bool m_InitTeamInfo; // 0xE8

	// Methods

	// RVA: 0x16424FC Offset: 0x16424FC VA: 0x16424FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x16425A0 Offset: 0x16425A0 VA: 0x16425A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16429AC Offset: 0x16429AC VA: 0x16429AC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1642A08 Offset: 0x1642A08 VA: 0x1642A08 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1642F54 Offset: 0x1642F54 VA: 0x1642F54
	private void Update() { }

	// RVA: 0x1642CCC Offset: 0x1642CCC VA: 0x1642CCC
	private void InitTeamInfo() { }

	// RVA: 0x1642FF4 Offset: 0x1642FF4 VA: 0x1642FF4
	private void ShowScores() { }

	// RVA: 0x1642EF8 Offset: 0x1642EF8 VA: 0x1642EF8
	private void ResetScoreAnimation() { }

	// RVA: 0x1643298 Offset: 0x1643298 VA: 0x1643298
	private void OnTeamScoreChange(UihudFootballgameScorechangeContext ctx) { }

	// RVA: 0x1643670 Offset: 0x1643670 VA: 0x1643670
	public void .ctor() { }

	// RVA: 0x1643728 Offset: 0x1643728 VA: 0x1643728
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1643730 Offset: 0x1643730 VA: 0x1643730
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1643738 Offset: 0x1643738 VA: 0x1643738
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EResultType // TypeDefIndex: 14507
{

	// Fields
	public int value__; // 0x0
	public const UIHudFootballGameRoundTransitionController.EResultType Win = 1;
	public const UIHudFootballGameRoundTransitionController.EResultType Lose = 2;
}

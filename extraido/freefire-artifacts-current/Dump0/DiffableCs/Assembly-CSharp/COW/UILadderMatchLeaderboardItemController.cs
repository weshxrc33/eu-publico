// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchLeaderboardItemController : UIEasyListItemController // TypeDefIndex: 17292
{

	// Fields
	private LadderMatchLeaderboardItemView m_View; // 0xC8
	private LeaderBoardInfo m_Info; // 0xD0
	private UIBaseProfileInfoController m_BaseProfile; // 0xD8
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xE0
	private const int m_TopRankThreshold = 3;
	private GameObject[] m_TopCupArray; // 0xE8
	private GameObject[] m_TopBgArray; // 0xF0
	private JAOINJHFCPM m_LadderMatchType; // 0xF8

	// Methods

	// RVA: 0x21AB648 Offset: 0x21AB648 VA: 0x21AB648
	public static ResourceID GetResourceID() { }

	// RVA: 0x21AB6F4 Offset: 0x21AB6F4 VA: 0x21AB6F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21ABB60 Offset: 0x21ABB60 VA: 0x21ABB60 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x21ABD14 Offset: 0x21ABD14 VA: 0x21ABD14 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x21AC620 Offset: 0x21AC620 VA: 0x21AC620
	private void SetScoreType(UILadderMatchLeaderboardItemController.ScoreType scoreType) { }

	// RVA: 0x21AC6E0 Offset: 0x21AC6E0 VA: 0x21AC6E0
	public void SetSelfUI(bool isRegion, bool showClosedUI = false) { }

	// RVA: 0x21ACA18 Offset: 0x21ACA18 VA: 0x21ACA18
	public void .ctor() { }

	// RVA: 0x21ACA20 Offset: 0x21ACA20 VA: 0x21ACA20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21ACA28 Offset: 0x21ACA28 VA: 0x21ACA28
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ScoreType // TypeDefIndex: 17291
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchLeaderboardItemController.ScoreType Score = 0;
	public const UILadderMatchLeaderboardItemController.ScoreType Star = 1;
	public const UILadderMatchLeaderboardItemController.ScoreType CSPeakTournament = 2;
}

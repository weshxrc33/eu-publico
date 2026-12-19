// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudBigHeadScoreInfoController : UIBaseController // TypeDefIndex: 21140
{

	// Fields
	private const int BIHHEADMODETEAMCOUNT = 6;
	private Dictionary<uint, UIHudBigHeadScoreInfoController.TeamScore> m_DicTeamIDToScore; // 0xB0
	private List<UIHudBigHeadScoreInfoController.TeamScore> m_TeamScores; // 0xB8
	private int m_CurrentLeadingScore; // 0xC0
	private int m_WinScore; // 0xC4
	private UIHudBigHeadScoreInfoView m_View; // 0xC8

	// Properties
	private int CurrentScore { get; }
	private int CurrentRank { get; }

	// Methods

	// RVA: 0x34086F0 Offset: 0x34086F0 VA: 0x34086F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x340879C Offset: 0x340879C VA: 0x340879C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3408F8C Offset: 0x3408F8C VA: 0x3408F8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3409150 Offset: 0x3409150 VA: 0x3409150
	private void OnSelfScoreChange(PlayerScoreChangedContext ctx) { }

	// RVA: 0x34092C0 Offset: 0x34092C0 VA: 0x34092C0
	private void OnOtherScoreChange(uint playerIdValue, int score) { }

	// RVA: 0x34095E0 Offset: 0x34095E0 VA: 0x34095E0
	private void OnLeadingScoreChange(int score) { }

	// RVA: 0x3408BF4 Offset: 0x3408BF4 VA: 0x3408BF4
	private void RefreshScoreText() { }

	// RVA: 0x340976C Offset: 0x340976C VA: 0x340976C
	private void OnQuitRevive(uint id) { }

	// RVA: 0x3408D08 Offset: 0x3408D08 VA: 0x3408D08
	private void RefreshRankText() { }

	// RVA: 0x340964C Offset: 0x340964C VA: 0x340964C
	private int get_CurrentScore() { }

	// RVA: 0x34097D4 Offset: 0x34097D4 VA: 0x34097D4
	private int get_CurrentRank() { }

	// RVA: 0x34098C4 Offset: 0x34098C4 VA: 0x34098C4
	private bool GetSelfTeamScore(UIHudBigHeadScoreInfoController.TeamScore teamScore) { }

	// RVA: 0x34099D4 Offset: 0x34099D4 VA: 0x34099D4
	public void OnAddPlayer(Player p) { }

	// RVA: 0x3409CC4 Offset: 0x3409CC4 VA: 0x3409CC4
	private int SortTeam(UIHudBigHeadScoreInfoController.TeamScore a, UIHudBigHeadScoreInfoController.TeamScore b) { }

	// RVA: 0x3409DA8 Offset: 0x3409DA8 VA: 0x3409DA8
	public uint GetLeadingTeamID() { }

	// RVA: 0x3409E70 Offset: 0x3409E70 VA: 0x3409E70
	public void OnWinScoreChange(int value) { }

	// RVA: 0x3409EDC Offset: 0x3409EDC VA: 0x3409EDC
	public void .ctor() { }

	// RVA: 0x3409FFC Offset: 0x3409FFC VA: 0x3409FFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x340A004 Offset: 0x340A004 VA: 0x340A004
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeamScore // TypeDefIndex: 21139
{

	// Fields
	public uint TeamID; // 0x10
	public int Score; // 0x14

	// Methods

	// RVA: 0x34095D8 Offset: 0x34095D8 VA: 0x34095D8
	public void .ctor() { }
}

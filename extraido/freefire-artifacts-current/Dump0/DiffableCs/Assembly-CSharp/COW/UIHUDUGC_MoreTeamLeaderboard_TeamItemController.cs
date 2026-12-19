// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_MoreTeamLeaderboard_TeamItemController : UIHUDUGC_BaseLeaderboard_TeamItemController // TypeDefIndex: 19623
{

	// Fields
	private UIHUDUGC_MoreTeamLeaderboard_TeamItemView m_View; // 0xB0
	private List<UIHUDUGC_MoreTeamLeaderboard_TeammateItemController> m_Teammates; // 0xB8
	private List<int> m_ScoreTypes; // 0xC0
	private Action<Vector3> m_ClickHelpBtnAction; // 0xC8
	private List<object> m_CustomScoreTypes; // 0xD0

	// Methods

	// RVA: 0x2C80438 Offset: 0x2C80438 VA: 0x2C80438
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C804E4 Offset: 0x2C804E4 VA: 0x2C804E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C7C2CC Offset: 0x2C7C2CC VA: 0x2C7C2CC
	public void SetViewData(List<int> scoreTypes) { }

	// RVA: 0x2C7F5BC Offset: 0x2C7F5BC VA: 0x2C7F5BC
	public void SetViewDataByCustomScore(List<object> scoreTypes) { }

	// RVA: 0x2C80D3C Offset: 0x2C80D3C VA: 0x2C80D3C Slot: 56
	public override UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player) { }

	// RVA: 0x2C80F10 Offset: 0x2C80F10 VA: 0x2C80F10
	public UIHUDUGC_MoreTeamLeaderboard_TeammateItemController CreateTeammateItemWithCustomScore(Player player, List<object> scoreTypes) { }

	// RVA: 0x2C7F9B0 Offset: 0x2C7F9B0 VA: 0x2C7F9B0
	public void RefreshAllTeammateScores(List<object> players, List<object> scoreTypes, List<object> scoreContent) { }

	// RVA: 0x2C812B4 Offset: 0x2C812B4 VA: 0x2C812B4 Slot: 57
	public override void DestroyAllTeammateItems(Action<HMGPJFPFGNN> action) { }

	// RVA: 0x2C814B8 Offset: 0x2C814B8 VA: 0x2C814B8
	public void SetTeamID(int teamIndex, bool isSelf) { }

	// RVA: 0x2C7C8D4 Offset: 0x2C7C8D4 VA: 0x2C7C8D4
	public void SetTeamRank(int rank) { }

	// RVA: 0x2C7C75C Offset: 0x2C7C75C VA: 0x2C7C75C
	public void SetTeamScore(int score) { }

	// RVA: 0x2C7C6A4 Offset: 0x2C7C6A4 VA: 0x2C7C6A4
	public void SetTeamColor(Color color) { }

	// RVA: 0x2C7C25C Offset: 0x2C7C25C VA: 0x2C7C25C
	public void SetHelpBtnAction(Action<Vector3> action) { }

	// RVA: 0x2C81710 Offset: 0x2C81710 VA: 0x2C81710
	private void OnHelpBtnClick() { }

	// RVA: 0x2C7FD40 Offset: 0x2C7FD40 VA: 0x2C7FD40
	public void Reposition() { }

	// RVA: 0x2C7F534 Offset: 0x2C7F534 VA: 0x2C7F534
	public void SetHelpBtnActive(bool active) { }

	// RVA: 0x2C817B0 Offset: 0x2C817B0 VA: 0x2C817B0
	public void .ctor() { }

	// RVA: 0x2C8183C Offset: 0x2C8183C VA: 0x2C8183C
	public void <>iFixBaseProxy_OnUIInit() { }
}

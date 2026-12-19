// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_TwoTeamLeaderboard_TeamItemController : UIHUDUGC_BaseLeaderboard_TeamItemController // TypeDefIndex: 19688
{

	// Fields
	private UIHUDUGC_TwoTeamLeaderboard_TeamItemView m_View; // 0xB0
	private List<UIHUDUGC_TwoTeamLeaderboard_TeammateItemController> m_TeammateList; // 0xB8
	private List<int> m_ScoreTypes; // 0xC0
	private List<object> m_CustomScoreTypes; // 0xC8

	// Methods

	// RVA: 0x2CEAAB4 Offset: 0x2CEAAB4 VA: 0x2CEAAB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CEAB60 Offset: 0x2CEAB60 VA: 0x2CEAB60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CEACFC Offset: 0x2CEACFC VA: 0x2CEACFC
	public void SetViewData(List<int> scoreTypes) { }

	// RVA: 0x2CEA228 Offset: 0x2CEA228 VA: 0x2CEA228
	public void SetViewDataByCustomScore(List<object> scoreTypes) { }

	// RVA: 0x2CEB6E8 Offset: 0x2CEB6E8 VA: 0x2CEB6E8 Slot: 56
	public override UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player) { }

	// RVA: 0x2CEB8B0 Offset: 0x2CEB8B0 VA: 0x2CEB8B0
	public UIHUDUGC_TwoTeamLeaderboard_TeammateItemController CreateTeammateItemWithCustomScore(Player player, List<object> scoreTypes) { }

	// RVA: 0x2CEA638 Offset: 0x2CEA638 VA: 0x2CEA638
	public void RefreshAllTeammateScores(List<object> players, List<object> scoreTypes, List<object> scoreContent) { }

	// RVA: 0x2CE9224 Offset: 0x2CE9224 VA: 0x2CE9224
	public void CheckScrollView() { }

	// RVA: 0x2CEBC48 Offset: 0x2CEBC48 VA: 0x2CEBC48 Slot: 57
	public override void DestroyAllTeammateItems(Action<HMGPJFPFGNN> action) { }

	// RVA: 0x2CE9164 Offset: 0x2CE9164 VA: 0x2CE9164
	public void Reposition() { }

	// RVA: 0x2CEBF18 Offset: 0x2CEBF18 VA: 0x2CEBF18
	public void .ctor() { }

	// RVA: 0x2CEBFA4 Offset: 0x2CEBFA4 VA: 0x2CEBFA4
	public void <>iFixBaseProxy_OnUIInit() { }
}

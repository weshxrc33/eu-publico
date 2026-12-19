// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_MoreTeamLeaderboardController : UIHUDUGC_BaseLeaderboardController // TypeDefIndex: 19621
{

	// Fields
	private UIHUDUGC_MoreTeamLeaderboardView m_View; // 0xE8
	private UGCMoreTeamLeaderboardHudRepItem m_ViewData; // 0xF0
	private Dictionary<int, UIHUDUGC_MoreTeamLeaderboard_TeamItemController> m_TeamDict; // 0xF8
	private Dictionary<HMGPJFPFGNN, UIHUDUGC_BaseLeaderboard_TeammateItemController> m_TeammateDict; // 0x100
	private UIDetailTipsInUGCMatchResultController m_HelpTips; // 0x108

	// Methods

	// RVA: 0x2C7A17C Offset: 0x2C7A17C VA: 0x2C7A17C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C7A228 Offset: 0x2C7A228 VA: 0x2C7A228 Slot: 60
	protected override void InitView() { }

	// RVA: 0x2C7A4B4 Offset: 0x2C7A4B4 VA: 0x2C7A4B4 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C7A768 Offset: 0x2C7A768 VA: 0x2C7A768 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C7A7F8 Offset: 0x2C7A7F8 VA: 0x2C7A7F8 Slot: 63
	protected override UIHUDUGC_BaseLeaderboard_TeamItemController GetTeamItem(int teamIndex) { }

	// RVA: 0x2C7A8E0 Offset: 0x2C7A8E0 VA: 0x2C7A8E0 Slot: 61
	protected override UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player) { }

	// RVA: 0x2C7AAFC Offset: 0x2C7AAFC VA: 0x2C7AAFC Slot: 62
	protected override UIHUDUGC_BaseLeaderboard_TeammateItemController FindTeammateItem(HMGPJFPFGNN playerId) { }

	// RVA: 0x2C7AC2C Offset: 0x2C7AC2C VA: 0x2C7AC2C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C7AD54 Offset: 0x2C7AD54 VA: 0x2C7AD54 Slot: 65
	protected override void UpdateAllTeammateItemInfo() { }

	// RVA: 0x2C7AF54 Offset: 0x2C7AF54 VA: 0x2C7AF54
	private void PostTeamTableReposition() { }

	// RVA: 0x2C7B064 Offset: 0x2C7B064 VA: 0x2C7B064
	private void OnSpaceBtnClick() { }

	// RVA: 0x2C7B280 Offset: 0x2C7B280 VA: 0x2C7B280
	private void OnHelpBtnClick(Vector3 position) { }

	// RVA: 0x2C7B674 Offset: 0x2C7B674 VA: 0x2C7B674
	private int GetTeamIndex(int index) { }

	// RVA: 0x2C7B79C Offset: 0x2C7B79C VA: 0x2C7B79C
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C7B80C Offset: 0x2C7B80C VA: 0x2C7B80C
	private void OnTeamIndexsChanged(List<object> cur) { }

	// RVA: 0x2C7CA18 Offset: 0x2C7CA18 VA: 0x2C7CA18
	private void OnTeamRanksChanged(List<object> cur) { }

	// RVA: 0x2C7CCB0 Offset: 0x2C7CCB0 VA: 0x2C7CCB0
	private void OnTeamScoresChanged(List<object> cur) { }

	// RVA: 0x2C7CF14 Offset: 0x2C7CF14 VA: 0x2C7CF14
	private void OnTeamColorsChanged(List<object> cur) { }

	// RVA: 0x2C7D17C Offset: 0x2C7D17C VA: 0x2C7D17C
	private void OnPlayerScoreTypesChanged(List<object> cur) { }

	// RVA: 0x2C7D5D4 Offset: 0x2C7D5D4 VA: 0x2C7D5D4
	public void .ctor() { }

	// RVA: 0x2C7D6B4 Offset: 0x2C7D6B4 VA: 0x2C7D6B4
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C7D6BC Offset: 0x2C7D6BC VA: 0x2C7D6BC
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C7D6C4 Offset: 0x2C7D6C4 VA: 0x2C7D6C4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2C7D6CC Offset: 0x2C7D6CC VA: 0x2C7D6CC
	public void <>iFixBaseProxy_UpdateAllTeammateItemInfo() { }
}

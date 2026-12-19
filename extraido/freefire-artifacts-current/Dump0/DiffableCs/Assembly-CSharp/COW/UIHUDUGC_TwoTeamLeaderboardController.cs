// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_TwoTeamLeaderboardController : UIHUDUGC_BaseLeaderboardController // TypeDefIndex: 19686
{

	// Fields
	private UIHUDUGC_TwoTeamLeaderboardView m_View; // 0xE8
	private UGCTwoTeamLeaderboardHudRepItem m_ViewData; // 0xF0
	private List<UIHUDUGC_TwoTeamLeaderboard_TeamItemController> m_Teams; // 0xF8
	private Dictionary<HMGPJFPFGNN, UIHUDUGC_BaseLeaderboard_TeammateItemController> m_TeammateDict; // 0x100

	// Methods

	// RVA: 0x2CC620C Offset: 0x2CC620C VA: 0x2CC620C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CC62B8 Offset: 0x2CC62B8 VA: 0x2CC62B8 Slot: 60
	protected override void InitView() { }

	// RVA: 0x2CC64E0 Offset: 0x2CC64E0 VA: 0x2CC64E0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2CC6728 Offset: 0x2CC6728 VA: 0x2CC6728 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CC6A6C Offset: 0x2CC6A6C VA: 0x2CC6A6C Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CC6AFC Offset: 0x2CC6AFC VA: 0x2CC6AFC Slot: 63
	protected override UIHUDUGC_BaseLeaderboard_TeamItemController GetTeamItem(int teamIndex) { }

	// RVA: 0x2CC6D00 Offset: 0x2CC6D00 VA: 0x2CC6D00 Slot: 61
	protected override UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player) { }

	// RVA: 0x2CC6F00 Offset: 0x2CC6F00 VA: 0x2CC6F00 Slot: 62
	protected override UIHUDUGC_BaseLeaderboard_TeammateItemController FindTeammateItem(HMGPJFPFGNN playerId) { }

	// RVA: 0x2CC7030 Offset: 0x2CC7030 VA: 0x2CC7030 Slot: 65
	protected override void UpdateAllTeammateItemInfo() { }

	// RVA: 0x2CC71F0 Offset: 0x2CC71F0 VA: 0x2CC71F0
	private void OnSpaceBtnClick() { }

	// RVA: 0x2CC740C Offset: 0x2CC740C VA: 0x2CC740C
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CC747C Offset: 0x2CC747C VA: 0x2CC747C
	private void OnTeamIndexChanged(int cur) { }

	// RVA: 0x2CC7524 Offset: 0x2CC7524 VA: 0x2CC7524
	private void RefreshUIForTeamIndexChanged(int teamIndex, List<object> playerArray, Transform teamItemParent) { }

	// RVA: 0x2CC7C38 Offset: 0x2CC7C38 VA: 0x2CC7C38
	private void OnLeftTeamScoreChanged(int cur) { }

	// RVA: 0x2CC7CD8 Offset: 0x2CC7CD8 VA: 0x2CC7CD8
	private void OnRightTeamScoreChanged(int cur) { }

	// RVA: 0x2CC7D78 Offset: 0x2CC7D78 VA: 0x2CC7D78
	private void OnPlayerScoreTypesChanged(List<object> cur) { }

	// RVA: 0x2CC819C Offset: 0x2CC819C VA: 0x2CC819C
	private void OnLeftPlayerArrayChanged(List<object> cur) { }

	// RVA: 0x2CC8B84 Offset: 0x2CC8B84 VA: 0x2CC8B84
	private void OnRightPlayerArrayChanged(List<object> cur) { }

	// RVA: 0x2CC956C Offset: 0x2CC956C VA: 0x2CC956C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2CC964C Offset: 0x2CC964C VA: 0x2CC964C
	private void <OnLeftPlayerArrayChanged>b__20_0(HMGPJFPFGNN playerID) { }

	[CompilerGenerated]
	// RVA: 0x2CC96CC Offset: 0x2CC96CC VA: 0x2CC96CC
	private void <OnRightPlayerArrayChanged>b__21_0(HMGPJFPFGNN playerID) { }

	// RVA: 0x2CC974C Offset: 0x2CC974C VA: 0x2CC974C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2CC9754 Offset: 0x2CC9754 VA: 0x2CC9754
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CC975C Offset: 0x2CC975C VA: 0x2CC975C
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2CC9764 Offset: 0x2CC9764 VA: 0x2CC9764
	public void <>iFixBaseProxy_UpdateAllTeammateItemInfo() { }
}

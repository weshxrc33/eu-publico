// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDUGC_SingleLeaderboardController : UIHUDUGC_BaseLeaderboardController, IEasyList // TypeDefIndex: 19669
{

	// Fields
	private UIHUDUGC_SingleLeaderboardView m_View; // 0xE8
	private UGCSingleLeaderboardHudRepItem m_ViewData; // 0xF0
	private Dictionary<HMGPJFPFGNN, UIHUDUGC_SingleLeaderboard_ItemController> m_PlayerDict; // 0xF8
	private UIDetailTipsInUGCMatchResultController m_HelpTips; // 0x100
	private Dictionary<int, UILabel> m_LabelDict; // 0x108
	private UIHUDUGC_SingleLeaderboard_ItemController m_SelfRankItem; // 0x110
	private List<int> m_ScoreTypeList; // 0x118
	private int m_EasyListSelfItemIndex; // 0x120
	private List<PlayerLeaderBoardData> m_PlayerDataList; // 0x128

	// Methods

	// RVA: 0x2CB0800 Offset: 0x2CB0800 VA: 0x2CB0800
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CB08AC Offset: 0x2CB08AC VA: 0x2CB08AC Slot: 60
	protected override void InitView() { }

	// RVA: 0x2CB0C90 Offset: 0x2CB0C90 VA: 0x2CB0C90 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CB0EB4 Offset: 0x2CB0EB4 VA: 0x2CB0EB4 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CB0F44 Offset: 0x2CB0F44 VA: 0x2CB0F44 Slot: 63
	protected override UIHUDUGC_BaseLeaderboard_TeamItemController GetTeamItem(int teamIndex) { }

	// RVA: 0x2CB0FAC Offset: 0x2CB0FAC VA: 0x2CB0FAC Slot: 61
	protected override UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player) { }

	// RVA: 0x2CB1014 Offset: 0x2CB1014 VA: 0x2CB1014 Slot: 62
	protected override UIHUDUGC_BaseLeaderboard_TeammateItemController FindTeammateItem(HMGPJFPFGNN playerId) { }

	// RVA: 0x2CB1144 Offset: 0x2CB1144 VA: 0x2CB1144 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2CB13C4 Offset: 0x2CB13C4 VA: 0x2CB13C4
	private void OnSpaceBtnClick() { }

	// RVA: 0x2CB15E0 Offset: 0x2CB15E0 VA: 0x2CB15E0
	private uint GetPlayerID(int index) { }

	// RVA: 0x2CB16CC Offset: 0x2CB16CC VA: 0x2CB16CC
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CB173C Offset: 0x2CB173C VA: 0x2CB173C
	private void OnPlayersChanged(List<object> cur) { }

	// RVA: 0x2CB1D0C Offset: 0x2CB1D0C VA: 0x2CB1D0C
	private void OnPlayerRanksChanged(List<object> cur) { }

	// RVA: 0x2CB2124 Offset: 0x2CB2124 VA: 0x2CB2124
	private void OnPlayerScoreTypesChanged(List<object> cur) { }

	// RVA: 0x2CB2588 Offset: 0x2CB2588 VA: 0x2CB2588
	private void UpdateTitles(List<int> scoreTypes) { }

	// RVA: 0x2CB28DC Offset: 0x2CB28DC VA: 0x2CB28DC
	private string GetInfoTitle(MDDIIONCGLL infoType) { }

	// RVA: 0x2CB2A8C Offset: 0x2CB2A8C VA: 0x2CB2A8C Slot: 66
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2CB2B6C Offset: 0x2CB2B6C VA: 0x2CB2B6C Slot: 67
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2CB2BDC Offset: 0x2CB2BDC VA: 0x2CB2BDC
	private void OnScrollViewDragMoving() { }

	// RVA: 0x2CB2D90 Offset: 0x2CB2D90 VA: 0x2CB2D90
	public void .ctor() { }

	// RVA: 0x2CB2F18 Offset: 0x2CB2F18 VA: 0x2CB2F18
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CB2F20 Offset: 0x2CB2F20 VA: 0x2CB2F20
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2CB2F28 Offset: 0x2CB2F28 VA: 0x2CB2F28
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19666
{

	// Fields
	public static readonly UIHUDUGC_SingleLeaderboardController.<>c <>9; // 0x0
	public static Predicate<PlayerLeaderBoardData> <>9__20_0; // 0x8
	public static Comparison<PlayerLeaderBoardData> <>9__21_0; // 0x10

	// Methods

	// RVA: 0x2CB2F30 Offset: 0x2CB2F30 VA: 0x2CB2F30
	private static void .cctor() { }

	// RVA: 0x2CB2F94 Offset: 0x2CB2F94 VA: 0x2CB2F94
	public void .ctor() { }

	// RVA: 0x2CB2F9C Offset: 0x2CB2F9C VA: 0x2CB2F9C
	internal bool <OnPlayersChanged>b__20_0(PlayerLeaderBoardData x) { }

	// RVA: 0x2CB308C Offset: 0x2CB308C VA: 0x2CB308C
	internal int <OnPlayerRanksChanged>b__21_0(PlayerLeaderBoardData a, PlayerLeaderBoardData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 19667
{

	// Fields
	public int pid; // 0x10

	// Methods

	// RVA: 0x2CB3158 Offset: 0x2CB3158 VA: 0x2CB3158
	public void .ctor() { }

	// RVA: 0x2CB3160 Offset: 0x2CB3160 VA: 0x2CB3160
	internal bool <OnPlayersChanged>b__1(PlayerLeaderBoardData d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 19668
{

	// Fields
	public uint pid; // 0x10

	// Methods

	// RVA: 0x2CB320C Offset: 0x2CB320C VA: 0x2CB320C
	public void .ctor() { }

	// RVA: 0x2CB3214 Offset: 0x2CB3214 VA: 0x2CB3214
	internal bool <OnPlayerRanksChanged>b__1(PlayerLeaderBoardData d) { }
}

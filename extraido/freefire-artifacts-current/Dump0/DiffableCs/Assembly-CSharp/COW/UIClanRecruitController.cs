// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanRecruitController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20083
{

	// Fields
	private const string FRIEND_NOT_IN_GUILD = "T_48_TT_GUILD_INVITEABLEPERSON";
	private const string SEARCH_RESULT = "T_40_L_FRIEND_SEARCHRESULT";
	private const string NO_RESULT = "T_43_L_GUILD_NOINVATIONRESULT";
	private UIClanRecruitView m_View; // 0xF0
	private UIClanRecruitController.ClanRecruitStyle m_RecruitUIStyle; // 0xF8
	private UIClanRecruitController.ESearchBtnState m_SearchBtnState; // 0xFC
	private UIClanRecruitController.EnumSortState m_CurrentSortState; // 0x100
	private UIClanRecruitController.EnumSortType m_CurrentSortType; // 0x104
	private List<ClanApplicationAndInvitationInfo> m_ClanApplicationList; // 0x108
	private Color32 White; // 0x110
	private Color32 Grey; // 0x114
	private bool m_ShowApprovalToggle; // 0x118
	private bool m_IsApprovalToggleChosen; // 0x119
	private bool m_IsApplyRequestFinish; // 0x11A
	private bool m_IsApplyRequesting; // 0x11B
	private bool m_IsAllClanApplyRead; // 0x11C
	private UIModelFriends m_ModelFriends; // 0x120
	private UIModelClan m_ModelClan; // 0x128
	private List<FriendAccountInfo> m_Friends; // 0x130
	private List<FriendAccountInfo> m_RecommendFriends; // 0x138
	private List<FriendAccountInfo> m_SearchResultFriends; // 0x140

	// Properties
	private UIEasyList RecruitPlayerList { get; }
	private UIEasyList RecruitRecommendPlayerList { get; }

	// Methods

	// RVA: 0x2F1C9E4 Offset: 0x2F1C9E4 VA: 0x2F1C9E4
	private UIEasyList get_RecruitPlayerList() { }

	// RVA: 0x2F1CA6C Offset: 0x2F1CA6C VA: 0x2F1CA6C
	private UIEasyList get_RecruitRecommendPlayerList() { }

	// RVA: 0x2F1CAF4 Offset: 0x2F1CAF4 VA: 0x2F1CAF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F1CBA0 Offset: 0x2F1CBA0 VA: 0x2F1CBA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F1D584 Offset: 0x2F1D584 VA: 0x2F1D584
	public void ShowApplyUIAfterInit() { }

	// RVA: 0x2F1D254 Offset: 0x2F1D254 VA: 0x2F1D254
	private void InitUIState() { }

	// RVA: 0x2F1D6D8 Offset: 0x2F1D6D8 VA: 0x2F1D6D8
	private void ChangeRecruitUIStyle() { }

	// RVA: 0x2F1DA08 Offset: 0x2F1DA08 VA: 0x2F1DA08 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F1DA6C Offset: 0x2F1DA6C VA: 0x2F1DA6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F1DAD0 Offset: 0x2F1DAD0 VA: 0x2F1DAD0
	private void OnCommunityBtnClick() { }

	// RVA: 0x2F1DE5C Offset: 0x2F1DE5C VA: 0x2F1DE5C
	private void OnRecruitBtnClick() { }

	// RVA: 0x2F1E0A8 Offset: 0x2F1E0A8 VA: 0x2F1E0A8
	private void OnSearchBtnClick() { }

	// RVA: 0x2F1EA98 Offset: 0x2F1EA98 VA: 0x2F1EA98
	private void OnSearchInputGetFocus() { }

	// RVA: 0x2F1EB44 Offset: 0x2F1EB44 VA: 0x2F1EB44
	private void OnRefreshBtnClick() { }

	// RVA: 0x2F1EDCC Offset: 0x2F1EDCC VA: 0x2F1EDCC
	private void RefreshAllRecruitUI() { }

	// RVA: 0x2F1F774 Offset: 0x2F1F774 VA: 0x2F1F774
	private bool IsClanRegionInviteable(FriendAccountInfo info) { }

	// RVA: 0x2F1E25C Offset: 0x2F1E25C VA: 0x2F1E25C
	private void TryRefreshFriendsList(bool force = false) { }

	// RVA: 0x2F1F7FC Offset: 0x2F1F7FC VA: 0x2F1F7FC
	private void BuildRecommendStrangers(List<ulong> excludeAccountIds) { }

	// RVA: 0x2F1FD88 Offset: 0x2F1FD88 VA: 0x2F1FD88
	private static void AppendWithLimit(List<FriendAccountInfo> target, List<FriendAccountInfo> source, int maxTotal) { }

	// RVA: 0x2F1FF30 Offset: 0x2F1FF30 VA: 0x2F1FF30
	private static int GetRecommendGradeWeight(FriendAccountInfo info) { }

	// RVA: 0x2F1FFC8 Offset: 0x2F1FFC8 VA: 0x2F1FFC8
	private static int CompareRecentTeammate(FriendAccountInfo a, FriendAccountInfo b) { }

	// RVA: 0x2F1EEA4 Offset: 0x2F1EEA4 VA: 0x2F1EEA4
	private void TryRefreshRecommendFriendList(bool force = false) { }

	// RVA: 0x2F201C0 Offset: 0x2F201C0 VA: 0x2F201C0
	private List<FriendAccountInfo> FilterInviteablePlayers(List<FriendAccountInfo> source) { }

	// RVA: 0x2F1E89C Offset: 0x2F1E89C VA: 0x2F1E89C
	private void TryRefreshSearchFriendsList() { }

	// RVA: 0x2F1F2B8 Offset: 0x2F1F2B8 VA: 0x2F1F2B8
	private void TryRefreshNoSearchResultFriendsList() { }

	// RVA: 0x2F1EBFC Offset: 0x2F1EBFC VA: 0x2F1EBFC
	private void SearchPlayer() { }

	// RVA: 0x2F1D600 Offset: 0x2F1D600 VA: 0x2F1D600
	private void OnApprovalToggleClick() { }

	// RVA: 0x2F20924 Offset: 0x2F20924 VA: 0x2F20924
	private void OnRecruitToggleClick() { }

	// RVA: 0x2F209C4 Offset: 0x2F209C4 VA: 0x2F209C4
	private void OnClickClanPromotionBtn() { }

	// RVA: 0x2F20DEC Offset: 0x2F20DEC VA: 0x2F20DEC
	private void OnClickBRSortBtn() { }

	// RVA: 0x2F21214 Offset: 0x2F21214 VA: 0x2F21214
	private void OnClickCSSortBtn() { }

	// RVA: 0x2F21094 Offset: 0x2F21094 VA: 0x2F21094
	private void SortMember() { }

	// RVA: 0x2F21314 Offset: 0x2F21314 VA: 0x2F21314
	private int BRRankComparison(ClanApplicationAndInvitationInfo p1, ClanApplicationAndInvitationInfo p2) { }

	// RVA: 0x2F21518 Offset: 0x2F21518 VA: 0x2F21518
	private int CSRankComparison(ClanApplicationAndInvitationInfo p1, ClanApplicationAndInvitationInfo p2) { }

	// RVA: 0x2F21480 Offset: 0x2F21480 VA: 0x2F21480
	private void SwapComparer(ref ClanApplicationAndInvitationInfo p1, ref ClanApplicationAndInvitationInfo p2) { }

	// RVA: 0x2F20EEC Offset: 0x2F20EEC VA: 0x2F20EEC
	private void ClearAllIconColor() { }

	// RVA: 0x2F205C8 Offset: 0x2F205C8 VA: 0x2F205C8
	private void TryRefreshApplyPlayerList() { }

	// RVA: 0x2F216C4 Offset: 0x2F216C4 VA: 0x2F216C4 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2F217C8 Offset: 0x2F217C8 VA: 0x2F217C8 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2F21838 Offset: 0x2F21838 VA: 0x2F21838 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F21A6C Offset: 0x2F21A6C VA: 0x2F21A6C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F21B2C Offset: 0x2F21B2C VA: 0x2F21B2C
	public void .ctor() { }

	// RVA: 0x2F21C68 Offset: 0x2F21C68 VA: 0x2F21C68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F21C70 Offset: 0x2F21C70 VA: 0x2F21C70
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2F21C78 Offset: 0x2F21C78 VA: 0x2F21C78
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ClanRecruitStyle // TypeDefIndex: 20079
{

	// Fields
	public int value__; // 0x0
	public const UIClanRecruitController.ClanRecruitStyle None = 0;
	public const UIClanRecruitController.ClanRecruitStyle RecruitWithRecommendFriend = 1;
	public const UIClanRecruitController.ClanRecruitStyle SearchFriend = 2;
	public const UIClanRecruitController.ClanRecruitStyle RecommendFriend = 3;
	public const UIClanRecruitController.ClanRecruitStyle NoSearchResult = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EnumSortState // TypeDefIndex: 20080
{

	// Fields
	public int value__; // 0x0
	public const UIClanRecruitController.EnumSortState None = 0;
	public const UIClanRecruitController.EnumSortState AscendingOrder = 1;
	public const UIClanRecruitController.EnumSortState DescendingOrder = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EnumSortType // TypeDefIndex: 20081
{

	// Fields
	public int value__; // 0x0
	public const UIClanRecruitController.EnumSortType None = 0;
	public const UIClanRecruitController.EnumSortType BRRank = 1;
	public const UIClanRecruitController.EnumSortType CSRank = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESearchBtnState // TypeDefIndex: 20082
{

	// Fields
	public int value__; // 0x0
	public const UIClanRecruitController.ESearchBtnState Search = 0;
	public const UIClanRecruitController.ESearchBtnState Clear = 1;
}

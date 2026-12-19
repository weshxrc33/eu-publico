// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2InviteGroupBoxController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17528
{

	// Fields
	private UILobbyV2InviteGroupBoxView m_View; // 0xB0
	private string INVITE_FILTER; // 0xB8
	private UIModelChampionship m_ModelChampionship; // 0xC0
	private UIModelCupMatch m_ModelCupMatch; // 0xC8
	private UIModelRelationShip m_ModelRelationShip; // 0xD0
	private UIModelFriends m_ModelFriends; // 0xD8
	private UIModelGroup m_ModelGroup; // 0xE0
	private UIModelMatch m_ModelMatch; // 0xE8
	private UIModelClan m_ModelClan; // 0xF0
	private UIModelUser m_ModelUser; // 0xF8
	private UIModelCustomRoom m_ModelCustomRoom; // 0x100
	private GroupInviteMemberType m_InviteType; // 0x108
	private List<FriendAccountInfoData> m_CachedFriends; // 0x110
	private List<ClanMember> m_CachedClanMembers; // 0x118
	private List<FriendAccountInfo> m_RecommandPlayer; // 0x120
	private List<RoomPlayerInfo> m_CachedRoomPlayers; // 0x128
	private List<ulong> m_RecommandPlayerIdList; // 0x130
	private const int NewBeeRecItemPoolSize = 3;
	private List<UINewBeeRecFriendItemController> m_NewBeeRecFriendItemList; // 0x138
	private bool m_NewBeeRecItemsInitialized; // 0x140
	private bool m_HastUpdateRecent; // 0x141
	private ulong m_LastRefreshTime; // 0x148
	private bool m_HasSearch; // 0x150
	private bool m_IsSearchingStranger; // 0x151
	private string m_PendingSearchText; // 0x158
	private List<FriendAccountInfo> m_ExactSearchResults; // 0x160
	private List<FriendAccountInfo> m_FuzzySearchResults; // 0x168
	private bool m_ExactSearchCompleted; // 0x170
	private bool m_FuzzySearchCompleted; // 0x171
	private List<FriendAccountInfoData> m_DisplayedSearchResults; // 0x178
	private uint m_WinkCall; // 0x180
	private List<ulong> m_CurrrentMemebers; // 0x188
	private int m_OriginalScrollViewTopOffset; // 0x190
	private const int STRANGER_SEARCH_HINT_HEIGHT = 50;
	private float m_LastSearchTime; // 0x194
	private UIClickMask m_StatusClickMask; // 0x198
	private UICommonCodeInputWindowController m_CodeInputWindow; // 0x1A0
	private UILobbyV2GroupInviteItemController m_FloatingWindow; // 0x1A8
	private UILobbyV2LeaderBoardController m_LobbyV2LeaderBoardController; // 0x1B0
	private UILobbyV2GroupInviteItemController.GroupInviteUI m_InviteUI; // 0x1B8
	private bool m_ReuqestedChampionshipTeamMembersPresence; // 0x1BC
	private bool m_RequestedCupTeamMembersPresence; // 0x1BD
	private bool m_HasPublicRoot; // 0x1BE
	private bool m_HasLastUseFloatingWindow; // 0x1BF
	private bool m_IsShowFullTeamcode; // 0x1C0
	private uint m_DelayCallClanIcon; // 0x1C4
	private bool m_IsShowClanIcon; // 0x1C8
	private uint m_ItemCountInScrollView; // 0x1CC
	private bool m_IsInGame; // 0x1D0
	private bool m_IsInGameUGCSocial; // 0x1D1
	private bool m_NeedResetScrollViewPosition; // 0x1D2
	private Vector3 m_AddFriendDefaultLocalPos; // 0x1D4
	private Vector3 m_LightDefaultLocalPos; // 0x1E0
	private const float AddFriendOffset = 74;
	private ulong m_LastRequestRecommandPlayerInfoTime; // 0x1F0

	// Methods

	// RVA: 0x22EA634 Offset: 0x22EA634 VA: 0x22EA634
	public static ResourceID GetResourceID() { }

	// RVA: 0x22EA6E0 Offset: 0x22EA6E0 VA: 0x22EA6E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22EBBB8 Offset: 0x22EBBB8 VA: 0x22EBBB8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x22EC0B4 Offset: 0x22EC0B4 VA: 0x22EC0B4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x22EC1F8 Offset: 0x22EC1F8 VA: 0x22EC1F8
	public void SetData(GroupInviteMemberType defaultInviteType = 0) { }

	// RVA: 0x22EC004 Offset: 0x22EC004 VA: 0x22EC004
	private void InitItemCountData() { }

	// RVA: 0x22ECFBC Offset: 0x22ECFBC VA: 0x22ECFBC
	private void OnClickRefreshNewBeeRecCountDownLabelBtn() { }

	// RVA: 0x22ED0A4 Offset: 0x22ED0A4 VA: 0x22ED0A4
	private void OnClickRefreshNewBeeRecBtn() { }

	// RVA: 0x22ED434 Offset: 0x22ED434 VA: 0x22ED434
	private void RefreshNewBeeRecFriendList() { }

	[IteratorStateMachine]
	// RVA: 0x22EE51C Offset: 0x22EE51C VA: 0x22EE51C
	private IEnumerator DelayRepositionBottomGridTable() { }

	// RVA: 0x22EDED8 Offset: 0x22EDED8 VA: 0x22EDED8
	private int GetNewBeeRecommendCount() { }

	// RVA: 0x22EE128 Offset: 0x22EE128 VA: 0x22EE128
	private void InitNewBeeRecFriendItemPool() { }

	// RVA: 0x22EE5D0 Offset: 0x22EE5D0 VA: 0x22EE5D0
	private void TryResumeNewBeeRecCountDown() { }

	// RVA: 0x22ED2C0 Offset: 0x22ED2C0 VA: 0x22ED2C0
	private void StartNewBeeRecRefreshCountDown() { }

	[IteratorStateMachine]
	// RVA: 0x22EE7B8 Offset: 0x22EE7B8 VA: 0x22EE7B8
	private IEnumerator NewBeeRecRefreshCountDownCoroutine(ulong endTime) { }

	// RVA: 0x22EE884 Offset: 0x22EE884 VA: 0x22EE884
	private void RefreshAddFriendItemView() { }

	// RVA: 0x22EEAD0 Offset: 0x22EEAD0 VA: 0x22EEAD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22EEC54 Offset: 0x22EEC54 VA: 0x22EEC54
	public void OnClickAddFriend() { }

	// RVA: 0x22EECFC Offset: 0x22EECFC VA: 0x22EECFC
	public void OnClickAddClan() { }

	[IDTag(2)]
	// RVA: 0x22EEDBC Offset: 0x22EEDBC VA: 0x22EEDBC
	private void OnGroupChangeNtf(GroupLeaveNtfContext ctx) { }

	[IDTag(1)]
	// RVA: 0x22EEEB0 Offset: 0x22EEEB0 VA: 0x22EEEB0
	private void OnGroupChangeNtf(GroupDismissNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x22EEE24 Offset: 0x22EEE24 VA: 0x22EEE24
	private void OnGroupChangeNtf() { }

	// RVA: 0x22EEF18 Offset: 0x22EEF18 VA: 0x22EEF18
	private void OnGroupUIEnter(UiLobbygroupJoinContext ctx) { }

	// RVA: 0x22EC410 Offset: 0x22EC410 VA: 0x22EC410
	private void SetInviteType() { }

	// RVA: 0x22ECCB4 Offset: 0x22ECCB4 VA: 0x22ECCB4
	private void UpdateRefreshState(bool inCD = false) { }

	// RVA: 0x22EF008 Offset: 0x22EF008 VA: 0x22EF008
	private void OnRefreshBtnClick() { }

	// RVA: 0x22EC724 Offset: 0x22EC724 VA: 0x22EC724
	private void RefreshFriendsList() { }

	// RVA: 0x22F0094 Offset: 0x22F0094 VA: 0x22F0094
	private void PartialUpdateCachedClanMembersInfo() { }

	// RVA: 0x22F04B0 Offset: 0x22F04B0 VA: 0x22F04B0
	private void PartialUpdateCachedFriendsInfo() { }

	// RVA: 0x22F0868 Offset: 0x22F0868 VA: 0x22F0868
	private void OnFriendToggleBtnClick() { }

	// RVA: 0x22F0C1C Offset: 0x22F0C1C VA: 0x22F0C1C
	private void OnClanToggleBtnClick() { }

	// RVA: 0x22F0EB0 Offset: 0x22F0EB0 VA: 0x22F0EB0
	private void OnRecentToggleClick() { }

	// RVA: 0x22F122C Offset: 0x22F122C VA: 0x22F122C
	private void OnRoomToggleClick() { }

	// RVA: 0x22F1328 Offset: 0x22F1328 VA: 0x22F1328
	private void SetRecentUIData() { }

	// RVA: 0x22F10AC Offset: 0x22F10AC VA: 0x22F10AC
	private void SetRecentRecommandUIData() { }

	// RVA: 0x22EF704 Offset: 0x22EF704 VA: 0x22EF704
	private void UpdateRoomPlayersList() { }

	// RVA: 0x22F1C54 Offset: 0x22F1C54 VA: 0x22F1C54
	private void RefreshRoomUIData() { }

	// RVA: 0x22F1824 Offset: 0x22F1824 VA: 0x22F1824
	private List<FriendAccountInfo> GetRecommandPlayerNotInGroup() { }

	// RVA: 0x22F1CDC Offset: 0x22F1CDC VA: 0x22F1CDC
	private void SetClanUIData() { }

	// RVA: 0x22F2084 Offset: 0x22F2084 VA: 0x22F2084
	private void SetFriendUIData() { }

	// RVA: 0x22F2304 Offset: 0x22F2304 VA: 0x22F2304
	private void SetTeamUIData() { }

	// RVA: 0x22F24AC Offset: 0x22F24AC VA: 0x22F24AC
	private void SetCupUIData() { }

	// RVA: 0x22EC57C Offset: 0x22EC57C VA: 0x22EC57C
	private void RefreshInviteUI() { }

	// RVA: 0x22F2718 Offset: 0x22F2718 VA: 0x22F2718
	private void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x22F279C Offset: 0x22F279C VA: 0x22F279C
	private IEnumerator DelayRefreshNewBeeRecFriendList() { }

	// RVA: 0x22F2850 Offset: 0x22F2850 VA: 0x22F2850 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x22F344C Offset: 0x22F344C VA: 0x22F344C
	private void ClearStrangerSearchState() { }

	// RVA: 0x22F3568 Offset: 0x22F3568 VA: 0x22F3568
	private void onSearchBtnClick() { }

	// RVA: 0x22F3E04 Offset: 0x22F3E04 VA: 0x22F3E04
	private void RefreshScrollView() { }

	// RVA: 0x22F4658 Offset: 0x22F4658 VA: 0x22F4658
	private void OnClickMask(string args) { }

	// RVA: 0x22F490C Offset: 0x22F490C VA: 0x22F490C
	private void OnMatchmakingShow() { }

	// RVA: 0x22F4980 Offset: 0x22F4980 VA: 0x22F4980
	private void OnSelectGameMode(MapModeData ctx) { }

	// RVA: 0x22F4A50 Offset: 0x22F4A50 VA: 0x22F4A50
	private void RefreshFriendState() { }

	[IDTag(1)]
	// RVA: 0x22F4B18 Offset: 0x22F4B18 VA: 0x22F4B18
	private void ChangePublicState(bool isPublic) { }

	[IDTag(0)]
	// RVA: 0x22EB834 Offset: 0x22EB834 VA: 0x22EB834
	private void ChangePublicState(bool isPublic, bool isManual) { }

	// RVA: 0x22F47A4 Offset: 0x22F47A4 VA: 0x22F47A4
	public void OnClickClose() { }

	// RVA: 0x22F4D88 Offset: 0x22F4D88 VA: 0x22F4D88
	private void FinishedTween() { }

	// RVA: 0x22F4E04 Offset: 0x22F4E04 VA: 0x22F4E04 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22F4FB4 Offset: 0x22F4FB4 VA: 0x22F4FB4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22F2BD0 Offset: 0x22F2BD0 VA: 0x22F2BD0
	private void RequestRecommandPlayerInfo() { }

	// RVA: 0x22F6544 Offset: 0x22F6544 VA: 0x22F6544
	private void AddRecommandReason(ulong uid, ERecommandReason reason) { }

	// RVA: 0x22F63D4 Offset: 0x22F63D4 VA: 0x22F63D4
	private void AddRecommandPlayer(ulong uid) { }

	// RVA: 0x22F66EC Offset: 0x22F66EC VA: 0x22F66EC
	private void AddRecommandPlayerWithoutCheck(ulong uid) { }

	// RVA: 0x22F54A4 Offset: 0x22F54A4 VA: 0x22F54A4
	private void UpdateRecommandPlayer() { }

	// RVA: 0x22F68C4 Offset: 0x22F68C4 VA: 0x22F68C4
	public void UpdateFloatingWindow() { }

	// RVA: 0x22F6D18 Offset: 0x22F6D18 VA: 0x22F6D18
	public void UpdateFloatingWindowWhenRefresh() { }

	// RVA: 0x22EF4F8 Offset: 0x22EF4F8 VA: 0x22EF4F8
	private void SetStrangerSearchHintSpace(bool enabled) { }

	// RVA: 0x22F4174 Offset: 0x22F4174 VA: 0x22F4174
	private void SearchStrangerAccount(string searchText) { }

	// RVA: 0x22F578C Offset: 0x22F578C VA: 0x22F578C
	private void ShowStrangerSearchResult() { }

	// RVA: 0x22F62A8 Offset: 0x22F62A8 VA: 0x22F62A8
	private void RefreshStrangerSearchResultPresence() { }

	// RVA: 0x22EF9A8 Offset: 0x22EF9A8 VA: 0x22EF9A8
	private void UpdateView() { }

	// RVA: 0x22F4500 Offset: 0x22F4500 VA: 0x22F4500
	private void ResetClipPos() { }

	// RVA: 0x22F7094 Offset: 0x22F7094 VA: 0x22F7094
	private void ResetSearchInput() { }

	// RVA: 0x22F719C Offset: 0x22F719C VA: 0x22F719C
	private void OnSearchInputGetFocus() { }

	// RVA: 0x22F7254 Offset: 0x22F7254 VA: 0x22F7254
	private void OnSearchInputChange() { }

	// RVA: 0x22F7368 Offset: 0x22F7368 VA: 0x22F7368
	public void ShowGroupInviteLeaderBox() { }

	// RVA: 0x22F74D4 Offset: 0x22F74D4 VA: 0x22F74D4
	private void OnChangeBtnClick() { }

	// RVA: 0x22EBA28 Offset: 0x22EBA28 VA: 0x22EBA28
	private void SetSocialStatus() { }

	// RVA: 0x22F76E4 Offset: 0x22F76E4 VA: 0x22F76E4
	private void OnClickStatusBtn() { }

	// RVA: 0x22F7AD4 Offset: 0x22F7AD4 VA: 0x22F7AD4
	private void OnClickBtnInviteMe() { }

	// RVA: 0x22F7BC8 Offset: 0x22F7BC8 VA: 0x22F7BC8
	private void OnClickBtnOnline() { }

	// RVA: 0x22F7C88 Offset: 0x22F7C88 VA: 0x22F7C88
	private void OnClickBtnQuickAddFriend() { }

	// RVA: 0x22F7DFC Offset: 0x22F7DFC VA: 0x22F7DFC
	private void OnClickBtnDontDisturb() { }

	// RVA: 0x22F7EBC Offset: 0x22F7EBC VA: 0x22F7EBC
	private void OnQuickEnter() { }

	// RVA: 0x22F84C4 Offset: 0x22F84C4 VA: 0x22F84C4
	private void OnGroupCodeEnter(object data) { }

	// RVA: 0x22F8718 Offset: 0x22F8718 VA: 0x22F8718
	private void OnSerachMiniClick() { }

	// RVA: 0x22F4C8C Offset: 0x22F4C8C VA: 0x22F4C8C
	private void OnReturnBtnClick() { }

	// RVA: 0x22F877C Offset: 0x22F877C VA: 0x22F877C Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x22F8888 Offset: 0x22F8888 VA: 0x22F8888 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x22F88F8 Offset: 0x22F88F8 VA: 0x22F88F8
	private int CompareFriendListInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x22F8ACC Offset: 0x22F8ACC VA: 0x22F8ACC
	public Vector3 GetBriefBoxPos() { }

	// RVA: 0x22EBE44 Offset: 0x22EBE44 VA: 0x22EBE44
	private void SwitchTeamcodeStyle(bool isShowFull) { }

	// RVA: 0x22F2698 Offset: 0x22F2698 VA: 0x22F2698
	private void RefreshTeamcode() { }

	// RVA: 0x22ECD4C Offset: 0x22ECD4C VA: 0x22ECD4C
	private void CancelClanIconCarousel() { }

	// RVA: 0x22ECE08 Offset: 0x22ECE08 VA: 0x22ECE08
	private void SetClanIconCarousel() { }

	// RVA: 0x22F14D4 Offset: 0x22F14D4 VA: 0x22F14D4
	private List<FriendAccountInfoData> GetFriendAccountInfoData(List<FriendAccountInfo> list) { }

	// RVA: 0x22F4B88 Offset: 0x22F4B88 VA: 0x22F4B88
	private bool IsOpenHippoCrisisLobby() { }

	// RVA: 0x22EFFB0 Offset: 0x22EFFB0 VA: 0x22EFFB0
	private void SetDisablePlayerInputDrag() { }

	// RVA: 0x22F8B3C Offset: 0x22F8B3C VA: 0x22F8B3C
	public GroupInviteMemberType GetCurrentInviteType() { }

	// RVA: 0x22EE9C8 Offset: 0x22EE9C8 VA: 0x22EE9C8
	private void UpdateAddFriendContainerAnchor() { }

	// RVA: 0x22F8B94 Offset: 0x22F8B94 VA: 0x22F8B94
	public void SetInGameUGCSocialState() { }

	// RVA: 0x22F29F8 Offset: 0x22F29F8 VA: 0x22F29F8
	private void ResetScrollViewPosition() { }

	// RVA: 0x22F8CB4 Offset: 0x22F8CB4 VA: 0x22F8CB4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22F8FA4 Offset: 0x22F8FA4 VA: 0x22F8FA4
	private void <OnRefreshBtnClick>b__79_0() { }

	[CompilerGenerated]
	// RVA: 0x22F8FAC Offset: 0x22F8FAC VA: 0x22F8FAC
	private int <UpdateRoomPlayersList>b__89_0(RoomPlayerInfo a, RoomPlayerInfo b) { }

	[CompilerGenerated]
	// RVA: 0x22F9020 Offset: 0x22F9020 VA: 0x22F9020
	private void <OnClickStatusBtn>b__133_0() { }

	[CompilerGenerated]
	// RVA: 0x22F9090 Offset: 0x22F9090 VA: 0x22F9090
	private void <SetClanIconCarousel>b__149_0() { }

	// RVA: 0x22F91D4 Offset: 0x22F91D4 VA: 0x22F91D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22F91DC Offset: 0x22F91DC VA: 0x22F91DC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x22F91E4 Offset: 0x22F91E4 VA: 0x22F91E4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x22F91EC Offset: 0x22F91EC VA: 0x22F91EC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x22F91F4 Offset: 0x22F91F4 VA: 0x22F91F4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17520
{

	// Fields
	public static readonly UILobbyV2InviteGroupBoxController.<>c <>9; // 0x0
	public static Predicate<RoomPlayerInfo> <>9__89_1; // 0x8
	public static Func<FriendAccountInfoData, FriendAccountInfo> <>9__102_1; // 0x10

	// Methods

	// RVA: 0x22F91FC Offset: 0x22F91FC VA: 0x22F91FC
	private static void .cctor() { }

	// RVA: 0x22F9260 Offset: 0x22F9260 VA: 0x22F9260
	public void .ctor() { }

	// RVA: 0x22F9268 Offset: 0x22F9268 VA: 0x22F9268
	internal bool <UpdateRoomPlayersList>b__89_1(RoomPlayerInfo player) { }

	// RVA: 0x22F9298 Offset: 0x22F9298 VA: 0x22F9298
	internal FriendAccountInfo <onSearchBtnClick>b__102_1(FriendAccountInfoData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass102_0 // TypeDefIndex: 17521
{

	// Fields
	public UILobbyV2InviteGroupBoxController <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x22F92B0 Offset: 0x22F92B0 VA: 0x22F92B0
	public void .ctor() { }

	// RVA: 0x22F92B8 Offset: 0x22F92B8 VA: 0x22F92B8
	internal void <onSearchBtnClick>b__0() { }

	// RVA: 0x22F92EC Offset: 0x22F92EC VA: 0x22F92EC
	internal bool <onSearchBtnClick>b__2(TeamMemberWithAccountInfo a) { }

	// RVA: 0x22F9330 Offset: 0x22F9330 VA: 0x22F9330
	internal bool <onSearchBtnClick>b__3(UIModelCupMatch.AccountInfoBasicWithCupInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 17522
{

	// Fields
	public ulong uid; // 0x10

	// Methods

	// RVA: 0x22F9374 Offset: 0x22F9374 VA: 0x22F9374
	public void .ctor() { }

	// RVA: 0x22F937C Offset: 0x22F937C VA: 0x22F937C
	internal bool <AddRecommandPlayer>b__0(ulong item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 17523
{

	// Fields
	public ulong uid; // 0x10

	// Methods

	// RVA: 0x22F938C Offset: 0x22F938C VA: 0x22F938C
	public void .ctor() { }

	// RVA: 0x22F9394 Offset: 0x22F9394 VA: 0x22F9394
	internal bool <AddRecommandPlayerWithoutCheck>b__0(ulong item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 17524
{

	// Fields
	public FriendAccountInfo player; // 0x10

	// Methods

	// RVA: 0x22F93A4 Offset: 0x22F93A4 VA: 0x22F93A4
	public void .ctor() { }

	// RVA: 0x22F93AC Offset: 0x22F93AC VA: 0x22F93AC
	internal bool <GetRecommandPlayerNotInGroup>b__0(ulong id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshNewBeeRecFriendList>d__99 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17525
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2InviteGroupBoxController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22F93D0 Offset: 0x22F93D0 VA: 0x22F93D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22F93FC Offset: 0x22F93FC VA: 0x22F93FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22F9400 Offset: 0x22F9400 VA: 0x22F9400 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22F9484 Offset: 0x22F9484 VA: 0x22F9484 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22F948C Offset: 0x22F948C VA: 0x22F948C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22F94CC Offset: 0x22F94CC VA: 0x22F94CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRepositionBottomGridTable>d__63 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17526
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2InviteGroupBoxController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22F94D4 Offset: 0x22F94D4 VA: 0x22F94D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22F9500 Offset: 0x22F9500 VA: 0x22F9500 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22F9504 Offset: 0x22F9504 VA: 0x22F9504 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22F95F4 Offset: 0x22F95F4 VA: 0x22F95F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22F95FC Offset: 0x22F95FC VA: 0x22F95FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22F963C Offset: 0x22F963C VA: 0x22F963C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <NewBeeRecRefreshCountDownCoroutine>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17527
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ulong endTime; // 0x20
	public UILobbyV2InviteGroupBoxController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22F9644 Offset: 0x22F9644 VA: 0x22F9644
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22F9670 Offset: 0x22F9670 VA: 0x22F9670 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22F9674 Offset: 0x22F9674 VA: 0x22F9674 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22F98BC Offset: 0x22F98BC VA: 0x22F98BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22F98C4 Offset: 0x22F98C4 VA: 0x22F98C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22F9904 Offset: 0x22F9904 VA: 0x22F9904 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

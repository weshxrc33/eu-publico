// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInviteGroupBoxController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22402
{

	// Fields
	protected UIInviteGroupBoxView m_View; // 0xB0
	private uint m_DelayCall; // 0xB8
	private string INVITE_FILTER; // 0xC0
	private UIModelChampionship m_ModelChampionship; // 0xC8
	private UIModelCupMatch m_ModelCupMatch; // 0xD0
	private UIModelRelationShip m_ModelRelationShip; // 0xD8
	private UIModelFriends m_ModelFriends; // 0xE0
	private UIModelMatch m_ModelMatch; // 0xE8
	private UIModelClan m_ModelClan; // 0xF0
	private UIModelUser m_ModelUser; // 0xF8
	private GroupInviteMemberType m_InviteType; // 0x100
	private List<FriendAccountInfo> m_CachedFriends; // 0x108
	private List<ClanMember> m_CachedOnlineClanMembers; // 0x110
	private List<FriendAccountInfo> m_RecommandPlayer; // 0x118
	private List<ulong> m_RecommandPlayerIdList; // 0x120
	private bool m_HastUpdateRecent; // 0x128
	private ulong m_LastRefreshTime; // 0x130
	private ulong m_LastChangePublicTime; // 0x138
	private bool m_HasSearch; // 0x140
	private uint m_WinkCall; // 0x144
	private List<ulong> m_CurrrentMemebers; // 0x148
	private UICommonCodeInputWindowController m_CodeInputWindow; // 0x150
	private UIGroupInviteItemController m_FloatingWindow; // 0x158
	private UIGroupInviteItemController.GroupInviteUI m_InviteUI; // 0x160
	private Action m_OnClose; // 0x168
	private bool m_ReuqestedChampionshipTeamMembersPresence; // 0x170
	private bool m_RequestedCupTeamMembersPresence; // 0x171
	private bool m_HasPublicRoot; // 0x172
	private bool m_HasLastUseFloatingWindow; // 0x173
	private UIModelGroup __ModelGroup; // 0x178

	// Properties
	private UIModelGroup m_ModelGroup { get; }

	// Methods

	// RVA: 0x3AA0D54 Offset: 0x3AA0D54 VA: 0x3AA0D54
	private UIModelGroup get_m_ModelGroup() { }

	// RVA: 0x3AA0E28 Offset: 0x3AA0E28 VA: 0x3AA0E28
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AA0FC4 Offset: 0x3AA0FC4 VA: 0x3AA0FC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AA1F14 Offset: 0x3AA1F14 VA: 0x3AA1F14 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(1)]
	// RVA: 0x3AA1FE4 Offset: 0x3AA1FE4 VA: 0x3AA1FE4
	public void SetData(Action onOpen, Action onClose) { }

	[IDTag(0)]
	// RVA: 0x3AA2100 Offset: 0x3AA2100 VA: 0x3AA2100
	public void SetData(Vector3 worldPos, Vector3 scale, Action onOpen, Action onClose) { }

	// RVA: 0x3AA3154 Offset: 0x3AA3154 VA: 0x3AA3154 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AA3744 Offset: 0x3AA3744 VA: 0x3AA3744
	public void OnClickAddFriend() { }

	// RVA: 0x3AA37EC Offset: 0x3AA37EC VA: 0x3AA37EC
	public void OnClickAddClan() { }

	// RVA: 0x3AA38AC Offset: 0x3AA38AC VA: 0x3AA38AC
	private void OnGroupChangeNtf() { }

	// RVA: 0x3AA3938 Offset: 0x3AA3938 VA: 0x3AA3938
	private void OnGroupUIEnter(UiLobbygroupJoinContext ctx) { }

	// RVA: 0x3AA233C Offset: 0x3AA233C VA: 0x3AA233C
	private void SetInviteType() { }

	// RVA: 0x3AA2C5C Offset: 0x3AA2C5C VA: 0x3AA2C5C
	private void UpdateRefreshState(bool inCD = false) { }

	// RVA: 0x3AA3A28 Offset: 0x3AA3A28 VA: 0x3AA3A28
	private void OnRefreshBtnClick() { }

	// RVA: 0x3AA2778 Offset: 0x3AA2778 VA: 0x3AA2778
	private void RefreshFriendsList() { }

	// RVA: 0x3AA4524 Offset: 0x3AA4524 VA: 0x3AA4524
	private void PartialUpdateCachedClanMembersInfo() { }

	// RVA: 0x3AA48EC Offset: 0x3AA48EC VA: 0x3AA48EC
	private void PartialUpdateCachedFriendsInfo() { }

	// RVA: 0x3AA4C7C Offset: 0x3AA4C7C VA: 0x3AA4C7C
	private void OnFriendToggleBtnClick() { }

	// RVA: 0x3AA4EA0 Offset: 0x3AA4EA0 VA: 0x3AA4EA0
	private void OnClanToggleBtnClick() { }

	// RVA: 0x3AA5050 Offset: 0x3AA5050 VA: 0x3AA5050
	private void OnRecentToggleClick() { }

	// RVA: 0x3AA5258 Offset: 0x3AA5258 VA: 0x3AA5258
	private void SetRecentUIData() { }

	// RVA: 0x3AA514C Offset: 0x3AA514C VA: 0x3AA514C
	private void SetRecentRecommandUIData() { }

	// RVA: 0x3AA539C Offset: 0x3AA539C VA: 0x3AA539C
	private List<FriendAccountInfo> GetRecommandPlayerNotInGroup() { }

	// RVA: 0x3AA5DA4 Offset: 0x3AA5DA4 VA: 0x3AA5DA4
	private void SetClanUIData() { }

	// RVA: 0x3AA610C Offset: 0x3AA610C VA: 0x3AA610C
	private void SetFriendUIData() { }

	// RVA: 0x3AA632C Offset: 0x3AA632C VA: 0x3AA632C
	private void SetTeamUIData() { }

	// RVA: 0x3AA6478 Offset: 0x3AA6478 VA: 0x3AA6478
	private void SetCupUIData() { }

	// RVA: 0x3AA24C4 Offset: 0x3AA24C4 VA: 0x3AA24C4
	private void RefreshInviteUI() { }

	// RVA: 0x3AA660C Offset: 0x3AA660C VA: 0x3AA660C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3AA66E0 Offset: 0x3AA66E0 VA: 0x3AA66E0
	private void onSearchBtnClick() { }

	// RVA: 0x3AA6D9C Offset: 0x3AA6D9C VA: 0x3AA6D9C
	private void RefreshScrollView() { }

	// RVA: 0x3AA7100 Offset: 0x3AA7100 VA: 0x3AA7100
	private void OnClickMask(string args) { }

	// RVA: 0x3AA733C Offset: 0x3AA733C VA: 0x3AA733C
	private void OnTweenFinish() { }

	// RVA: 0x3AA740C Offset: 0x3AA740C VA: 0x3AA740C
	private void OnMatchmakingShow() { }

	// RVA: 0x3AA746C Offset: 0x3AA746C VA: 0x3AA746C
	private void OnSelectGameMode(MapModeData ctx) { }

	[IDTag(1)]
	// RVA: 0x3AA753C Offset: 0x3AA753C VA: 0x3AA753C
	private void ChangePublicState(bool isPublic) { }

	[IDTag(0)]
	// RVA: 0x3AA1D30 Offset: 0x3AA1D30 VA: 0x3AA1D30
	private void ChangePublicState(bool isPublic, bool isManual) { }

	// RVA: 0x3AA724C Offset: 0x3AA724C VA: 0x3AA724C
	public void OnClickClose() { }

	// RVA: 0x3AA77AC Offset: 0x3AA77AC VA: 0x3AA77AC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3AA78C8 Offset: 0x3AA78C8 VA: 0x3AA78C8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3AA7ECC Offset: 0x3AA7ECC VA: 0x3AA7ECC
	private void RequestRecommandPlayerInfo() { }

	// RVA: 0x3AA8804 Offset: 0x3AA8804 VA: 0x3AA8804
	private void AddRecommandReason(ulong uid, ERecommandReason reason) { }

	// RVA: 0x3AA8604 Offset: 0x3AA8604 VA: 0x3AA8604
	private void AddRecommandPlayer(ulong uid) { }

	// RVA: 0x3AA7BDC Offset: 0x3AA7BDC VA: 0x3AA7BDC
	private void UpdateRecommandPlayer() { }

	// RVA: 0x3AA57D0 Offset: 0x3AA57D0 VA: 0x3AA57D0
	private void UpdateFloatingWindow() { }

	// RVA: 0x3AA5F38 Offset: 0x3AA5F38 VA: 0x3AA5F38
	private void UpdateFloatingWindowRecommandPlayer() { }

	// RVA: 0x3AA3F10 Offset: 0x3AA3F10 VA: 0x3AA3F10
	private void UpdateView() { }

	// RVA: 0x3AA6FA8 Offset: 0x3AA6FA8 VA: 0x3AA6FA8
	private void ResetClipPos() { }

	// RVA: 0x3AA8934 Offset: 0x3AA8934 VA: 0x3AA8934
	private void ResetSearchInput() { }

	// RVA: 0x3AA8A28 Offset: 0x3AA8A28 VA: 0x3AA8A28
	private void OnSearchInputGetFocus() { }

	// RVA: 0x3AA8AE0 Offset: 0x3AA8AE0 VA: 0x3AA8AE0
	private void OnSearchInputChange() { }

	// RVA: 0x3AA2CF4 Offset: 0x3AA2CF4 VA: 0x3AA2CF4
	private void UpdateGroupInfo() { }

	// RVA: 0x3AA75AC Offset: 0x3AA75AC VA: 0x3AA75AC
	private void SetGroupData() { }

	// RVA: 0x3AA8BBC Offset: 0x3AA8BBC VA: 0x3AA8BBC
	private void OnClickChangePublic() { }

	// RVA: 0x3AA8E78 Offset: 0x3AA8E78 VA: 0x3AA8E78
	private void OnClickCommunity() { }

	// RVA: 0x3AA9850 Offset: 0x3AA9850 VA: 0x3AA9850
	private void OnQuickEnter() { }

	// RVA: 0x3AA9E60 Offset: 0x3AA9E60 VA: 0x3AA9E60
	private void OnGroupCodeEnter(object data) { }

	// RVA: 0x3AAA0B8 Offset: 0x3AAA0B8 VA: 0x3AAA0B8 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3AAA1C4 Offset: 0x3AAA1C4 VA: 0x3AAA1C4 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3AAA234 Offset: 0x3AAA234 VA: 0x3AAA234
	private int CompareFriendListInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x3AAA2E8 Offset: 0x3AAA2E8 VA: 0x3AAA2E8
	public Vector3 GetBriefBoxPos() { }

	// RVA: 0x3AAA358 Offset: 0x3AAA358 VA: 0x3AAA358
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3AAA50C Offset: 0x3AAA50C VA: 0x3AAA50C
	private void <OnRefreshBtnClick>b__44_0() { }

	// RVA: 0x3AAA514 Offset: 0x3AAA514 VA: 0x3AAA514
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AAA51C Offset: 0x3AAA51C VA: 0x3AAA51C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3AAA524 Offset: 0x3AAA524 VA: 0x3AAA524
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3AAA52C Offset: 0x3AAA52C VA: 0x3AAA52C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 22399
{

	// Fields
	public FriendAccountInfo player; // 0x10

	// Methods

	// RVA: 0x3AA5D9C Offset: 0x3AA5D9C VA: 0x3AA5D9C
	public void .ctor() { }

	// RVA: 0x3AAA534 Offset: 0x3AAA534 VA: 0x3AAA534
	internal bool <GetRecommandPlayerNotInGroup>b__0(ulong id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 22400
{

	// Fields
	public UIInviteGroupBoxController <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x3AA6D94 Offset: 0x3AA6D94 VA: 0x3AA6D94
	public void .ctor() { }

	// RVA: 0x3AAA558 Offset: 0x3AAA558 VA: 0x3AAA558
	internal void <onSearchBtnClick>b__0() { }

	// RVA: 0x3AAA58C Offset: 0x3AAA58C VA: 0x3AAA58C
	internal bool <onSearchBtnClick>b__1(FriendAccountInfo a) { }

	// RVA: 0x3AAA5C8 Offset: 0x3AAA5C8 VA: 0x3AAA5C8
	internal bool <onSearchBtnClick>b__2(ClanMember a) { }

	// RVA: 0x3AAA60C Offset: 0x3AAA60C VA: 0x3AAA60C
	internal bool <onSearchBtnClick>b__3(TeamMemberWithAccountInfo a) { }

	// RVA: 0x3AAA650 Offset: 0x3AAA650 VA: 0x3AAA650
	internal bool <onSearchBtnClick>b__4(UIModelCupMatch.AccountInfoBasicWithCupInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 22401
{

	// Fields
	public ulong uid; // 0x10

	// Methods

	// RVA: 0x3AA892C Offset: 0x3AA892C VA: 0x3AA892C
	public void .ctor() { }

	// RVA: 0x3AAA694 Offset: 0x3AAA694 VA: 0x3AAA694
	internal bool <AddRecommandPlayer>b__0(ulong item) { }

	// RVA: 0x3AAA6A4 Offset: 0x3AAA6A4 VA: 0x3AAA6A4
	internal bool <AddRecommandPlayer>b__1(ulong item) { }
}

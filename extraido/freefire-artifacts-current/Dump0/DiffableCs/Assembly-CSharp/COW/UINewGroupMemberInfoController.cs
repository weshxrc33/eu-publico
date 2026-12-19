// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewGroupMemberInfoController : UIBaseGroupMemberInfoController, IUIModelDataChangeObserver // TypeDefIndex: 22823
{

	// Fields
	private UINewGroupMemberInfoView m_View; // 0xD0
	private int MemberIndex; // 0xD8
	private GroupReservationShowInfo m_ReserveInfo; // 0xE0
	private RematchPlayer m_RematchInfo; // 0xE8
	protected List<ResourceID> m_needDownLoadTeammateResList; // 0xF0
	private UINewBriefProfileInfoController m_CallSign; // 0xF8
	private UIHonorChallengeTitleController m_HonorChallengeTitleCtrl; // 0x100
	private UIModelGroup m_ModelGroup; // 0x108
	private UIModelProfile m_ModelProfile; // 0x110
	private float m_FadeIconTime; // 0x118
	private uint m_GroupAnimId; // 0x11C
	private float m_CDTime; // 0x120
	private bool m_IsInRemindCD; // 0x124
	private UIModelChat m_ChatModel; // 0x128
	private UIModelLeaderBoardTitle m_LeaderBoardTitleModel; // 0x130
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x138
	private UIModelFriends m_ModelFriend; // 0x140
	private float m_NextChangeChatBubbleTime; // 0x148
	private float m_NextBubbleAnimTime; // 0x14C
	private const float CHAT_BUBBLE_ENDANIM_TIME = 0.2;
	private const int CHAT_BUBBLE_SHORT_WIDTH = 52;
	private ChatStickerData m_StickerData; // 0x150
	private uint m_ShowTitleID; // 0x158
	private TitleInfo m_TitleData; // 0x160
	private GameObject m_TitleVFXResGO; // 0x168
	private float m_ladderIconSize; // 0x170
	private bool m_HasChatBubble; // 0x174
	private bool m_IsLeader; // 0x175
	private UILeaderBoardTitleSingleController m_LeaderBoardTitleSingleCtrl; // 0x178
	private UIBRRankIconController m_BRRankIconController; // 0x180
	private UICSRankIconController m_CSRankIconController; // 0x188
	private GameObject m_Ready; // 0x190
	private GameObject m_Leader; // 0x198
	private UIReserveGroupMemberInfoController m_ReserveGroupMemberInfoCtrl; // 0x1A0
	private UIRematchGroupMemberInfoController m_RematchGroupMemberInfoCtrl; // 0x1A8
	private UIHippoCrisisMemberValueController m_HippoCrisisMemberValueCtrl; // 0x1B0
	private GameObject m_FakeMemberObj; // 0x1B8
	private GameObject m_RemindPlayShot; // 0x1C0
	private UILaunchTagFrameController m_LaunchTag; // 0x1C8
	private UIModelCredit m_ModelCredit; // 0x1D0
	private bool m_ShowInHippoCrisis; // 0x1D8
	private uint m_CachedShowBanMatchBubbleGameMode; // 0x1DC
	private Vector3[] m_ClickAvatarPosArray; // 0x1E0
	private Vector3[] m_ClickAvatarBoxSizeArray; // 0x1E8
	private Vector3 m_OriginClickAvatarPos; // 0x1F0
	private Vector3 m_OriginClickAvatarBoxSize; // 0x1FC
	private Vector3 m_NoticeGridPos; // 0x208
	private Vector3 m_TopIconGroupDefaultLocalPosition; // 0x214
	private UIPrimeGroupMemberInfoShareClothesController m_ShareClothesController; // 0x220
	private UIDuoEmoteInviteBubbleController m_DuoEmoteInviteBubbleCtrl; // 0x228
	private UITitleCommonController m_TitleCtrl; // 0x230
	private UIPrimeShareClothesBubbleController m_ShareClothesBubbleController; // 0x238

	// Methods

	// RVA: 0x3C8559C Offset: 0x3C8559C VA: 0x3C8559C Slot: 56
	public override GroupMemberInfo GetMemberInfo() { }

	// RVA: 0x3C855FC Offset: 0x3C855FC VA: 0x3C855FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C856A8 Offset: 0x3C856A8 VA: 0x3C856A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C866C4 Offset: 0x3C866C4 VA: 0x3C866C4
	private void InitGroupMemberGroupAnim() { }

	// RVA: 0x3C867CC Offset: 0x3C867CC VA: 0x3C867CC
	private void Update() { }

	// RVA: 0x3C86CF8 Offset: 0x3C86CF8 VA: 0x3C86CF8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3C87418 Offset: 0x3C87418 VA: 0x3C87418 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C8763C Offset: 0x3C8763C VA: 0x3C8763C Slot: 57
	public override void SetCallSignData(GroupMemberInfo memInfo) { }

	// RVA: 0x3C8787C Offset: 0x3C8787C VA: 0x3C8787C Slot: 73
	public override void StreakScroll(uint streakScrollIndex) { }

	// RVA: 0x3C87970 Offset: 0x3C87970 VA: 0x3C87970 Slot: 59
	public override void SetUIData(GroupMemberInfo memInfo, bool leader, int idx = 0) { }

	// RVA: 0x3C8A860 Offset: 0x3C8A860 VA: 0x3C8A860 Slot: 60
	public override void SetReserveUIData(GroupReservationShowInfo info, int idx = 0) { }

	// RVA: 0x3C8AB6C Offset: 0x3C8AB6C VA: 0x3C8AB6C Slot: 61
	public override void SetRematchUIData(RematchPlayer player, int idx = 0) { }

	// RVA: 0x3C88A68 Offset: 0x3C88A68 VA: 0x3C88A68
	private void RefreshHonorChallengeTitle() { }

	// RVA: 0x3C88170 Offset: 0x3C88170 VA: 0x3C88170
	private void HideHonorChallengeTitle() { }

	// RVA: 0x3C8AF00 Offset: 0x3C8AF00 VA: 0x3C8AF00
	private void RefreshWeaponPowerVisible() { }

	// RVA: 0x3C8B278 Offset: 0x3C8B278 VA: 0x3C8B278
	private void ClearRematchUIData() { }

	// RVA: 0x3C8B414 Offset: 0x3C8B414 VA: 0x3C8B414
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x3C899E8 Offset: 0x3C899E8 VA: 0x3C899E8
	private void SetFakeMemberUIData(GroupMemberInfo memInfo, int idx) { }

	// RVA: 0x3C89E98 Offset: 0x3C89E98 VA: 0x3C89E98
	private void SetRematchPhantomMemberUIData(GroupMemberInfo memInfo, int idx) { }

	[IDTag(1)]
	// RVA: 0x3C8B474 Offset: 0x3C8B474 VA: 0x3C8B474
	private void OnInteractMuteStateChange(ulong user_id, bool isMute) { }

	[IDTag(0)]
	// RVA: 0x3C8B798 Offset: 0x3C8B798 VA: 0x3C8B798
	private void OnInteractMuteStateChange(bool isMute) { }

	// RVA: 0x3C8B8C0 Offset: 0x3C8B8C0 VA: 0x3C8B8C0 Slot: 62
	public override void SetMute(bool isMute) { }

	// RVA: 0x3C8BA14 Offset: 0x3C8BA14 VA: 0x3C8BA14 Slot: 63
	public override void RefreshProfile() { }

	// RVA: 0x3C8BAEC Offset: 0x3C8BAEC VA: 0x3C8BAEC
	private void OnChannelResume() { }

	// RVA: 0x3C8BC9C Offset: 0x3C8BC9C VA: 0x3C8BC9C
	public void InitMemberCreditBehaviorMuteState() { }

	// RVA: 0x3C8BFFC Offset: 0x3C8BFFC VA: 0x3C8BFFC
	private void OnTeamateVadStateChange(string text, bool flag1) { }

	// RVA: 0x3C8C0C0 Offset: 0x3C8C0C0 VA: 0x3C8C0C0
	private void OnMuteStateChange(string text, bool isMute) { }

	// RVA: 0x3C8C1E4 Offset: 0x3C8C1E4 VA: 0x3C8C1E4 Slot: 64
	public override void SetRelationshipState() { }

	// RVA: 0x3C88C84 Offset: 0x3C88C84 VA: 0x3C88C84
	private void RefreshRankLimitIcon() { }

	// RVA: 0x3C8C40C Offset: 0x3C8C40C VA: 0x3C8C40C Slot: 66
	public override void SetReadyState(bool ready, bool leader, bool isMixedGroupMemberInGameOrResult) { }

	// RVA: 0x3C8C528 Offset: 0x3C8C528 VA: 0x3C8C528 Slot: 74
	public override void ResetScroll() { }

	// RVA: 0x3C8C600 Offset: 0x3C8C600 VA: 0x3C8C600
	public void OnGroupAllReadyStateChanged(bool allReady) { }

	// RVA: 0x3C8C66C Offset: 0x3C8C66C VA: 0x3C8C66C
	public void OnRemindSuccess() { }

	// RVA: 0x3C8C6F0 Offset: 0x3C8C6F0 VA: 0x3C8C6F0
	public void OnMatchMakingShow() { }

	// RVA: 0x3C8C7A0 Offset: 0x3C8C7A0 VA: 0x3C8C7A0
	public void OnMatchMakingHide() { }

	// RVA: 0x3C8C80C Offset: 0x3C8C80C VA: 0x3C8C80C
	public void RefreshNoticeView() { }

	// RVA: 0x3C86E98 Offset: 0x3C86E98 VA: 0x3C86E98
	private void SetNoticeBtnView(bool allReady) { }

	// RVA: 0x3C8CA6C Offset: 0x3C8CA6C VA: 0x3C8CA6C
	private void ClothesUpdate(UiAvatarClothUpdateContext ctx) { }

	[IDTag(1)]
	// RVA: 0x3C8CB58 Offset: 0x3C8CB58 VA: 0x3C8CB58
	private void RefreshPrimeSetShareView(UiAvatarUpdateContext ctx) { }

	[IDTag(0)]
	// RVA: 0x3C87108 Offset: 0x3C87108 VA: 0x3C87108
	private void RefreshPrimeSetShareView() { }

	// RVA: 0x3C8CBC0 Offset: 0x3C8CBC0 VA: 0x3C8CBC0
	private bool ShouldOffsetNoticeGridForMixedGroupStats() { }

	// RVA: 0x3C8C878 Offset: 0x3C8C878 VA: 0x3C8C878
	private void RefreshNoticeGridPosition() { }

	// RVA: 0x3C8CC44 Offset: 0x3C8CC44 VA: 0x3C8CC44
	public void OpenPrimeSetShareGuide() { }

	// RVA: 0x3C8CEA8 Offset: 0x3C8CEA8 VA: 0x3C8CEA8 Slot: 67
	public override void SetFriendState(bool friend, UIBaseGroupMemberInfoController.InviteClickCallBack cb) { }

	// RVA: 0x3C8CFA8 Offset: 0x3C8CFA8 VA: 0x3C8CFA8 Slot: 68
	public override void SetOptionalMapResState(EGroup.PlayerPatchOptionalResStatus status) { }

	// RVA: 0x3C8D214 Offset: 0x3C8D214 VA: 0x3C8D214 Slot: 80
	public override float GetNeedDownloadSize() { }

	// RVA: 0x3C88DE0 Offset: 0x3C88DE0 VA: 0x3C88DE0
	private void RefreshDownLoadTeammateEquipmentContainer(bool IsProduceOwnedDynamicDownloadInfo = true) { }

	// RVA: 0x3C8D740 Offset: 0x3C8D740 VA: 0x3C8D740
	public void SetDownloadCtrlDepth() { }

	// RVA: 0x3C8DDDC Offset: 0x3C8DDDC VA: 0x3C8DDDC
	private void DownLoadOneTeamateEquipmentClick() { }

	// RVA: 0x3C8DF18 Offset: 0x3C8DF18 VA: 0x3C8DF18 Slot: 79
	public override void DownLoadOneTeamateEquipment() { }

	// RVA: 0x3C8E2A4 Offset: 0x3C8E2A4 VA: 0x3C8E2A4
	private void DownLoadAllTeamateEquipmentClick() { }

	// RVA: 0x3C8D528 Offset: 0x3C8D528 VA: 0x3C8D528
	private List<uint> GetItemIdsNeedDownLoadInShared() { }

	// RVA: 0x3C8D88C Offset: 0x3C8D88C VA: 0x3C8D88C
	private List<uint> GetItemIdsNeedDownLoadFromTeammate() { }

	// RVA: 0x3C8E484 Offset: 0x3C8E484 VA: 0x3C8E484
	private void OnNoticeBtnClick() { }

	// RVA: 0x3C8E658 Offset: 0x3C8E658 VA: 0x3C8E658 Slot: 70
	public override bool NeedScroll() { }

	// RVA: 0x3C8E730 Offset: 0x3C8E730 VA: 0x3C8E730 Slot: 71
	public override uint GetScrollCount() { }

	// RVA: 0x3C8E808 Offset: 0x3C8E808 VA: 0x3C8E808 Slot: 72
	public override bool HasStreakScrollItem() { }

	// RVA: 0x3C86C18 Offset: 0x3C86C18 VA: 0x3C86C18
	private void ShowNoticeCD(bool show) { }

	// RVA: 0x3C8E8E0 Offset: 0x3C8E8E0 VA: 0x3C8E8E0 Slot: 69
	public override void EnableInivte(bool enable) { }

	// RVA: 0x3C8E9D4 Offset: 0x3C8E9D4 VA: 0x3C8E9D4
	private void OnGroupChangeNtf() { }

	// RVA: 0x3C8893C Offset: 0x3C8893C VA: 0x3C8893C
	public void OnCallSignScrollItemsChanged() { }

	// RVA: 0x3C8EBC0 Offset: 0x3C8EBC0 VA: 0x3C8EBC0
	private void OnClickAvatar() { }

	// RVA: 0x3C8EFD4 Offset: 0x3C8EFD4 VA: 0x3C8EFD4
	private void OnClickRematchAvatar() { }

	// RVA: 0x3C8F294 Offset: 0x3C8F294 VA: 0x3C8F294
	private void OnClickReserveAvatar() { }

	// RVA: 0x3C8F694 Offset: 0x3C8F694 VA: 0x3C8F694
	private void UpdateNickNameAndAlias() { }

	// RVA: 0x3C8F774 Offset: 0x3C8F774 VA: 0x3C8F774 Slot: 77
	public override void SetLaunchTagPosAndScale(Vector3 pos, float scale) { }

	// RVA: 0x3C8F8A8 Offset: 0x3C8F8A8 VA: 0x3C8F8A8 Slot: 76
	public override void SetChatBubbleWorldPosition(Vector3 position) { }

	// RVA: 0x3C8F990 Offset: 0x3C8F990 VA: 0x3C8F990
	protected void OnContentClick() { }

	// RVA: 0x3C8FB54 Offset: 0x3C8FB54 VA: 0x3C8FB54
	private bool BeforeSetChatBubbleData() { }

	// RVA: 0x3C8FD58 Offset: 0x3C8FD58 VA: 0x3C8FD58
	private void AfterSetChatBubbleData(float bubbleCdTime) { }

	// RVA: 0x3C8FEB0 Offset: 0x3C8FEB0 VA: 0x3C8FEB0
	private void SetDuoEmoteInviteBubble(GEvent _data) { }

	// RVA: 0x3C90170 Offset: 0x3C90170 VA: 0x3C90170
	private void SetChatBubbleData(UINewGroupMemberInfoController.EChatBubbleShowState bubble_state = 0, string chat_content, bool isCreditPunishBubble = false) { }

	// RVA: 0x3C90684 Offset: 0x3C90684 VA: 0x3C90684 Slot: 81
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C91028 Offset: 0x3C91028 VA: 0x3C91028 Slot: 82
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C882F4 Offset: 0x3C882F4 VA: 0x3C882F4
	private void UpdateGroupChatBubble() { }

	// RVA: 0x3C91174 Offset: 0x3C91174 VA: 0x3C91174
	private void OnEmotePlayEnd(uint groupEmoteID, ulong accountID) { }

	// RVA: 0x3C916FC Offset: 0x3C916FC VA: 0x3C916FC
	private void OnSendTitle(UiSendTitleContext ctx) { }

	// RVA: 0x3C90E2C Offset: 0x3C90E2C VA: 0x3C90E2C
	private void OnShowAccountLaunchTag(ulong accountID) { }

	// RVA: 0x3C91870 Offset: 0x3C91870 VA: 0x3C91870
	private void OnShowAccountLaunchTagSelf(ShowLaunchTagSelfContext data) { }

	// RVA: 0x3C87534 Offset: 0x3C87534 VA: 0x3C87534
	private void RemoveTitleVFX() { }

	// RVA: 0x3C91BF0 Offset: 0x3C91BF0 VA: 0x3C91BF0 Slot: 75
	public override void ResetMute() { }

	// RVA: 0x3C885A0 Offset: 0x3C885A0 VA: 0x3C885A0
	public void RefreshLeaderBoardTitle() { }

	// RVA: 0x3C91E68 Offset: 0x3C91E68 VA: 0x3C91E68
	private void ShowSingleTitleCtrl(LeaderBoardTitleShowingParams showParams) { }

	// RVA: 0x3C8B078 Offset: 0x3C8B078 VA: 0x3C8B078
	private void RefreshTopIconGroupPosition() { }

	// RVA: 0x3C9203C Offset: 0x3C9203C VA: 0x3C9203C
	private void OnOpenHippoCrisisLobby(bool openHCLobby) { }

	// RVA: 0x3C8A43C Offset: 0x3C8A43C VA: 0x3C8A43C
	private void SetChangeHippoCrisisView() { }

	// RVA: 0x3C8A5A0 Offset: 0x3C8A5A0 VA: 0x3C8A5A0
	private void SetHippoCrisisView() { }

	// RVA: 0x3C922E4 Offset: 0x3C922E4 VA: 0x3C922E4
	private void SetCreditPunishBubbleContent(string content) { }

	// RVA: 0x3C923C0 Offset: 0x3C923C0 VA: 0x3C923C0
	private bool CheckAndSetCreditPunishBubble() { }

	// RVA: 0x3C90EB8 Offset: 0x3C90EB8 VA: 0x3C90EB8
	private void RefreshBanMatchBubble() { }

	[IDTag(0)]
	// RVA: 0x3C912D4 Offset: 0x3C912D4 VA: 0x3C912D4
	private void TryShowLaunchTag(List<ItemTagInfo> launchTagList) { }

	[IDTag(1)]
	// RVA: 0x3C91904 Offset: 0x3C91904 VA: 0x3C91904
	private void TryShowLaunchTag(ItemTagInfo launchTagInfo) { }

	// RVA: 0x3C9259C Offset: 0x3C9259C VA: 0x3C9259C Slot: 78
	public override void HideLaunchTag() { }

	// RVA: 0x3C9264C Offset: 0x3C9264C VA: 0x3C9264C
	private void OnPrimeSetShareNtf(GEvent _data) { }

	// RVA: 0x3C929F8 Offset: 0x3C929F8 VA: 0x3C929F8
	public void OnInTakePhotoState() { }

	// RVA: 0x3C92AA8 Offset: 0x3C92AA8 VA: 0x3C92AA8
	public void OnOutTakePhotoState() { }

	// RVA: 0x3C92B80 Offset: 0x3C92B80 VA: 0x3C92B80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C92DA8 Offset: 0x3C92DA8 VA: 0x3C92DA8
	private void <RefreshDownLoadTeammateEquipmentContainer>b__96_0() { }

	[CompilerGenerated]
	// RVA: 0x3C92DB0 Offset: 0x3C92DB0 VA: 0x3C92DB0
	private void <RefreshDownLoadTeammateEquipmentContainer>b__96_1() { }

	[CompilerGenerated]
	// RVA: 0x3C937DC Offset: 0x3C937DC VA: 0x3C937DC
	private void <RefreshDownLoadTeammateEquipmentContainer>b__96_2() { }

	// RVA: 0x3C937E4 Offset: 0x3C937E4 VA: 0x3C937E4
	public GroupMemberInfo <>iFixBaseProxy_GetMemberInfo() { }

	// RVA: 0x3C937EC Offset: 0x3C937EC VA: 0x3C937EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C937F4 Offset: 0x3C937F4 VA: 0x3C937F4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3C937FC Offset: 0x3C937FC VA: 0x3C937FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3C93804 Offset: 0x3C93804 VA: 0x3C93804
	public void <>iFixBaseProxy_SetCallSignData(GroupMemberInfo P0) { }

	// RVA: 0x3C9380C Offset: 0x3C9380C VA: 0x3C9380C
	public void <>iFixBaseProxy_StreakScroll(uint P0) { }

	// RVA: 0x3C93814 Offset: 0x3C93814 VA: 0x3C93814
	public void <>iFixBaseProxy_SetUIData(GroupMemberInfo P0, bool P1, int P2) { }

	// RVA: 0x3C9381C Offset: 0x3C9381C VA: 0x3C9381C
	public void <>iFixBaseProxy_SetReserveUIData(GroupReservationShowInfo P0, int P1) { }

	// RVA: 0x3C93824 Offset: 0x3C93824 VA: 0x3C93824
	public void <>iFixBaseProxy_SetRematchUIData(RematchPlayer P0, int P1) { }

	// RVA: 0x3C9382C Offset: 0x3C9382C VA: 0x3C9382C
	public void <>iFixBaseProxy_SetMute(bool P0) { }

	// RVA: 0x3C93834 Offset: 0x3C93834 VA: 0x3C93834
	public void <>iFixBaseProxy_RefreshProfile() { }

	// RVA: 0x3C9383C Offset: 0x3C9383C VA: 0x3C9383C
	public void <>iFixBaseProxy_SetRelationshipState() { }

	// RVA: 0x3C93844 Offset: 0x3C93844 VA: 0x3C93844
	public void <>iFixBaseProxy_SetReadyState(bool P0, bool P1, bool P2) { }

	// RVA: 0x3C9384C Offset: 0x3C9384C VA: 0x3C9384C
	public void <>iFixBaseProxy_ResetScroll() { }

	// RVA: 0x3C93854 Offset: 0x3C93854 VA: 0x3C93854
	public void <>iFixBaseProxy_SetFriendState(bool P0, UIBaseGroupMemberInfoController.InviteClickCallBack P1) { }

	// RVA: 0x3C9385C Offset: 0x3C9385C VA: 0x3C9385C
	public void <>iFixBaseProxy_SetOptionalMapResState(EGroup.PlayerPatchOptionalResStatus P0) { }

	// RVA: 0x3C93864 Offset: 0x3C93864 VA: 0x3C93864
	public float <>iFixBaseProxy_GetNeedDownloadSize() { }

	// RVA: 0x3C9386C Offset: 0x3C9386C VA: 0x3C9386C
	public void <>iFixBaseProxy_DownLoadOneTeamateEquipment() { }

	// RVA: 0x3C93874 Offset: 0x3C93874 VA: 0x3C93874
	public bool <>iFixBaseProxy_NeedScroll() { }

	// RVA: 0x3C9387C Offset: 0x3C9387C VA: 0x3C9387C
	public uint <>iFixBaseProxy_GetScrollCount() { }

	// RVA: 0x3C93884 Offset: 0x3C93884 VA: 0x3C93884
	public bool <>iFixBaseProxy_HasStreakScrollItem() { }

	// RVA: 0x3C9388C Offset: 0x3C9388C VA: 0x3C9388C
	public void <>iFixBaseProxy_EnableInivte(bool P0) { }

	// RVA: 0x3C93894 Offset: 0x3C93894 VA: 0x3C93894
	public void <>iFixBaseProxy_SetLaunchTagPosAndScale(Vector3 P0, float P1) { }

	// RVA: 0x3C9389C Offset: 0x3C9389C VA: 0x3C9389C
	public void <>iFixBaseProxy_SetChatBubbleWorldPosition(Vector3 P0) { }

	// RVA: 0x3C938A4 Offset: 0x3C938A4 VA: 0x3C938A4
	public void <>iFixBaseProxy_ResetMute() { }

	// RVA: 0x3C938AC Offset: 0x3C938AC VA: 0x3C938AC
	public void <>iFixBaseProxy_HideLaunchTag() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EChatBubbleShowState // TypeDefIndex: 22819
{

	// Fields
	public int value__; // 0x0
	public const UINewGroupMemberInfoController.EChatBubbleShowState None = 0;
	public const UINewGroupMemberInfoController.EChatBubbleShowState Sticker = 1;
	public const UINewGroupMemberInfoController.EChatBubbleShowState Title = 2;
	public const UINewGroupMemberInfoController.EChatBubbleShowState SimpleContent = 3;
	public const UINewGroupMemberInfoController.EChatBubbleShowState MultiContent = 4;
	public const UINewGroupMemberInfoController.EChatBubbleShowState LaunchTag = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22820
{

	// Fields
	public static readonly UINewGroupMemberInfoController.<>c <>9; // 0x0
	public static Comparison<ResourceID> <>9__96_3; // 0x8
	public static Converter<ItemTagInfo, ItemTagInfo> <>9__142_0; // 0x10

	// Methods

	// RVA: 0x3CB429C Offset: 0x3CB429C VA: 0x3CB429C
	private static void .cctor() { }

	// RVA: 0x3CB4300 Offset: 0x3CB4300 VA: 0x3CB4300
	public void .ctor() { }

	// RVA: 0x3CB4308 Offset: 0x3CB4308 VA: 0x3CB4308
	internal int <RefreshDownLoadTeammateEquipmentContainer>b__96_3(ResourceID a, ResourceID b) { }

	// RVA: 0x3CB4390 Offset: 0x3CB4390 VA: 0x3CB4390
	internal ItemTagInfo <TryShowLaunchTag>b__142_0(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 22821
{

	// Fields
	public GroupMemberInfo memInfo; // 0x10

	// Methods

	// RVA: 0x3CB439C Offset: 0x3CB439C VA: 0x3CB439C
	public void .ctor() { }

	// RVA: 0x3CB43A4 Offset: 0x3CB43A4 VA: 0x3CB43A4
	internal bool <SetCallSignData>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 22822
{

	// Fields
	public List<ResourceID> res_list; // 0x10
	public UINewGroupMemberInfoController <>4__this; // 0x18

	// Methods

	// RVA: 0x3CB43D4 Offset: 0x3CB43D4 VA: 0x3CB43D4
	public void .ctor() { }

	// RVA: 0x3CB43DC Offset: 0x3CB43DC VA: 0x3CB43DC
	internal void <RefreshDownLoadTeammateEquipmentContainer>b__4() { }
}

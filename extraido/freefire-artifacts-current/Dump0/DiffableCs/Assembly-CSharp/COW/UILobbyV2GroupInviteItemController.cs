// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2GroupInviteItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17509
{

	// Fields
	private UILobbyV2GroupInviteItemView m_View; // 0xC8
	private uint m_GroupFullMemberCount; // 0xD0
	public GroupInviteMemberType InviteType; // 0xD4
	private UILobbyV2GroupInviteItemController.EFriendStatusType m_FriendStatusType; // 0xD8
	public int ItemIdex; // 0xDC
	private object m_Data; // 0xE0
	private UILobbyV2GroupInviteItemController.GroupInviteUI m_InviteUI; // 0xE8
	private ClanMember clanMemberInfo; // 0xF0
	private FriendAccountInfo friendInfo; // 0xF8
	private TeamMemberWithAccountInfo teamMemberInfo; // 0x100
	private UIModelCupMatch.AccountInfoBasicWithCupInfo cupMatchTeamMemberInfo; // 0x108
	private TeamUpRecommendAccountInfo teamUpRecommendPlayerInfo; // 0x110
	private RoomPlayerInfo roomPlayerInfo; // 0x118
	private UIModelFriends m_ModelFriend; // 0x120
	private UIModelTeamReserve m_ModelTeamReserve; // 0x128
	private UIModelGroup m_ModelGroup; // 0x130
	private UIModelMatch m_ModelMatch; // 0x138
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x140
	private UIModelChampionship m_ModelChampionShip; // 0x148
	private UIModelCupMatch m_ModelCupMatch; // 0x150
	protected ulong m_AccountId; // 0x158
	private bool m_IsCoolingDown; // 0x160
	private UIBaseProfileInfoController m_BaseProfile; // 0x168
	private UIPopupMessageBoxController m_MesBoxCtrl; // 0x170
	private UILobbyV2ReserveAndObserveWndController m_ResAndObsWndCtrl; // 0x178
	private UILobbyV2UGCReserveWndController m_UGCResWndCtrl; // 0x180
	private bool m_IsFloatingWindow; // 0x188
	private UIModelRelationShip m_ModelRelationShip; // 0x190
	private EInvitePushType m_InvitePushType; // 0x198
	private bool m_IsInGame; // 0x19C
	private uint m_FriendGameMode; // 0x1A0
	private UIModelOptionalDownload m_ModelDownload; // 0x1A8
	private UINewDownloadInfoController m_DownloadCtrl; // 0x1B0
	private float m_NextCheckTime; // 0x1B8
	private const string PRIMENICKNAMEKEY = "[x1.5][S0][-]{0}";
	private bool m_IsUGCInviteCoolDown; // 0x1BC
	private bool m_ShowReasonReachLimit; // 0x1BD
	private const uint MAX_REASON_WIDTH = 228;
	private List<UIBaseController> m_RecommendReasonCtrls; // 0x1C0

	// Properties
	public bool IsFloatingWindow { get; set; }
	public bool HasGroup { get; }
	public bool InGame { get; }

	// Methods

	// RVA: 0x22D4A20 Offset: 0x22D4A20 VA: 0x22D4A20
	public bool get_IsFloatingWindow() { }

	// RVA: 0x22D4A80 Offset: 0x22D4A80 VA: 0x22D4A80
	public void set_IsFloatingWindow(bool value) { }

	// RVA: 0x22D4AEC Offset: 0x22D4AEC VA: 0x22D4AEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x22D4B98 Offset: 0x22D4B98 VA: 0x22D4B98
	public bool get_HasGroup() { }

	// RVA: 0x22D54F4 Offset: 0x22D54F4 VA: 0x22D54F4
	public bool get_InGame() { }

	// RVA: 0x22D5560 Offset: 0x22D5560 VA: 0x22D5560 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22D6180 Offset: 0x22D6180 VA: 0x22D6180 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x22D6374 Offset: 0x22D6374 VA: 0x22D6374
	private void RefreshGroupFullUI(bool show) { }

	// RVA: 0x22D64B8 Offset: 0x22D64B8 VA: 0x22D64B8
	private void SetInviteDefaultBtnState() { }

	// RVA: 0x22D697C Offset: 0x22D697C VA: 0x22D697C
	public void SetReserveDefaultBtnState() { }

	// RVA: 0x22D60F0 Offset: 0x22D60F0 VA: 0x22D60F0
	public void SetDefaultBtnStatus() { }

	// RVA: 0x22D5154 Offset: 0x22D5154 VA: 0x22D5154
	public EPresence.AccountPresence GetPresence() { }

	// RVA: 0x22D4C50 Offset: 0x22D4C50 VA: 0x22D4C50
	public EPresence.SocialPresence GetSocialPresence() { }

	// RVA: 0x22D6A44 Offset: 0x22D6A44 VA: 0x22D6A44
	private bool IsInSocialHall(BaseProfileInfo info) { }

	// RVA: 0x22D6910 Offset: 0x22D6910 VA: 0x22D6910
	public bool IsOffline() { }

	// RVA: 0x22D6AC8 Offset: 0x22D6AC8 VA: 0x22D6AC8
	private void OnBgBtnClick() { }

	// RVA: 0x22D7900 Offset: 0x22D7900 VA: 0x22D7900
	private void InviteFriend() { }

	// RVA: 0x22D88D8 Offset: 0x22D88D8 VA: 0x22D88D8
	public void onBtnReserveClick() { }

	// RVA: 0x22D8C74 Offset: 0x22D8C74 VA: 0x22D8C74
	private void OnBtnObserveClick() { }

	// RVA: 0x22D9028 Offset: 0x22D9028 VA: 0x22D9028
	private void OnClickSocialAreaBtn() { }

	// RVA: 0x22D9A30 Offset: 0x22D9A30 VA: 0x22D9A30
	private bool IsNinthResDownloadReady() { }

	// RVA: 0x22D9AA4 Offset: 0x22D9AA4 VA: 0x22D9AA4
	private void FixedUpdate() { }

	// RVA: 0x22D9524 Offset: 0x22D9524 VA: 0x22D9524
	private void RefreshDownloadState() { }

	// RVA: 0x22D9D84 Offset: 0x22D9D84 VA: 0x22D9D84
	private void OnDownloadStateChangeCallback() { }

	// RVA: 0x22D9C28 Offset: 0x22D9C28 VA: 0x22D9C28
	private bool CanShowDownloadCtrl() { }

	// RVA: 0x22D5FE4 Offset: 0x22D5FE4 VA: 0x22D5FE4
	private void SetDownloadContainerVisable(bool isShow) { }

	// RVA: 0x22D627C Offset: 0x22D627C VA: 0x22D627C
	private void HideDownloadCtrl() { }

	// RVA: 0x22D9E74 Offset: 0x22D9E74 VA: 0x22D9E74
	private void OnBtnWorkshopReserveClick() { }

	// RVA: 0x22DA294 Offset: 0x22DA294 VA: 0x22DA294 Slot: 66
	protected virtual void OnBtnInviteClick() { }

	// RVA: 0x22DC468 Offset: 0x22DC468 VA: 0x22DC468
	private void OnAddFriendBtnClick() { }

	// RVA: 0x22DBF84 Offset: 0x22DBF84 VA: 0x22DBF84
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x22DA834 Offset: 0x22DA834 VA: 0x22DA834
	private void ClickJoinInGroup() { }

	// RVA: 0x22DB994 Offset: 0x22DB994 VA: 0x22DB994
	private void ClickInviteFriend() { }

	// RVA: 0x22DCE60 Offset: 0x22DCE60 VA: 0x22DCE60
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x22DC9C0 Offset: 0x22DC9C0 VA: 0x22DC9C0
	private void RefreshStateAfterInviteOrJoin() { }

	// RVA: 0x22DCC94 Offset: 0x22DCC94 VA: 0x22DCC94
	private ulong GetAccountID() { }

	// RVA: 0x22DD208 Offset: 0x22DD208 VA: 0x22DD208
	private bool CheckCanGroupInvite(BaseProfileInfo info, uint matchMode) { }

	// RVA: 0x22DD2AC Offset: 0x22DD2AC VA: 0x22DD2AC
	private bool CheckCanGroupJoin(BaseProfileInfo info) { }

	// RVA: 0x22DD350 Offset: 0x22DD350 VA: 0x22DD350
	private bool CheckCanGroupInviteAndJoin(BaseProfileInfo info, uint matchMode) { }

	// RVA: 0x22DD44C Offset: 0x22DD44C VA: 0x22DD44C
	private void SetGroupFullStatus(uint maxMemberCount) { }

	// RVA: 0x22DD4BC Offset: 0x22DD4BC VA: 0x22DD4BC
	private void SetFriendStatusTypeInGroup(BaseProfileInfo info) { }

	// RVA: 0x22DDB78 Offset: 0x22DDB78 VA: 0x22DDB78
	private void ModifyFriendStatusTypeForSocialArea(EPresence.AccountPresence presence) { }

	// RVA: 0x22DDC38 Offset: 0x22DDC38 VA: 0x22DDC38
	private void SetFriendStatusTypeInRoom(EPresence.AccountPresence presence, BaseProfileInfo info) { }

	// RVA: 0x22DDF54 Offset: 0x22DDF54 VA: 0x22DDF54
	private void SetFriendStatusTypeInGameUGC(EPresence.AccountPresence presence, BaseProfileInfo info) { }

	// RVA: 0x22DE0FC Offset: 0x22DE0FC VA: 0x22DE0FC
	private void SetFriendStatusType(BaseProfileInfo info) { }

	// RVA: 0x22D4F64 Offset: 0x22D4F64 VA: 0x22D4F64
	private ulong GetGroupID() { }

	// RVA: 0x22DCD88 Offset: 0x22DCD88 VA: 0x22DCD88
	private void GetTargetGameModeAndMatchMode(out uint targetGameMode, out uint targetMatchMode) { }

	// RVA: 0x22D8558 Offset: 0x22D8558 VA: 0x22D8558
	private EGroup.InviteeType GetInviteeType(GroupInviteMemberType type) { }

	// RVA: 0x22DE368 Offset: 0x22DE368 VA: 0x22DE368
	public void ClearUIData() { }

	// RVA: 0x22D5F10 Offset: 0x22D5F10 VA: 0x22D5F10
	private void SetObserveButtonState(bool show, bool showUGCHalfJoin) { }

	// RVA: 0x22DC730 Offset: 0x22DC730 VA: 0x22DC730
	public bool IsRoomLimit() { }

	// RVA: 0x22DE508 Offset: 0x22DE508 VA: 0x22DE508
	private void RefreshInviteBtnState() { }

	// RVA: 0x22DEA34 Offset: 0x22DEA34 VA: 0x22DEA34
	private void OnCancelMatch() { }

	// RVA: 0x22DEDEC Offset: 0x22DEDEC VA: 0x22DEDEC
	public void RefreshInviteBtnVisibility() { }

	// RVA: 0x22DEF6C Offset: 0x22DEF6C VA: 0x22DEF6C
	private void RefreshInviteBtnFinal() { }

	// RVA: 0x22DF128 Offset: 0x22DF128 VA: 0x22DF128
	private void SetReserveStatus() { }

	// RVA: 0x22DF26C Offset: 0x22DF26C VA: 0x22DF26C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x22DF390 Offset: 0x22DF390 VA: 0x22DF390
	private void SetBaseProfileData(BaseProfileInfo info, uint showFlag) { }

	// RVA: 0x22DF4B0 Offset: 0x22DF4B0 VA: 0x22DF4B0 Slot: 67
	protected virtual void RefreshData() { }

	// RVA: 0x22E0DAC Offset: 0x22E0DAC VA: 0x22E0DAC
	public void ShowTeamUpRecommendInfo() { }

	[IteratorStateMachine]
	// RVA: 0x22E131C Offset: 0x22E131C VA: 0x22E131C
	private IEnumerator ShowCommonFriendAndSocialLight() { }

	// RVA: 0x22E13F8 Offset: 0x22E13F8 VA: 0x22E13F8
	private void CheckShowMaxLimit(UIBaseController ctrl) { }

	// RVA: 0x22E052C Offset: 0x22E052C VA: 0x22E052C
	private void RefreshSocialAreaBtn() { }

	// RVA: 0x22E0B8C Offset: 0x22E0B8C VA: 0x22E0B8C
	private void UpdateCsRankState(uint rank, uint rankpoint, uint peakRankPos, uint brRank, bool isShowCSIcon = true, bool isShowCSPeakIcon = false, uint csPeakPoints = 0) { }

	// RVA: 0x22D8ED4 Offset: 0x22D8ED4 VA: 0x22D8ED4
	private void RefreshReserveAndObserveWndView() { }

	// RVA: 0x22DA160 Offset: 0x22DA160 VA: 0x22DA160
	private void RefreshUGCReserveWndView() { }

	// RVA: 0x22E0890 Offset: 0x22E0890 VA: 0x22E0890
	private void UpdateHCRankState(uint rank, uint rankpoint) { }

	// RVA: 0x22E09EC Offset: 0x22E09EC VA: 0x22E09EC
	private void UpdateBrRankState(uint rank, uint rankpoint, uint peakRankPos, uint csRank, bool isShowBRIcon = true) { }

	// RVA: 0x22E041C Offset: 0x22E041C VA: 0x22E041C
	private bool CanShowReserveBtn(FriendAccountInfo info) { }

	// RVA: 0x22E15D8 Offset: 0x22E15D8 VA: 0x22E15D8
	private void OnClickRefreshRecommendBtn() { }

	// RVA: 0x22E17A0 Offset: 0x22E17A0 VA: 0x22E17A0
	private void OnClickHeadBtn() { }

	// RVA: 0x22E1AD4 Offset: 0x22E1AD4 VA: 0x22E1AD4
	private void OnGroupChangeNtf() { }

	// RVA: 0x22E1B64 Offset: 0x22E1B64 VA: 0x22E1B64
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x22E0338 Offset: 0x22E0338 VA: 0x22E0338
	private bool IsRankingMatch() { }

	// RVA: 0x22E1BCC Offset: 0x22E1BCC VA: 0x22E1BCC
	public void SetInviteUIType(UILobbyV2GroupInviteItemController.GroupInviteUI ui) { }

	// RVA: 0x22E1C34 Offset: 0x22E1C34 VA: 0x22E1C34
	public void SetInviteMemberType(GroupInviteMemberType ui) { }

	// RVA: 0x22E1C9C Offset: 0x22E1C9C VA: 0x22E1C9C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22E1D88 Offset: 0x22E1D88 VA: 0x22E1D88 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22E1F3C Offset: 0x22E1F3C VA: 0x22E1F3C
	public void SetFloatingWindowsBG(bool isActive) { }

	// RVA: 0x22E1FB8 Offset: 0x22E1FB8 VA: 0x22E1FB8
	public void SetClanIconCarousel(bool isShowClanIcon) { }

	// RVA: 0x22E20BC Offset: 0x22E20BC VA: 0x22E20BC
	public void ShowRecommendIcon(bool show) { }

	// RVA: 0x22E2180 Offset: 0x22E2180 VA: 0x22E2180
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22E2198 Offset: 0x22E2198 VA: 0x22E2198
	private void <OnClickSocialAreaBtn>b__59_0() { }

	[CompilerGenerated]
	// RVA: 0x22E2324 Offset: 0x22E2324 VA: 0x22E2324
	private void <ClickJoinInGroup>b__71_5() { }

	[CompilerGenerated]
	// RVA: 0x22E2334 Offset: 0x22E2334 VA: 0x22E2334
	private void <ClickJoinInGroup>b__71_2() { }

	[CompilerGenerated]
	// RVA: 0x22E23F8 Offset: 0x22E23F8 VA: 0x22E23F8
	private void <ClickJoinInGroup>b__71_3() { }

	[CompilerGenerated]
	// RVA: 0x22E2408 Offset: 0x22E2408 VA: 0x22E2408
	private void <ClickJoinInGroup>b__71_7() { }

	[CompilerGenerated]
	// RVA: 0x22E2418 Offset: 0x22E2418 VA: 0x22E2418
	private void <ClickJoinInGroup>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x22E24DC Offset: 0x22E24DC VA: 0x22E24DC
	private void <ClickJoinInGroup>b__71_1() { }

	// RVA: 0x22E24EC Offset: 0x22E24EC VA: 0x22E24EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22E24F4 Offset: 0x22E24F4 VA: 0x22E24F4
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendStatusType // TypeDefIndex: 17505
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2GroupInviteItemController.EFriendStatusType None = 0;
	public const UILobbyV2GroupInviteItemController.EFriendStatusType CanInvite = 1;
	public const UILobbyV2GroupInviteItemController.EFriendStatusType CanJoinGroup = 2;
	public const UILobbyV2GroupInviteItemController.EFriendStatusType CanInviteAndJoin = 3;
	public const UILobbyV2GroupInviteItemController.EFriendStatusType GroupIsFull = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GroupInviteUI // TypeDefIndex: 17506
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2GroupInviteItemController.GroupInviteUI Group = 0;
	public const UILobbyV2GroupInviteItemController.GroupInviteUI Room = 1;
	public const UILobbyV2GroupInviteItemController.GroupInviteUI InGameUGC = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 17507
{

	// Fields
	public UIModelCustomRoom modelRoom; // 0x10
	public ulong roomId; // 0x18
	public uint roomType; // 0x20
	public UILobbyV2GroupInviteItemController <>4__this; // 0x28

	// Methods

	// RVA: 0x22DCC8C Offset: 0x22DCC8C VA: 0x22DCC8C
	public void .ctor() { }

	// RVA: 0x22E24FC Offset: 0x22E24FC VA: 0x22E24FC
	internal void <ClickJoinInGroup>b__4() { }

	// RVA: 0x22E2534 Offset: 0x22E2534 VA: 0x22E2534
	internal void <ClickJoinInGroup>b__6() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowCommonFriendAndSocialLight>d__101 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17508
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2GroupInviteItemController <>4__this; // 0x20
	private TeamUpRecommendAccountInfo <info>5__2; // 0x28
	private bool <isBr>5__3; // 0x30
	private RankingStatsSummary <stats>5__4; // 0x38
	private TeamUpRecommendConfigDesc <config>5__5; // 0x40
	private UITeamUpRecommendReasonItemController <ctrl>5__6; // 0x48
	private bool <hasAddLeaderBoardTitle>5__7; // 0x50
	private List.Enumerator<SocialHighLight> <>7__wrap7; // 0x58
	private UILeaderBoardTitleIconController <weaponTitleCtrl>5__9; // 0x70
	private UISocialHighlightIconController <highLightCtrl>5__10; // 0x78

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22E13CC Offset: 0x22E13CC VA: 0x22E13CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22E256C Offset: 0x22E256C VA: 0x22E256C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22E25F0 Offset: 0x22E25F0 VA: 0x22E25F0 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x22E38C0 Offset: 0x22E38C0 VA: 0x22E38C0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x22E3950 Offset: 0x22E3950 VA: 0x22E3950 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22E3958 Offset: 0x22E3958 VA: 0x22E3958 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22E3998 Offset: 0x22E3998 VA: 0x22E3998 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2ResidentFriendItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17553
{

	// Fields
	private UILobbyV2ResidentFriendItemView m_View; // 0xC8
	private uint m_GroupFullMemberCount; // 0xD0
	private UIModelTeamReserve m_ModelTeamReserve; // 0xD8
	private UIModelGroup m_ModelGroup; // 0xE0
	private UIModelFriends m_ModelFriends; // 0xE8
	private UIModelMatch m_ModelMatch; // 0xF0
	private FriendAccountInfo m_FriendInfo; // 0xF8
	private UILobbyV2ReserveAndObserveWndController m_ResAndObsWndCtrl; // 0x100
	private UILobbyV2ResidentFriendItemController.EFriendStatusType m_FriendStatusType; // 0x108
	private ulong m_AccountId; // 0x110
	private bool m_IsCoolingDown; // 0x118
	private bool m_SentInvite; // 0x119
	private string m_NickName; // 0x120
	private const uint INVITEORJOINWNDOFFSET = 168;
	private UIModelRelationShip m_ModelRelationShip; // 0x128
	private EInvitePushType m_InvitePushType; // 0x130
	private UIPopupMessageBoxController m_MesBoxCtrl; // 0x138
	private bool m_IsInGame; // 0x140
	private uint m_FriendGameMode; // 0x144
	private UIModelOptionalDownload m_ModelDownload; // 0x148
	private UINewDownloadInfoController m_DownloadCtrl; // 0x150
	private float m_NextCheckTime; // 0x158
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x160
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeak; // 0x168
	private GameObject m_PrimeAvatarFrame; // 0x170
	private ResourceID m_AvatarFrameRes; // 0x178

	// Properties
	public bool HasGroup { get; }

	// Methods

	// RVA: 0x23097F0 Offset: 0x23097F0 VA: 0x23097F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x230989C Offset: 0x230989C VA: 0x230989C
	public bool get_HasGroup() { }

	// RVA: 0x2309A14 Offset: 0x2309A14 VA: 0x2309A14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x230A51C Offset: 0x230A51C VA: 0x230A51C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x230A710 Offset: 0x230A710 VA: 0x230A710
	public void SetUIData(uint showState = 0) { }

	// RVA: 0x230B440 Offset: 0x230B440 VA: 0x230B440
	private void UpdatePin(uint pinId) { }

	// RVA: 0x230BB54 Offset: 0x230BB54 VA: 0x230BB54
	private void RefreshGroupFullUI(bool show) { }

	// RVA: 0x230BC98 Offset: 0x230BC98 VA: 0x230BC98
	private void SetInviteDefaultBtnState() { }

	// RVA: 0x230BFEC Offset: 0x230BFEC VA: 0x230BFEC
	public void SetReserveDefaultBtnState() { }

	// RVA: 0x230A3A8 Offset: 0x230A3A8 VA: 0x230A3A8
	public void SetDefaultBtnStatus() { }

	// RVA: 0x230999C Offset: 0x230999C VA: 0x230999C
	private EPresence.AccountPresence GetPresence() { }

	// RVA: 0x230C0B4 Offset: 0x230C0B4 VA: 0x230C0B4
	private void OnHeadBtnClick() { }

	// RVA: 0x230C528 Offset: 0x230C528 VA: 0x230C528
	private EGroup.InviteeType GetFriendInviteeType() { }

	// RVA: 0x230C6A8 Offset: 0x230C6A8 VA: 0x230C6A8
	private void InviteFriend() { }

	// RVA: 0x230CC54 Offset: 0x230CC54 VA: 0x230CC54
	private void OnBtnObserveClick() { }

	// RVA: 0x230CFC0 Offset: 0x230CFC0 VA: 0x230CFC0
	private void OnClickSocialAreaBtn() { }

	// RVA: 0x230D9C8 Offset: 0x230D9C8 VA: 0x230D9C8
	private bool IsNinthResDownloadReady() { }

	// RVA: 0x230DA3C Offset: 0x230DA3C VA: 0x230DA3C
	private void FixedUpdate() { }

	// RVA: 0x230D4BC Offset: 0x230D4BC VA: 0x230D4BC
	private void RefreshDownloadState() { }

	// RVA: 0x230DD1C Offset: 0x230DD1C VA: 0x230DD1C
	private void OnDownloadStateChangeCallback() { }

	// RVA: 0x230DBC0 Offset: 0x230DBC0 VA: 0x230DBC0
	private bool CanShowDownloadCtrl() { }

	// RVA: 0x230A410 Offset: 0x230A410 VA: 0x230A410
	private void SetDownloadContainerVisable(bool isShow) { }

	// RVA: 0x230A618 Offset: 0x230A618 VA: 0x230A618
	private void HideDownloadCtrl() { }

	// RVA: 0x230DE0C Offset: 0x230DE0C VA: 0x230DE0C
	private void onBtnReserveClick() { }

	// RVA: 0x230E1A4 Offset: 0x230E1A4 VA: 0x230E1A4
	private void onBtnInviteClick() { }

	// RVA: 0x230F8F4 Offset: 0x230F8F4 VA: 0x230F8F4
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x230E6A8 Offset: 0x230E6A8 VA: 0x230E6A8
	private void ClickJoinInGroup() { }

	// RVA: 0x230F314 Offset: 0x230F314 VA: 0x230F314
	private void ClickInviteFriend() { }

	// RVA: 0x230FE0C Offset: 0x230FE0C VA: 0x230FE0C
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x230FFC4 Offset: 0x230FFC4 VA: 0x230FFC4
	public void ClearUIData() { }

	// RVA: 0x230A2D4 Offset: 0x230A2D4 VA: 0x230A2D4
	private void SetObserveButtonState(bool show, bool showUGCHalfJoin) { }

	// RVA: 0x2310110 Offset: 0x2310110 VA: 0x2310110
	private void RefreshInviteBtnState() { }

	// RVA: 0x230FC70 Offset: 0x230FC70 VA: 0x230FC70
	private void RefreshStateAfterInviteOrJoin() { }

	// RVA: 0x2310320 Offset: 0x2310320 VA: 0x2310320
	private void OnCancelMatch() { }

	// RVA: 0x23105D4 Offset: 0x23105D4 VA: 0x23105D4
	private void SetReserveStatus() { }

	// RVA: 0x2310758 Offset: 0x2310758 VA: 0x2310758 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2310920 Offset: 0x2310920 VA: 0x2310920
	private void RefreshData() { }

	// RVA: 0x2311044 Offset: 0x2311044 VA: 0x2311044
	private void RefreshSocialAreaBtn() { }

	// RVA: 0x230CEB4 Offset: 0x230CEB4 VA: 0x230CEB4
	private void RefreshReserveAndObserveWndView() { }

	// RVA: 0x23112CC Offset: 0x23112CC VA: 0x23112CC
	private bool CheckCanGroupInvite(BaseProfileInfo info, uint matchMode) { }

	// RVA: 0x2311370 Offset: 0x2311370 VA: 0x2311370
	private bool CheckCanGroupJoin(BaseProfileInfo info) { }

	// RVA: 0x2311414 Offset: 0x2311414 VA: 0x2311414
	private bool CheckCanGroupInviteAndJoin(BaseProfileInfo info, uint matchMode) { }

	// RVA: 0x2311510 Offset: 0x2311510 VA: 0x2311510
	private void SetGroupFullStatus(uint maxMemberCount) { }

	// RVA: 0x2311580 Offset: 0x2311580 VA: 0x2311580
	private void SetFriendStatusTypeInGroup(BaseProfileInfo info) { }

	// RVA: 0x2310D40 Offset: 0x2310D40 VA: 0x2310D40
	private void SetFriendStatusType(BaseProfileInfo info) { }

	// RVA: 0x2310F60 Offset: 0x2310F60 VA: 0x2310F60
	private void RefreshInviteBtnFinal() { }

	// RVA: 0x230B920 Offset: 0x230B920 VA: 0x230B920
	private void RefreshSocialStatus(bool isShowSocialStatus) { }

	// RVA: 0x2310EA8 Offset: 0x2310EA8 VA: 0x2310EA8
	private bool ShowReserveBtn(FriendAccountInfo info) { }

	// RVA: 0x2311CA8 Offset: 0x2311CA8 VA: 0x2311CA8
	private void OnGroupChangeNtf() { }

	// RVA: 0x2311D28 Offset: 0x2311D28 VA: 0x2311D28
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x2310C5C Offset: 0x2310C5C VA: 0x2310C5C
	private bool IsRankingMatch() { }

	// RVA: 0x230B2F0 Offset: 0x230B2F0 VA: 0x230B2F0
	private void RefreshLiveNickname() { }

	// RVA: 0x2311E08 Offset: 0x2311E08 VA: 0x2311E08 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2311F24 Offset: 0x2311F24 VA: 0x2311F24 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x230BF1C Offset: 0x230BF1C VA: 0x230BF1C
	public bool IsOffline() { }

	// RVA: 0x2311D90 Offset: 0x2311D90 VA: 0x2311D90
	public void RefreshInviteBtnVisibility() { }

	// RVA: 0x230B5A8 Offset: 0x230B5A8 VA: 0x230B5A8
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x23121B4 Offset: 0x23121B4 VA: 0x23121B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2312230 Offset: 0x2312230 VA: 0x2312230
	private void <OnClickSocialAreaBtn>b__44_0() { }

	// RVA: 0x23123BC Offset: 0x23123BC VA: 0x23123BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23123C4 Offset: 0x23123C4 VA: 0x23123C4
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendStatusType // TypeDefIndex: 17550
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2ResidentFriendItemController.EFriendStatusType None = 0;
	public const UILobbyV2ResidentFriendItemController.EFriendStatusType CanInvite = 1;
	public const UILobbyV2ResidentFriendItemController.EFriendStatusType CanJoinGroup = 2;
	public const UILobbyV2ResidentFriendItemController.EFriendStatusType CanInviteAndJoin = 3;
	public const UILobbyV2ResidentFriendItemController.EFriendStatusType GroupIsFull = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GroupInviteUI // TypeDefIndex: 17551
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2ResidentFriendItemController.GroupInviteUI Group = 0;
	public const UILobbyV2ResidentFriendItemController.GroupInviteUI Room = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 17552
{

	// Fields
	public UIModelCustomRoom modelRoom; // 0x10
	public UILobbyV2ResidentFriendItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x2353B34 Offset: 0x2353B34 VA: 0x2353B34
	public void .ctor() { }

	// RVA: 0x2353B3C Offset: 0x2353B3C VA: 0x2353B3C
	internal void <ClickJoinInGroup>b__2() { }

	// RVA: 0x2353B78 Offset: 0x2353B78 VA: 0x2353B78
	internal void <ClickJoinInGroup>b__3() { }

	// RVA: 0x2353B9C Offset: 0x2353B9C VA: 0x2353B9C
	internal void <ClickJoinInGroup>b__0() { }

	// RVA: 0x2353CFC Offset: 0x2353CFC VA: 0x2353CFC
	internal void <ClickJoinInGroup>b__1() { }
}

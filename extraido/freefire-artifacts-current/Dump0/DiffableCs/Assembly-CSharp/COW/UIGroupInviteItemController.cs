// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGroupInviteItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 21020
{

	// Fields
	private UIGroupInviteItemView m_View; // 0xC8
	public GroupInviteMemberType InviteType; // 0xD0
	public int ItemIdex; // 0xD4
	private object m_Data; // 0xD8
	protected UIGroupInviteItemController.EFriendStatusType m_FriendStatusType; // 0xE0
	private UIGroupInviteItemController.GroupInviteUI m_InviteUI; // 0xE4
	private ClanMember clanMemberInfo; // 0xE8
	private FriendAccountInfo friendInfo; // 0xF0
	private TeamMemberWithAccountInfo teamMemberInfo; // 0xF8
	private UIModelCupMatch.AccountInfoBasicWithCupInfo cupMatchTeamMemberInfo; // 0x100
	private ulong m_AccountId; // 0x108
	private UIModelTeamReserve m_ModelTeamReserve; // 0x110
	private UIModelGroup m_ModelGroup; // 0x118
	private UIModelFriends m_ModelFriend; // 0x120
	private float m_StartTime; // 0x128
	private bool m_IsCoolingDown; // 0x12C
	private UIBaseProfileInfoController m_BaseProfile; // 0x130
	private bool m_SentInvite; // 0x138
	private bool m_IsFloatingWindow; // 0x139
	private EInvitePushType m_InvitePushType; // 0x13C

	// Properties
	public bool IsFloatingWindow { get; set; }
	public bool HasGroup { get; }
	public bool InGame { get; }

	// Methods

	// RVA: 0x3378ACC Offset: 0x3378ACC VA: 0x3378ACC
	public bool get_IsFloatingWindow() { }

	// RVA: 0x3378B2C Offset: 0x3378B2C VA: 0x3378B2C
	public void set_IsFloatingWindow(bool value) { }

	// RVA: 0x3378B98 Offset: 0x3378B98 VA: 0x3378B98
	public static ResourceID GetResourceID() { }

	// RVA: 0x3378C44 Offset: 0x3378C44 VA: 0x3378C44
	public bool get_HasGroup() { }

	// RVA: 0x3378FEC Offset: 0x3378FEC VA: 0x3378FEC
	public bool get_InGame() { }

	// RVA: 0x3379078 Offset: 0x3379078 VA: 0x3379078 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3379734 Offset: 0x3379734 VA: 0x3379734 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3379944 Offset: 0x3379944 VA: 0x3379944
	private void SetInviteDefaultBtnState() { }

	// RVA: 0x3379BE8 Offset: 0x3379BE8 VA: 0x3379BE8
	public void SetReserveDefaultBtnState() { }

	// RVA: 0x33796CC Offset: 0x33796CC VA: 0x33796CC
	public void SetDefaultBtnStatus() { }

	// RVA: 0x3379B7C Offset: 0x3379B7C VA: 0x3379B7C
	public bool IsOffline() { }

	// RVA: 0x3378CB0 Offset: 0x3378CB0 VA: 0x3378CB0
	public EPresence.AccountPresence GetPresence() { }

	// RVA: 0x3379CB0 Offset: 0x3379CB0 VA: 0x3379CB0
	public EPresence.SocialPresence GetSocialPresence() { }

	// RVA: 0x3379FEC Offset: 0x3379FEC VA: 0x3379FEC
	private void OnBgBtnClick() { }

	// RVA: 0x337A7B0 Offset: 0x337A7B0 VA: 0x337A7B0
	public void SetSelected(bool v) { }

	// RVA: 0x337A814 Offset: 0x337A814 VA: 0x337A814
	private void InviteFriend() { }

	// RVA: 0x337B664 Offset: 0x337B664 VA: 0x337B664
	private void onBtnReserveClick() { }

	// RVA: 0x337B8F4 Offset: 0x337B8F4 VA: 0x337B8F4 Slot: 66
	protected virtual void onBtnInviteClick() { }

	// RVA: 0x337C3E8 Offset: 0x337C3E8 VA: 0x337C3E8
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x337BB54 Offset: 0x337BB54 VA: 0x337BB54
	private void ClickJoinInGroup() { }

	// RVA: 0x337BFA0 Offset: 0x337BFA0 VA: 0x337BFA0
	private void ClickInviteFriend() { }

	// RVA: 0x337D108 Offset: 0x337D108 VA: 0x337D108
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x337CC1C Offset: 0x337CC1C VA: 0x337CC1C
	private void RefreshStateAfterInviteOrJoin() { }

	// RVA: 0x337CE54 Offset: 0x337CE54 VA: 0x337CE54
	private ulong GetAccountID() { }

	// RVA: 0x337D4A4 Offset: 0x337D4A4 VA: 0x337D4A4
	private void SetFriendStatusTypeInGroup(EPresence.AccountPresence presence, BaseProfileInfo info) { }

	// RVA: 0x337D61C Offset: 0x337D61C VA: 0x337D61C
	private void SetFriendStatusTypeInRoom(EPresence.AccountPresence presence) { }

	// RVA: 0x337D690 Offset: 0x337D690 VA: 0x337D690
	private void SetFriendStatusType(EPresence.AccountPresence presence, BaseProfileInfo info) { }

	// RVA: 0x337CF34 Offset: 0x337CF34 VA: 0x337CF34
	private ulong GetGroupID() { }

	// RVA: 0x337B324 Offset: 0x337B324 VA: 0x337B324
	private EGroup.InviteeType GetInviteeType(GroupInviteMemberType type) { }

	// RVA: 0x337D7C4 Offset: 0x337D7C4 VA: 0x337D7C4
	public void ClearUIData() { }

	// RVA: 0x337C98C Offset: 0x337C98C VA: 0x337C98C
	public bool IsRoomLimit() { }

	// RVA: 0x337D970 Offset: 0x337D970 VA: 0x337D970
	private void RefreshInviteBtnState() { }

	// RVA: 0x337DFC0 Offset: 0x337DFC0 VA: 0x337DFC0
	public void RefreshInviteBtnVisibility() { }

	// RVA: 0x337E194 Offset: 0x337E194 VA: 0x337E194
	private void SetReserveStatus() { }

	// RVA: 0x337E318 Offset: 0x337E318 VA: 0x337E318 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x337EF90 Offset: 0x337EF90 VA: 0x337EF90
	private void UpdateCsRankState(uint rank, uint rankpoint, uint peakRankPos) { }

	// RVA: 0x337EE10 Offset: 0x337EE10 VA: 0x337EE10
	private void UpdateBrRankState(uint rank, uint rankpoint, uint peakRankPos) { }

	// RVA: 0x337ED88 Offset: 0x337ED88 VA: 0x337ED88
	private bool ShowReserveBtn(FriendAccountInfo info) { }

	// RVA: 0x337F134 Offset: 0x337F134 VA: 0x337F134
	private void OnGroupChangeNtf() { }

	// RVA: 0x337F1C4 Offset: 0x337F1C4 VA: 0x337F1C4
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x337ECA4 Offset: 0x337ECA4 VA: 0x337ECA4
	private bool IsRankingMatch() { }

	// RVA: 0x337F350 Offset: 0x337F350 VA: 0x337F350
	public void SetInviteUIType(UIGroupInviteItemController.GroupInviteUI ui) { }

	// RVA: 0x337F3B8 Offset: 0x337F3B8 VA: 0x337F3B8
	public void SetInviteMemberType(GroupInviteMemberType ui) { }

	// RVA: 0x337F420 Offset: 0x337F420 VA: 0x337F420 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x337F4A8 Offset: 0x337F4A8 VA: 0x337F4A8 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x337F574 Offset: 0x337F574 VA: 0x337F574
	public void SetFloatingWindowsBG(bool isActive) { }

	// RVA: 0x337F5F0 Offset: 0x337F5F0 VA: 0x337F5F0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x337F5F8 Offset: 0x337F5F8 VA: 0x337F5F8
	private bool <OnJoinNtf>b__64_0(GroupMemberInfo a) { }

	// RVA: 0x337F618 Offset: 0x337F618 VA: 0x337F618
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x337F620 Offset: 0x337F620 VA: 0x337F620
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendStatusType // TypeDefIndex: 21018
{

	// Fields
	public int value__; // 0x0
	public const UIGroupInviteItemController.EFriendStatusType None = 0;
	public const UIGroupInviteItemController.EFriendStatusType CanInvite = 1;
	public const UIGroupInviteItemController.EFriendStatusType CanJoinGroup = 2;
	public const UIGroupInviteItemController.EFriendStatusType CanInviteAndJoin = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GroupInviteUI // TypeDefIndex: 21019
{

	// Fields
	public int value__; // 0x0
	public const UIGroupInviteItemController.GroupInviteUI Group = 0;
	public const UIGroupInviteItemController.GroupInviteUI Room = 1;
}

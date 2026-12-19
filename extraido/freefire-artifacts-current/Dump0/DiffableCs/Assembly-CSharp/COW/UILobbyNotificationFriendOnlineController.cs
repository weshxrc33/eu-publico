// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyNotificationFriendOnlineController : UILobbyNotificationPopUpContentBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22549
{

	// Fields
	private UILobbyNotificationFriendOnlineView m_View; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private UIModelGroup m_ModelGroup; // 0xC8
	private UIModelTeamReserve m_ModelTeamReserve; // 0xD0
	private UILobbyNotificationFriendOnlineController.EFriendType m_FriendType; // 0xD8
	private ulong m_AccountId; // 0xE0
	private VeteranFriendOnlineNtf m_VeteranNtf; // 0xE8
	private RelatedFriendOnlineNtf m_ConfidantNtf; // 0xF0
	private AccountInfoBasic m_TeamUpRecommendAccountInfo; // 0xF8
	private FriendAccountInfo m_FriendAccountInfo; // 0x100
	private FriendAccountInfo m_TeamUpFriendIntimacyInfo; // 0x108
	private UIBaseProfileInfoController m_ProfileCtrl; // 0x110

	// Properties
	protected override ENotificationPopUpType NotificationType { get; }
	private UIBaseProfileInfoController ProfileCtrl { get; }

	// Methods

	// RVA: 0x3B561E0 Offset: 0x3B561E0 VA: 0x3B561E0 Slot: 56
	protected override ENotificationPopUpType get_NotificationType() { }

	// RVA: 0x3B56268 Offset: 0x3B56268 VA: 0x3B56268
	private UIBaseProfileInfoController get_ProfileCtrl() { }

	// RVA: 0x3B5647C Offset: 0x3B5647C VA: 0x3B5647C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B56528 Offset: 0x3B56528 VA: 0x3B56528 Slot: 61
	protected override void InitView() { }

	// RVA: 0x3B56788 Offset: 0x3B56788 VA: 0x3B56788 Slot: 62
	protected override UIButton InitInteractionButton() { }

	// RVA: 0x3B567F0 Offset: 0x3B567F0 VA: 0x3B567F0 Slot: 63
	protected override void OnInteractionBtnClick() { }

	// RVA: 0x3B58644 Offset: 0x3B58644 VA: 0x3B58644 Slot: 64
	public override void OnCloseClick() { }

	// RVA: 0x3B58724 Offset: 0x3B58724 VA: 0x3B58724 Slot: 65
	public override void OnIgnoreNotification() { }

	// RVA: 0x3B587F4 Offset: 0x3B587F4 VA: 0x3B587F4 Slot: 60
	public override void OnOutAnimFinished() { }

	// RVA: 0x3B588C4 Offset: 0x3B588C4 VA: 0x3B588C4 Slot: 57
	protected override void OnReset() { }

	[IDTag(4)]
	// RVA: 0x3B58960 Offset: 0x3B58960 VA: 0x3B58960 Slot: 58
	protected override void OnSetViewData(object data) { }

	[IDTag(0)]
	// RVA: 0x3B58C94 Offset: 0x3B58C94 VA: 0x3B58C94
	private void OnSetViewData(RelatedFriendOnlineNtf data) { }

	[IDTag(1)]
	// RVA: 0x3B58DEC Offset: 0x3B58DEC VA: 0x3B58DEC
	private void OnSetViewData(VeteranFriendOnlineNtf data) { }

	[IDTag(2)]
	// RVA: 0x3B58F3C Offset: 0x3B58F3C VA: 0x3B58F3C
	private void OnSetViewData(FriendAccountInfo data) { }

	[IDTag(3)]
	// RVA: 0x3B590B8 Offset: 0x3B590B8 VA: 0x3B590B8
	private void OnSetViewData(FriendOnlineNtf friendOnlineNtf) { }

	// RVA: 0x3B58BAC Offset: 0x3B58BAC VA: 0x3B58BAC
	private void ClearInviteUI() { }

	// RVA: 0x3B59204 Offset: 0x3B59204 VA: 0x3B59204 Slot: 67
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B59290 Offset: 0x3B59290 VA: 0x3B59290 Slot: 66
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B56B30 Offset: 0x3B56B30 VA: 0x3B56B30
	private void InviteConfidantFriend() { }

	// RVA: 0x3B59A58 Offset: 0x3B59A58 VA: 0x3B59A58
	private void InviteFriend_Confidant() { }

	// RVA: 0x3B5988C Offset: 0x3B5988C VA: 0x3B5988C
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x3B5A184 Offset: 0x3B5A184 VA: 0x3B5A184
	private EGroup.InviteeType GetInviteeType(ulong accountId) { }

	// RVA: 0x3B596F4 Offset: 0x3B596F4 VA: 0x3B596F4
	private EPresence.AccountPresence GetPresence() { }

	// RVA: 0x3B597C0 Offset: 0x3B597C0 VA: 0x3B597C0
	private EPresence.SocialPresence GetSocailPresence() { }

	// RVA: 0x3B593D0 Offset: 0x3B593D0 VA: 0x3B593D0
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x3B5A278 Offset: 0x3B5A278 VA: 0x3B5A278
	private bool IsRoomLimit_Confidant() { }

	// RVA: 0x3B570BC Offset: 0x3B570BC VA: 0x3B570BC
	private void InviteVeteranFriend() { }

	// RVA: 0x3B5A5DC Offset: 0x3B5A5DC VA: 0x3B5A5DC
	private void InviteFriend_Veteran() { }

	// RVA: 0x3B5A3F8 Offset: 0x3B5A3F8 VA: 0x3B5A3F8
	private bool IsRoomLimit_Veteran() { }

	// RVA: 0x3B577B4 Offset: 0x3B577B4 VA: 0x3B577B4
	private void InviteNewFriend() { }

	// RVA: 0x3B5AD40 Offset: 0x3B5AD40 VA: 0x3B5AD40
	private void InviteFriend_NewFriend() { }

	// RVA: 0x3B57DFC Offset: 0x3B57DFC VA: 0x3B57DFC
	private void InviteTeamUpFriendIntimacy() { }

	// RVA: 0x3B5B30C Offset: 0x3B5B30C VA: 0x3B5B30C
	public void .ctor() { }

	// RVA: 0x3B5B41C Offset: 0x3B5B41C VA: 0x3B5B41C
	public void <>iFixBaseProxy_OnInteractionBtnClick() { }

	// RVA: 0x3B5B420 Offset: 0x3B5B420 VA: 0x3B5B420
	public void <>iFixBaseProxy_OnCloseClick() { }

	// RVA: 0x3B5B47C Offset: 0x3B5B47C VA: 0x3B5B47C
	public void <>iFixBaseProxy_OnIgnoreNotification() { }

	// RVA: 0x3B5B4D0 Offset: 0x3B5B4D0 VA: 0x3B5B4D0
	public void <>iFixBaseProxy_OnOutAnimFinished() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EFriendType // TypeDefIndex: 22547
{

	// Fields
	public int value__; // 0x0
	public const UILobbyNotificationFriendOnlineController.EFriendType None = 0;
	public const UILobbyNotificationFriendOnlineController.EFriendType Confidant = 1;
	public const UILobbyNotificationFriendOnlineController.EFriendType Veteran = 2;
	public const UILobbyNotificationFriendOnlineController.EFriendType TeamUpRecommend = 3;
	public const UILobbyNotificationFriendOnlineController.EFriendType NewFriendInvite = 4;
	public const UILobbyNotificationFriendOnlineController.EFriendType TeamUpFriendIntimacy = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 22548
{

	// Fields
	public ulong veteranAccountId; // 0x10

	// Methods

	// RVA: 0x3B5AD38 Offset: 0x3B5AD38 VA: 0x3B5AD38
	public void .ctor() { }

	// RVA: 0x3B5B524 Offset: 0x3B5B524 VA: 0x3B5B524
	internal bool <IsRoomLimit_Veteran>b__0(FriendAccountInfo x) { }
}

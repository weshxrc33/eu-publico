// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2GameAssistExpiredTeamUpItemController : UILobbyV2GameAssistNormalItemController, IUIModelDataChangeObserver // TypeDefIndex: 22581
{

	// Fields
	private UILobbyV2GameAssistExpiredTeamUpItemView m_View; // 0xD0
	private AssistExpiredTeamUpInfo m_Info; // 0xD8
	private FriendAccountInfo m_FriendInfo; // 0xE0
	private UIBaseProfileInfoController m_ProfileCtrl; // 0xE8
	private UIModelFriends m_ModelFriends; // 0xF0
	private UIModelRelationShip m_ModelRelationShip; // 0xF8
	private UIModelGroup m_ModelGroup; // 0x100
	private UIModelTeamReserve m_ModelTeamReserve; // 0x108
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0x110
	private UIModelMatch m_ModelMatch; // 0x118
	private UILobbyV2GameAssistExpiredTeamUpItemController.EFriendStatusType m_FriendStatusType; // 0x120
	private EInvitePushType m_InvitePushType; // 0x124
	private bool m_IsCoolingDown; // 0x128
	private UIPopupMessageBoxController m_MesBoxCtrl; // 0x130

	// Methods

	// RVA: 0x3B767D8 Offset: 0x3B767D8 VA: 0x3B767D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B76884 Offset: 0x3B76884 VA: 0x3B76884 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B76E38 Offset: 0x3B76E38 VA: 0x3B76E38 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B77700 Offset: 0x3B77700 VA: 0x3B77700
	private void ClearUIData() { }

	// RVA: 0x3B777F8 Offset: 0x3B777F8 VA: 0x3B777F8
	private bool IsRankingMatch() { }

	// RVA: 0x3B778DC Offset: 0x3B778DC VA: 0x3B778DC
	private void SetFriendStatusType() { }

	// RVA: 0x3B77BAC Offset: 0x3B77BAC VA: 0x3B77BAC
	private void SetReserveStatus() { }

	// RVA: 0x3B76DD0 Offset: 0x3B76DD0 VA: 0x3B76DD0
	private void SetDefaultBtnStatus() { }

	// RVA: 0x3B7890C Offset: 0x3B7890C VA: 0x3B7890C
	private void SetReserveDefaultBtnState() { }

	// RVA: 0x3B78554 Offset: 0x3B78554 VA: 0x3B78554
	private void SetInviteDefaultBtnState() { }

	// RVA: 0x3B789D4 Offset: 0x3B789D4 VA: 0x3B789D4
	private void RefreshStateAfterInviteOrJoin() { }

	// RVA: 0x3B77D4C Offset: 0x3B77D4C VA: 0x3B77D4C
	private void UpdateBrRankState(uint rank, uint rankpoint, uint peakRankPos, bool isShowBRIcon = true) { }

	// RVA: 0x3B77ED4 Offset: 0x3B77ED4 VA: 0x3B77ED4
	private void UpdateCsRankState(uint rank, uint rankpoint, uint peakRankPos, bool isShowCSIcon = true) { }

	// RVA: 0x3B78100 Offset: 0x3B78100 VA: 0x3B78100
	private void RefreshInviteBtnState() { }

	// RVA: 0x3B78C0C Offset: 0x3B78C0C VA: 0x3B78C0C
	private bool IsRoomLimit() { }

	// RVA: 0x3B78080 Offset: 0x3B78080 VA: 0x3B78080
	private bool IsOffline() { }

	// RVA: 0x3B78D58 Offset: 0x3B78D58 VA: 0x3B78D58
	private void OnProfileBtnClick() { }

	// RVA: 0x3B78ED4 Offset: 0x3B78ED4 VA: 0x3B78ED4
	private void OnInviteBtnClick() { }

	// RVA: 0x3B79160 Offset: 0x3B79160 VA: 0x3B79160
	private void ClickJoinInGroup() { }

	// RVA: 0x3B7993C Offset: 0x3B7993C VA: 0x3B7993C
	private void ClickInviteFriend() { }

	// RVA: 0x3B7A280 Offset: 0x3B7A280 VA: 0x3B7A280
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x3B7A404 Offset: 0x3B7A404 VA: 0x3B7A404
	private void InviteFriend() { }

	// RVA: 0x3B79E84 Offset: 0x3B79E84 VA: 0x3B79E84
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x3B7AA5C Offset: 0x3B7AA5C VA: 0x3B7AA5C
	private void OnReserveBtnClick() { }

	// RVA: 0x3B7AEC8 Offset: 0x3B7AEC8 VA: 0x3B7AEC8
	private void OnSocialAreaBtnClick() { }

	// RVA: 0x3B7B0DC Offset: 0x3B7B0DC VA: 0x3B7B0DC
	private void OnAddFriendBtnClick() { }

	// RVA: 0x3B7B230 Offset: 0x3B7B230 VA: 0x3B7B230 Slot: 60
	protected override void SetRead() { }

	// RVA: 0x3B7B310 Offset: 0x3B7B310 VA: 0x3B7B310 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B7B398 Offset: 0x3B7B398 VA: 0x3B7B398 Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B7B464 Offset: 0x3B7B464 VA: 0x3B7B464
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B7B474 Offset: 0x3B7B474 VA: 0x3B7B474
	private void <ClickJoinInGroup>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x3B7B520 Offset: 0x3B7B520 VA: 0x3B7B520
	private void <ClickJoinInGroup>b__33_1() { }

	// RVA: 0x3B7B55C Offset: 0x3B7B55C VA: 0x3B7B55C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B7B564 Offset: 0x3B7B564 VA: 0x3B7B564
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x3B7B56C Offset: 0x3B7B56C VA: 0x3B7B56C
	public void <>iFixBaseProxy_SetRead() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EFriendStatusType // TypeDefIndex: 22580
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2GameAssistExpiredTeamUpItemController.EFriendStatusType None = 0;
	public const UILobbyV2GameAssistExpiredTeamUpItemController.EFriendStatusType CanInvite = 1;
	public const UILobbyV2GameAssistExpiredTeamUpItemController.EFriendStatusType CanJoinGroup = 2;
	public const UILobbyV2GameAssistExpiredTeamUpItemController.EFriendStatusType CanInviteAndJoin = 3;
}

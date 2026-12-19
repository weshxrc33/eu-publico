// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2ReserveAndObserveWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22614
{

	// Fields
	private UILobbyV2ReserveAndObserveWndView m_View; // 0xF0
	private UIModelTeamReserve m_ModelTeamReserve; // 0xF8
	private UIModelFriendObserve m_ModelFriendObserve; // 0x100
	private UIModelFriends m_ModelFriends; // 0x108
	protected UIModelSceneEdit m_ModelSceneEdit; // 0x110
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x118
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0x120
	private FriendAccountInfo m_FriendInfo; // 0x128
	private SceneEditSlotInfo m_SlotInfo; // 0x130
	private MapConfigData m_MapConfig; // 0x138
	private ulong m_AccountID; // 0x140
	private uint m_MapConfigID; // 0x148
	private uint m_CurMatchMode; // 0x14C
	private uint m_CurGameMode; // 0x150
	private string m_CurWorkshopCode; // 0x158
	private bool m_IsDownloading; // 0x160
	private UILobbyV2ReserveAndObserveWndController.EFriendStatusType m_FriendStatusType; // 0x164
	private UIModelGroup m_ModelGroup; // 0x168
	private UIModelCustomRoom m_ModelCustomRoom; // 0x170
	private UIPopupMessageBoxController m_MesBoxCtrl; // 0x178
	private bool m_IsCoolingDown; // 0x180
	private bool m_CanJoinUGCHalfway; // 0x181

	// Methods

	// RVA: 0x3BC13B8 Offset: 0x3BC13B8 VA: 0x3BC13B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BC1464 Offset: 0x3BC1464 VA: 0x3BC1464 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BC1DFC Offset: 0x3BC1DFC VA: 0x3BC1DFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BC1E60 Offset: 0x3BC1E60 VA: 0x3BC1E60 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3BC1EC0 Offset: 0x3BC1EC0 VA: 0x3BC1EC0
	private void OnReserveBtnClick() { }

	// RVA: 0x3BC21DC Offset: 0x3BC21DC VA: 0x3BC21DC
	private void OnObserveBtnClick() { }

	// RVA: 0x3BC2FA0 Offset: 0x3BC2FA0 VA: 0x3BC2FA0
	private void OnWorkshopReserveBtnClick() { }

	// RVA: 0x3BC31EC Offset: 0x3BC31EC VA: 0x3BC31EC
	private void OnInviteBtnClick() { }

	// RVA: 0x3BC41D8 Offset: 0x3BC41D8 VA: 0x3BC41D8
	private EGroup.InviteeType GetInviteeTypeForFriend() { }

	// RVA: 0x3BC3EFC Offset: 0x3BC3EFC VA: 0x3BC3EFC
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x3BC4020 Offset: 0x3BC4020 VA: 0x3BC4020
	private void InviteFriend() { }

	// RVA: 0x3BC42F0 Offset: 0x3BC42F0 VA: 0x3BC42F0
	private void OnJoinBtnClick() { }

	// RVA: 0x3BC4E58 Offset: 0x3BC4E58 VA: 0x3BC4E58
	private void OnGroupFullBtnClick() { }

	// RVA: 0x3BC3844 Offset: 0x3BC3844 VA: 0x3BC3844
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x3BC3C30 Offset: 0x3BC3C30 VA: 0x3BC3C30
	private void RefreshInviteBtnState() { }

	// RVA: 0x3BC4FC4 Offset: 0x3BC4FC4 VA: 0x3BC4FC4
	private void OnCancelMatch() { }

	// RVA: 0x3BC1C3C Offset: 0x3BC1C3C VA: 0x3BC1C3C
	public void SetReserveDefaultBtnState() { }

	// RVA: 0x3BC1D2C Offset: 0x3BC1D2C VA: 0x3BC1D2C
	public void SetInviteDefaultBtnState() { }

	// RVA: 0x3BC522C Offset: 0x3BC522C VA: 0x3BC522C
	public void SetViewData(ulong accountID, uint mapConfigID, uint matchMode, uint gameMode, FriendAccountInfo friendInfo, uint friendStatusType = 0) { }

	// RVA: 0x3BC5784 Offset: 0x3BC5784 VA: 0x3BC5784
	private void SetLineActive() { }

	// RVA: 0x3BC564C Offset: 0x3BC564C VA: 0x3BC564C
	private void SetInviteState(FriendAccountInfo friendInfo, UILobbyV2ReserveAndObserveWndController.EFriendStatusType friendStatusType = 0) { }

	// RVA: 0x3BC54E0 Offset: 0x3BC54E0 VA: 0x3BC54E0
	public void SetReserveStatus() { }

	// RVA: 0x3BC5AC0 Offset: 0x3BC5AC0 VA: 0x3BC5AC0
	public void SetPosition(Vector3 itemPos) { }

	// RVA: 0x3BC2B58 Offset: 0x3BC2B58 VA: 0x3BC2B58
	private bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x3BC5B6C Offset: 0x3BC5B6C VA: 0x3BC5B6C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BC5E14 Offset: 0x3BC5E14 VA: 0x3BC5E14 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BC5704 Offset: 0x3BC5704 VA: 0x3BC5704
	private void SetUGCHalfwayJoinState(FriendAccountInfo friendInfo) { }

	// RVA: 0x3BC5ED4 Offset: 0x3BC5ED4 VA: 0x3BC5ED4
	private void RefreshUGCHalfJoinBtn() { }

	// RVA: 0x3BC5FEC Offset: 0x3BC5FEC VA: 0x3BC5FEC
	private void OnJoinUGCGameBtnClick() { }

	// RVA: 0x3BC60D0 Offset: 0x3BC60D0 VA: 0x3BC60D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BC60E0 Offset: 0x3BC60E0 VA: 0x3BC60E0
	private void <OnObserveBtnClick>b__27_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x3BC6350 Offset: 0x3BC6350 VA: 0x3BC6350
	private void <OnJoinBtnClick>b__33_2() { }

	[CompilerGenerated]
	// RVA: 0x3BC6384 Offset: 0x3BC6384 VA: 0x3BC6384
	private void <OnJoinBtnClick>b__33_3() { }

	[CompilerGenerated]
	// RVA: 0x3BC6394 Offset: 0x3BC6394 VA: 0x3BC6394
	private void <OnJoinBtnClick>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x3BC63F4 Offset: 0x3BC63F4 VA: 0x3BC63F4
	private void <OnJoinBtnClick>b__33_1() { }

	// RVA: 0x3BC6404 Offset: 0x3BC6404 VA: 0x3BC6404
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BC640C Offset: 0x3BC640C VA: 0x3BC640C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3BC6414 Offset: 0x3BC6414 VA: 0x3BC6414
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendStatusType // TypeDefIndex: 22613
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2ReserveAndObserveWndController.EFriendStatusType None = 0;
	public const UILobbyV2ReserveAndObserveWndController.EFriendStatusType CanInvite = 1;
	public const UILobbyV2ReserveAndObserveWndController.EFriendStatusType CanJoinGroup = 2;
	public const UILobbyV2ReserveAndObserveWndController.EFriendStatusType CanInviteAndJoin = 3;
	public const UILobbyV2ReserveAndObserveWndController.EFriendStatusType GroupIsFull = 4;
}

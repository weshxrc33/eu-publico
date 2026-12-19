// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetBuddyApplicationWndController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19172
{

	// Fields
	private UISparkPetBuddyApplicationWndView m_View; // 0xF0
	private UIModelFriends m_ModelFriends; // 0xF8
	private UIModelSparkPet m_ModelSparkPet; // 0x100
	private readonly List<FriendAccountInfo> m_Friends; // 0x108
	private FriendAccountInfo m_SelectedFriendInfo; // 0x110
	private bool m_IsRespondingSparkCollab; // 0x118

	// Properties
	internal FriendAccountInfo SelectedFriendInfo { get; }
	internal ulong SelectedAccountId { get; }

	// Methods

	// RVA: 0x2A8048C Offset: 0x2A8048C VA: 0x2A8048C
	internal FriendAccountInfo get_SelectedFriendInfo() { }

	// RVA: 0x2A8037C Offset: 0x2A8037C VA: 0x2A8037C
	internal ulong get_SelectedAccountId() { }

	// RVA: 0x2A804EC Offset: 0x2A804EC VA: 0x2A804EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A805A0 Offset: 0x2A805A0 VA: 0x2A805A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A80910 Offset: 0x2A80910 VA: 0x2A80910 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A80AA4 Offset: 0x2A80AA4 VA: 0x2A80AA4
	private void RefreshFriendList() { }

	// RVA: 0x2A80A48 Offset: 0x2A80A48 VA: 0x2A80A48
	private void RefreshSparkCollabReceivedRequestList() { }

	// RVA: 0x2A80F8C Offset: 0x2A80F8C VA: 0x2A80F8C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A81048 Offset: 0x2A81048 VA: 0x2A81048 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A811B4 Offset: 0x2A811B4 VA: 0x2A811B4
	private void OnConfirmBtnClick() { }

	// RVA: 0x2A81210 Offset: 0x2A81210 VA: 0x2A81210
	private UISparkPetBuddyBindWndController GetBuddyBindWnd() { }

	// RVA: 0x2A8142C Offset: 0x2A8142C VA: 0x2A8142C Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2A81578 Offset: 0x2A81578 VA: 0x2A81578 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2A815E8 Offset: 0x2A815E8 VA: 0x2A815E8
	internal bool IsFriendSelected(FriendAccountInfo friendInfo) { }

	// RVA: 0x2A816F4 Offset: 0x2A816F4 VA: 0x2A816F4
	private void OnItemClick(UISparkPetBuddyApplicationItemController itemController) { }

	// RVA: 0x2A818C4 Offset: 0x2A818C4 VA: 0x2A818C4
	private void RefreshVisibleSelection() { }

	// RVA: 0x2A80E48 Offset: 0x2A80E48 VA: 0x2A80E48
	private void ClearSelectedItem() { }

	// RVA: 0x2A80EB8 Offset: 0x2A80EB8 VA: 0x2A80EB8
	private void SelectFirstFriendIfAvailable() { }

	// RVA: 0x2A81A30 Offset: 0x2A81A30 VA: 0x2A81A30
	public void .ctor() { }

	// RVA: 0x2A81ABC Offset: 0x2A81ABC VA: 0x2A81ABC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A81AC4 Offset: 0x2A81AC4 VA: 0x2A81AC4
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventFriendCallbackController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 14759
{

	// Fields
	private UIBigEventFriendCallbackView m_View; // 0xF0
	private UIModelShare m_ModelShare; // 0xF8

	// Methods

	// RVA: 0x170BB74 Offset: 0x170BB74 VA: 0x170BB74
	public static ResourceID GetResourceID() { }

	// RVA: 0x170BC18 Offset: 0x170BC18 VA: 0x170BC18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x170C104 Offset: 0x170C104 VA: 0x170C104 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x170BF10 Offset: 0x170BF10 VA: 0x170BF10
	private void SetData() { }

	// RVA: 0x170C68C Offset: 0x170C68C VA: 0x170C68C
	private void RefreshList(List<FriendAccountInfo> accountList, bool keep_page = false) { }

	// RVA: 0x170C8BC Offset: 0x170C8BC VA: 0x170C8BC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x170C940 Offset: 0x170C940 VA: 0x170C940
	private void OnInviteButtonClick() { }

	// RVA: 0x170CD88 Offset: 0x170CD88 VA: 0x170CD88 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x170CE78 Offset: 0x170CE78 VA: 0x170CE78 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x170C1BC Offset: 0x170C1BC VA: 0x170C1BC
	private List<FriendAccountInfo> GetCallbackData() { }

	// RVA: 0x170CF20 Offset: 0x170CF20 VA: 0x170CF20
	public void .ctor() { }

	// RVA: 0x170CF28 Offset: 0x170CF28 VA: 0x170CF28
	public void <>iFixBaseProxy_OnUIInit() { }
}

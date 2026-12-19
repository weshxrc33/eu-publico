// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFriendExtraInfoWindowController : UIPopupWindowController, IEasyList // TypeDefIndex: 20489
{

	// Fields
	private UIFriendExtraInfoWindowView m_View; // 0xF0

	// Methods

	// RVA: 0x30C634C Offset: 0x30C634C VA: 0x30C634C
	public static ResourceID GetResourceID() { }

	// RVA: 0x30C6400 Offset: 0x30C6400 VA: 0x30C6400 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30C665C Offset: 0x30C665C VA: 0x30C665C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30C66C0 Offset: 0x30C66C0 VA: 0x30C66C0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30C67A0 Offset: 0x30C67A0 VA: 0x30C67A0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: -1 Offset: -1
	public void RefreshList<T>(List<T> dataList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D6960 Offset: 0x79D6960 VA: 0x79D6960
	|-UIFriendExtraInfoWindowController.RefreshList<object>
	|
	|-RVA: 0x79D6A88 Offset: 0x79D6A88 VA: 0x79D6A88
	|-UIFriendExtraInfoWindowController.RefreshList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x30C6810 Offset: 0x30C6810 VA: 0x30C6810
	public void ShowCommonFriendsList(List<FriendAccountInfo> commonFriends, string playerName) { }

	// RVA: 0x30C6AC4 Offset: 0x30C6AC4 VA: 0x30C6AC4
	private int CompareByIntimacy(FriendAccountInfo a, FriendAccountInfo b) { }

	// RVA: 0x30C6B50 Offset: 0x30C6B50 VA: 0x30C6B50
	public void .ctor() { }

	// RVA: 0x30C6B58 Offset: 0x30C6B58 VA: 0x30C6B58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30C6B60 Offset: 0x30C6B60 VA: 0x30C6B60
	public void <>iFixBaseProxy_OnUIDestory() { }
}

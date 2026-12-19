// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardTabController : UIBaseController, IEasyList // TypeDefIndex: 19240
{

	// Fields
	protected UIStandardTabView m_View; // 0xB0
	public Action<int> onItemClick; // 0xB8
	protected int count; // 0xC0
	private const int MAX_ITEM_NUM = 8;

	// Methods

	// RVA: 0x2B03064 Offset: 0x2B03064 VA: 0x2B03064
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B021C8 Offset: 0x2B021C8 VA: 0x2B021C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: -1 Offset: -1
	public void RefreshEasyList<T>(List<T> dataList, bool framing = false, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E7C28 Offset: 0x79E7C28 VA: 0x79E7C28
	|-UIStandardTabController.RefreshEasyList<object>
	|
	|-RVA: 0x79E7CE4 Offset: 0x79E7CE4 VA: 0x79E7CE4
	|-UIStandardTabController.RefreshEasyList<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void RefreshEasyListNoClear<T>(List<T> dataList, bool resetScroll = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E7DCC Offset: 0x79E7DCC VA: 0x79E7DCC
	|-UIStandardTabController.RefreshEasyListNoClear<object>
	|
	|-RVA: 0x79E7E7C Offset: 0x79E7E7C VA: 0x79E7E7C
	|-UIStandardTabController.RefreshEasyListNoClear<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x2B03110 Offset: 0x2B03110 VA: 0x2B03110 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B03180 Offset: 0x2B03180 VA: 0x2B03180 Slot: 58
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B02F74 Offset: 0x2B02F74 VA: 0x2B02F74 Slot: 59
	protected virtual UIStandardTabItemController CreateTabItem(Transform container) { }

	// RVA: 0x2B0323C Offset: 0x2B0323C VA: 0x2B0323C
	public void OnItemClick(int index) { }

	// RVA: 0x2B032C4 Offset: 0x2B032C4 VA: 0x2B032C4
	public void UpdatePanelDepth(int newDepth) { }

	// RVA: 0x2B03394 Offset: 0x2B03394 VA: 0x2B03394
	public UIStandardTabItemController GetTabItemControllerByIndex(int index, bool needScroll = true) { }

	// RVA: 0x2B0344C Offset: 0x2B0344C VA: 0x2B0344C
	public void SelectTabItemByIndex(int index, bool needScroll = true) { }

	// RVA: 0x2B034DC Offset: 0x2B034DC VA: 0x2B034DC
	public UIEasyListItemController[] GetAllEasyListItemCtrls() { }

	// RVA: 0x2B0354C Offset: 0x2B0354C VA: 0x2B0354C
	public void ChangeScollviewHieghtByItemHeight(float itemNum) { }

	// RVA: 0x2B03810 Offset: 0x2B03810 VA: 0x2B03810
	public void ChangeTopArrowHeight(float offsetY) { }

	// RVA: 0x2B02EE4 Offset: 0x2B02EE4 VA: 0x2B02EE4
	public void .ctor() { }

	// RVA: 0x2B03980 Offset: 0x2B03980 VA: 0x2B03980
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardTopTabController : UIBaseController, IEasyList // TypeDefIndex: 19254
{

	// Fields
	protected UIStandardTopTabView m_View; // 0xB0
	public Action<int> onItemClick; // 0xB8
	protected int count; // 0xC0
	public bool IsCurSelectSuccess; // 0xC4

	// Methods

	// RVA: 0x2B0ADDC Offset: 0x2B0ADDC VA: 0x2B0ADDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B0AE88 Offset: 0x2B0AE88 VA: 0x2B0AE88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: -1 Offset: -1
	public void RefreshEasyList<DataType>(List<DataType> dataList, bool framing = false, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true, float itemWidth = 0, float itemHeight = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E8094 Offset: 0x79E8094 VA: 0x79E8094
	|-UIStandardTopTabController.RefreshEasyList<object>
	|
	|-RVA: 0x79E8160 Offset: 0x79E8160 VA: 0x79E8160
	|-UIStandardTopTabController.RefreshEasyList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x2B0B28C Offset: 0x2B0B28C VA: 0x2B0B28C
	public void OnItemClick(int index) { }

	// RVA: 0x2B0B314 Offset: 0x2B0B314 VA: 0x2B0B314 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B0B384 Offset: 0x2B0B384 VA: 0x2B0B384 Slot: 58
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B0B4A0 Offset: 0x2B0B4A0 VA: 0x2B0B4A0
	public UIButton GetBtnClose() { }

	// RVA: 0x2B0B500 Offset: 0x2B0B500 VA: 0x2B0B500
	public void UpdatePanelDepth(int newDepth) { }

	// RVA: 0x2B0B640 Offset: 0x2B0B640 VA: 0x2B0B640
	public int GetPanelDepth() { }

	// RVA: 0x2B0B6B0 Offset: 0x2B0B6B0 VA: 0x2B0B6B0
	public UIStandardTopTabItemController GetTabItemControllerByIndex(int index) { }

	// RVA: 0x2B0B768 Offset: 0x2B0B768 VA: 0x2B0B768
	public UIStandardTopTabItemController GetTabItemControllerByData(StandardTopTabItemViewData data) { }

	// RVA: 0x2B0B818 Offset: 0x2B0B818 VA: 0x2B0B818
	public void SelectTabItemByIndex(int index) { }

	// RVA: 0x2B0B894 Offset: 0x2B0B894 VA: 0x2B0B894
	public float GetEasyListItemWidth() { }

	// RVA: 0x2B0B904 Offset: 0x2B0B904 VA: 0x2B0B904
	public void SetScrollViewHeight(float height) { }

	// RVA: 0x2B0B9A0 Offset: 0x2B0B9A0 VA: 0x2B0B9A0
	public void .ctor() { }

	// RVA: 0x2B0BA38 Offset: 0x2B0BA38 VA: 0x2B0BA38
	public void <>iFixBaseProxy_OnUIInit() { }
}

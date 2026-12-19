// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardTabVariableController : UIBaseController, IEasyList // TypeDefIndex: 19257
{

	// Fields
	private UIStandardTopTabView m_View; // 0xB0
	public Action<int> onItemClick; // 0xB8
	public bool IsCurSelectSuccess; // 0xC0
	private float m_ScrollViewWidth; // 0xC4
	private uint m_ItemFullScreenCnt; // 0xC8

	// Methods

	// RVA: 0x2B0DC18 Offset: 0x2B0DC18 VA: 0x2B0DC18
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B0DCC4 Offset: 0x2B0DCC4 VA: 0x2B0DCC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: -1 Offset: -1
	public void RefreshEasyList<DataType>(List<DataType> dataList, bool framing = false, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E7F58 Offset: 0x79E7F58 VA: 0x79E7F58
	|-UIStandardTabVariableController.RefreshEasyList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x2B0D94C Offset: 0x2B0D94C VA: 0x2B0D94C
	public void OnItemClick(int index) { }

	// RVA: 0x2B0DFC8 Offset: 0x2B0DFC8 VA: 0x2B0DFC8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B0E038 Offset: 0x2B0E038 VA: 0x2B0E038 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B0E118 Offset: 0x2B0E118 VA: 0x2B0E118
	public void UpdatePanelDepth(int newDepth) { }

	// RVA: 0x2B0E260 Offset: 0x2B0E260 VA: 0x2B0E260
	public void SelectTabItemByIndex(int index) { }

	// RVA: 0x2B0E2E4 Offset: 0x2B0E2E4 VA: 0x2B0E2E4
	public void HideCloseBtn() { }

	// RVA: 0x2B0E3C0 Offset: 0x2B0E3C0 VA: 0x2B0E3C0
	public UIEasyListItemController[] GetTabItems() { }

	// RVA: 0x2B0E430 Offset: 0x2B0E430 VA: 0x2B0E430
	public void SetEasyListView(float itemWidth) { }

	// RVA: 0x2B0E4EC Offset: 0x2B0E4EC VA: 0x2B0E4EC
	public void .ctor() { }

	// RVA: 0x2B0E584 Offset: 0x2B0E584 VA: 0x2B0E584
	public void <>iFixBaseProxy_OnUIInit() { }
}

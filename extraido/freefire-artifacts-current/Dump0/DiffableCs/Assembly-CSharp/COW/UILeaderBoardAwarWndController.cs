// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILeaderBoardAwarWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 22450
{

	// Fields
	private UILeaderBoardAwarWndView m_View; // 0xF0
	private List<LeaderBoardAwarWndItemData> m_ItemsDataList; // 0xF8

	// Methods

	// RVA: 0x3AD412C Offset: 0x3AD412C VA: 0x3AD412C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AD41D8 Offset: 0x3AD41D8 VA: 0x3AD41D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AD43AC Offset: 0x3AD43AC VA: 0x3AD43AC
	public void SetData(List<List<BaseItemInfo>> itemsDataList, List<string> labelList, string title = "") { }

	// RVA: 0x3AD46E4 Offset: 0x3AD46E4 VA: 0x3AD46E4 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3AD47E0 Offset: 0x3AD47E0 VA: 0x3AD47E0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3AD4850 Offset: 0x3AD4850 VA: 0x3AD4850
	public void .ctor() { }

	// RVA: 0x3AD4858 Offset: 0x3AD4858 VA: 0x3AD4858
	public void <>iFixBaseProxy_OnUIInit() { }
}

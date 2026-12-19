// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardDrawerTabController : UIBaseController // TypeDefIndex: 19218
{

	// Fields
	protected UIStandardDrawerTabView m_View; // 0xB0
	protected List<UIStandardTabItemController> mainTabList; // 0xB8
	protected int maxMainTabItemIndex; // 0xC0
	protected int curMainTabItemIndex; // 0xC4
	private int m_MaxTabCountWithoutScroll; // 0xC8

	// Methods

	// RVA: 0x2AF20F8 Offset: 0x2AF20F8 VA: 0x2AF20F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AF21A4 Offset: 0x2AF21A4 VA: 0x2AF21A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AF2398 Offset: 0x2AF2398 VA: 0x2AF2398
	public void CreateTabByData(StandardTabItemViewData mainTabData, List<StandardSubTabItemViewData> subTabDataist, bool needupdateanim = false) { }

	// RVA: 0x2AF2588 Offset: 0x2AF2588 VA: 0x2AF2588
	public void SetSnapToTop() { }

	// RVA: 0x2AF25FC Offset: 0x2AF25FC VA: 0x2AF25FC
	public void ShrinkVisibleAreaFromBottom(float offset) { }

	// RVA: 0x2AEACCC Offset: 0x2AEACCC VA: 0x2AEACCC Slot: 56
	protected virtual UIStandardTabItemController CreateTabItem(Transform container, StandardTabItemViewData mainTabData) { }

	// RVA: 0x2AF294C Offset: 0x2AF294C VA: 0x2AF294C
	public void SelectSubTabByIndex(int mainTabIndex, int subTabIndex, bool isFocusMainTab = false) { }

	// RVA: 0x2AF2F00 Offset: 0x2AF2F00 VA: 0x2AF2F00
	public void SelectDefaultSubTab(int mainTabIndex) { }

	// RVA: 0x2AF2778 Offset: 0x2AF2778 VA: 0x2AF2778
	private void UpdateScrollViewState() { }

	// RVA: 0x2AF3064 Offset: 0x2AF3064 VA: 0x2AF3064
	public void ReposTab() { }

	// RVA: 0x2AF2E34 Offset: 0x2AF2E34 VA: 0x2AF2E34
	public UIStandardTabItemController GetTabItemControllerByIndex(int index) { }

	// RVA: 0x2AF30DC Offset: 0x2AF30DC VA: 0x2AF30DC
	public uint GetScrollviewPanelDepth() { }

	// RVA: 0x2AF2A7C Offset: 0x2AF2A7C VA: 0x2AF2A7C
	public void SelectMainTabByIndex(int index, bool isDrawerOpen = false, bool isNeedUpdateSubItemState = true, bool isFocusMainTab = false) { }

	// RVA: 0x2AF321C Offset: 0x2AF321C VA: 0x2AF321C
	public void SelectMainTabByExpara(object Expara, bool goSubTab = false) { }

	// RVA: 0x2AF3360 Offset: 0x2AF3360 VA: 0x2AF3360
	public int GetCurTabItemIndex() { }

	// RVA: 0x2AF33C0 Offset: 0x2AF33C0 VA: 0x2AF33C0
	public bool IsMainTabNoSubTabItem(int mainTabIndex) { }

	// RVA: 0x2AF3474 Offset: 0x2AF3474 VA: 0x2AF3474
	public void SetGuideContainerPos(Vector3 pos) { }

	// RVA: 0x2AF352C Offset: 0x2AF352C VA: 0x2AF352C
	public UIWidget GetGuideWidght() { }

	// RVA: 0x2AF3594 Offset: 0x2AF3594 VA: 0x2AF3594
	public void SetStandardTabItemVisible(int index, bool visible) { }

	// RVA: 0x2AF36F8 Offset: 0x2AF36F8 VA: 0x2AF36F8
	public void RefreshArrowObject() { }

	// RVA: 0x2AEAC30 Offset: 0x2AEAC30 VA: 0x2AEAC30
	public void .ctor() { }

	// RVA: 0x2AF37F0 Offset: 0x2AF37F0 VA: 0x2AF37F0
	public void <>iFixBaseProxy_OnUIInit() { }
}

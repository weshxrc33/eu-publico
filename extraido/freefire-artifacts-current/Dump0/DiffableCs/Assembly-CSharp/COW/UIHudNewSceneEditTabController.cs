// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudNewSceneEditTabController : UIBaseController // TypeDefIndex: 18699
{

	// Fields
	private const uint COLLABORATE_OPTION_ID = 9999;
	private UIHudNewSceneEditTabView m_View; // 0xB0
	private BNOIPMIBMLF m_SceneEditGame; // 0xB8
	private List<UIHudNewScenenEditSubTabController> m_SubTabControllers; // 0xC0
	private uint m_OptionID; // 0xC8
	private int m_SelectedSubTab; // 0xCC
	private int m_RevertSelectedSubTab; // 0xD0
	private bool m_IsFold; // 0xD4
	private bool m_IsSearchTab; // 0xD5
	private bool previousState; // 0xD6

	// Methods

	// RVA: 0x287F828 Offset: 0x287F828 VA: 0x287F828
	public static ResourceID GetResourceID() { }

	// RVA: 0x287F8D4 Offset: 0x287F8D4 VA: 0x287F8D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x287FB78 Offset: 0x287FB78 VA: 0x287FB78
	public UIToggleButton GetToggleButton() { }

	[IDTag(0)]
	// RVA: 0x287FBE0 Offset: 0x287FBE0 VA: 0x287FBE0
	public void RefreshData(WorkShopResourceTypeData tabData) { }

	[IDTag(1)]
	// RVA: 0x288057C Offset: 0x288057C VA: 0x288057C
	public void RefreshData(WorkShopResourceTypeData tabData, HashSet<uint> subTabs) { }

	// RVA: 0x287FF8C Offset: 0x287FF8C VA: 0x287FF8C
	private void RefreshTabContent(WorkShopResourceTypeData tabData) { }

	// RVA: 0x28800BC Offset: 0x28800BC VA: 0x28800BC
	private void RefreshSubContent(WorkShopResourceTypeData tabData, List<WorkShopResourceTypeData> subTabTypeDataList) { }

	// RVA: 0x2880B3C Offset: 0x2880B3C VA: 0x2880B3C
	private void OnSelectSubTab(UIToggleButton button) { }

	[IDTag(1)]
	// RVA: 0x2880EC4 Offset: 0x2880EC4 VA: 0x2880EC4
	public void SelectSubTab(int index) { }

	[IDTag(0)]
	// RVA: 0x2880F40 Offset: 0x2880F40 VA: 0x2880F40
	public void SelectSubTab() { }

	[IDTag(1)]
	// RVA: 0x28811B8 Offset: 0x28811B8 VA: 0x28811B8
	public void SwitchFoldState() { }

	[IDTag(0)]
	// RVA: 0x2880AD0 Offset: 0x2880AD0 VA: 0x2880AD0
	public void SwitchFoldState(bool state) { }

	// RVA: 0x2881224 Offset: 0x2881224 VA: 0x2881224
	public void RefreshFoldState() { }

	// RVA: 0x2881308 Offset: 0x2881308 VA: 0x2881308
	public void SaveCurrent() { }

	// RVA: 0x288136C Offset: 0x288136C VA: 0x288136C
	public void RevertSelect() { }

	// RVA: 0x28813E0 Offset: 0x28813E0 VA: 0x28813E0
	public void RefreshTabNew() { }

	// RVA: 0x28815AC Offset: 0x28815AC VA: 0x28815AC
	public UIHudNewScenenEditSubTabController GetGuideCtrl() { }

	// RVA: 0x288168C Offset: 0x288168C VA: 0x288168C
	public void .ctor() { }

	// RVA: 0x2881758 Offset: 0x2881758 VA: 0x2881758
	public void <>iFixBaseProxy_OnUIInit() { }
}

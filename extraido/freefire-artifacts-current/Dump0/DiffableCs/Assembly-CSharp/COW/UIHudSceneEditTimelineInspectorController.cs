// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineInspectorController : UIPopupWindowController // TypeDefIndex: 18626
{

	// Fields
	private UIHudSceneEditTimelineInspectorView m_View; // 0xF0
	private SceneEditObjectBase mModifyObject; // 0xF8
	private UIHudSceneEditTimelineInspectorController.NavigateInfo m_CurNavigateInfo; // 0x100
	private Dictionary<string, UIBaseController> m_AttributeItemUI; // 0x108
	private Dictionary<long, IUISceneEditItemAttributeRefreshView> m_PropIDMappingView; // 0x110
	private List<UIBaseController> m_AttributeItemUIList; // 0x118
	private UISceneEditItemAttributeEditMode m_EditMode; // 0x120
	private Stack<UIHudSceneEditTimelineInspectorController.NavigateInfo> m_AttributeConfigStack; // 0x128

	// Methods

	// RVA: 0x283AA44 Offset: 0x283AA44 VA: 0x283AA44
	public static ResourceID GetResourceID() { }

	// RVA: 0x283AAF0 Offset: 0x283AAF0 VA: 0x283AAF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x283AEA8 Offset: 0x283AEA8 VA: 0x283AEA8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x283AF08 Offset: 0x283AF08 VA: 0x283AF08
	private void OnRefreshAttributeUI(UiHudSceneeditTimelineAttributeRefreshContext ctx) { }

	// RVA: 0x283B698 Offset: 0x283B698 VA: 0x283B698
	private void OnRefreshSingleAttributeUI(UiHudSceneeditTimelineAttributeSingleRefreshContext ctx) { }

	// RVA: 0x283CBCC Offset: 0x283CBCC VA: 0x283CBCC
	private void OnAttributeContainerReposition() { }

	// RVA: 0x283CC4C Offset: 0x283CC4C VA: 0x283CC4C
	private void OnAttributeItemReposition() { }

	// RVA: 0x283AF94 Offset: 0x283AF94 VA: 0x283AF94
	public void RefreshItemInfo(GAMJHMNCFKN attributeConfig, List<ItemEditAttributeUIData_V2> uiDatas, SceneEditObjectBase objectBase) { }

	// RVA: 0x283B718 Offset: 0x283B718 VA: 0x283B718
	public void RefreshSingleUIByConfig(ItemEditAttributeUIData_V2 uiData) { }

	// RVA: 0x283E718 Offset: 0x283E718 VA: 0x283E718
	private void NavigateToSubMenu(GAMJHMNCFKN attributeConfig, List<ItemEditAttributeUIData_V2> uiDatas) { }

	// RVA: 0x283E7F0 Offset: 0x283E7F0 VA: 0x283E7F0
	private void NavigateBackToParentMenu() { }

	// RVA: 0x283CCC4 Offset: 0x283CCC4 VA: 0x283CCC4
	public void CreateAttributeItemUI(ItemEditAttributeUIData_V2 uiData, int siblingIndex = -1) { }

	// RVA: 0x283E8D4 Offset: 0x283E8D4 VA: 0x283E8D4 Slot: 39
	public override void Show() { }

	// RVA: 0x283E964 Offset: 0x283E964 VA: 0x283E964 Slot: 40
	public override void Hide() { }

	// RVA: 0x283EAF0 Offset: 0x283EAF0 VA: 0x283EAF0
	private void OnCloseButtonClick() { }

	// RVA: 0x283EBA8 Offset: 0x283EBA8 VA: 0x283EBA8
	public void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x283EE20 Offset: 0x283EE20 VA: 0x283EE20
	public void SetInspectorEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x283F28C Offset: 0x283F28C VA: 0x283F28C
	public void .ctor() { }

	// RVA: 0x283F414 Offset: 0x283F414 VA: 0x283F414
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x283F41C Offset: 0x283F41C VA: 0x283F41C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x283F424 Offset: 0x283F424 VA: 0x283F424
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x283F42C Offset: 0x283F42C VA: 0x283F42C
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NavigateInfo // TypeDefIndex: 18625
{

	// Fields
	public GAMJHMNCFKN Config; // 0x10
	public List<ItemEditAttributeUIData_V2> Datas; // 0x18

	// Methods

	// RVA: 0x283EDB8 Offset: 0x283EDB8 VA: 0x283EDB8
	public bool IsValid() { }

	// RVA: 0x283CCBC Offset: 0x283CCBC VA: 0x283CCBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeCustomEventController : UIBaseController, IUIHudSceneEditInspectorItemAttribute // TypeDefIndex: 18527
{

	// Fields
	private UISceneEditItemAttributeEventClipView m_View; // 0xB0
	private List<UISceneEditItemAttributeCustomEventItemController> m_ChildrenCtrls; // 0xB8
	[CompilerGenerated]
	private Action OnRefreshListRequested; // 0xC0
	public Action<GAMJHMNCFKN, List<ItemEditAttributeUIData_V2>> OnNavigateToSubMenu; // 0xC8
	public Action<GAMJHMNCFKN, List<ItemEditAttributeUIData_V2>, SceneEditObjectBase> OnRefreshInspetor; // 0xD0
	private UISceneEditItemAttributeCustomEventItemController m_CurrentEventItem; // 0xD8
	private ItemEditAttributeUIDataCustomEventSelector mData; // 0xE0

	// Methods

	[CompilerGenerated]
	// RVA: 0x27DE564 Offset: 0x27DE564 VA: 0x27DE564 Slot: 56
	public void add_OnRefreshListRequested(Action value) { }

	[CompilerGenerated]
	// RVA: 0x27DE608 Offset: 0x27DE608 VA: 0x27DE608 Slot: 57
	public void remove_OnRefreshListRequested(Action value) { }

	// RVA: 0x27DE6AC Offset: 0x27DE6AC VA: 0x27DE6AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x27DE760 Offset: 0x27DE760 VA: 0x27DE760 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27DE9E0 Offset: 0x27DE9E0 VA: 0x27DE9E0
	public void OnItemRemove(UISceneEditItemAttributeCustomEventItemController item) { }

	// RVA: 0x27DF10C Offset: 0x27DF10C VA: 0x27DF10C
	public void OnItemJump(UISceneEditItemAttributeCustomEventItemController item) { }

	// RVA: 0x27DF330 Offset: 0x27DF330 VA: 0x27DF330
	public void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27DEB78 Offset: 0x27DEB78 VA: 0x27DEB78
	private void RefreshList() { }

	// RVA: 0x27DF518 Offset: 0x27DF518 VA: 0x27DF518
	private void OnBtnAddClick() { }

	// RVA: 0x27DF5D8 Offset: 0x27DF5D8 VA: 0x27DF5D8 Slot: 58
	public void TriggerRefresh() { }

	// RVA: 0x27DF654 Offset: 0x27DF654 VA: 0x27DF654
	public void .ctor() { }

	// RVA: 0x27DF70C Offset: 0x27DF70C VA: 0x27DF70C
	public void <>iFixBaseProxy_OnUIInit() { }
}

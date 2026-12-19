// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeChildrenController : UIBaseController, IUIHudSceneEditInspectorItemAttribute // TypeDefIndex: 18522
{

	// Fields
	private UISceneEditItemAttributeChildrenView m_View; // 0xB0
	private List<UISceneEditChildAttributeItem> mChildren; // 0xB8
	private List<GameObject> mCachedItems; // 0xC0
	private SceneEditObjectGroup mGroup; // 0xC8
	private UISceneEditChildAttributeItem mSelect; // 0xD0
	private int mDragIndex; // 0xD8
	private float mDragFrameOffsetY; // 0xDC
	[CompilerGenerated]
	private Action OnRefreshListRequested; // 0xE0
	private SceneEditAgent agent; // 0xE8
	private BNOIPMIBMLF m_Game; // 0xF0
	private ItemEditAttributeUIDataChildren mData; // 0xF8

	// Properties
	private SceneEditAgent Agent { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x27D9F88 Offset: 0x27D9F88 VA: 0x27D9F88 Slot: 56
	public void add_OnRefreshListRequested(Action value) { }

	[CompilerGenerated]
	// RVA: 0x27DA02C Offset: 0x27DA02C VA: 0x27DA02C Slot: 57
	public void remove_OnRefreshListRequested(Action value) { }

	// RVA: 0x27DA0D0 Offset: 0x27DA0D0 VA: 0x27DA0D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x27DA17C Offset: 0x27DA17C VA: 0x27DA17C
	private SceneEditAgent get_Agent() { }

	// RVA: 0x27DA28C Offset: 0x27DA28C VA: 0x27DA28C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27DA5C4 Offset: 0x27DA5C4 VA: 0x27DA5C4 Slot: 39
	public override void Show() { }

	// RVA: 0x27DA850 Offset: 0x27DA850 VA: 0x27DA850
	private void RefreshList() { }

	// RVA: 0x27DADCC Offset: 0x27DADCC VA: 0x27DADCC
	public void OnItemRemove(UISceneEditChildAttributeItem item) { }

	// RVA: 0x27DAF38 Offset: 0x27DAF38 VA: 0x27DAF38
	public void OnItemJump(UISceneEditChildAttributeItem item) { }

	// RVA: 0x27DB088 Offset: 0x27DB088 VA: 0x27DB088
	public void OnItemSelect(UISceneEditChildAttributeItem item) { }

	// RVA: 0x27DB1E0 Offset: 0x27DB1E0 VA: 0x27DB1E0
	private void ChildAttributeCloseBtnCallback() { }

	// RVA: 0x27DB38C Offset: 0x27DB38C VA: 0x27DB38C
	public void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27DB548 Offset: 0x27DB548 VA: 0x27DB548
	private void OnBtnAddClick() { }

	// RVA: 0x27DB76C Offset: 0x27DB76C VA: 0x27DB76C
	public Vector3 GetItemRelativePositon(Vector3 position) { }

	// RVA: 0x27DB824 Offset: 0x27DB824 VA: 0x27DB824
	public void DragItemStart(UISceneEditChildAttributeItem item) { }

	// RVA: 0x27DB8EC Offset: 0x27DB8EC VA: 0x27DB8EC
	public void DragItem(UISceneEditChildAttributeItem item, Vector2 delta) { }

	// RVA: 0x27DBB78 Offset: 0x27DBB78 VA: 0x27DBB78
	public void DragItemEnd(UISceneEditChildAttributeItem item) { }

	// RVA: 0x27DBE0C Offset: 0x27DBE0C VA: 0x27DBE0C Slot: 58
	public void TriggerRefresh() { }

	// RVA: 0x27DBE88 Offset: 0x27DBE88 VA: 0x27DBE88
	public void .ctor() { }

	// RVA: 0x27DBFA4 Offset: 0x27DBFA4 VA: 0x27DBFA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27DBFAC Offset: 0x27DBFAC VA: 0x27DBFAC
	public void <>iFixBaseProxy_Show() { }
}

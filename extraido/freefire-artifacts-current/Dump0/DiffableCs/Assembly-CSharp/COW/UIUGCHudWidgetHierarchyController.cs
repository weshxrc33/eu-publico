// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetHierarchyController : UIBaseController // TypeDefIndex: 19476
{

	// Fields
	private UIModelUGCHudEdit m_Model; // 0xB0
	private UIUGCHudWidgetHierarchyView m_View; // 0xB8
	private List<UIUGCHudWidgetHierarchyNodeItemController> m_NodeItemList; // 0xC0
	private List<UIUGCHudWidgetHierarchyNodeItemController> m_ValidItemList; // 0xC8
	private UIUGCHudWidgetHierarchyNodeItemController m_SelectedItem; // 0xD0
	private RecordUGCHudWidgetHierarchyCommand m_RecordCommand; // 0xD8
	private bool m_IsExpand; // 0xE0
	private float m_ScrollViewTop; // 0xE4
	private float m_ScrollViewBottom; // 0xE8
	private int m_DragFrameDefaultHeight; // 0xEC
	private float m_ItemSpace; // 0xF0
	private const int DRAG_FRAME_MIN_HEIGHT = 6;
	private const float THRESHOLD_Y = 10;
	private bool m_IsWidgetSelectedByHierarchy; // 0xF4

	// Properties
	public bool IsWidgetSelectedByHierarchy { get; set; }
	public Transform NodeRoot { get; }

	// Methods

	// RVA: 0x2BEA740 Offset: 0x2BEA740 VA: 0x2BEA740
	public bool get_IsWidgetSelectedByHierarchy() { }

	// RVA: 0x2BEA6D8 Offset: 0x2BEA6D8 VA: 0x2BEA6D8
	public void set_IsWidgetSelectedByHierarchy(bool value) { }

	// RVA: 0x2BEE930 Offset: 0x2BEE930 VA: 0x2BEE930
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BEE9DC Offset: 0x2BEE9DC VA: 0x2BEE9DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BEEE24 Offset: 0x2BEEE24 VA: 0x2BEEE24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2BEEF04 Offset: 0x2BEEF04 VA: 0x2BEEF04
	public Transform get_NodeRoot() { }

	// RVA: 0x2BEC098 Offset: 0x2BEC098 VA: 0x2BEC098
	public void SetSelectedWidget(UGCHudWidget widget) { }

	// RVA: 0x2BEC54C Offset: 0x2BEC54C VA: 0x2BEC54C
	public void SetAddHudWidget(UGCHudWidget widget, bool includeChildren) { }

	// RVA: 0x2BEC7F0 Offset: 0x2BEC7F0 VA: 0x2BEC7F0
	public void SetRemoveHudWidget(UGCHudWidget widget, bool includeChildren) { }

	// RVA: 0x2BE9278 Offset: 0x2BE9278 VA: 0x2BE9278
	public void InitNodeItems(GameObject go) { }

	// RVA: 0x2BE9404 Offset: 0x2BE9404 VA: 0x2BE9404
	public void ShowSecondItemGuide() { }

	// RVA: 0x2BE8A34 Offset: 0x2BE8A34 VA: 0x2BE8A34
	public void SetExpand(bool expand) { }

	// RVA: 0x2BF0540 Offset: 0x2BF0540 VA: 0x2BF0540
	public Vector3 GetItemRelativePositon(Vector3 position) { }

	// RVA: 0x2BF05F8 Offset: 0x2BF05F8 VA: 0x2BF05F8
	public void LongPressItem(UIUGCHudWidgetHierarchyNodeItemController item) { }

	// RVA: 0x2BF0B7C Offset: 0x2BF0B7C VA: 0x2BF0B7C
	public void DragItem(UIUGCHudWidgetHierarchyNodeItemController item, Vector2 delta) { }

	// RVA: 0x2BF1080 Offset: 0x2BF1080 VA: 0x2BF1080
	public void ReleaseItem(UIUGCHudWidgetHierarchyNodeItemController item) { }

	// RVA: 0x2BF1ACC Offset: 0x2BF1ACC VA: 0x2BF1ACC
	public void Reset() { }

	// RVA: 0x2BF1B90 Offset: 0x2BF1B90 VA: 0x2BF1B90
	public void AddNodeToRoot(UIUGCHudWidgetHierarchyNodeItemController node) { }

	// RVA: 0x2BF0434 Offset: 0x2BF0434 VA: 0x2BF0434
	public void UpdateLayout() { }

	// RVA: 0x2BF1D38 Offset: 0x2BF1D38 VA: 0x2BF1D38
	private void OnHierarchyShowGuide(int value) { }

	// RVA: 0x2BEFF94 Offset: 0x2BEFF94 VA: 0x2BEFF94
	private void AddNodeFromChildren(Transform trans, UIUGCHudWidgetHierarchyNodeItemController node) { }

	// RVA: 0x2BF0224 Offset: 0x2BF0224 VA: 0x2BF0224
	private void DeleteNode(UIUGCHudWidgetHierarchyNodeItemController node, bool includeChildren) { }

	// RVA: 0x2BEF1E0 Offset: 0x2BEF1E0 VA: 0x2BEF1E0
	private UIUGCHudWidgetHierarchyNodeItemController FindNodeItem(UGCHudWidget widget) { }

	// RVA: 0x2BEF46C Offset: 0x2BEF46C VA: 0x2BEF46C
	private UIUGCHudWidgetHierarchyNodeItemController GetNodeItem() { }

	// RVA: 0x2BF08E4 Offset: 0x2BF08E4 VA: 0x2BF08E4
	private void UpdateValidItemList() { }

	// RVA: 0x2BF20F4 Offset: 0x2BF20F4 VA: 0x2BF20F4
	private void OnSwitchBtnClick() { }

	// RVA: 0x2BF2248 Offset: 0x2BF2248 VA: 0x2BF2248
	private void OnClickItemCallback(UIUGCHudWidgetHierarchyNodeItemController item) { }

	// RVA: 0x2BF23F4 Offset: 0x2BF23F4 VA: 0x2BF23F4
	private void OnExpandItemCallback() { }

	// RVA: 0x2BEEFD4 Offset: 0x2BEEFD4 VA: 0x2BEEFD4
	private bool SetSelectedItem(UIUGCHudWidgetHierarchyNodeItemController item, bool force = false) { }

	// RVA: 0x2BF0FA0 Offset: 0x2BF0FA0 VA: 0x2BF0FA0
	private void StartRecord(UIUGCHudWidgetHierarchyNodeItemController item) { }

	// RVA: 0x2BF18A0 Offset: 0x2BF18A0 VA: 0x2BF18A0
	private void EndRecord() { }

	// RVA: 0x2BF2474 Offset: 0x2BF2474 VA: 0x2BF2474
	public void .ctor() { }

	// RVA: 0x2BF255C Offset: 0x2BF255C VA: 0x2BF255C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BF2564 Offset: 0x2BF2564 VA: 0x2BF2564
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19475
{

	// Fields
	public static readonly UIUGCHudWidgetHierarchyController.<>c <>9; // 0x0
	public static Comparison<UIUGCHudWidgetHierarchyNodeItemController> <>9__40_0; // 0x8

	// Methods

	// RVA: 0x2BF256C Offset: 0x2BF256C VA: 0x2BF256C
	private static void .cctor() { }

	// RVA: 0x2BF25D0 Offset: 0x2BF25D0 VA: 0x2BF25D0
	public void .ctor() { }

	// RVA: 0x2BF25D8 Offset: 0x2BF25D8 VA: 0x2BF25D8
	internal int <UpdateValidItemList>b__40_0(UIUGCHudWidgetHierarchyNodeItemController a, UIUGCHudWidgetHierarchyNodeItemController b) { }
}

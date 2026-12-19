// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditTimelineResNodeItemController : UIBaseController // TypeDefIndex: 18646
{

	// Fields
	private UIHudSceneEditTimelineResItemView m_View; // 0xB0
	private UIHudSceneEditTimelineResMgrPanelController m_HierarchyController; // 0xB8
	private UIHudSceneEditTimelineResNodeItemController m_Parent; // 0xC0
	private List<UIHudSceneEditTimelineResNodeItemController> m_Children; // 0xC8
	private Action<UIHudSceneEditTimelineResNodeItemController> m_ItemSelectedCallback; // 0xD0
	private Action m_ExpandCallback; // 0xD8
	private const float m_OffsetX = 30;
	private const float DRAG_TIME = 0.5;
	public const float ITEM_HEIGHT = 50;
	public const float HALF_ITEM_HEIGHT = 25;
	private static uint s_MaxHierarchyLimit; // 0x0
	private SceneEditObjectBase m_SceneEditObj; // 0xE0
	private float m_InitPosX; // 0xE8
	private bool m_IsExpand; // 0xEC
	[CompilerGenerated]
	private int <Hierarchy>k__BackingField; // 0xF0

	// Properties
	public SceneEditObjectBase SceneEditObj { get; }
	public int Hierarchy { get; set; }
	public int Index { get; set; }
	public bool IsExpand { get; }
	public UIHudSceneEditTimelineResNodeItemController ParentNode { get; }
	public List<UIHudSceneEditTimelineResNodeItemController> Children { get; }
	public int ChildCount { get; }
	public int ChildMaxRelativeHierary { get; }
	public UIHudSceneEditTimelineResMgrPanelController HierarchyController { get; }
	public Vector3 RelativePosition { get; }

	// Methods

	// RVA: 0x2849524 Offset: 0x2849524 VA: 0x2849524
	public SceneEditObjectBase get_SceneEditObj() { }

	// RVA: 0x284B214 Offset: 0x284B214 VA: 0x284B214
	public static ResourceID GetResourceID() { }

	// RVA: 0x284B2C0 Offset: 0x284B2C0 VA: 0x284B2C0 Slot: 26
	protected override void OnUIInit() { }

	[CompilerGenerated]
	// RVA: 0x284B5B8 Offset: 0x284B5B8 VA: 0x284B5B8
	public int get_Hierarchy() { }

	[CompilerGenerated]
	// RVA: 0x284B5C0 Offset: 0x284B5C0 VA: 0x284B5C0
	private void set_Hierarchy(int value) { }

	// RVA: 0x284B5C8 Offset: 0x284B5C8 VA: 0x284B5C8
	public int get_Index() { }

	// RVA: 0x284B638 Offset: 0x284B638 VA: 0x284B638
	public void set_Index(int value) { }

	// RVA: 0x284B6B4 Offset: 0x284B6B4 VA: 0x284B6B4
	public bool get_IsExpand() { }

	// RVA: 0x284B714 Offset: 0x284B714 VA: 0x284B714
	public UIHudSceneEditTimelineResNodeItemController get_ParentNode() { }

	// RVA: 0x284A75C Offset: 0x284A75C VA: 0x284A75C
	public List<UIHudSceneEditTimelineResNodeItemController> get_Children() { }

	// RVA: 0x284B774 Offset: 0x284B774 VA: 0x284B774
	public int get_ChildCount() { }

	// RVA: 0x284B7FC Offset: 0x284B7FC VA: 0x284B7FC
	public int get_ChildMaxRelativeHierary() { }

	// RVA: 0x284BBB8 Offset: 0x284BBB8 VA: 0x284BBB8
	public UIHudSceneEditTimelineResMgrPanelController get_HierarchyController() { }

	// RVA: 0x284B0B0 Offset: 0x284B0B0 VA: 0x284B0B0
	public Vector3 get_RelativePosition() { }

	// RVA: 0x284BD08 Offset: 0x284BD08 VA: 0x284BD08 Slot: 3
	public override string ToString() { }

	// RVA: 0x2849A70 Offset: 0x2849A70 VA: 0x2849A70
	public void SetViewData(SceneEditObjectBase item, string search) { }

	// RVA: 0x284BE78 Offset: 0x284BE78 VA: 0x284BE78
	public void SetItemName(string customizedName) { }

	// RVA: 0x2849E8C Offset: 0x2849E8C VA: 0x2849E8C
	public bool SetParent(UIHudSceneEditTimelineResNodeItemController parent, bool syncNode) { }

	// RVA: 0x284C2A4 Offset: 0x284C2A4 VA: 0x284C2A4
	public bool Insert(UIHudSceneEditTimelineResNodeItemController node, bool insertBack) { }

	// RVA: 0x284A470 Offset: 0x284A470 VA: 0x284A470
	public void SetCallback(Action<UIHudSceneEditTimelineResNodeItemController> selectedCallback, Action expandCallback) { }

	// RVA: 0x284C6F0 Offset: 0x284C6F0 VA: 0x284C6F0
	public void SetChildrenActived(bool value, bool recursive) { }

	// RVA: 0x284A648 Offset: 0x284A648 VA: 0x284A648
	public void OnRecycle(bool syncNode) { }

	// RVA: 0x284A7BC Offset: 0x284A7BC VA: 0x284A7BC
	public void Clear() { }

	// RVA: 0x284C548 Offset: 0x284C548 VA: 0x284C548
	public void UpdateLayout(bool upwards) { }

	// RVA: 0x284BD78 Offset: 0x284BD78 VA: 0x284BD78
	public void SetExpand(bool expand, bool recursive = false) { }

	// RVA: 0x284C0C0 Offset: 0x284C0C0 VA: 0x284C0C0
	protected void AddChildNode(UIHudSceneEditTimelineResNodeItemController node, bool syncNode) { }

	// RVA: 0x284BF6C Offset: 0x284BF6C VA: 0x284BF6C
	protected void RemoveChildNode(UIHudSceneEditTimelineResNodeItemController node, bool syncNode) { }

	// RVA: 0x284CA88 Offset: 0x284CA88 VA: 0x284CA88
	private void UpdateChildrenHierarchy() { }

	// RVA: 0x284A2E4 Offset: 0x284A2E4 VA: 0x284A2E4
	public void OnHierarchyDirty() { }

	// RVA: 0x2849584 Offset: 0x2849584 VA: 0x2849584
	public void SetSelected(bool value) { }

	// RVA: 0x284C958 Offset: 0x284C958 VA: 0x284C958
	protected void OnChildCountDirty() { }

	// RVA: 0x284B91C Offset: 0x284B91C VA: 0x284B91C
	private void ForeachChildren(List<UIHudSceneEditTimelineResNodeItemController> children, Func<UIHudSceneEditTimelineResNodeItemController, bool> func, bool recursive = true) { }

	// RVA: 0x284CC48 Offset: 0x284CC48 VA: 0x284CC48
	private void SetRetract() { }

	// RVA: 0x284CD48 Offset: 0x284CD48 VA: 0x284CD48
	private void OnBackgroundClick() { }

	// RVA: 0x284CDC8 Offset: 0x284CDC8 VA: 0x284CDC8
	private void OnArrowClick() { }

	// RVA: 0x284CEB4 Offset: 0x284CEB4 VA: 0x284CEB4
	public void .ctor() { }

	// RVA: 0x284CF78 Offset: 0x284CF78 VA: 0x284CF78
	private static void .cctor() { }

	// RVA: 0x284CFC8 Offset: 0x284CFC8 VA: 0x284CFC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x284CFD0 Offset: 0x284CFD0 VA: 0x284CFD0
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OperateStateEnum // TypeDefIndex: 18643
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditTimelineResNodeItemController.OperateStateEnum None = 0;
	public const UIHudSceneEditTimelineResNodeItemController.OperateStateEnum Drag = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18644
{

	// Fields
	public static readonly UIHudSceneEditTimelineResNodeItemController.<>c <>9; // 0x0
	public static MatchEvaluator <>9__41_0; // 0x8

	// Methods

	// RVA: 0x284CFD8 Offset: 0x284CFD8 VA: 0x284CFD8
	private static void .cctor() { }

	// RVA: 0x284D03C Offset: 0x284D03C VA: 0x284D03C
	public void .ctor() { }

	// RVA: 0x284D044 Offset: 0x284D044 VA: 0x284D044
	internal string <SetViewData>b__41_0(Match m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 18645
{

	// Fields
	public int value; // 0x10

	// Methods

	// RVA: 0x284B914 Offset: 0x284B914 VA: 0x284B914
	public void .ctor() { }

	// RVA: 0x284D0C8 Offset: 0x284D0C8 VA: 0x284D0C8
	internal bool <get_ChildMaxRelativeHierary>b__0(UIHudSceneEditTimelineResNodeItemController child) { }
}

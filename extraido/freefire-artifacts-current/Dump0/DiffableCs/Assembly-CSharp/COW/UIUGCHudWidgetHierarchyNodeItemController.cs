// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetHierarchyNodeItemController : UIBaseController // TypeDefIndex: 19479
{

	// Fields
	private UIUGCHudWidgetHierarchyNodeItemView m_View; // 0xB0
	private UGCHudWidget m_Widget; // 0xB8
	private UIUGCHudWidgetHierarchyController m_HierarchyController; // 0xC0
	private UIUGCHudWidgetHierarchyNodeItemController m_Parent; // 0xC8
	private List<UIUGCHudWidgetHierarchyNodeItemController> m_Children; // 0xD0
	private Action<UIUGCHudWidgetHierarchyNodeItemController> m_ItemSelectedCallback; // 0xD8
	private Action m_ExpandCallback; // 0xE0
	private const float m_OffsetX = 30;
	private const float DRAG_TIME = 0.5;
	public const float ITEM_HEIGHT = 62;
	public const float HALF_ITEM_HEIGHT = 31;
	private static uint s_MaxHierarchyLimit; // 0x0
	private int m_Index; // 0xE8
	private float m_InitPosX; // 0xEC
	private float m_PressTime; // 0xF0
	private bool m_IsPress; // 0xF4
	private bool m_IsExpand; // 0xF5
	private UIUGCHudWidgetHierarchyNodeItemController.OperateStateEnum m_OperateState; // 0xF8
	private bool m_NeedUpdateLayout; // 0xFC
	private bool m_UpdateLayoutUpwards; // 0xFD

	// Properties
	public uint Hierarchy { get; }
	public int Index { get; set; }
	public bool IsExpand { get; }
	public UGCHudWidget Widget { get; }
	public UIUGCHudWidgetHierarchyNodeItemController ParentNode { get; }
	public List<UIUGCHudWidgetHierarchyNodeItemController> Children { get; }
	public int ChildCount { get; }
	public uint ChildMaxRelativeHierary { get; }
	public UIUGCHudWidgetHierarchyController HierarchyController { get; }
	public Vector3 RelativePosition { get; }

	// Methods

	// RVA: 0x2BF2630 Offset: 0x2BF2630 VA: 0x2BF2630
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BF26DC Offset: 0x2BF26DC VA: 0x2BF26DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BF29B8 Offset: 0x2BF29B8 VA: 0x2BF29B8
	public uint get_Hierarchy() { }

	// RVA: 0x2BF2A94 Offset: 0x2BF2A94 VA: 0x2BF2A94
	public int get_Index() { }

	// RVA: 0x2BF2B04 Offset: 0x2BF2B04 VA: 0x2BF2B04
	public void set_Index(int value) { }

	// RVA: 0x2BF196C Offset: 0x2BF196C VA: 0x2BF196C
	public bool get_IsExpand() { }

	// RVA: 0x2BEEF74 Offset: 0x2BEEF74 VA: 0x2BEEF74
	public UGCHudWidget get_Widget() { }

	// RVA: 0x2BF01C4 Offset: 0x2BF01C4 VA: 0x2BF01C4
	public UIUGCHudWidgetHierarchyNodeItemController get_ParentNode() { }

	// RVA: 0x2BF1F40 Offset: 0x2BF1F40 VA: 0x2BF1F40
	public List<UIUGCHudWidgetHierarchyNodeItemController> get_Children() { }

	// RVA: 0x2BF2BE4 Offset: 0x2BF2BE4 VA: 0x2BF2BE4
	public int get_ChildCount() { }

	// RVA: 0x2BF2C6C Offset: 0x2BF2C6C VA: 0x2BF2C6C
	public uint get_ChildMaxRelativeHierary() { }

	// RVA: 0x2BF3044 Offset: 0x2BF3044 VA: 0x2BF3044
	public UIUGCHudWidgetHierarchyController get_HierarchyController() { }

	// RVA: 0x2BF085C Offset: 0x2BF085C VA: 0x2BF085C
	public Vector3 get_RelativePosition() { }

	// RVA: 0x2BEF720 Offset: 0x2BEF720 VA: 0x2BEF720
	public void BindWidget(UGCHudWidget widget) { }

	// RVA: 0x2BEFB38 Offset: 0x2BEFB38 VA: 0x2BEFB38
	public bool SetParent(UIUGCHudWidgetHierarchyNodeItemController node, bool syncWidget = false) { }

	// RVA: 0x2BF1520 Offset: 0x2BF1520 VA: 0x2BF1520
	public bool Insert(UIUGCHudWidgetHierarchyNodeItemController node, bool insertBack) { }

	// RVA: 0x2BF2060 Offset: 0x2BF2060 VA: 0x2BF2060
	public void SetCallback(Action<UIUGCHudWidgetHierarchyNodeItemController> selectedCallback, Action expandCallback) { }

	// RVA: 0x2BF372C Offset: 0x2BF372C VA: 0x2BF372C
	public void SetChildrenActived(bool value, bool recursive) { }

	// RVA: 0x2BF1E38 Offset: 0x2BF1E38 VA: 0x2BF1E38
	public void OnRecycle() { }

	// RVA: 0x2BF1FA0 Offset: 0x2BF1FA0 VA: 0x2BF1FA0
	public void Clear() { }

	// RVA: 0x2BF3954 Offset: 0x2BF3954 VA: 0x2BF3954
	private void OnEnable() { }

	// RVA: 0x2BF3554 Offset: 0x2BF3554 VA: 0x2BF3554
	public void UpdateLayout(bool upwards) { }

	// RVA: 0x2BF19CC Offset: 0x2BF19CC VA: 0x2BF19CC
	public void SetExpand(bool expand, bool recursive = false) { }

	// RVA: 0x2BF33E8 Offset: 0x2BF33E8 VA: 0x2BF33E8
	protected void AddChildNode(UIUGCHudWidgetHierarchyNodeItemController node) { }

	// RVA: 0x2BF3318 Offset: 0x2BF3318 VA: 0x2BF3318
	protected void RemoveChildNode(UIUGCHudWidgetHierarchyNodeItemController node) { }

	// RVA: 0x2BF3194 Offset: 0x2BF3194 VA: 0x2BF3194
	protected void OnHierarchyDirty() { }

	// RVA: 0x2BF39CC Offset: 0x2BF39CC VA: 0x2BF39CC
	protected void OnChildCountDirty() { }

	// RVA: 0x2BF2DA8 Offset: 0x2BF2DA8 VA: 0x2BF2DA8
	private void ForeachChildren(List<UIUGCHudWidgetHierarchyNodeItemController> children, Func<UIUGCHudWidgetHierarchyNodeItemController, bool> func, bool recursive = true) { }

	// RVA: 0x2BF3AFC Offset: 0x2BF3AFC VA: 0x2BF3AFC
	private void SetRetract() { }

	// RVA: 0x2BF3C18 Offset: 0x2BF3C18 VA: 0x2BF3C18
	private void OnWidgetNameChanged() { }

	// RVA: 0x2BF3CA0 Offset: 0x2BF3CA0 VA: 0x2BF3CA0
	private void SwitchOperateState(UIUGCHudWidgetHierarchyNodeItemController.OperateStateEnum state) { }

	// RVA: 0x2BF3D28 Offset: 0x2BF3D28 VA: 0x2BF3D28
	private void OnExitOperateState(UIUGCHudWidgetHierarchyNodeItemController.OperateStateEnum state) { }

	// RVA: 0x2BF3E2C Offset: 0x2BF3E2C VA: 0x2BF3E2C
	private void OnEnterOperateState(UIUGCHudWidgetHierarchyNodeItemController.OperateStateEnum state) { }

	// RVA: 0x2BF3FA4 Offset: 0x2BF3FA4 VA: 0x2BF3FA4
	private void OnArrowClick() { }

	// RVA: 0x2BF4090 Offset: 0x2BF4090 VA: 0x2BF4090
	private void OnActiveToggleClick() { }

	// RVA: 0x2BF41D0 Offset: 0x2BF41D0 VA: 0x2BF41D0
	private void OnClick() { }

	// RVA: 0x2BF42FC Offset: 0x2BF42FC VA: 0x2BF42FC
	private void OnPress(bool isPress) { }

	// RVA: 0x2BF43DC Offset: 0x2BF43DC VA: 0x2BF43DC
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x2BF4490 Offset: 0x2BF4490 VA: 0x2BF4490
	private void Update() { }

	// RVA: 0x2BF03CC Offset: 0x2BF03CC VA: 0x2BF03CC
	public UIWidget GetGuideWidget() { }

	// RVA: 0x2BF45A0 Offset: 0x2BF45A0 VA: 0x2BF45A0
	public void .ctor() { }

	// RVA: 0x2BF4664 Offset: 0x2BF4664 VA: 0x2BF4664
	private static void .cctor() { }

	// RVA: 0x2BF46B4 Offset: 0x2BF46B4 VA: 0x2BF46B4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OperateStateEnum // TypeDefIndex: 19477
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudWidgetHierarchyNodeItemController.OperateStateEnum None = 0;
	public const UIUGCHudWidgetHierarchyNodeItemController.OperateStateEnum Drag = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 19478
{

	// Fields
	public uint value; // 0x10

	// Methods

	// RVA: 0x2BF2DA0 Offset: 0x2BF2DA0 VA: 0x2BF2DA0
	public void .ctor() { }

	// RVA: 0x2BF46BC Offset: 0x2BF46BC VA: 0x2BF46BC
	internal bool <get_ChildMaxRelativeHierary>b__0(UIUGCHudWidgetHierarchyNodeItemController child) { }
}

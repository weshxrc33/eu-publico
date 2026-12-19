// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class UITurntableItemController : UIBaseController // TypeDefIndex: 39418
{

	// Fields
	public Transform LayoutTarget; // 0xB0
	private UIWidget[] m_Widgets; // 0xB8
	private Color[] m_BaseColors; // 0xC0
	private int[] m_BaseDepths; // 0xC8
	private bool[] m_AlphaRoots; // 0xD0
	private int m_MinDepth; // 0xD8
	private int m_DepthSpan; // 0xDC
	private UIPanel[] m_Panels; // 0xE0
	private UIPanel m_HostPanel; // 0xE8
	private int[] m_BasePanelDepths; // 0xF0
	private int m_MinPanelDepth; // 0xF8
	private int m_PanelDepthSpan; // 0xFC
	private int m_PanelDepthStep; // 0x100
	private readonly List<UITurntableItemController.AutoScrollLabelDepth> m_AutoScrollLabels; // 0x108
	private UIPanel m_OverlayPanel; // 0x110
	private UIPanel m_OverlayForegroundPanel; // 0x118
	private UIPanel[] m_OverlayChildPanels; // 0x120
	private int[] m_BaseOverlayChildDepths; // 0x128
	private int m_BaseOverlayDepth; // 0x130
	private int m_MinOverlayChildDepth; // 0x134
	[CompilerGenerated]
	private int <MaxItemPanelDepth>k__BackingField; // 0x138
	private Transform m_LayoutTarget; // 0x140
	private Vector3 m_BasePosition; // 0x148
	private Vector3 m_BaseScale; // 0x154
	private Quaternion m_BaseRotation; // 0x160
	private UITurntable m_TurntableOwner; // 0x170
	private Action<object, int> m_SetViewData; // 0x178
	private Action m_ReleaseBinding; // 0x180

	// Properties
	public int MaxItemPanelDepth { get; set; }
	internal bool HasTurntableOwner { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x730088C Offset: 0x730088C VA: 0x730088C
	public int get_MaxItemPanelDepth() { }

	[CompilerGenerated]
	// RVA: 0x7300894 Offset: 0x7300894 VA: 0x7300894
	private void set_MaxItemPanelDepth(int value) { }

	// RVA: -1 Offset: -1
	public static UITurntableItemController OpenWithContent<T>(Transform parent, out T content) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E91BC Offset: 0x79E91BC VA: 0x79E91BC
	|-UITurntableItemController.OpenWithContent<object>
	*/

	// RVA: 0x730089C Offset: 0x730089C VA: 0x730089C
	public void BindViewData(Action<object, int> setViewData, Action releaseBinding) { }

	// RVA: 0x7300978 Offset: 0x7300978 VA: 0x7300978 Slot: 56
	public virtual void SetViewData(object data, int data_index) { }

	// RVA: 0x730091C Offset: 0x730091C VA: 0x730091C
	private void ClearViewBinding() { }

	// RVA: 0x7300994 Offset: 0x7300994 VA: 0x7300994 Slot: 57
	public virtual void OnItemSelected() { }

	// RVA: 0x7300998 Offset: 0x7300998 VA: 0x7300998 Slot: 58
	public virtual void OnItemCancelSelected() { }

	// RVA: 0x730099C Offset: 0x730099C VA: 0x730099C
	internal void BindTurntable(UITurntable owner) { }

	// RVA: 0x73009A8 Offset: 0x73009A8 VA: 0x73009A8
	internal bool get_HasTurntableOwner() { }

	// RVA: 0x72FC844 Offset: 0x72FC844 VA: 0x72FC844
	internal bool IsOwnedByTurntable(UITurntable owner) { }

	// RVA: 0x7300A14 Offset: 0x7300A14 VA: 0x7300A14 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x7300A9C Offset: 0x7300A9C VA: 0x7300A9C Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x7300B24 Offset: 0x7300B24 VA: 0x7300B24 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x7300BAC Offset: 0x7300BAC VA: 0x7300BAC Slot: 59
	public virtual void RefreshTurntableVisuals() { }

	// RVA: 0x7300BE0 Offset: 0x7300BE0 VA: 0x7300BE0
	public void SetOverlayPanel(UIPanel panel) { }

	// RVA: 0x7300CC4 Offset: 0x7300CC4 VA: 0x7300CC4
	public void SetOverlayForegroundPanel(UIPanel panel) { }

	// RVA: 0x7300CD0 Offset: 0x7300CD0 VA: 0x7300CD0
	private bool IsOverlayTransform(Transform target) { }

	// RVA: 0x7300DA0 Offset: 0x7300DA0 VA: 0x7300DA0
	private void CacheTurntableVisuals() { }

	// RVA: 0x7301A34 Offset: 0x7301A34 VA: 0x7301A34
	private bool IsAutoScrollPanel(UIPanel panel) { }

	// RVA: 0x7301B50 Offset: 0x7301B50 VA: 0x7301B50 Slot: 60
	public virtual void ApplyTurntableLayout(UITurntableLayoutSettings layout, float phase, float period) { }

	// RVA: 0x7302230 Offset: 0x7302230 VA: 0x7302230 Slot: 61
	public virtual int GetItemDepthSpan() { }

	// RVA: 0x7302254 Offset: 0x7302254 VA: 0x7302254 Slot: 62
	public virtual void SetItemDepth(int baseDepth) { }

	// RVA: 0x7302378 Offset: 0x7302378 VA: 0x7302378 Slot: 63
	public virtual int GetItemPanelDepthSpan() { }

	// RVA: 0x730239C Offset: 0x730239C VA: 0x730239C Slot: 64
	public virtual void SetItemPanelOrder(int order, int panelDepthStride) { }

	// RVA: 0x72FFD30 Offset: 0x72FFD30 VA: 0x72FFD30
	public void SetOverlayPanelDepth(int depth) { }

	// RVA: 0x73028DC Offset: 0x73028DC VA: 0x73028DC Slot: 65
	public virtual void ReleaseTurntableVisuals() { }

	// RVA: 0x7302E6C Offset: 0x7302E6C VA: 0x7302E6C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x7302F24 Offset: 0x7302F24 VA: 0x7302F24
	private bool <CacheTurntableVisuals>b__49_0(UIWidget widget) { }

	[CompilerGenerated]
	// RVA: 0x7302F64 Offset: 0x7302F64 VA: 0x7302F64
	private bool <CacheTurntableVisuals>b__49_1(UIPanel panel) { }

	[CompilerGenerated]
	// RVA: 0x730302C Offset: 0x730302C VA: 0x730302C
	private bool <CacheTurntableVisuals>b__49_2(UIPanel panel) { }

	[CompilerGenerated]
	// RVA: 0x730306C Offset: 0x730306C VA: 0x730306C
	private bool <CacheTurntableVisuals>b__49_3(UIPanel panel) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class AutoScrollLabelDepth // TypeDefIndex: 39417
{

	// Fields
	public UILabel Label; // 0x10
	public UIPanel ParentPanel; // 0x18

	// Methods

	// RVA: 0x7302710 Offset: 0x7302710 VA: 0x7302710
	public void UpdateDepth() { }

	// RVA: 0x7301A2C Offset: 0x7301A2C VA: 0x7301A2C
	public void .ctor() { }
}

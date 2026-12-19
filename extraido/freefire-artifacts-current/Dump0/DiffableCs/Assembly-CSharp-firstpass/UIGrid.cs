// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer // TypeDefIndex: 41550
{

	// Fields
	public UIGrid.Arrangement arrangement; // 0x20
	public UIGrid.Sorting sorting; // 0x24
	public UIGrid.Alignment alignment; // 0x28
	public UIWidget.Pivot pivot; // 0x2C
	public int maxPerLine; // 0x30
	public float cellWidth; // 0x34
	public float cellHeight; // 0x38
	public bool SupportChangeSelected; // 0x3C
	public float selectedCellWidth; // 0x40
	public float selectedCellHeight; // 0x44
	public bool animateSmoothly; // 0x48
	public bool optimizeReposition; // 0x49
	public bool hideInactive; // 0x4A
	public bool keepWithinPanel; // 0x4B
	public UIGrid.OnReposition onReposition; // 0x50
	public Comparison<Transform> onCustomSort; // 0x58
	[HideInInspector]
	[SerializeField]
	private bool sorted; // 0x60
	protected bool mReposition; // 0x61
	protected UIPanel mPanel; // 0x68
	protected bool mInitDone; // 0x70
	protected uint mSelectedIndex; // 0x74
	private static List<Transform> m_TransformList; // 0x0

	// Properties
	public bool repositionNow { set; }

	// Methods

	// RVA: 0x13E1E24 Offset: 0x13E1E24 VA: 0x13E1E24
	public void set_repositionNow(bool value) { }

	// RVA: 0x13DE5B4 Offset: 0x13DE5B4 VA: 0x13DE5B4
	public List<Transform> GetChildList(List<Transform> cachedTransforms, bool canIncludeActiveSelf = false) { }

	// RVA: 0x13E8288 Offset: 0x13E8288 VA: 0x13E8288
	public Transform GetChild(int index) { }

	// RVA: 0x13E8328 Offset: 0x13E8328 VA: 0x13E8328
	public int GetIndex(Transform trans) { }

	// RVA: 0x13E839C Offset: 0x13E839C VA: 0x13E839C
	public void AddChild(Transform trans) { }

	// RVA: 0x13E83A4 Offset: 0x13E83A4 VA: 0x13E83A4
	public void AddChild(Transform trans, bool sort) { }

	// RVA: 0x13E8498 Offset: 0x13E8498 VA: 0x13E8498
	public bool RemoveChild(Transform t) { }

	// RVA: 0x13E853C Offset: 0x13E853C VA: 0x13E853C Slot: 4
	protected virtual void Init() { }

	// RVA: 0x13E85E0 Offset: 0x13E85E0 VA: 0x13E85E0 Slot: 5
	protected virtual void Start() { }

	// RVA: 0x13E864C Offset: 0x13E864C VA: 0x13E864C Slot: 6
	protected virtual void Update() { }

	// RVA: 0x13E868C Offset: 0x13E868C VA: 0x13E868C
	private void OnValidate() { }

	// RVA: 0x13E8778 Offset: 0x13E8778 VA: 0x13E8778
	public static int SortByName(Transform a, Transform b) { }

	// RVA: 0x13E87C4 Offset: 0x13E87C4 VA: 0x13E87C4
	public static int SortHorizontal(Transform a, Transform b) { }

	// RVA: 0x13E8890 Offset: 0x13E8890 VA: 0x13E8890
	public static int SortVertical(Transform a, Transform b) { }

	// RVA: 0x13E88F4 Offset: 0x13E88F4 VA: 0x13E88F4 Slot: 7
	protected virtual void Sort(List<Transform> list) { }

	[ContextMenu("Execute")]
	// RVA: 0x13E88F8 Offset: 0x13E88F8 VA: 0x13E88F8 Slot: 8
	public virtual void Reposition() { }

	// RVA: 0x13E8AA0 Offset: 0x13E8AA0 VA: 0x13E8AA0
	public void ConstrainWithinPanel() { }

	// RVA: 0x13E8BF4 Offset: 0x13E8BF4 VA: 0x13E8BF4
	public void SetSelectedItem(uint selectedIdx) { }

	// RVA: 0x13E8C4C Offset: 0x13E8C4C VA: 0x13E8C4C Slot: 9
	public virtual void ResetPosition(List<Transform> list) { }

	// RVA: 0x13E93CC Offset: 0x13E93CC VA: 0x13E93CC
	private void ApplyOriginOffset(Transform t, float fx, float fy) { }

	// RVA: 0x13E9504 Offset: 0x13E9504 VA: 0x13E9504
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnReposition : MulticastDelegate // TypeDefIndex: 41546
{

	// Methods

	// RVA: 0x13E9574 Offset: 0x13E9574 VA: 0x13E9574
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13E9614 Offset: 0x13E9614 VA: 0x13E9614 Slot: 13
	public virtual void Invoke();

	// RVA: 0x13E9628 Offset: 0x13E9628 VA: 0x13E9628 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x13E9680 Offset: 0x13E9680 VA: 0x13E9680 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Arrangement // TypeDefIndex: 41547
{

	// Fields
	public int value__; // 0x0
	public const UIGrid.Arrangement Horizontal = 0;
	public const UIGrid.Arrangement Vertical = 1;
	public const UIGrid.Arrangement CellSnap = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Sorting // TypeDefIndex: 41548
{

	// Fields
	public int value__; // 0x0
	public const UIGrid.Sorting None = 0;
	public const UIGrid.Sorting Alphabetic = 1;
	public const UIGrid.Sorting Horizontal = 2;
	public const UIGrid.Sorting Vertical = 3;
	public const UIGrid.Sorting Custom = 4;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Alignment // TypeDefIndex: 41549
{

	// Fields
	public int value__; // 0x0
	public const UIGrid.Alignment TopLeft = 0;
	public const UIGrid.Alignment TopRight = 1;
	public const UIGrid.Alignment BottomLeft = 2;
	public const UIGrid.Alignment BottomRight = 3;
}

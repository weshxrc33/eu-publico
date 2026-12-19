// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : UIWidgetContainer // TypeDefIndex: 41584
{

	// Fields
	public int columns; // 0x20
	public UITable.Direction direction; // 0x24
	public UITable.Sorting sorting; // 0x28
	public UIWidget.Pivot pivot; // 0x2C
	public UIWidget.Pivot cellAlignment; // 0x30
	public bool animateSmoothly; // 0x34
	public bool hideInactive; // 0x35
	public bool keepWithinPanel; // 0x36
	public Vector2 padding; // 0x38
	public UITable.OnReposition onReposition; // 0x40
	public Comparison<Transform> onCustomSort; // 0x48
	protected UIPanel mPanel; // 0x50
	protected bool mInitDone; // 0x58
	protected bool mReposition; // 0x59
	private List<Transform> mList; // 0x60
	private static List<Bounds> mSharedBounds; // 0x0
	private static List<Bounds> mSharedBoundsRows; // 0x8
	private static List<Bounds> mSharedBoundsCols; // 0x10

	// Properties
	public bool repositionNow { set; }

	// Methods

	// RVA: 0x148900C Offset: 0x148900C VA: 0x148900C
	public void set_repositionNow(bool value) { }

	// RVA: 0x1489028 Offset: 0x1489028 VA: 0x1489028
	public List<Transform> GetChildList() { }

	// RVA: 0x1489380 Offset: 0x1489380 VA: 0x1489380 Slot: 4
	protected virtual void Sort(List<Transform> list) { }

	// RVA: 0x1489424 Offset: 0x1489424 VA: 0x1489424 Slot: 5
	protected virtual void Start() { }

	// RVA: 0x148947C Offset: 0x148947C VA: 0x148947C Slot: 6
	protected virtual void Init() { }

	// RVA: 0x1489520 Offset: 0x1489520 VA: 0x1489520 Slot: 7
	protected virtual void LateUpdate() { }

	// RVA: 0x148956C Offset: 0x148956C VA: 0x148956C
	private void OnValidate() { }

	// RVA: 0x1489658 Offset: 0x1489658 VA: 0x1489658
	private static void EnsureBoundsListSize(List<Bounds> list, int size, bool reset) { }

	// RVA: 0x14897FC Offset: 0x14897FC VA: 0x14897FC
	protected void RepositionVariableSize(List<Transform> children) { }

	// RVA: 0x148A24C Offset: 0x148A24C VA: 0x148A24C
	private void RepositionVariableSizeLegacy(List<Transform> children) { }

	// RVA: 0x14898A0 Offset: 0x14898A0 VA: 0x14898A0
	private void RepositionVariableSizeOptimized(List<Transform> children) { }

	[ContextMenu("Execute")]
	// RVA: 0x148AC14 Offset: 0x148AC14 VA: 0x148AC14 Slot: 8
	public virtual void Reposition() { }

	// RVA: 0x148AEE0 Offset: 0x148AEE0 VA: 0x148AEE0
	public void .ctor() { }

	// RVA: 0x148AFB0 Offset: 0x148AFB0 VA: 0x148AFB0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnReposition : MulticastDelegate // TypeDefIndex: 41581
{

	// Methods

	// RVA: 0x148B0EC Offset: 0x148B0EC VA: 0x148B0EC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x148B18C Offset: 0x148B18C VA: 0x148B18C Slot: 13
	public virtual void Invoke();

	// RVA: 0x148B1A0 Offset: 0x148B1A0 VA: 0x148B1A0 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x148B1F8 Offset: 0x148B1F8 VA: 0x148B1F8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Direction // TypeDefIndex: 41582
{

	// Fields
	public int value__; // 0x0
	public const UITable.Direction Down = 0;
	public const UITable.Direction Up = 1;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Sorting // TypeDefIndex: 41583
{

	// Fields
	public int value__; // 0x0
	public const UITable.Sorting None = 0;
	public const UITable.Sorting Alphabetic = 1;
	public const UITable.Sorting Horizontal = 2;
	public const UITable.Sorting Vertical = 3;
	public const UITable.Sorting Custom = 4;
}

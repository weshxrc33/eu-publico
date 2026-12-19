// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
public class UIEffectWidget : UIWidget, ICustomRenderQueueWidget // TypeDefIndex: 41774
{

	// Fields
	public bool m_ChangeChildren; // 0x168
	public bool m_ChangeSharedMaterial; // 0x169
	public bool m_DelayShow; // 0x16A
	public bool m_MutilMat; // 0x16B
	public bool m_UseCustomCorners; // 0x16C
	public Rect m_WorldCornersRect; // 0x170
	private bool m_HasDelayed; // 0x180
	private bool m_Suspended; // 0x181
	private Coroutine m_ShowDelayedCoroutine; // 0x188
	private List<Renderer> m_CachedDelayShowRenderer; // 0x190
	public bool m_SkipSetRenderQueueWhenNotChanged; // 0x198
	private int m_LastSetRenderQueue; // 0x19C
	private int m_LastSetSortingOrder; // 0x1A0
	[SerializeField]
	[HideInInspector]
	protected int mSubDepth; // 0x1A4
	private Renderer m_CachedRenderer; // 0x1A8
	private List<Material> m_CachedRendererParticleMaterials; // 0x1B0
	private List<Renderer> _CachedChildrenRenderers; // 0x1B8

	// Properties
	public override bool hasVertices { get; }
	public int subDepth { get; set; }
	private Renderer CachedRenderer { get; }
	private List<Renderer> CachedChildrenRenderers { get; }
	public override Vector3[] worldCorners { get; }

	// Methods

	// RVA: 0x151A470 Offset: 0x151A470 VA: 0x151A470 Slot: 31
	public override bool get_hasVertices() { }

	// RVA: 0x151A478 Offset: 0x151A478 VA: 0x151A478 Slot: 53
	public int get_subDepth() { }

	// RVA: 0x151A480 Offset: 0x151A480 VA: 0x151A480
	public void set_subDepth(int value) { }

	// RVA: 0x151A604 Offset: 0x151A604 VA: 0x151A604
	private Renderer get_CachedRenderer() { }

	// RVA: 0x151AA28 Offset: 0x151AA28 VA: 0x151AA28
	private List<Renderer> get_CachedChildrenRenderers() { }

	// RVA: 0x151AD84 Offset: 0x151AD84 VA: 0x151AD84 Slot: 15
	public override Vector3[] get_worldCorners() { }

	// RVA: 0x151AF18 Offset: 0x151AF18 VA: 0x151AF18 Slot: 35
	public override void GetWorldCorners(Vector3[] dst) { }

	// RVA: -1 Offset: -1
	public T GetComponentInParent<T>(Transform transform) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D67E0 Offset: 0x79D67E0 VA: 0x79D67E0
	|-UIEffectWidget.GetComponentInParent<object>
	*/

	// RVA: 0x151B030 Offset: 0x151B030 VA: 0x151B030
	private void RetrieveCachedRenderers() { }

	// RVA: 0x151B478 Offset: 0x151B478 VA: 0x151B478 Slot: 20
	protected override void OnEnable() { }

	// RVA: 0x151B970 Offset: 0x151B970 VA: 0x151B970 Slot: 22
	protected override void OnDisable() { }

	// RVA: 0x151BAC0 Offset: 0x151BAC0 VA: 0x151BAC0 Slot: 56
	public void Suspend() { }

	// RVA: 0x151BCCC Offset: 0x151BCCC VA: 0x151BCCC Slot: 57
	public void Resume() { }

	// RVA: 0x151A820 Offset: 0x151A820 VA: 0x151A820
	private Material GetActiveTrailMaterial(int i, Renderer renderer) { }

	// RVA: 0x151BEE0 Offset: 0x151BEE0 VA: 0x151BEE0 Slot: 55
	public void SetRenderQueue(int renderQueue, int sortingOrder) { }

	[IteratorStateMachine]
	// RVA: 0x151B8F8 Offset: 0x151B8F8 VA: 0x151B8F8
	private IEnumerator ShowDelayedRenderer() { }

	// RVA: 0x151C1C4 Offset: 0x151C1C4 VA: 0x151C1C4
	private void SetRenderQueueWithParam(Renderer render, int renderQueue, bool isSharedMat) { }

	// RVA: 0x151C488 Offset: 0x151C488 VA: 0x151C488
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDelayedRenderer>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 41773
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEffectWidget <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x151C45C Offset: 0x151C45C VA: 0x151C45C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x151C528 Offset: 0x151C528 VA: 0x151C528 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x151C52C Offset: 0x151C52C VA: 0x151C52C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x151C800 Offset: 0x151C800 VA: 0x151C800 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x151C808 Offset: 0x151C808 VA: 0x151C808 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x151C848 Offset: 0x151C848 VA: 0x151C848 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Center Scroll View on Child")]
public class UICenterOnChild : MonoBehaviour // TypeDefIndex: 41530
{

	// Fields
	public float springStrength; // 0x20
	public float nextPageThreshold; // 0x24
	public SpringPanel.OnFinished onFinished; // 0x28
	public UICenterOnChild.OnCenterCallback onCenter; // 0x30
	private UIScrollView mScrollView; // 0x38
	private GameObject mCenteredObject; // 0x40

	// Properties
	public GameObject centeredObject { get; }

	// Methods

	// RVA: 0x13DD73C Offset: 0x13DD73C VA: 0x13DD73C
	public GameObject get_centeredObject() { }

	// RVA: 0x13DD744 Offset: 0x13DD744 VA: 0x13DD744
	private void Start() { }

	// RVA: 0x13DE3F4 Offset: 0x13DE3F4 VA: 0x13DE3F4
	private void OnEnable() { }

	// RVA: 0x13DE4B4 Offset: 0x13DE4B4 VA: 0x13DE4B4
	private void OnDisable() { }

	// RVA: 0x13DE56C Offset: 0x13DE56C VA: 0x13DE56C
	private void OnDragFinished() { }

	// RVA: 0x13DE5A4 Offset: 0x13DE5A4 VA: 0x13DE5A4
	private void OnValidate() { }

	[ContextMenu("Execute")]
	// RVA: 0x13DD748 Offset: 0x13DD748 VA: 0x13DD748
	public void Recenter() { }

	// RVA: 0x13DECF8 Offset: 0x13DECF8 VA: 0x13DECF8
	private void CenterOn(Transform target, Vector3 panelCenter) { }

	// RVA: 0x13DEF90 Offset: 0x13DEF90 VA: 0x13DEF90
	public void CenterOn(Transform target) { }

	// RVA: 0x13DF0FC Offset: 0x13DF0FC VA: 0x13DF0FC
	public void ForceCenterOn(Transform target) { }

	[IteratorStateMachine]
	// RVA: 0x13DF190 Offset: 0x13DF190 VA: 0x13DF190
	private IEnumerator ForceCenterOnI(Transform target) { }

	// RVA: 0x13DF248 Offset: 0x13DF248 VA: 0x13DF248
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnCenterCallback : MulticastDelegate // TypeDefIndex: 41528
{

	// Methods

	// RVA: 0x13DF2DC Offset: 0x13DF2DC VA: 0x13DF2DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13DF390 Offset: 0x13DF390 VA: 0x13DF390 Slot: 13
	public virtual void Invoke(GameObject centeredObject);

	// RVA: 0x13DF3A4 Offset: 0x13DF3A4 VA: 0x13DF3A4 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject centeredObject, AsyncCallback callback, object object);

	// RVA: 0x13DF3F4 Offset: 0x13DF3F4 VA: 0x13DF3F4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ForceCenterOnI>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 41529
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICenterOnChild <>4__this; // 0x20
	public Transform target; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x13DF21C Offset: 0x13DF21C VA: 0x13DF21C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x13DF400 Offset: 0x13DF400 VA: 0x13DF400 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x13DF404 Offset: 0x13DF404 VA: 0x13DF404 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x13DF598 Offset: 0x13DF598 VA: 0x13DF598 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x13DF5A0 Offset: 0x13DF5A0 VA: 0x13DF5A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x13DF5E0 Offset: 0x13DF5E0 VA: 0x13DF5E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

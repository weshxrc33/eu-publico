// Dll : Assembly-CSharp.dll
// Namespace: 
public class UICurveScrollViewUtil : MonoBehaviour // TypeDefIndex: 487
{

	// Fields
	public Transform CircleCenter; // 0x20
	public bool IsClockwise; // 0x28
	public float ItemAngle; // 0x2C
	public float RoationTime; // 0x30
	public List<Transform> RollingItems; // 0x38
	[HideInInspector]
	public bool IsRolling; // 0x40
	private float timer; // 0x44

	// Methods

	// RVA: 0x3F9D4D0 Offset: 0x3F9D4D0 VA: 0x3F9D4D0
	private void Awake() { }

	// RVA: 0x3F9D4D4 Offset: 0x3F9D4D4 VA: 0x3F9D4D4
	public void StartRolling(bool isClockWise, Action onFinish) { }

	[IteratorStateMachine]
	// RVA: 0x3F9D584 Offset: 0x3F9D584 VA: 0x3F9D584
	private IEnumerator ClockwiseRollingCor(bool clockWise, Action onFinish) { }

	[ContextMenu("ResetPosition")]
	// RVA: 0x3F9D64C Offset: 0x3F9D64C VA: 0x3F9D64C
	public void ResetPosition() { }

	// RVA: 0x3F9D7F0 Offset: 0x3F9D7F0 VA: 0x3F9D7F0
	public void AddRollingItems(Transform transform) { }

	// RVA: 0x3F9D924 Offset: 0x3F9D924 VA: 0x3F9D924
	public void ClearRollingItems() { }

	// RVA: 0x3F9D998 Offset: 0x3F9D998 VA: 0x3F9D998
	public Transform GetRollingItem(int index) { }

	// RVA: 0x3F9D788 Offset: 0x3F9D788 VA: 0x3F9D788
	private Vector3 CalcRotation(Vector3 beMovedItem, bool isClockWise, float angle) { }

	// RVA: 0x3F9DA28 Offset: 0x3F9DA28 VA: 0x3F9DA28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ClockwiseRollingCor>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 486
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICurveScrollViewUtil <>4__this; // 0x20
	public bool clockWise; // 0x28
	public Action onFinish; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F9D620 Offset: 0x3F9D620 VA: 0x3F9D620
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F9DAB4 Offset: 0x3F9DAB4 VA: 0x3F9DAB4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F9DAB8 Offset: 0x3F9DAB8 VA: 0x3F9DAB8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F9DDC4 Offset: 0x3F9DDC4 VA: 0x3F9DDC4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F9DDCC Offset: 0x3F9DDCC VA: 0x3F9DDCC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F9DE0C Offset: 0x3F9DE0C VA: 0x3F9DE0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

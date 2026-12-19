// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFWSTrophyCup : MonoBehaviour // TypeDefIndex: 76
{

	// Fields
	private Vector3 m_targetPos; // 0x20
	public float minYChange; // 0x2C
	public GameObject CupRoot; // 0x30
	public Transform RotationRoot; // 0x38
	public Transform[] Flags_3_Array; // 0x40
	public Transform[] Flags_2_Array; // 0x48
	public Camera booyahCamera; // 0x50
	public GameObject booyahAnimRoot; // 0x58
	private List<uint> m_attachedRess; // 0x60
	private float m_RotationPassTime; // 0x68
	private AudioResource m_audio; // 0x70
	private WaitForSeconds m_CalculateTargetPosInterval; // 0x78

	// Methods

	// RVA: 0x1545A40 Offset: 0x1545A40 VA: 0x1545A40
	private void Awake() { }

	// RVA: 0x1545FA8 Offset: 0x1545FA8 VA: 0x1545FA8
	private void OnDestroy() { }

	[IteratorStateMachine]
	// RVA: 0x1545EB8 Offset: 0x1545EB8 VA: 0x1545EB8
	private IEnumerator StartFlame() { }

	// RVA: 0x154611C Offset: 0x154611C VA: 0x154611C
	private void CalculateTargetPos() { }

	[IteratorStateMachine]
	// RVA: 0x1545F30 Offset: 0x1545F30 VA: 0x1545F30
	private IEnumerator UpdateCup() { }

	// RVA: 0x15463C0 Offset: 0x15463C0 VA: 0x15463C0
	private void ChangeFlags() { }

	// RVA: 0x15474F8 Offset: 0x15474F8 VA: 0x15474F8
	private void TryAttachLocalPlayerFlagEffect(uint flag, Transform flagRoot) { }

	// RVA: 0x1547248 Offset: 0x1547248 VA: 0x1547248
	private void ClearFlags() { }

	// RVA: 0x15477E4 Offset: 0x15477E4 VA: 0x15477E4
	public void PlayLocalPlayePosBooyahAnim() { }

	// RVA: 0x1547AA4 Offset: 0x1547AA4 VA: 0x1547AA4
	private void PlayBooyahAnim() { }

	// RVA: 0x1547EF4 Offset: 0x1547EF4 VA: 0x1547EF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 73
{

	// Fields
	public PILDANKCHCG ffwsModule; // 0x10

	// Methods

	// RVA: 0x1547470 Offset: 0x1547470 VA: 0x1547470
	public void .ctor() { }

	// RVA: 0x1547F8C Offset: 0x1547F8C VA: 0x1547F8C
	internal int <ChangeFlags>b__0(MatchTeam a, MatchTeam b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartFlame>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 74
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FFWSTrophyCup <>4__this; // 0x20
	private float <passTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x15460F0 Offset: 0x15460F0 VA: 0x15460F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1548074 Offset: 0x1548074 VA: 0x1548074 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1548078 Offset: 0x1548078 VA: 0x1548078 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x154817C Offset: 0x154817C VA: 0x154817C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1548184 Offset: 0x1548184 VA: 0x1548184 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x15481C4 Offset: 0x15481C4 VA: 0x15481C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateCup>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 75
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FFWSTrophyCup <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1546394 Offset: 0x1546394 VA: 0x1546394
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x15481CC Offset: 0x15481CC VA: 0x15481CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x15481D0 Offset: 0x15481D0 VA: 0x15481D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x15483F0 Offset: 0x15483F0 VA: 0x15483F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x15483F8 Offset: 0x15483F8 VA: 0x15483F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1548438 Offset: 0x1548438 VA: 0x1548438 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

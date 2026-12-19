// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public class RagdollUtility : MonoBehaviour // TypeDefIndex: 42078
{

	// Fields
	[Tooltip("If you have multiple IK components, then this should be the one that solves last each frame.")]
	public IK ik; // 0x20
	[Tooltip("How long does it take to blend from ragdoll to animation?")]
	public float ragdollToAnimationTime; // 0x28
	[Tooltip("If true, IK can be used on top of physical ragdoll simulation.")]
	public bool applyIkOnRagdoll; // 0x2C
	[Tooltip("How much velocity transfer from animation to ragdoll?")]
	public float applyVelocity; // 0x30
	[Tooltip("How much angular velocity to transfer from animation to ragdoll?")]
	public float applyAngularVelocity; // 0x34
	private Animator animator; // 0x38
	private RagdollUtility.Rigidbone[] rigidbones; // 0x40
	private RagdollUtility.Child[] children; // 0x48
	private bool enableRagdollFlag; // 0x50
	private AnimatorUpdateMode animatorUpdateMode; // 0x54
	private IK[] allIKComponents; // 0x58
	private bool[] fixTransforms; // 0x60
	private float ragdollWeight; // 0x68
	private float ragdollWeightV; // 0x6C
	private bool fixedFrame; // 0x70
	private bool[] disabledIKComponents; // 0x78
	private bool animatorDisabled; // 0x80

	// Properties
	private bool isRagdoll { get; }
	private bool ikUsed { get; }

	// Methods

	// RVA: 0x146B474 Offset: 0x146B474 VA: 0x146B474
	public void EnableRagdoll() { }

	// RVA: 0x146B520 Offset: 0x146B520 VA: 0x146B520
	public void DisableRagdoll() { }

	// RVA: 0x146B6CC Offset: 0x146B6CC VA: 0x146B6CC
	public void Start() { }

	[IteratorStateMachine]
	// RVA: 0x146B654 Offset: 0x146B654 VA: 0x146B654
	private IEnumerator DisableRagdollSmooth() { }

	// RVA: 0x146BE3C Offset: 0x146BE3C VA: 0x146BE3C
	public void Update() { }

	// RVA: 0x146C100 Offset: 0x146C100 VA: 0x146C100
	public void FixedUpdate() { }

	// RVA: 0x146C21C Offset: 0x146C21C VA: 0x146C21C
	public void LateUpdate() { }

	// RVA: 0x146C5DC Offset: 0x146C5DC VA: 0x146C5DC
	private void AfterLastIK() { }

	// RVA: 0x146C358 Offset: 0x146C358 VA: 0x146C358
	private void AfterAnimation() { }

	// RVA: 0x146C554 Offset: 0x146C554 VA: 0x146C554
	private void OnFinalPose() { }

	// RVA: 0x146C6CC Offset: 0x146C6CC VA: 0x146C6CC
	private void RagdollEnabler() { }

	// RVA: 0x146B4AC Offset: 0x146B4AC VA: 0x146B4AC
	private bool get_isRagdoll() { }

	// RVA: 0x146C670 Offset: 0x146C670 VA: 0x146C670
	private void RecordVelocities() { }

	// RVA: 0x146C3E8 Offset: 0x146C3E8 VA: 0x146C3E8
	private bool get_ikUsed() { }

	// RVA: 0x146B5CC Offset: 0x146B5CC VA: 0x146B5CC
	private void StoreLocalState() { }

	// RVA: 0x146C1B0 Offset: 0x146C1B0 VA: 0x146C1B0
	private void FixTransforms(float weight) { }

	// RVA: 0x146CDBC Offset: 0x146CDBC VA: 0x146CDBC
	private void OnDestroy() { }

	// RVA: 0x146CF30 Offset: 0x146CF30 VA: 0x146CF30
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class Rigidbone // TypeDefIndex: 42075
{

	// Fields
	public Rigidbody r; // 0x10
	public Transform t; // 0x18
	public Collider collider; // 0x20
	public Joint joint; // 0x28
	public Rigidbody c; // 0x30
	public bool updateAnchor; // 0x38
	public Vector3 deltaPosition; // 0x3C
	public Quaternion deltaRotation; // 0x48
	public float deltaTime; // 0x58
	public Vector3 lastPosition; // 0x5C
	public Quaternion lastRotation; // 0x68

	// Methods

	// RVA: 0x146BBC4 Offset: 0x146BBC4 VA: 0x146BBC4
	public void .ctor(Rigidbody r) { }

	// RVA: 0x146CB7C Offset: 0x146CB7C VA: 0x146CB7C
	public void RecordVelocity() { }

	// RVA: 0x146C910 Offset: 0x146C910 VA: 0x146C910
	public void WakeUp(float velocityWeight, float angularVelocityWeight) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class Child // TypeDefIndex: 42076
{

	// Fields
	public Transform t; // 0x10
	public Vector3 localPosition; // 0x18
	public Quaternion localRotation; // 0x24

	// Methods

	// RVA: 0x146BD98 Offset: 0x146BD98 VA: 0x146BD98
	public void .ctor(Transform transform) { }

	// RVA: 0x146CCAC Offset: 0x146CCAC VA: 0x146CCAC
	public void FixTransform(float weight) { }

	// RVA: 0x146CC5C Offset: 0x146CC5C VA: 0x146CC5C
	public void StoreLocalState() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DisableRagdollSmooth>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 42077
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RagdollUtility <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x146BE10 Offset: 0x146BE10 VA: 0x146BE10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x146D068 Offset: 0x146D068 VA: 0x146D068 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x146D06C Offset: 0x146D06C VA: 0x146D06C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x146D270 Offset: 0x146D270 VA: 0x146D270 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x146D278 Offset: 0x146D278 VA: 0x146D278 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x146D2B8 Offset: 0x146D2B8 VA: 0x146D2B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

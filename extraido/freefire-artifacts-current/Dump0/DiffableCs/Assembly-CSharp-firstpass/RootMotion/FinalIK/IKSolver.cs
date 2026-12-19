// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[Serializable]
public abstract class IKSolver // TypeDefIndex: 42062
{

	// Fields
	[HideInInspector]
	public bool executedInEditor; // 0x10
	[HideInInspector]
	public Vector3 IKPosition; // 0x14
	[Tooltip("The positional or the master weight of the solver.")]
	[Range(0, 1)]
	public float IKPositionWeight; // 0x20
	[CompilerGenerated]
	private bool <initiated>k__BackingField; // 0x24
	public IKSolver.UpdateDelegate OnPreInitiate; // 0x28
	public IKSolver.UpdateDelegate OnPostInitiate; // 0x30
	public IKSolver.UpdateDelegate OnPreUpdate; // 0x38
	public IKSolver.UpdateDelegate OnPostUpdate; // 0x40
	protected bool firstInitiation; // 0x48
	[SerializeField]
	[HideInInspector]
	protected Transform root; // 0x50

	// Properties
	public bool initiated { get; set; }

	// Methods

	// RVA: 0x1464358 Offset: 0x1464358 VA: 0x1464358
	public bool IsValid() { }

	//  Slot: 4
	public abstract bool IsValid(ref string message);

	// RVA: 0x1463A90 Offset: 0x1463A90 VA: 0x1463A90
	public void Initiate(Transform root) { }

	// RVA: 0x146397C Offset: 0x146397C VA: 0x146397C
	public void Update() { }

	// RVA: 0x14643D8 Offset: 0x14643D8 VA: 0x14643D8
	public Transform GetRoot() { }

	[CompilerGenerated]
	// RVA: 0x14643E0 Offset: 0x14643E0 VA: 0x14643E0
	public bool get_initiated() { }

	[CompilerGenerated]
	// RVA: 0x14643E8 Offset: 0x14643E8 VA: 0x14643E8
	private void set_initiated(bool value) { }

	//  Slot: 5
	public abstract IKSolver.Point[] GetPoints();

	//  Slot: 6
	public abstract IKSolver.Point GetPoint(Transform transform);

	//  Slot: 7
	public abstract void FixTransforms();

	//  Slot: 8
	public abstract void StoreDefaultLocalState();

	//  Slot: 9
	protected abstract void OnInitiate();

	//  Slot: 10
	protected abstract void OnUpdate();

	// RVA: 0x14643F0 Offset: 0x14643F0 VA: 0x14643F0
	protected void LogWarning(string message) { }

	// RVA: 0x14644C0 Offset: 0x14644C0 VA: 0x14644C0
	public static Transform ContainsDuplicateBone(IKSolver.Bone[] bones) { }

	// RVA: 0x14645FC Offset: 0x14645FC VA: 0x14645FC
	public static bool HierarchyIsValid(IKSolver.Bone[] bones) { }

	// RVA: 0x1464690 Offset: 0x1464690 VA: 0x1464690
	protected static float PreSolveBones(ref IKSolver.Bone[] bones) { }

	// RVA: 0x1464854 Offset: 0x1464854 VA: 0x1464854
	protected void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Point // TypeDefIndex: 42057
{

	// Fields
	public Transform transform; // 0x10
	[Range(0, 1)]
	public float weight; // 0x18
	public Vector3 solverPosition; // 0x1C
	public Quaternion solverRotation; // 0x28
	public Vector3 defaultLocalPosition; // 0x38
	public Quaternion defaultLocalRotation; // 0x44

	// Methods

	// RVA: 0x146486C Offset: 0x146486C VA: 0x146486C
	public void StoreDefaultLocalState() { }

	// RVA: 0x14648BC Offset: 0x14648BC VA: 0x14648BC
	public void FixTransform() { }

	// RVA: 0x14649B4 Offset: 0x14649B4 VA: 0x14649B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Bone : IKSolver.Point // TypeDefIndex: 42058
{

	// Fields
	public float length; // 0x54
	public float sqrMag; // 0x58
	public Vector3 axis; // 0x5C
	private RotationLimit _rotationLimit; // 0x68
	private bool isLimited; // 0x70

	// Properties
	public RotationLimit rotationLimit { get; set; }

	// Methods

	// RVA: 0x1464A24 Offset: 0x1464A24 VA: 0x1464A24
	public RotationLimit get_rotationLimit() { }

	// RVA: 0x1464B48 Offset: 0x1464B48 VA: 0x1464B48
	public void set_rotationLimit(RotationLimit value) { }

	// RVA: 0x1464BCC Offset: 0x1464BCC VA: 0x1464BCC
	public void Swing(Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x1464E60 Offset: 0x1464E60 VA: 0x1464E60
	public static void SolverSwing(IKSolver.Bone[] bones, int index, Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x1465140 Offset: 0x1465140 VA: 0x1465140
	public void Swing2D(Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x1465358 Offset: 0x1465358 VA: 0x1465358
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Node : IKSolver.Point // TypeDefIndex: 42059
{

	// Fields
	public float length; // 0x54
	public float effectorPositionWeight; // 0x58
	public float effectorRotationWeight; // 0x5C
	public Vector3 offset; // 0x60

	// Methods

	// RVA: 0x1465410 Offset: 0x1465410 VA: 0x1465410
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class UpdateDelegate : MulticastDelegate // TypeDefIndex: 42060
{

	// Methods

	// RVA: 0x14654D8 Offset: 0x14654D8 VA: 0x14654D8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1465578 Offset: 0x1465578 VA: 0x1465578 Slot: 13
	public virtual void Invoke();

	// RVA: 0x146558C Offset: 0x146558C VA: 0x146558C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14655E4 Offset: 0x14655E4 VA: 0x14655E4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class IterationDelegate : MulticastDelegate // TypeDefIndex: 42061
{

	// Methods

	// RVA: 0x1465660 Offset: 0x1465660 VA: 0x1465660
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1465704 Offset: 0x1465704 VA: 0x1465704 Slot: 13
	public virtual void Invoke(int i);

	// RVA: 0x1465718 Offset: 0x1465718 VA: 0x1465718 Slot: 14
	public virtual IAsyncResult BeginInvoke(int i, AsyncCallback callback, object object);

	// RVA: 0x14657D4 Offset: 0x14657D4 VA: 0x14657D4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

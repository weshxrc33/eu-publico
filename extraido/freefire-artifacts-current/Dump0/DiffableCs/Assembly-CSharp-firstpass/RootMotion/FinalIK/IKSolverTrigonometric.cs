// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[Serializable]
public class IKSolverTrigonometric : IKSolver // TypeDefIndex: 42067
{

	// Fields
	public Transform target; // 0x58
	[Range(0, 1)]
	public float IKRotationWeight; // 0x60
	public Quaternion IKRotation; // 0x64
	public Vector3 bendNormal; // 0x74
	public IKSolverTrigonometric.TrigonometricBone bone1; // 0x80
	public IKSolverTrigonometric.TrigonometricBone bone2; // 0x88
	public IKSolverTrigonometric.TrigonometricBone bone3; // 0x90
	protected Vector3 weightIKPosition; // 0x98
	protected bool directHierarchy; // 0xA4

	// Methods

	// RVA: 0x1466DE0 Offset: 0x1466DE0 VA: 0x1466DE0
	public void SetBendGoalPosition(Vector3 goalPosition, float weight) { }

	// RVA: 0x1466F70 Offset: 0x1466F70 VA: 0x1466F70
	public void SetBendPlaneToCurrent() { }

	// RVA: 0x1467104 Offset: 0x1467104 VA: 0x1467104
	public void SetIKRotation(Quaternion rotation) { }

	// RVA: 0x1467110 Offset: 0x1467110 VA: 0x1467110
	public void SetIKRotationWeight(float weight) { }

	// RVA: 0x1467130 Offset: 0x1467130 VA: 0x1467130
	public Quaternion GetIKRotation() { }

	// RVA: 0x146713C Offset: 0x146713C VA: 0x146713C
	public float GetIKRotationWeight() { }

	// RVA: 0x1467144 Offset: 0x1467144 VA: 0x1467144 Slot: 5
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x1467260 Offset: 0x1467260 VA: 0x1467260 Slot: 6
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x146739C Offset: 0x146739C VA: 0x146739C Slot: 8
	public override void StoreDefaultLocalState() { }

	// RVA: 0x1467464 Offset: 0x1467464 VA: 0x1467464 Slot: 7
	public override void FixTransforms() { }

	// RVA: 0x14674BC Offset: 0x14674BC VA: 0x14674BC Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x14678FC Offset: 0x14678FC VA: 0x14678FC
	public bool SetChain(Transform bone1, Transform bone2, Transform bone3, Transform root) { }

	// RVA: 0x1467978 Offset: 0x1467978 VA: 0x1467978
	public static void Solve(Transform bone1, Transform bone2, Transform bone3, Vector3 targetPosition, Vector3 bendNormal, float weight) { }

	// RVA: 0x1467EA4 Offset: 0x1467EA4 VA: 0x1467EA4
	private static Vector3 GetDirectionToBendPoint(Vector3 direction, float directionMag, Vector3 bendDirection, float sqrMag1, float sqrMag2) { }

	// RVA: 0x1468050 Offset: 0x1468050 VA: 0x1468050 Slot: 9
	protected override void OnInitiate() { }

	// RVA: 0x1468218 Offset: 0x1468218 VA: 0x1468218
	private bool IsDirectHierarchy() { }

	// RVA: 0x146818C Offset: 0x146818C VA: 0x146818C
	public void InitiateBones() { }

	// RVA: 0x1468330 Offset: 0x1468330 VA: 0x1468330 Slot: 10
	protected override void OnUpdate() { }

	// RVA: 0x1468C10 Offset: 0x1468C10 VA: 0x1468C10 Slot: 11
	protected virtual void OnInitiateVirtual() { }

	// RVA: 0x1468C14 Offset: 0x1468C14 VA: 0x1468C14 Slot: 12
	protected virtual void OnUpdateVirtual() { }

	// RVA: 0x1468C18 Offset: 0x1468C18 VA: 0x1468C18 Slot: 13
	protected virtual void OnPostSolveVirtual() { }

	// RVA: 0x1468A0C Offset: 0x1468A0C VA: 0x1468A0C
	protected Vector3 GetBendDirection(Vector3 IKPosition, Vector3 bendNormal) { }

	// RVA: 0x1466A00 Offset: 0x1466A00 VA: 0x1466A00
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class TrigonometricBone : IKSolver.Bone // TypeDefIndex: 42066
{

	// Fields
	private Quaternion targetToLocalSpace; // 0x74
	private Vector3 defaultLocalBendNormal; // 0x84

	// Methods

	// RVA: 0x1468C1C Offset: 0x1468C1C VA: 0x1468C1C
	public void Initiate(Vector3 childPosition, Vector3 bendNormal) { }

	// RVA: 0x1468D18 Offset: 0x1468D18 VA: 0x1468D18
	public Quaternion GetRotation(Vector3 direction, Vector3 bendNormal) { }

	// RVA: 0x1468DBC Offset: 0x1468DBC VA: 0x1468DBC
	public Vector3 GetBendNormalFromCurrentRotation() { }

	// RVA: 0x1468DF8 Offset: 0x1468DF8 VA: 0x1468DF8
	public void .ctor() { }
}

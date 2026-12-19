// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[Serializable]
public class IKSolverLimb : IKSolverTrigonometric // TypeDefIndex: 42065
{

	// Fields
	public AvatarIKGoal goal; // 0xA8
	public IKSolverLimb.BendModifier bendModifier; // 0xAC
	[Range(0, 1)]
	public float maintainRotationWeight; // 0xB0
	[Range(0, 1)]
	public float bendModifierWeight; // 0xB4
	public Transform bendGoal; // 0xB8
	private bool maintainBendFor1Frame; // 0xC0
	private bool maintainRotationFor1Frame; // 0xC1
	private Quaternion defaultRootRotation; // 0xC4
	private Quaternion parentDefaultRotation; // 0xD4
	private Quaternion bone3RotationBeforeSolve; // 0xE4
	private Quaternion maintainRotation; // 0xF4
	private Quaternion bone3DefaultRotation; // 0x104
	private Vector3 _bendNormal; // 0x114
	private Vector3 animationNormal; // 0x120
	private IKSolverLimb.AxisDirection[] axisDirectionsLeft; // 0x130
	private IKSolverLimb.AxisDirection[] axisDirectionsRight; // 0x138

	// Properties
	private IKSolverLimb.AxisDirection[] axisDirections { get; }

	// Methods

	// RVA: 0x14657E0 Offset: 0x14657E0 VA: 0x14657E0
	public void MaintainRotation() { }

	// RVA: 0x1465834 Offset: 0x1465834 VA: 0x1465834
	public void MaintainBend() { }

	// RVA: 0x1465884 Offset: 0x1465884 VA: 0x1465884 Slot: 11
	protected override void OnInitiateVirtual() { }

	// RVA: 0x1465DE4 Offset: 0x1465DE4 VA: 0x1465DE4 Slot: 12
	protected override void OnUpdateVirtual() { }

	// RVA: 0x1466954 Offset: 0x1466954 VA: 0x1466954 Slot: 13
	protected override void OnPostSolveVirtual() { }

	// RVA: 0x14642C8 Offset: 0x14642C8 VA: 0x14642C8
	public void .ctor() { }

	// RVA: 0x1466B54 Offset: 0x1466B54 VA: 0x1466B54
	public void .ctor(AvatarIKGoal goal) { }

	// RVA: 0x1466BF0 Offset: 0x1466BF0 VA: 0x1466BF0
	private IKSolverLimb.AxisDirection[] get_axisDirections() { }

	// RVA: 0x1465C38 Offset: 0x1465C38 VA: 0x1465C38
	private void StoreAxisDirections(ref IKSolverLimb.AxisDirection[] axisDirections) { }

	// RVA: 0x1465E9C Offset: 0x1465E9C VA: 0x1465E9C
	private Vector3 GetModifiedBendNormal() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public enum BendModifier // TypeDefIndex: 42063
{

	// Fields
	public int value__; // 0x0
	public const IKSolverLimb.BendModifier Animation = 0;
	public const IKSolverLimb.BendModifier Target = 1;
	public const IKSolverLimb.BendModifier Parent = 2;
	public const IKSolverLimb.BendModifier Arm = 3;
	public const IKSolverLimb.BendModifier Goal = 4;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public struct AxisDirection // TypeDefIndex: 42064
{

	// Fields
	public Vector3 direction; // 0x0
	public Vector3 axis; // 0xC
	public float dot; // 0x18

	// Methods

	// RVA: 0x1466C0C Offset: 0x1466C0C VA: 0x1466C0C
	public void .ctor(Vector3 direction, Vector3 axis) { }
}

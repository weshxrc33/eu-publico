// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public abstract class Poser : SolverManager // TypeDefIndex: 42072
{

	// Fields
	public Transform poseRoot; // 0x40
	[Range(0, 1)]
	public float weight; // 0x48
	[Range(0, 1)]
	public float localRotationWeight; // 0x4C
	[Range(0, 1)]
	public float localPositionWeight; // 0x50
	private bool initiated; // 0x54

	// Methods

	//  Slot: 7
	public abstract void AutoMapping();

	// RVA: 0x146AB74 Offset: 0x146AB74 VA: 0x146AB74 Slot: 8
	public virtual void AutoMapping(Transform[] bones) { }

	// RVA: 0x146AB78 Offset: 0x146AB78 VA: 0x146AB78
	public void UpdateManual() { }

	//  Slot: 9
	protected abstract void InitiatePoser();

	//  Slot: 10
	protected abstract void UpdatePoser();

	//  Slot: 11
	protected abstract void FixPoserTransforms();

	// RVA: 0x146ABA8 Offset: 0x146ABA8 VA: 0x146ABA8 Slot: 5
	protected override void UpdateSolver() { }

	// RVA: 0x146AC0C Offset: 0x146AC0C VA: 0x146AC0C Slot: 4
	protected override void InitiateSolver() { }

	// RVA: 0x146AC54 Offset: 0x146AC54 VA: 0x146AC54 Slot: 6
	protected override void FixTransforms() { }

	// RVA: 0x146AB64 Offset: 0x146AB64 VA: 0x146AB64
	protected void .ctor() { }
}

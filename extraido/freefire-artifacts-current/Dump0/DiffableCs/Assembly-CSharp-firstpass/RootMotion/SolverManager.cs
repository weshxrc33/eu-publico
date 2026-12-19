// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion
public class SolverManager : MonoBehaviour // TypeDefIndex: 42050
{

	// Fields
	[Tooltip("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
	public bool fixTransforms; // 0x20
	private Animator animator; // 0x28
	private Animation legacy; // 0x30
	private bool updateFrame; // 0x38
	private bool componentInitiated; // 0x39
	private bool skipSolverUpdate; // 0x3A

	// Properties
	private bool animatePhysics { get; }
	private bool isAnimated { get; }

	// Methods

	// RVA: 0x1462AB4 Offset: 0x1462AB4 VA: 0x1462AB4 Slot: 4
	protected virtual void InitiateSolver() { }

	// RVA: 0x1462AB8 Offset: 0x1462AB8 VA: 0x1462AB8 Slot: 5
	protected virtual void UpdateSolver() { }

	// RVA: 0x1462ABC Offset: 0x1462ABC VA: 0x1462ABC Slot: 6
	protected virtual void FixTransforms() { }

	// RVA: 0x1462AC0 Offset: 0x1462AC0 VA: 0x1462AC0
	private void OnDisable() { }

	// RVA: 0x1462BF0 Offset: 0x1462BF0 VA: 0x1462BF0
	private void Start() { }

	// RVA: 0x1462C4C Offset: 0x1462C4C VA: 0x1462C4C
	private bool get_animatePhysics() { }

	// RVA: 0x1462B94 Offset: 0x1462B94 VA: 0x1462B94
	private void Initiate() { }

	// RVA: 0x1463100 Offset: 0x1463100 VA: 0x1463100
	private void Update() { }

	// RVA: 0x1462D68 Offset: 0x1462D68 VA: 0x1462D68
	private void FindAnimatorRecursive(Transform t, bool findInChildren) { }

	// RVA: 0x1463158 Offset: 0x1463158 VA: 0x1463158
	private bool get_isAnimated() { }

	// RVA: 0x1463224 Offset: 0x1463224 VA: 0x1463224
	private void FixedUpdate() { }

	// RVA: 0x1463290 Offset: 0x1463290 VA: 0x1463290
	private void LateUpdate() { }

	// RVA: 0x14632E8 Offset: 0x14632E8 VA: 0x14632E8
	public void .ctor() { }
}

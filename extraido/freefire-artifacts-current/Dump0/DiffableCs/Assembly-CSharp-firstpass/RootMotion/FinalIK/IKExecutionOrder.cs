// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public class IKExecutionOrder : MonoBehaviour // TypeDefIndex: 42055
{

	// Fields
	[Tooltip("The IK components, assign in the order in which you wish to update them.")]
	public IK[] IKComponents; // 0x20
	[Tooltip("Optional. Assign it if you are using 'Animate Physics' as the Update Mode.")]
	public Animator animator; // 0x28
	private bool fixedFrame; // 0x30

	// Properties
	private bool animatePhysics { get; }

	// Methods

	// RVA: 0x1463CDC Offset: 0x1463CDC VA: 0x1463CDC
	private bool get_animatePhysics() { }

	// RVA: 0x1463DA4 Offset: 0x1463DA4 VA: 0x1463DA4
	private void Start() { }

	// RVA: 0x1463E00 Offset: 0x1463E00 VA: 0x1463E00
	private void Update() { }

	// RVA: 0x1463F74 Offset: 0x1463F74 VA: 0x1463F74
	private void FixedUpdate() { }

	// RVA: 0x1464044 Offset: 0x1464044 VA: 0x1464044
	private void LateUpdate() { }

	// RVA: 0x1463ECC Offset: 0x1463ECC VA: 0x1463ECC
	private void FixTransforms() { }

	// RVA: 0x14641D0 Offset: 0x14641D0 VA: 0x14641D0
	public void .ctor() { }
}

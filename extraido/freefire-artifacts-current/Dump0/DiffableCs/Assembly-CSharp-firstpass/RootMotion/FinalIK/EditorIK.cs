// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[ExecuteInEditMode]
public class EditorIK : MonoBehaviour // TypeDefIndex: 42088
{

	// Fields
	[Tooltip("If slot assigned, will update Animator before IK.")]
	public Animator animator; // 0x20
	[Tooltip("Create/Final IK/Editor IK Pose")]
	public EditorIKPose defaultPose; // 0x28
	[HideInInspector]
	public Transform[] bones; // 0x30
	[CompilerGenerated]
	private IK <ik>k__BackingField; // 0x38

	// Properties
	public IK ik { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x147106C Offset: 0x147106C VA: 0x147106C
	public IK get_ik() { }

	[CompilerGenerated]
	// RVA: 0x1471074 Offset: 0x1471074 VA: 0x1471074
	private void set_ik(IK value) { }

	// RVA: 0x147107C Offset: 0x147107C VA: 0x147107C
	private void OnEnable() { }

	// RVA: 0x1471294 Offset: 0x1471294 VA: 0x1471294
	private void OnDisable() { }

	// RVA: 0x1471594 Offset: 0x1471594 VA: 0x1471594
	private void OnDestroy() { }

	// RVA: 0x1471778 Offset: 0x1471778 VA: 0x1471778
	public void StoreDefaultPose() { }

	// RVA: 0x1471960 Offset: 0x1471960 VA: 0x1471960
	public bool Initiate() { }

	// RVA: 0x1471C18 Offset: 0x1471C18 VA: 0x1471C18
	public void Update() { }

	// RVA: 0x1471F5C Offset: 0x1471F5C VA: 0x1471F5C
	public void .ctor() { }
}

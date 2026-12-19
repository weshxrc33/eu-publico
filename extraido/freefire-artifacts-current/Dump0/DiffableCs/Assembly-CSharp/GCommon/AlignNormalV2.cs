// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteAlways]
public class AlignNormalV2 : MonoBehaviour // TypeDefIndex: 38711
{

	// Fields
	public GameObject Target; // 0x20
	public float RayLength; // 0x28
	public LayerMask LayerMask; // 0x2C
	public Vector3 RayCastoffset; // 0x30
	public Vector3 Rotation; // 0x3C
	public Vector3 Offset; // 0x48
	public bool IsMovable; // 0x54
	public bool IgnoreSLevelObject; // 0x55
	public bool NoGroundSnapping; // 0x56
	public bool RotateAsTarget; // 0x57
	public bool RotateAsTarget_KeepXZHeading; // 0x58
	public float ParticleRotate; // 0x5C
	private ParticleSystem[] m_AlignParticles; // 0x60
	private ParticleSystem.MainModule[] m_Mains; // 0x68
	private Matrix4x4 m_CacheLocalToWorld; // 0x70
	private RaycastHit[] hitInfos; // 0xB0

	// Methods

	// RVA: 0x711DB44 Offset: 0x711DB44 VA: 0x711DB44
	private void Start() { }

	// RVA: 0x711E578 Offset: 0x711E578 VA: 0x711E578
	private void Update() { }

	// RVA: 0x711E610 Offset: 0x711E610 VA: 0x711E610
	public void OnUpdate() { }

	// RVA: 0x711DB68 Offset: 0x711DB68 VA: 0x711DB68
	private void AttachParticle() { }

	// RVA: 0x711E6A8 Offset: 0x711E6A8 VA: 0x711E6A8
	private void RotateParticles() { }

	// RVA: 0x711EA00 Offset: 0x711EA00 VA: 0x711EA00
	private void BubbleSortByDistance(RaycastHit[] hits, int n) { }

	// RVA: 0x711EB60 Offset: 0x711EB60 VA: 0x711EB60
	private bool IsSLevelObject(Collider collider) { }

	// RVA: 0x711E85C Offset: 0x711E85C VA: 0x711E85C
	private static float SignedAngle360(Vector3 from, Vector3 to, Vector3 up) { }

	// RVA: 0x711DC80 Offset: 0x711DC80 VA: 0x711DC80
	private void UpdateImp() { }

	// RVA: 0x711ED00 Offset: 0x711ED00 VA: 0x711ED00
	public void .ctor() { }
}

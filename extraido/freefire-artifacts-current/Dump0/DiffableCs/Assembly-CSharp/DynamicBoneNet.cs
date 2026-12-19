// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("Dynamic Bone/DynamicBoneNet")]
public class DynamicBoneNet : DynamicBone // TypeDefIndex: 574
{

	// Fields
	private Dictionary<int, List<DynamicBoneNet.Particle>> m_ParticleDic; // 0x170
	private List<Transform> m_RootChildren; // 0x178
	private SortedDictionary<string, Transform> m_ChildSortedDic; // 0x180
	private Vector3 m_currentScale; // 0x188

	// Methods

	// RVA: 0x4B22350 Offset: 0x4B22350 VA: 0x4B22350
	private void Start() { }

	// RVA: 0x4B22420 Offset: 0x4B22420 VA: 0x4B22420
	private void Update() { }

	// RVA: 0x4B22670 Offset: 0x4B22670 VA: 0x4B22670
	private void LateUpdate() { }

	// RVA: 0x4B226D8 Offset: 0x4B226D8 VA: 0x4B226D8
	private void CheckDistance() { }

	// RVA: 0x4B22D74 Offset: 0x4B22D74 VA: 0x4B22D74
	private void OnEnable() { }

	// RVA: 0x4B22DA4 Offset: 0x4B22DA4 VA: 0x4B22DA4
	private void OnDisable() { }

	// RVA: 0x4B22DD4 Offset: 0x4B22DD4 VA: 0x4B22DD4
	private void OnValidate() { }

	// RVA: 0x4B228D4 Offset: 0x4B228D4 VA: 0x4B228D4
	private void UpdateDynamicBones(float t) { }

	// RVA: 0x4B24700 Offset: 0x4B24700 VA: 0x4B24700 Slot: 4
	public override void SetupParticles() { }

	// RVA: 0x4B24F18 Offset: 0x4B24F18 VA: 0x4B24F18
	private void AppendParticles(Transform b, int parentIndex, float boneLength, List<DynamicBoneNet.Particle> particleList, int listIndex) { }

	// RVA: 0x4B25924 Offset: 0x4B25924 VA: 0x4B25924
	private Vector3 LinePointProjection(Vector3 P, Vector3 A, Vector3 B) { }

	// RVA: 0x4B2598C Offset: 0x4B2598C VA: 0x4B2598C Slot: 5
	public override void InitTransforms() { }

	// RVA: 0x4B25B40 Offset: 0x4B25B40 VA: 0x4B25B40 Slot: 6
	public override void ResetParticlesPosition() { }

	// RVA: 0x4B22F28 Offset: 0x4B22F28 VA: 0x4B22F28
	private void UpdateParticles1() { }

	// RVA: 0x4B23230 Offset: 0x4B23230 VA: 0x4B23230
	private void UpdateParticles2(bool useColliderCache = false) { }

	// RVA: 0x4B23EE8 Offset: 0x4B23EE8 VA: 0x4B23EE8
	private void SkipUpdateParticles() { }

	// RVA: 0x4B243D4 Offset: 0x4B243D4 VA: 0x4B243D4
	private void ApplyParticlesToTransforms() { }

	// RVA: 0x4B25D5C Offset: 0x4B25D5C VA: 0x4B25D5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Particle // TypeDefIndex: 572
{

	// Fields
	public Transform m_Transform; // 0x10
	public int m_ParentIndex; // 0x18
	public float m_Damping; // 0x1C
	public float m_Elasticity; // 0x20
	public float m_Stiffness; // 0x24
	public float m_Inert; // 0x28
	public float m_Radius; // 0x2C
	public float m_BoneLength; // 0x30
	public DynamicBoneNet.Particle m_ColomnParent; // 0x38
	public DynamicBoneNet.Particle m_RowParent; // 0x40
	public float m_Length2Parent; // 0x48
	public float m_Length2NetParent; // 0x4C
	public Vector3 m_Position; // 0x50
	public Vector3 m_PrevPosition; // 0x5C
	public Vector3 m_EndOffset; // 0x68
	public Vector3 m_InitLocalPosition; // 0x74
	public Quaternion m_InitLocalRotation; // 0x80

	// Methods

	// RVA: 0x4B2582C Offset: 0x4B2582C VA: 0x4B2582C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 573
{

	// Fields
	public Transform b; // 0x10

	// Methods

	// RVA: 0x4B25824 Offset: 0x4B25824 VA: 0x4B25824
	public void .ctor() { }

	// RVA: 0x4B25ECC Offset: 0x4B25ECC VA: 0x4B25ECC
	internal bool <AppendParticles>b__0(Transform temp) { }
}

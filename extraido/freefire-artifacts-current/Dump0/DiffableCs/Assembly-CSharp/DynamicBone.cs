// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour // TypeDefIndex: 568
{

	// Fields
	public Transform m_Root; // 0x20
	public float m_UpdateRate; // 0x28
	[Range(0, 1)]
	public float m_Damping; // 0x2C
	public AnimationCurve m_DampingDistrib; // 0x30
	[Range(0, 1)]
	public float m_Elasticity; // 0x38
	public AnimationCurve m_ElasticityDistrib; // 0x40
	[Range(0, 1)]
	public float m_Stiffness; // 0x48
	public AnimationCurve m_StiffnessDistrib; // 0x50
	[Range(0, 1)]
	public float m_Inert; // 0x58
	public AnimationCurve m_InertDistrib; // 0x60
	public float m_Radius; // 0x68
	public AnimationCurve m_RadiusDistrib; // 0x70
	public float m_EndLength; // 0x78
	public Vector3 m_EndOffset; // 0x7C
	public Vector3 m_Gravity; // 0x88
	public Vector3 m_Force; // 0x94
	public List<DynamicBoneCollider> m_Colliders; // 0xA0
	public DynamicBoneAngleLimit[] m_AngleLimits; // 0xA8
	public List<Transform> m_Exclusions; // 0xB0
	public List<Transform> m_ValidBones; // 0xB8
	public bool m_AnimationControlled; // 0xC0
	public bool m_Permanant; // 0xC1
	private float m_DumbTime; // 0xC4
	private float m_OrginalStiffness; // 0xC8
	[CompilerGenerated]
	private bool <FullInert>k__BackingField; // 0xCC
	public DynamicBone.FreezeAxis m_FreezeAxis; // 0xD0
	public bool m_DistantDisable; // 0xD4
	public Transform m_ReferenceObject; // 0xD8
	public float m_DistanceToObject; // 0xE0
	public Vector3 m_RandomAcceleration; // 0xE4
	public int m_RandomAccelerationInterval; // 0xF0
	protected int m_RAIndex; // 0xF4
	protected int m_RALerpCount; // 0xF8
	protected Vector3 m_LocalGravity; // 0xFC
	protected Vector3 m_ObjectMove; // 0x108
	protected Vector3 m_ObjectPrevPosition; // 0x114
	protected int m_RandomAccelerationCount; // 0x120
	protected float m_BoneTotalLength; // 0x124
	protected float m_ObjectScale; // 0x128
	protected float m_Time; // 0x12C
	protected float m_Weight; // 0x130
	protected bool m_DistantDisabled; // 0x134
	protected bool m_Rand; // 0x135
	private Vector3 m_CurrentRandomAcceleration; // 0x138
	private int m_PreUpdateCount; // 0x144
	public bool m_UseRandomForce; // 0x148
	public bool m_RemoveWhenUMARebuild; // 0x149
	public float m_MaxMoveDelta; // 0x14C
	private List<DynamicBone.Particle> m_Particles; // 0x150
	private float m_DeltaTime; // 0x158
	protected DynamicBone.CachedCollider[] m_CachedColliders; // 0x160
	protected int m_CachedColliderCount; // 0x168
	public DynamicBone.UpdateMode m_UpdateMode; // 0x16C

	// Properties
	public bool FullInert { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4B1CBC8 Offset: 0x4B1CBC8 VA: 0x4B1CBC8
	public bool get_FullInert() { }

	[CompilerGenerated]
	// RVA: 0x4B1CBD0 Offset: 0x4B1CBD0 VA: 0x4B1CBD0
	public void set_FullInert(bool value) { }

	// RVA: 0x4B1CBD8 Offset: 0x4B1CBD8 VA: 0x4B1CBD8
	private void PreUpdate() { }

	// RVA: 0x4B1CC38 Offset: 0x4B1CC38 VA: 0x4B1CC38
	private void Start() { }

	// RVA: 0x4B1CC84 Offset: 0x4B1CC84 VA: 0x4B1CC84
	private void FixedUpdate() { }

	// RVA: 0x4B1CCF8 Offset: 0x4B1CCF8 VA: 0x4B1CCF8
	private void Update() { }

	// RVA: 0x4B1CD6C Offset: 0x4B1CD6C VA: 0x4B1CD6C
	private void Awake() { }

	// RVA: 0x4B1CD70 Offset: 0x4B1CD70 VA: 0x4B1CD70
	public void ResetDumbTime() { }

	// RVA: 0x4B1CDB4 Offset: 0x4B1CDB4 VA: 0x4B1CDB4
	private void LateUpdate() { }

	// RVA: 0x4B1D24C Offset: 0x4B1D24C VA: 0x4B1D24C
	private void Prepare(bool useAngleLimit) { }

	// RVA: 0x4B1D050 Offset: 0x4B1D050 VA: 0x4B1D050
	private void CheckDistance() { }

	// RVA: 0x4B1DBD4 Offset: 0x4B1DBD4 VA: 0x4B1DBD4
	private void OnEnable() { }

	// RVA: 0x4B1DC04 Offset: 0x4B1DC04 VA: 0x4B1DC04
	private void OnDisable() { }

	// RVA: 0x4B1DC34 Offset: 0x4B1DC34 VA: 0x4B1DC34
	private void OnValidate() { }

	// RVA: 0x4B1CFC4 Offset: 0x4B1CFC4 VA: 0x4B1CFC4
	public void SetWeight(float w) { }

	// RVA: 0x4B1DD88 Offset: 0x4B1DD88 VA: 0x4B1DD88
	public float GetWeight() { }

	// RVA: 0x4B1D4B4 Offset: 0x4B1D4B4 VA: 0x4B1D4B4
	private void UpdateDynamicBones(float t, bool useAngleLimit) { }

	// RVA: 0x4B1F4FC Offset: 0x4B1F4FC VA: 0x4B1F4FC Slot: 4
	public virtual void SetupParticles() { }

	// RVA: 0x4B1F884 Offset: 0x4B1F884 VA: 0x4B1F884
	private void AppendParticles(Transform b, int parentIndex, float boneLength) { }

	// RVA: 0x4B20188 Offset: 0x4B20188 VA: 0x4B20188 Slot: 5
	public virtual void InitTransforms() { }

	// RVA: 0x4B202B0 Offset: 0x4B202B0 VA: 0x4B202B0 Slot: 6
	public virtual void ResetParticlesPosition() { }

	// RVA: 0x4B1E104 Offset: 0x4B1E104 VA: 0x4B1E104
	private void UpdateParticles1(float timeVar, int loopIndex) { }

	// RVA: 0x4B1E5C4 Offset: 0x4B1E5C4 VA: 0x4B1E5C4
	private void UpdateParticles2(float timeVar, bool useColliderCache, bool useAngleLimit) { }

	// RVA: 0x4B2042C Offset: 0x4B2042C VA: 0x4B2042C
	private void ApplyAngleLimit(DynamicBone.Particle p, DynamicBone.Particle p0, DynamicBoneAngleLimit limit, float restLength) { }

	// RVA: 0x4B2101C Offset: 0x4B2101C VA: 0x4B2101C
	private void UpdateAngleLimitSolverRotation(DynamicBone.Particle p, DynamicBone.Particle p0) { }

	// RVA: 0x4B1DFE4 Offset: 0x4B1DFE4 VA: 0x4B1DFE4
	private void InitializeAngleLimitSolverRotations() { }

	// RVA: 0x4B2134C Offset: 0x4B2134C VA: 0x4B2134C
	private static void ApplyAxisAngleLimit(Vector3 side, Vector3 up, Vector3 forward, float angleMin, float angleMax, ref Vector3 direction) { }

	// RVA: 0x4B1DD90 Offset: 0x4B1DD90 VA: 0x4B1DD90
	protected void BuildColliderCache() { }

	// RVA: 0x4B1F068 Offset: 0x4B1F068 VA: 0x4B1F068
	private void SkipUpdateParticles() { }

	// RVA: 0x4B1D93C Offset: 0x4B1D93C VA: 0x4B1D93C
	private void ApplyParticlesToTransforms() { }

	// RVA: 0x4B217D4 Offset: 0x4B217D4 VA: 0x4B217D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FreezeAxis // TypeDefIndex: 563
{

	// Fields
	public int value__; // 0x0
	public const DynamicBone.FreezeAxis None = 0;
	public const DynamicBone.FreezeAxis X = 1;
	public const DynamicBone.FreezeAxis Y = 2;
	public const DynamicBone.FreezeAxis Z = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Particle // TypeDefIndex: 564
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
	public float m_Length2Parent; // 0x34
	public Vector3 m_Position; // 0x38
	public Vector3 m_PrevPosition; // 0x44
	public Vector3 m_EndOffset; // 0x50
	public Vector3 m_InitLocalPosition; // 0x5C
	public Quaternion m_InitLocalRotation; // 0x68
	public Vector3 m_TransformPosition; // 0x78
	public Vector3 m_TransformLocalPosition; // 0x84
	public Quaternion m_TransformRotation; // 0x90
	public Quaternion m_TransformLocalRotation; // 0xA0
	public Quaternion m_SolverRotation; // 0xB0
	public Matrix4x4 m_TransformLocalToWorldMatrix; // 0xC0

	// Methods

	// RVA: 0x4B20090 Offset: 0x4B20090 VA: 0x4B20090
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected struct CachedCollider // TypeDefIndex: 565
{

	// Fields
	public float radius; // 0x0
	public bool isSphere; // 0x4
	public bool isOutside; // 0x5
	public Vector3 p0; // 0x8
	public Vector3 p1; // 0x14
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UpdateMode // TypeDefIndex: 566
{

	// Fields
	public int value__; // 0x0
	public const DynamicBone.UpdateMode Normal = 0;
	public const DynamicBone.UpdateMode AnimatePhysics = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 567
{

	// Fields
	public Transform b; // 0x10

	// Methods

	// RVA: 0x4B20088 Offset: 0x4B20088 VA: 0x4B20088
	public void .ctor() { }

	// RVA: 0x4B21B10 Offset: 0x4B21B10 VA: 0x4B21B10
	internal bool <AppendParticles>b__0(Transform temp) { }
}

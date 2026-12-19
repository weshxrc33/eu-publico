// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("Dynamic Bone/Dynamic Bone Collider")]
public class DynamicBoneCollider : MonoBehaviour // TypeDefIndex: 571
{

	// Fields
	public Vector3 m_Center; // 0x20
	public float m_Radius; // 0x2C
	public float m_Height; // 0x30
	public DynamicBoneCollider.Direction m_Direction; // 0x34
	public DynamicBoneCollider.Bound m_Bound; // 0x38
	private int m_CacheFrame; // 0x3C
	private bool m_FrameEnabled; // 0x40
	private float m_FrameRadius; // 0x44
	private float m_FrameH; // 0x48
	private Vector3 m_FrameP0; // 0x4C
	private Vector3 m_FrameP1; // 0x58

	// Methods

	// RVA: 0x4B2160C Offset: 0x4B2160C VA: 0x4B2160C
	public bool UpdateFrameCache() { }

	// RVA: 0x4B217A0 Offset: 0x4B217A0 VA: 0x4B217A0
	public void GetCachedData(out float radius, out float h, out Vector3 p0, out Vector3 p1) { }

	// RVA: 0x4B21B80 Offset: 0x4B21B80 VA: 0x4B21B80
	private void OnValidate() { }

	// RVA: 0x4B20D40 Offset: 0x4B20D40 VA: 0x4B20D40
	public void Collide(ref Vector3 particlePosition, float particleRadius) { }

	// RVA: 0x4B21B94 Offset: 0x4B21B94 VA: 0x4B21B94
	public void PostCollide(ref Vector3 particlePosition, ref Vector3 parentParticlePosition, float particleRadius) { }

	// RVA: 0x4B20A38 Offset: 0x4B20A38 VA: 0x4B20A38
	public static void OutsideSphere(ref Vector3 particlePosition, float particleRadius, Vector3 sphereCenter, float sphereRadius) { }

	// RVA: 0x4B21E00 Offset: 0x4B21E00 VA: 0x4B21E00
	public static Vector3 OutsideSphereDelta(Vector3 particlePosition, float particleRadius, Vector3 sphereCenter, float sphereRadius) { }

	// RVA: 0x4B21F90 Offset: 0x4B21F90 VA: 0x4B21F90
	public static Vector3 OutsideCapsuleDelta(Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius) { }

	// RVA: 0x4B22268 Offset: 0x4B22268 VA: 0x4B22268
	private static Vector3 LinePointProjection(Vector3 P, Vector3 A, Vector3 B) { }

	// RVA: 0x4B20A94 Offset: 0x4B20A94 VA: 0x4B20A94
	public static void InsideSphere(ref Vector3 particlePosition, float particleRadius, Vector3 sphereCenter, float sphereRadius) { }

	// RVA: 0x4B20AEC Offset: 0x4B20AEC VA: 0x4B20AEC
	public static void OutsideCapsule(ref Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius) { }

	// RVA: 0x4B20C1C Offset: 0x4B20C1C VA: 0x4B20C1C
	public static void InsideCapsule(ref Vector3 particlePosition, float particleRadius, Vector3 capsuleP0, Vector3 capsuleP1, float capsuleRadius) { }

	// RVA: 0x4B222D0 Offset: 0x4B222D0 VA: 0x4B222D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Direction // TypeDefIndex: 569
{

	// Fields
	public int value__; // 0x0
	public const DynamicBoneCollider.Direction X = 0;
	public const DynamicBoneCollider.Direction Y = 1;
	public const DynamicBoneCollider.Direction Z = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Bound // TypeDefIndex: 570
{

	// Fields
	public int value__; // 0x0
	public const DynamicBoneCollider.Bound Outside = 0;
	public const DynamicBoneCollider.Bound Inside = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("HangLib/HangCollider_Capsule")]
public class HangCollider_Capsule : HangCollider // TypeDefIndex: 578
{

	// Fields
	public float ColliCapsuleRadius; // 0x24
	public float ColliCapsuleHeight; // 0x28
	private Vector3 m_CachedPosition; // 0x2C
	private Vector3 m_CachedForward; // 0x38
	private float m_CachedRadius; // 0x44
	private float m_CachedHeight; // 0x48

	// Methods

	// RVA: 0x4B25F5C Offset: 0x4B25F5C VA: 0x4B25F5C
	public void Update() { }

	// RVA: 0x4B260AC Offset: 0x4B260AC VA: 0x4B260AC
	public void Collider_Capsule(ref Vector3 Pos, float Rad, Matrix4x4 simulationFromRenderMatrix, bool hasRenderFromSimulationMatrix) { }

	// RVA: 0x4B268E4 Offset: 0x4B268E4 VA: 0x4B268E4 Slot: 4
	public override HangColliderType GetColliderType() { }

	// RVA: 0x4B268EC Offset: 0x4B268EC VA: 0x4B268EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
public class ClientHitFlyToCenterTrigger : MonoBehaviour // TypeDefIndex: 102
{

	// Fields
	public Vector3 TargetFlyPostion; // 0x20
	public float HitFlySpeedXZ; // 0x2C
	public float HitFlySpeedY; // 0x30
	public float HitFlyTime; // 0x34
	private Transform m_CachedTransform; // 0x38
	private float m_lastHitFlyTime; // 0x40

	// Methods

	// RVA: 0x154BDFC Offset: 0x154BDFC VA: 0x154BDFC
	private void Awake() { }

	// RVA: 0x154BEB4 Offset: 0x154BEB4 VA: 0x154BEB4
	private void OnTriggerStay(Collider other) { }

	// RVA: 0x154C440 Offset: 0x154C440 VA: 0x154C440
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x154C03C Offset: 0x154C03C VA: 0x154C03C
	private void HitFly(Player player) { }

	// RVA: 0x154C5B0 Offset: 0x154C5B0 VA: 0x154C5B0
	public void .ctor() { }
}

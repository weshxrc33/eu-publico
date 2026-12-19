// Dll : Assembly-CSharp.dll
// Namespace: 
public class FootballHitTrigger : MonoBehaviour // TypeDefIndex: 233
{

	// Fields
	private SphereCollider m_HitTrigger; // 0x20
	private Vector3 m_CurMoveVelocity; // 0x28
	private Transform m_CachTransform; // 0x38

	// Methods

	// RVA: 0x15618C0 Offset: 0x15618C0 VA: 0x15618C0
	public void InitTrigger(float triggerRadius) { }

	// RVA: 0x156198C Offset: 0x156198C VA: 0x156198C
	public void UpdateRadius(float triggerRadius) { }

	// RVA: 0x15619B8 Offset: 0x15619B8 VA: 0x15619B8
	public void UpdateMoveVelocity(Vector3 velocity) { }

	// RVA: 0x15619C4 Offset: 0x15619C4 VA: 0x15619C4
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x1561BC4 Offset: 0x1561BC4 VA: 0x1561BC4
	public void .ctor() { }
}

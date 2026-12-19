// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawArrow : MonoBehaviour // TypeDefIndex: 302
{

	// Fields
	[HideInInspector]
	public Transform m_Transform; // 0x20
	public float m_Length; // 0x28
	public Color m_Color; // 0x2C
	public Transform[] m_Target; // 0x40

	// Methods

	// RVA: 0x1FDB160 Offset: 0x1FDB160 VA: 0x1FDB160
	private void Reset() { }

	// RVA: 0x1FDB190 Offset: 0x1FDB190 VA: 0x1FDB190
	private void OnDrawGizmos() { }

	// RVA: 0x1FDB3F0 Offset: 0x1FDB3F0 VA: 0x1FDB3F0
	public static void ForGizmo(Vector3 pos, Vector3 direction, Color color, float arrowHeadLength = 0.25, float arrowHeadAngle = 20) { }

	// RVA: 0x1FDB6C0 Offset: 0x1FDB6C0 VA: 0x1FDB6C0
	public void .ctor() { }
}

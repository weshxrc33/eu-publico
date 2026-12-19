// Dll : Assembly-CSharp.dll
// Namespace: 
public class HangResourcesManager : TSingleton<HangResourcesManager> // TypeDefIndex: 585
{

	// Fields
	private Queue<GameObject> m_hangStrings; // 0x10
	private Queue<GameObject> m_hangPivots; // 0x18
	private Queue<GameObject> m_hangCollider_Capsules; // 0x20
	private Queue<GameObject> m_hangCollider_Planes; // 0x28
	private Queue<GameObject> m_hangCollider_Spheres; // 0x30
	private GameObject m_Parent; // 0x38
	private const int maxHangStringsCapacity = 20;
	private const int maxHangPivotsCapacity = 10;
	private const int maxHangCollider_CapsulesCapacity = 10;
	private const int maxHangCollider_PlanesCapacity = 10;
	private const int maxHangCollider_SpheresCapacity = 10;

	// Methods

	// RVA: 0x4B289D8 Offset: 0x4B289D8 VA: 0x4B289D8
	private void Init() { }

	// RVA: 0x4B28AE4 Offset: 0x4B28AE4 VA: 0x4B28AE4
	public void GetHangString(out GameObject obj, out HangString hangstring) { }

	// RVA: 0x4B28D40 Offset: 0x4B28D40 VA: 0x4B28D40
	public void GetHangPivot(out GameObject obj) { }

	// RVA: 0x4B28F74 Offset: 0x4B28F74 VA: 0x4B28F74
	public void GetHangColliderCapsule(out GameObject obj, out HangCollider_Capsule hangcollidercapsule) { }

	// RVA: 0x4B291D0 Offset: 0x4B291D0 VA: 0x4B291D0
	public void GetHangColliderPlane(out GameObject obj, out HangCollider_Plane hangcolliderplane) { }

	// RVA: 0x4B2942C Offset: 0x4B2942C VA: 0x4B2942C
	public void GetHangColliderSphere(out GameObject obj, out HangCollider_Sphere hangcollidersphere) { }

	// RVA: 0x4B29688 Offset: 0x4B29688 VA: 0x4B29688
	public void RecyleHangString(GameObject obj) { }

	// RVA: 0x4B29818 Offset: 0x4B29818 VA: 0x4B29818
	public void RecyleHangPivot(GameObject obj) { }

	// RVA: 0x4B299A8 Offset: 0x4B299A8 VA: 0x4B299A8
	public void RecyleHangColliderCapsule(GameObject obj) { }

	// RVA: 0x4B29B38 Offset: 0x4B29B38 VA: 0x4B29B38
	public void RecyleHangColliderPlane(GameObject obj) { }

	// RVA: 0x4B29CC8 Offset: 0x4B29CC8 VA: 0x4B29CC8
	public void RecyleHangColliderSphere(GameObject obj) { }

	// RVA: 0x4B29E58 Offset: 0x4B29E58 VA: 0x4B29E58
	public void .ctor() { }
}

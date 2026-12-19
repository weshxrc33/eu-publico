// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class GameObjectRecycleInfo : ObjectPoolCallbackBase // TypeDefIndex: 38771
{

	// Fields
	private GameObject m_GameObject; // 0x18
	private Transform m_Parent; // 0x20
	private bool m_Actived; // 0x28

	// Methods

	// RVA: 0x7148DA4 Offset: 0x7148DA4 VA: 0x7148DA4
	public void Recycle(GameObject go, Transform binRoot) { }

	// RVA: 0x7148B50 Offset: 0x7148B50 VA: 0x7148B50
	public void Restore() { }

	// RVA: 0x71490F4 Offset: 0x71490F4 VA: 0x71490F4 Slot: 8
	public override void OnCollected() { }

	// RVA: 0x71491BC Offset: 0x71491BC VA: 0x71491BC
	public void .ctor() { }
}

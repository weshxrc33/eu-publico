// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class SceneEditEnvironmentPlaneAO // TypeDefIndex: 32509
{

	// Fields
	private int m_LayerMask; // 0x10
	private Dictionary<GameObject, KeyValuePair<ResourceID, GameObject>> m_GoAoDic; // 0x18

	// Methods

	// RVA: 0x562B734 Offset: 0x562B734 VA: 0x562B734
	public void AddPlaneAO(GameObject go, ResourceID resID) { }

	// RVA: 0x562C828 Offset: 0x562C828 VA: 0x562C828
	public void RemovePlaneAO(GameObject go) { }

	// RVA: 0x562C5FC Offset: 0x562C5FC VA: 0x562C5FC
	private GameObject LoadPlaneAO(ResourceID resID, Transform parent) { }

	// RVA: 0x562B020 Offset: 0x562B020 VA: 0x562B020
	public void RefreshAllPlaneAOs() { }

	// RVA: 0x562BA74 Offset: 0x562BA74 VA: 0x562BA74
	private bool ValidPlaneAO(GameObject go) { }

	// RVA: 0x562AA20 Offset: 0x562AA20 VA: 0x562AA20
	public void .ctor() { }
}

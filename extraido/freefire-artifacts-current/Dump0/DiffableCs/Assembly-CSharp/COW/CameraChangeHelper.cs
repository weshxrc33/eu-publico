// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CameraChangeHelper : MonoBehaviour // TypeDefIndex: 32116
{

	// Fields
	private bool m_InWork; // 0x20
	public List<CameraParam> CameraParams; // 0x28

	// Properties
	public bool InWork { get; set; }

	// Methods

	// RVA: 0x5526594 Offset: 0x5526594 VA: 0x5526594
	public bool get_InWork() { }

	// RVA: 0x55265EC Offset: 0x55265EC VA: 0x55265EC
	public void set_InWork(bool value) { }

	// RVA: 0x552664C Offset: 0x552664C VA: 0x552664C
	public void ChangeCameraParams(uint previewType, Camera camera, Transform customTrans, bool keepPreviewType = false) { }

	// RVA: 0x5527240 Offset: 0x5527240 VA: 0x5527240
	private bool ApplyDepth(Camera camera, CameraParam sourceParam) { }

	// RVA: 0x5527340 Offset: 0x5527340 VA: 0x5527340
	public CameraParam GetCameraParam(uint previewType) { }

	// RVA: 0x55274F8 Offset: 0x55274F8 VA: 0x55274F8
	public void .ctor() { }
}

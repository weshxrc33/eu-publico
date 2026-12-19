// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class CameraParam // TypeDefIndex: 32115
{

	// Fields
	public FrontEndPreviewTypeForCameraChange PreviewType; // 0x10
	public bool ChangeCustomCamera; // 0x14
	public Camera CustomCamera; // 0x18
	public bool ChangeCustomVirtualCamera; // 0x20
	public List<CinemachineVirtualCamera> CustomVirtualCamera; // 0x28
	public Vector3 Position; // 0x30
	public bool UsePosition; // 0x3C
	public Vector3 Rotation; // 0x40
	public bool UseRotation; // 0x4C
	public float FieldOfView; // 0x50
	public float ClippingPanelFar; // 0x54
	public float ClippingPanelNear; // 0x58
	public bool UseClippingPanelNear; // 0x5C
	public float Depth; // 0x60
	public bool UseDepth; // 0x64

	// Methods

	// RVA: 0x5526580 Offset: 0x5526580 VA: 0x5526580
	public void .ctor() { }
}

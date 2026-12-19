// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCBasicCameraObject : MonoBehaviour // TypeDefIndex: 32751
{

	// Fields
	public GameObject Perspective; // 0x20
	public GameObject Orthogonal; // 0x28
	private bool m_Selected; // 0x30
	private GEKOLGOFKED m_CameraProjectionMode; // 0x34
	private float m_Fov; // 0x38
	private float m_OrthogonalSize; // 0x3C

	// Properties
	public GEKOLGOFKED CameraProjectionMode { get; set; }
	public float Fov { get; set; }
	public float OrthogonalSize { get; set; }

	// Methods

	// RVA: 0x5701640 Offset: 0x5701640 VA: 0x5701640
	public void SetSelected(bool selected) { }

	// RVA: 0x57016E8 Offset: 0x57016E8 VA: 0x57016E8
	public void set_CameraProjectionMode(GEKOLGOFKED value) { }

	// RVA: 0x5701798 Offset: 0x5701798 VA: 0x5701798
	public GEKOLGOFKED get_CameraProjectionMode() { }

	// RVA: 0x57017F8 Offset: 0x57017F8 VA: 0x57017F8
	public void set_Fov(float value) { }

	// RVA: 0x5701920 Offset: 0x5701920 VA: 0x5701920
	public float get_Fov() { }

	// RVA: 0x5701980 Offset: 0x5701980 VA: 0x5701980
	public void set_OrthogonalSize(float value) { }

	// RVA: 0x5701AA4 Offset: 0x5701AA4 VA: 0x5701AA4
	public float get_OrthogonalSize() { }

	// RVA: 0x5701B04 Offset: 0x5701B04 VA: 0x5701B04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
public class IIVFloatingLand : MonoBehaviour // TypeDefIndex: 13698
{

	// Fields
	public GameObject Model; // 0x20
	public SceneGraphicsOverride Fog; // 0x28
	public List<IIVFloatingLandEggCameraFilter> CameraFilters; // 0x30
	public Vector3 MapCenterPos; // 0x38
	private bool m_Notice; // 0x44
	private PGPMAGIKKHH m_CurEggType; // 0x48
	private Dictionary<uint, IIVFloatingLandEggCameraFilter> m_CameraFilterDict; // 0x50

	// Methods

	// RVA: 0x68E6738 Offset: 0x68E6738 VA: 0x68E6738
	private void Awake() { }

	// RVA: 0x68E693C Offset: 0x68E693C VA: 0x68E693C
	private void Update() { }

	// RVA: 0x68E6F34 Offset: 0x68E6F34 VA: 0x68E6F34
	private void OnEnable() { }

	// RVA: 0x68E6CD0 Offset: 0x68E6CD0 VA: 0x68E6CD0
	private void SetCurCameraFilter() { }

	// RVA: 0x68E6F90 Offset: 0x68E6F90 VA: 0x68E6F90
	public void .ctor() { }
}

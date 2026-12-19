// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCBasicCameraEntity : MonoBehaviour // TypeDefIndex: 32983
{

	// Fields
	private UGCBasicCameraRepItem m_BasicCameraRepItem; // 0x20
	private UGCTransformRepItem m_TransformRepItem; // 0x28
	private Player m_MountPlayer; // 0x30
	private GDKBIHNOKBH m_MountObserver; // 0x38
	public string EntityID; // 0x40
	private UGCTransformModule m_TrsModule; // 0x48
	private Camera m_Camera; // 0x50
	private Transform m_CachedCameraTrs; // 0x58
	private Transform m_CachedTrs; // 0x60

	// Properties
	private UGCTransformModule TrsModule { get; }
	public Vector3 WorldPos { get; }
	public Quaternion WorldRot { get; }
	public float Fov { get; }
	public int CameraProjectionMode { get; }
	public float OrthographicSize { get; }
	public int CullingMask { get; }
	private Camera Camera { get; }
	private Transform CachedCameraTrs { get; }
	private Transform CachedTrs { get; }

	// Methods

	// RVA: 0x57CFFE0 Offset: 0x57CFFE0 VA: 0x57CFFE0
	private UGCTransformModule get_TrsModule() { }

	// RVA: 0x57D0188 Offset: 0x57D0188 VA: 0x57D0188
	public Vector3 get_WorldPos() { }

	// RVA: 0x57D0260 Offset: 0x57D0260 VA: 0x57D0260
	public Quaternion get_WorldRot() { }

	// RVA: 0x57D0338 Offset: 0x57D0338 VA: 0x57D0338
	public float get_Fov() { }

	// RVA: 0x57D03B0 Offset: 0x57D03B0 VA: 0x57D03B0
	public int get_CameraProjectionMode() { }

	// RVA: 0x57D0428 Offset: 0x57D0428 VA: 0x57D0428
	public float get_OrthographicSize() { }

	// RVA: 0x57D04A0 Offset: 0x57D04A0 VA: 0x57D04A0
	public int get_CullingMask() { }

	// RVA: 0x57D0510 Offset: 0x57D0510 VA: 0x57D0510
	private Camera get_Camera() { }

	// RVA: 0x57D062C Offset: 0x57D062C VA: 0x57D062C
	private Transform get_CachedCameraTrs() { }

	// RVA: 0x57D0738 Offset: 0x57D0738 VA: 0x57D0738
	private Transform get_CachedTrs() { }

	// RVA: 0x57D083C Offset: 0x57D083C VA: 0x57D083C
	private void OnDestroy() { }

	// RVA: 0x57D08E4 Offset: 0x57D08E4 VA: 0x57D08E4
	private void Update() { }

	// RVA: 0x57D0B6C Offset: 0x57D0B6C VA: 0x57D0B6C
	public static UGCBasicCameraEntity Create(string entityID) { }

	// RVA: 0x57D1028 Offset: 0x57D1028 VA: 0x57D1028
	private void CameraProjectionModeChangeEvent(int newValue) { }

	// RVA: 0x57D10C0 Offset: 0x57D10C0 VA: 0x57D10C0
	private void FovChangeEvent(float newValue) { }

	// RVA: 0x57D1164 Offset: 0x57D1164 VA: 0x57D1164
	private void OrthographicSizeChangeEvent(float newValue) { }

	// RVA: 0x57D1208 Offset: 0x57D1208 VA: 0x57D1208
	private void CullingMaskChangeEvent(int newValue) { }

	// RVA: 0x57D1318 Offset: 0x57D1318 VA: 0x57D1318
	private void LocalPositionChangeEvent(Vector3 newValue) { }

	// RVA: 0x57D1488 Offset: 0x57D1488 VA: 0x57D1488
	private void LocalRotationQChangeEvent(Quaternion newValue) { }

	// RVA: 0x57D1604 Offset: 0x57D1604 VA: 0x57D1604
	private void OnParentChange(string parentEntityID) { }

	[IDTag(1)]
	// RVA: 0x57D1C30 Offset: 0x57D1C30 VA: 0x57D1C30
	public void Mount(Player mountPlayer) { }

	[IDTag(1)]
	// RVA: 0x57D1D44 Offset: 0x57D1D44 VA: 0x57D1D44
	public void UnMount(Player mountPlayer) { }

	[IDTag(0)]
	// RVA: 0x57D1E58 Offset: 0x57D1E58 VA: 0x57D1E58
	public void Mount(GDKBIHNOKBH mountObserver) { }

	[IDTag(0)]
	// RVA: 0x57D1EE0 Offset: 0x57D1EE0 VA: 0x57D1EE0
	public void UnMount(GDKBIHNOKBH mountObserver) { }

	// RVA: 0x57D09B8 Offset: 0x57D09B8 VA: 0x57D09B8
	private bool IsValid(bool force = false) { }

	// RVA: 0x57D1F68 Offset: 0x57D1F68 VA: 0x57D1F68
	public void .ctor() { }
}

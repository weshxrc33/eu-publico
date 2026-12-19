// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBasicCameraRepItem // TypeDefIndex: 13933
{

	// Fields
	public const int PROP_ID_CAMERAPROJECTIONMODE = -449000;
	public const int PROP_ID_FOV = -449001;
	public const int PROP_ID_ORTHOGRAPHICSIZE = -449002;
	public const int PROP_ID_CULLINGMASK = -449003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnCameraProjectionModeChangeEvent; // 0x18
	public Action<float> OnFovChangeEvent; // 0x20
	public Action<float> OnOrthographicSizeChangeEvent; // 0x28
	public Action<int> OnCullingMaskChangeEvent; // 0x30
	[CompilerGenerated]
	private int <CameraProjectionMode>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Fov>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <OrthographicSize>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <CullingMask>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public int CameraProjectionMode { get; set; }
	public float Fov { get; set; }
	public float OrthographicSize { get; set; }
	public int CullingMask { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EADD5C Offset: 0x6EADD5C VA: 0x6EADD5C
	public int get_CameraProjectionMode() { }

	[CompilerGenerated]
	// RVA: 0x6EADD64 Offset: 0x6EADD64 VA: 0x6EADD64
	private void set_CameraProjectionMode(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EADD6C Offset: 0x6EADD6C VA: 0x6EADD6C
	public float get_Fov() { }

	[CompilerGenerated]
	// RVA: 0x6EADD74 Offset: 0x6EADD74 VA: 0x6EADD74
	private void set_Fov(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EADD7C Offset: 0x6EADD7C VA: 0x6EADD7C
	public float get_OrthographicSize() { }

	[CompilerGenerated]
	// RVA: 0x6EADD84 Offset: 0x6EADD84 VA: 0x6EADD84
	private void set_OrthographicSize(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EADD8C Offset: 0x6EADD8C VA: 0x6EADD8C
	public int get_CullingMask() { }

	[CompilerGenerated]
	// RVA: 0x6EADD94 Offset: 0x6EADD94 VA: 0x6EADD94
	private void set_CullingMask(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EADD9C Offset: 0x6EADD9C VA: 0x6EADD9C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EADDA4 Offset: 0x6EADDA4 VA: 0x6EADDA4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EADDAC Offset: 0x6EADDAC VA: 0x6EADDAC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EADF84 Offset: 0x6EADF84 VA: 0x6EADF84
	public void OnDestroy() { }

	// RVA: 0x6EAE0AC Offset: 0x6EAE0AC VA: 0x6EAE0AC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

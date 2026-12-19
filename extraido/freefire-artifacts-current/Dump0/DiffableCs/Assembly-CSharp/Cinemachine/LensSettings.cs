// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[Serializable]
public struct LensSettings // TypeDefIndex: 1498
{

	// Fields
	public static LensSettings Default; // 0x0
	[Tooltip("This is the camera view in vertical degrees. For cinematic people, a 50mm lens on a super-35mm sensor would equal a 19.6 degree FOV")]
	[Range(1, 179)]
	public float FieldOfView; // 0x0
	[Tooltip("When using an orthographic camera, this defines the half-height, in world coordinates, of the camera view.")]
	public float OrthographicSize; // 0x4
	[Tooltip("This defines the near region in the renderable range of the camera frustum. Raising this value will stop the game from drawing things near the camera, which can sometimes come in handy.  Larger values will also increase your shadow resolution.")]
	public float NearClipPlane; // 0x8
	[Tooltip("This defines the far region of the renderable range of the camera frustum. Typically you want to set this value as low as possible without cutting off desired distant objects")]
	public float FarClipPlane; // 0xC
	[Range(-180, 180)]
	[Tooltip("Camera Z roll, or tilt, in degrees.")]
	public float Dutch; // 0x10
	[CompilerGenerated]
	private bool <Orthographic>k__BackingField; // 0x14
	[CompilerGenerated]
	private bool <IsPhysicalCamera>k__BackingField; // 0x15
	[CompilerGenerated]
	private Vector2 <SensorSize>k__BackingField; // 0x18
	public Vector2 LensShift; // 0x20

	// Properties
	public bool Orthographic { get; set; }
	public bool IsPhysicalCamera { get; set; }
	public Vector2 SensorSize { get; set; }
	public float Aspect { get; }

	// Methods

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20FC0C4 Offset: 0x20FC0C4 VA: 0x20FC0C4
	public bool get_Orthographic() { }

	[CompilerGenerated]
	// RVA: 0x20FC0D4 Offset: 0x20FC0D4 VA: 0x20FC0D4
	public void set_Orthographic(bool value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20FC0E4 Offset: 0x20FC0E4 VA: 0x20FC0E4
	public bool get_IsPhysicalCamera() { }

	[CompilerGenerated]
	// RVA: 0x20FC0F4 Offset: 0x20FC0F4 VA: 0x20FC0F4
	public void set_IsPhysicalCamera(bool value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20FC104 Offset: 0x20FC104 VA: 0x20FC104
	public Vector2 get_SensorSize() { }

	[CompilerGenerated]
	// RVA: 0x20FC114 Offset: 0x20FC114 VA: 0x20FC114
	public void set_SensorSize(Vector2 value) { }

	// RVA: 0x20FC124 Offset: 0x20FC124 VA: 0x20FC124
	public float get_Aspect() { }

	// RVA: 0x20FC2B4 Offset: 0x20FC2B4 VA: 0x20FC2B4
	public static LensSettings FromCamera(Camera fromCamera) { }

	// RVA: 0x20FBDAC Offset: 0x20FBDAC VA: 0x20FBDAC
	public void SnapshotCameraReadOnlyProperties(Camera camera) { }

	// RVA: 0x20FC410 Offset: 0x20FC410 VA: 0x20FC410
	public void SnapshotCameraReadOnlyProperties(ref LensSettings lens) { }

	// RVA: 0x20FC578 Offset: 0x20FC578 VA: 0x20FC578
	public void .ctor(float fov, float orthographicSize, float nearClip, float farClip, float dutch) { }

	// RVA: 0x20F1EB4 Offset: 0x20F1EB4 VA: 0x20F1EB4
	public static LensSettings Lerp(LensSettings lensA, LensSettings lensB, float t) { }

	// RVA: 0x20FC5B0 Offset: 0x20FC5B0 VA: 0x20FC5B0
	public void Validate() { }

	// RVA: 0x20FC740 Offset: 0x20FC740 VA: 0x20FC740
	private static void .cctor() { }
}

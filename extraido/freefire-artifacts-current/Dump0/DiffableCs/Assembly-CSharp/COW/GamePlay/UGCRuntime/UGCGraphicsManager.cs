// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCGraphicsManager : MonoBehaviour // TypeDefIndex: 38378
{

	// Fields
	[CompilerGenerated]
	private static UGCGraphicsManager <Instance>k__BackingField; // 0x0
	private UGCEntityDataStore m_ds; // 0x20
	private readonly List<UGCGraphicsManager.CameraPixelRequest> m_cameraPixelRequests; // 0x28
	private Texture2D m_cameraPixelReadTexture; // 0x30
	private Camera m_cameraPixelCaptureCamera; // 0x38
	private bool m_cameraPixelPostRenderHooked; // 0x40

	// Properties
	public static UGCGraphicsManager Instance { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6F95C58 Offset: 0x6F95C58 VA: 0x6F95C58
	public static UGCGraphicsManager get_Instance() { }

	[CompilerGenerated]
	// RVA: 0x6F95CA4 Offset: 0x6F95CA4 VA: 0x6F95CA4
	private static void set_Instance(UGCGraphicsManager value) { }

	// RVA: 0x6F95D00 Offset: 0x6F95D00 VA: 0x6F95D00
	public static UGCGraphicsManager CreateInstance() { }

	// RVA: 0x6F95E58 Offset: 0x6F95E58 VA: 0x6F95E58
	public void Init() { }

	// RVA: 0x6F960A0 Offset: 0x6F960A0 VA: 0x6F960A0
	public void Uninit() { }

	// RVA: 0x6F96470 Offset: 0x6F96470 VA: 0x6F96470
	private void OnDestroy() { }

	// RVA: 0x6F965CC Offset: 0x6F965CC VA: 0x6F965CC
	public UGCGraphicsManager.CameraPixelRequest RequestCameraPixel(Camera gameCamera, int pixelX, int pixelY, int sourceWidth, int sourceHeight) { }

	// RVA: 0x6F96B24 Offset: 0x6F96B24 VA: 0x6F96B24
	private void OnGameCameraPostRender(Camera cam) { }

	// RVA: 0x6F968A8 Offset: 0x6F968A8 VA: 0x6F968A8
	private void UnhookCameraPixelPostRender() { }

	// RVA: 0x6F96A00 Offset: 0x6F96A00 VA: 0x6F96A00
	private void AbortPendingCameraPixelRequests() { }

	// RVA: 0x6F96348 Offset: 0x6F96348 VA: 0x6F96348
	private void ResetCameraPixelReader() { }

	// RVA: 0x6F97040 Offset: 0x6F97040 VA: 0x6F97040
	private void OnAddLineRenderEntity(string entityID) { }

	// RVA: 0x6F971E0 Offset: 0x6F971E0 VA: 0x6F971E0
	private void OnRemoveLineRenderEntity(string entityID) { }

	// RVA: 0x6F973C4 Offset: 0x6F973C4 VA: 0x6F973C4
	private void OnAddProjectileTrajectory(string entityID) { }

	// RVA: 0x6F97564 Offset: 0x6F97564 VA: 0x6F97564
	private void OnRemoveProjectileTrajectory(string entityID) { }

	// RVA: 0x6F97748 Offset: 0x6F97748 VA: 0x6F97748
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CameraPixelRequest // TypeDefIndex: 38377
{

	// Fields
	public int pixelX; // 0x10
	public int pixelY; // 0x14
	public int sourceWidth; // 0x18
	public int sourceHeight; // 0x1C
	public bool done; // 0x20
	public bool success; // 0x21
	public Color32 color; // 0x24

	// Methods

	// RVA: 0x6F968A0 Offset: 0x6F968A0 VA: 0x6F968A0
	public void .ctor() { }
}

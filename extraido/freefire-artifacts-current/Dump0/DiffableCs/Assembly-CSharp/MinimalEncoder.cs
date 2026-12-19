// Dll : Assembly-CSharp.dll
// Namespace: 
public class MinimalEncoder : MonoBehaviour // TypeDefIndex: 687
{

	// Fields
	public Camera selfCamera; // 0x20
	private static MinimalEncoder s_activeEncoder; // 0x0
	private MinimalEncoderCameraHook m_captureCameraHook; // 0x28
	private Camera m_pendingCaptureCamera; // 0x30
	private const int PendingRetryFrames = 180;
	private const int HookWatchdogFrames = 3;
	private int m_pendingRetryFrames; // 0x38
	private int m_recordWidth; // 0x3C
	private int m_recordHeight; // 0x40
	private bool m_sizeMismatchLogged; // 0x44
	private int m_lastPostRenderFrame; // 0x48
	private int m_frameCounter; // 0x4C
	private float _startTime; // 0x50
	private RenderTexture m_ownRT; // 0x58
	private RenderTexture m_recordRT; // 0x60
	private Camera m_selfCamera; // 0x68
	private List<Camera> m_managedCameras; // 0x70
	private List<PostEffectManagerBase> m_injectedManagers; // 0x78
	private List<Camera> m_cachedLowerCameras; // 0x80
	private List<PostEffectManagerBase> m_cachedLowerCameraPEs; // 0x88
	private HashSet<Camera> m_customShadowCameras; // 0x90
	private Camera[] m_allCamerasBuffer; // 0x98

	// Properties
	public static bool IsCapturing { get; }

	// Methods

	// RVA: 0x62B7A48 Offset: 0x62B7A48 VA: 0x62B7A48
	public static bool get_IsCapturing() { }

	// RVA: 0x62B7ACC Offset: 0x62B7ACC VA: 0x62B7ACC
	private void OnEnable() { }

	// RVA: 0x62B7AD0 Offset: 0x62B7AD0 VA: 0x62B7AD0
	private void OnDisable() { }

	// RVA: 0x62B7AD4 Offset: 0x62B7AD4 VA: 0x62B7AD4
	public static void RequestCaptureCamera(Camera camera) { }

	// RVA: 0x62B7AD8 Offset: 0x62B7AD8 VA: 0x62B7AD8
	public static bool TryRequestHigherCaptureCamera(Camera camera, out Camera previousCamera) { }

	// RVA: 0x62B7AFC Offset: 0x62B7AFC VA: 0x62B7AFC
	public static void ReleaseCaptureCamera(Camera camera, Camera previousCamera) { }

	// RVA: 0x62B7B00 Offset: 0x62B7B00 VA: 0x62B7B00
	public static void ReleaseCaptureCamera() { }

	// RVA: 0x62B7B04 Offset: 0x62B7B04 VA: 0x62B7B04
	public void .ctor() { }
}

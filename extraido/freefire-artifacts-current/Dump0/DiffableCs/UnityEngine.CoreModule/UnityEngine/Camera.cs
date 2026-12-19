// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Shaders/Shader.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Misc/GameObjectUtility.h")]
[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
[RequireComponent]
[NativeHeader(nullReferenceDelegate = , SpawnPointList = , <>4__this = , argumentNullDelegate = , BatterySpawnPoints = , m_Collider = , ZoneFadeDist = , preWillRenderCanvases = , argumentDelegate = , m_Collider = , , AnimType_LigthThenToFade = , , <HasExplicitThis>k__BackingField = , NotificationOpened = , bytes = , , , , , , bytes = , , , , popMaterialCount = , , HasExplicitThis = , NotificationOpened = , bytes = , , , , , , , , , popMaterialCount = , , HasExplicitThis = , NotificationOpened = , bytes = , , , , , , NotificationOpened = , , progress = , popMaterialCount = , )]
public sealed class Camera : Behaviour // TypeDefIndex: 42231
{

	// Fields
	public const float kMinAperture = 0.7;
	public const float kMaxAperture = 32;
	public const int kMinBladeCount = 3;
	public const int kMaxBladeCount = 11;
	public static Camera.CameraCallback onPreCull; // 0x0
	public static Camera.CameraCallback onPreRender; // 0x8
	public static Camera.CameraCallback onPostRender; // 0x10

	// Properties
	[NativeProperty("Near")]
	public float nearClipPlane { get; set; }
	[NativeProperty("Far")]
	public float farClipPlane { get; set; }
	[NativeProperty("VerticalFieldOfView")]
	public float fieldOfView { get; set; }
	public RenderingPath renderingPath { set; }
	public bool skipCulling { set; }
	public bool skipInvokeOnWillRenderObject { set; }
	public bool allowHDR { get; set; }
	public bool allowMSAA { set; }
	public float orthographicSize { get; set; }
	public bool orthographic { get; set; }
	public TransparencySortMode transparencySortMode { get; set; }
	public float depth { get; set; }
	public float aspect { get; set; }
	public int cullingMask { get; set; }
	public int extraCullingMask { set; }
	public int eventMask { get; set; }
	public float[] layerCullDistances { get; set; }
	public bool useOcclusionCulling { set; }
	public Color backgroundColor { set; }
	public CameraClearFlags clearFlags { get; set; }
	public DepthTextureMode depthTextureMode { get; set; }
	public bool usePhysicalProperties { get; set; }
	public Vector2 sensorSize { get; }
	public Vector2 lensShift { get; set; }
	[NativeProperty("NormalizedViewportRect")]
	public Rect rect { get; set; }
	[NativeProperty("ScreenViewportRect")]
	public Rect pixelRect { get; }
	public int pixelWidth { get; }
	public int pixelHeight { get; }
	public RenderTexture targetTexture { get; set; }
	public int targetDisplay { get; set; }
	public Matrix4x4 worldToCameraMatrix { get; set; }
	public Matrix4x4 projectionMatrix { get; set; }
	public static Camera main { get; }
	public static Camera current { get; }
	public static int allCamerasCount { get; }
	public static Camera[] allCameras { get; }
	public int commandBufferCount { get; }

	// Methods

	// RVA: 0x8D41EAC Offset: 0x8D41EAC VA: 0x8D41EAC
	public void .ctor() { }

	// RVA: 0x8D41EB4 Offset: 0x8D41EB4 VA: 0x8D41EB4
	public float get_nearClipPlane() { }

	// RVA: 0x8D41F04 Offset: 0x8D41F04 VA: 0x8D41F04
	public void set_nearClipPlane(float value) { }

	// RVA: 0x8D41F68 Offset: 0x8D41F68 VA: 0x8D41F68
	public float get_farClipPlane() { }

	// RVA: 0x8D41FB8 Offset: 0x8D41FB8 VA: 0x8D41FB8
	public void set_farClipPlane(float value) { }

	// RVA: 0x8D4201C Offset: 0x8D4201C VA: 0x8D4201C
	public float get_fieldOfView() { }

	// RVA: 0x8D4206C Offset: 0x8D4206C VA: 0x8D4206C
	public void set_fieldOfView(float value) { }

	// RVA: 0x8D420D0 Offset: 0x8D420D0 VA: 0x8D420D0
	public void set_renderingPath(RenderingPath value) { }

	// RVA: 0x8D42134 Offset: 0x8D42134 VA: 0x8D42134
	public void set_skipCulling(bool value) { }

	// RVA: 0x8D42198 Offset: 0x8D42198 VA: 0x8D42198
	public void set_skipInvokeOnWillRenderObject(bool value) { }

	// RVA: 0x8D421FC Offset: 0x8D421FC VA: 0x8D421FC
	public bool get_allowHDR() { }

	// RVA: 0x8D4224C Offset: 0x8D4224C VA: 0x8D4224C
	public void set_allowHDR(bool value) { }

	// RVA: 0x8D422B0 Offset: 0x8D422B0 VA: 0x8D422B0
	public void set_allowMSAA(bool value) { }

	// RVA: 0x8D42314 Offset: 0x8D42314 VA: 0x8D42314
	public float get_orthographicSize() { }

	// RVA: 0x8D42364 Offset: 0x8D42364 VA: 0x8D42364
	public void set_orthographicSize(float value) { }

	// RVA: 0x8D423C8 Offset: 0x8D423C8 VA: 0x8D423C8
	public bool get_orthographic() { }

	// RVA: 0x8D42418 Offset: 0x8D42418 VA: 0x8D42418
	public void set_orthographic(bool value) { }

	// RVA: 0x8D4247C Offset: 0x8D4247C VA: 0x8D4247C
	public TransparencySortMode get_transparencySortMode() { }

	// RVA: 0x8D424CC Offset: 0x8D424CC VA: 0x8D424CC
	public void set_transparencySortMode(TransparencySortMode value) { }

	// RVA: 0x8D42530 Offset: 0x8D42530 VA: 0x8D42530
	public float get_depth() { }

	// RVA: 0x8D42580 Offset: 0x8D42580 VA: 0x8D42580
	public void set_depth(float value) { }

	// RVA: 0x8D425E4 Offset: 0x8D425E4 VA: 0x8D425E4
	public float get_aspect() { }

	// RVA: 0x8D42634 Offset: 0x8D42634 VA: 0x8D42634
	public void set_aspect(float value) { }

	// RVA: 0x8D42698 Offset: 0x8D42698 VA: 0x8D42698
	public void ResetAspect() { }

	// RVA: 0x8D426E8 Offset: 0x8D426E8 VA: 0x8D426E8
	public int get_cullingMask() { }

	// RVA: 0x8D42738 Offset: 0x8D42738 VA: 0x8D42738
	public void set_cullingMask(int value) { }

	// RVA: 0x8D4279C Offset: 0x8D4279C VA: 0x8D4279C
	public void set_extraCullingMask(int value) { }

	// RVA: 0x8D42800 Offset: 0x8D42800 VA: 0x8D42800
	public int get_eventMask() { }

	// RVA: 0x8D42850 Offset: 0x8D42850 VA: 0x8D42850
	public void set_eventMask(int value) { }

	[FreeFunction("CameraScripting::GetLayerCullDistances", HasExplicitThis = true)]
	// RVA: 0x8D428B4 Offset: 0x8D428B4 VA: 0x8D428B4
	private float[] GetLayerCullDistances() { }

	[FreeFunction("CameraScripting::SetLayerCullDistances", HasExplicitThis = true)]
	// RVA: 0x8D42904 Offset: 0x8D42904 VA: 0x8D42904
	private void SetLayerCullDistances(float[] d) { }

	// RVA: 0x8D42968 Offset: 0x8D42968 VA: 0x8D42968
	public float[] get_layerCullDistances() { }

	// RVA: 0x8D429B8 Offset: 0x8D429B8 VA: 0x8D429B8
	public void set_layerCullDistances(float[] value) { }

	// RVA: 0x8D42A78 Offset: 0x8D42A78 VA: 0x8D42A78
	public void set_useOcclusionCulling(bool value) { }

	// RVA: 0x8D42ADC Offset: 0x8D42ADC VA: 0x8D42ADC
	public void set_backgroundColor(Color value) { }

	// RVA: 0x8D42BB4 Offset: 0x8D42BB4 VA: 0x8D42BB4
	public CameraClearFlags get_clearFlags() { }

	// RVA: 0x8D42C04 Offset: 0x8D42C04 VA: 0x8D42C04
	public void set_clearFlags(CameraClearFlags value) { }

	// RVA: 0x8D42C68 Offset: 0x8D42C68 VA: 0x8D42C68
	public DepthTextureMode get_depthTextureMode() { }

	// RVA: 0x8D42CB8 Offset: 0x8D42CB8 VA: 0x8D42CB8
	public void set_depthTextureMode(DepthTextureMode value) { }

	// RVA: 0x8D42D1C Offset: 0x8D42D1C VA: 0x8D42D1C
	public void SetReplacementShader(Shader shader, string replacementTag) { }

	// RVA: 0x8D42D88 Offset: 0x8D42D88 VA: 0x8D42D88
	public bool get_usePhysicalProperties() { }

	// RVA: 0x8D42DD8 Offset: 0x8D42DD8 VA: 0x8D42DD8
	public void set_usePhysicalProperties(bool value) { }

	// RVA: 0x8D42E3C Offset: 0x8D42E3C VA: 0x8D42E3C
	public Vector2 get_sensorSize() { }

	// RVA: 0x8D42EFC Offset: 0x8D42EFC VA: 0x8D42EFC
	public Vector2 get_lensShift() { }

	// RVA: 0x8D42FBC Offset: 0x8D42FBC VA: 0x8D42FBC
	public void set_lensShift(Vector2 value) { }

	// RVA: 0x8D43090 Offset: 0x8D43090 VA: 0x8D43090
	public Rect get_rect() { }

	// RVA: 0x8D43154 Offset: 0x8D43154 VA: 0x8D43154
	public void set_rect(Rect value) { }

	// RVA: 0x8D4322C Offset: 0x8D4322C VA: 0x8D4322C
	public Rect get_pixelRect() { }

	[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = true)]
	// RVA: 0x8D432F0 Offset: 0x8D432F0 VA: 0x8D432F0
	public int get_pixelWidth() { }

	[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = true)]
	// RVA: 0x8D43340 Offset: 0x8D43340 VA: 0x8D43340
	public int get_pixelHeight() { }

	// RVA: 0x8D43390 Offset: 0x8D43390 VA: 0x8D43390
	public RenderTexture get_targetTexture() { }

	// RVA: 0x8D433E0 Offset: 0x8D433E0 VA: 0x8D433E0
	public void set_targetTexture(RenderTexture value) { }

	// RVA: 0x8D43444 Offset: 0x8D43444 VA: 0x8D43444
	public int get_targetDisplay() { }

	// RVA: 0x8D43494 Offset: 0x8D43494 VA: 0x8D43494
	public void set_targetDisplay(int value) { }

	[FreeFunction("CameraScripting::SetTargetBuffers", HasExplicitThis = true)]
	// RVA: 0x8D434F8 Offset: 0x8D434F8 VA: 0x8D434F8
	private void SetTargetBuffersImpl(RenderBuffer color, RenderBuffer depth) { }

	// RVA: 0x8D435C4 Offset: 0x8D435C4 VA: 0x8D435C4
	public void SetTargetBuffers(RenderBuffer colorBuffer, RenderBuffer depthBuffer) { }

	// RVA: 0x8D43624 Offset: 0x8D43624 VA: 0x8D43624
	public Matrix4x4 get_worldToCameraMatrix() { }

	// RVA: 0x8D43704 Offset: 0x8D43704 VA: 0x8D43704
	public void set_worldToCameraMatrix(Matrix4x4 value) { }

	// RVA: 0x8D437CC Offset: 0x8D437CC VA: 0x8D437CC
	public Matrix4x4 get_projectionMatrix() { }

	// RVA: 0x8D438AC Offset: 0x8D438AC VA: 0x8D438AC
	public void set_projectionMatrix(Matrix4x4 value) { }

	// RVA: 0x8D43974 Offset: 0x8D43974 VA: 0x8D43974
	public void ResetProjectionMatrix() { }

	// RVA: 0x8D439C4 Offset: 0x8D439C4 VA: 0x8D439C4
	public Vector3 WorldToScreenPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D43AC4 Offset: 0x8D43AC4 VA: 0x8D43AC4
	public Vector3 WorldToViewportPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D43BC4 Offset: 0x8D43BC4 VA: 0x8D43BC4
	public Vector3 ViewportToWorldPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D43CC4 Offset: 0x8D43CC4 VA: 0x8D43CC4
	public Vector3 ScreenToWorldPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D43DC4 Offset: 0x8D43DC4 VA: 0x8D43DC4
	public Vector3 WorldToScreenPoint(Vector3 position) { }

	// RVA: 0x8D43E38 Offset: 0x8D43E38 VA: 0x8D43E38
	public Vector3 WorldToViewportPoint(Vector3 position) { }

	// RVA: 0x8D43EAC Offset: 0x8D43EAC VA: 0x8D43EAC
	public Vector3 ViewportToWorldPoint(Vector3 position) { }

	// RVA: 0x8D43F20 Offset: 0x8D43F20 VA: 0x8D43F20
	public Vector3 ScreenToWorldPoint(Vector3 position) { }

	// RVA: 0x8D43F94 Offset: 0x8D43F94 VA: 0x8D43F94
	public Vector3 ScreenToViewportPoint(Vector3 position) { }

	// RVA: 0x8D44070 Offset: 0x8D44070 VA: 0x8D44070
	private Ray ViewportPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D44178 Offset: 0x8D44178 VA: 0x8D44178
	public Ray ViewportPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D44208 Offset: 0x8D44208 VA: 0x8D44208
	public Ray ViewportPointToRay(Vector3 pos) { }

	// RVA: 0x8D44294 Offset: 0x8D44294 VA: 0x8D44294
	private Ray ScreenPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D4439C Offset: 0x8D4439C VA: 0x8D4439C
	public Ray ScreenPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye) { }

	// RVA: 0x8D4442C Offset: 0x8D4442C VA: 0x8D4442C
	public Ray ScreenPointToRay(Vector3 pos) { }

	[FreeFunction("FindMainCamera")]
	// RVA: 0x8D444B8 Offset: 0x8D444B8 VA: 0x8D444B8
	public static Camera get_main() { }

	[FreeFunction("GetCurrentCameraPPtr")]
	// RVA: 0x8D444F8 Offset: 0x8D444F8 VA: 0x8D444F8
	public static Camera get_current() { }

	[FreeFunction("CameraScripting::GetAllCamerasCount")]
	// RVA: 0x8D44538 Offset: 0x8D44538 VA: 0x8D44538
	private static int GetAllCamerasCount() { }

	[FreeFunction("CameraScripting::GetAllCameras")]
	// RVA: 0x8D44578 Offset: 0x8D44578 VA: 0x8D44578
	private static int GetAllCamerasImpl([Out] Camera[] cam) { }

	// RVA: 0x8D445C8 Offset: 0x8D445C8 VA: 0x8D445C8
	public static int get_allCamerasCount() { }

	// RVA: 0x8D44608 Offset: 0x8D44608 VA: 0x8D44608
	public static Camera[] get_allCameras() { }

	// RVA: 0x8D446BC Offset: 0x8D446BC VA: 0x8D446BC
	public static int GetAllCameras(Camera[] cameras) { }

	[FreeFunction("CameraScripting::Render", HasExplicitThis = true)]
	// RVA: 0x8D447B8 Offset: 0x8D447B8 VA: 0x8D447B8
	public void Render() { }

	[FreeFunction("CameraScripting::CopyFrom", HasExplicitThis = true)]
	// RVA: 0x8D44808 Offset: 0x8D44808 VA: 0x8D44808
	public void CopyFrom(Camera other) { }

	// RVA: 0x8D4486C Offset: 0x8D4486C VA: 0x8D4486C
	public int get_commandBufferCount() { }

	// RVA: 0x8D448BC Offset: 0x8D448BC VA: 0x8D448BC
	public void RemoveAllCommandBuffers() { }

	[NativeName("AddCommandBuffer")]
	// RVA: 0x8D4490C Offset: 0x8D4490C VA: 0x8D4490C
	private void AddCommandBufferImpl(CameraEvent evt, CommandBuffer buffer) { }

	[NativeName("RemoveCommandBuffer")]
	// RVA: 0x8D44978 Offset: 0x8D44978 VA: 0x8D44978
	private void RemoveCommandBufferImpl(CameraEvent evt, CommandBuffer buffer) { }

	// RVA: 0x8D449E4 Offset: 0x8D449E4 VA: 0x8D449E4
	public void AddCommandBuffer(CameraEvent evt, CommandBuffer buffer) { }

	// RVA: 0x8D44B24 Offset: 0x8D44B24 VA: 0x8D44B24
	public void RemoveCommandBuffer(CameraEvent evt, CommandBuffer buffer) { }

	[RequiredByNativeCode]
	// RVA: 0x8D44C64 Offset: 0x8D44C64 VA: 0x8D44C64
	private static void FireOnPreCull(Camera cam) { }

	[RequiredByNativeCode]
	// RVA: 0x8D44CE0 Offset: 0x8D44CE0 VA: 0x8D44CE0
	private static void FireOnPreRender(Camera cam) { }

	[RequiredByNativeCode]
	// RVA: 0x8D44D5C Offset: 0x8D44D5C VA: 0x8D44D5C
	private static void FireOnPostRender(Camera cam) { }

	// RVA: 0x8D42B50 Offset: 0x8D42B50 VA: 0x8D42B50
	private void set_backgroundColor_Injected(ref Color value) { }

	// RVA: 0x8D42E98 Offset: 0x8D42E98 VA: 0x8D42E98
	private void get_sensorSize_Injected(out Vector2 ret) { }

	// RVA: 0x8D42F58 Offset: 0x8D42F58 VA: 0x8D42F58
	private void get_lensShift_Injected(out Vector2 ret) { }

	// RVA: 0x8D4302C Offset: 0x8D4302C VA: 0x8D4302C
	private void set_lensShift_Injected(ref Vector2 value) { }

	// RVA: 0x8D430F0 Offset: 0x8D430F0 VA: 0x8D430F0
	private void get_rect_Injected(out Rect ret) { }

	// RVA: 0x8D431C8 Offset: 0x8D431C8 VA: 0x8D431C8
	private void set_rect_Injected(ref Rect value) { }

	// RVA: 0x8D4328C Offset: 0x8D4328C VA: 0x8D4328C
	private void get_pixelRect_Injected(out Rect ret) { }

	// RVA: 0x8D43558 Offset: 0x8D43558 VA: 0x8D43558
	private void SetTargetBuffersImpl_Injected(ref RenderBuffer color, ref RenderBuffer depth) { }

	// RVA: 0x8D436A0 Offset: 0x8D436A0 VA: 0x8D436A0
	private void get_worldToCameraMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x8D43768 Offset: 0x8D43768 VA: 0x8D43768
	private void set_worldToCameraMatrix_Injected(ref Matrix4x4 value) { }

	// RVA: 0x8D43848 Offset: 0x8D43848 VA: 0x8D43848
	private void get_projectionMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x8D43910 Offset: 0x8D43910 VA: 0x8D43910
	private void set_projectionMatrix_Injected(ref Matrix4x4 value) { }

	// RVA: 0x8D43A44 Offset: 0x8D43A44 VA: 0x8D43A44
	private void WorldToScreenPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x8D43B44 Offset: 0x8D43B44 VA: 0x8D43B44
	private void WorldToViewportPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x8D43C44 Offset: 0x8D43C44 VA: 0x8D43C44
	private void ViewportToWorldPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x8D43D44 Offset: 0x8D43D44 VA: 0x8D43D44
	private void ScreenToWorldPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret) { }

	// RVA: 0x8D44004 Offset: 0x8D44004 VA: 0x8D44004
	private void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x8D440F8 Offset: 0x8D440F8 VA: 0x8D440F8
	private void ViewportPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret) { }

	// RVA: 0x8D4431C Offset: 0x8D4431C VA: 0x8D4431C
	private void ScreenPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum MonoOrStereoscopicEye // TypeDefIndex: 42229
{

	// Fields
	public int value__; // 0x0
	public const Camera.MonoOrStereoscopicEye Left = 0;
	public const Camera.MonoOrStereoscopicEye Right = 1;
	public const Camera.MonoOrStereoscopicEye Mono = 2;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class CameraCallback : MulticastDelegate // TypeDefIndex: 42230
{

	// Methods

	// RVA: 0x8D44E5C Offset: 0x8D44E5C VA: 0x8D44E5C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D44F10 Offset: 0x8D44F10 VA: 0x8D44F10 Slot: 13
	public virtual void Invoke(Camera cam);
}

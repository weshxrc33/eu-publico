// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class PlanarReflectionPro : MonoSingleton<PlanarReflectionPro> // TypeDefIndex: 751
{

	// Fields
	public LayerMask _reflectionMask; // 0x20
	public bool _reflectSkybox; // 0x24
	public float _clipPlaneOffset; // 0x28
	private const string _reflectionTex = "_ReflectionTex";
	public Material _sharedMaterial; // 0x30
	public ReflectionDownsampleMode _downsample; // 0x38
	private static Camera s_reflectionCamera; // 0x0
	private static bool s_insideRendering; // 0x8
	private ReflectionDownsampleMode _oldDownsample; // 0x3C
	private bool _oldReflectSkybox; // 0x40
	private LayerMask _oldReflectionMask; // 0x44
	private bool _cameraSettingsDirty; // 0x48
	private static int s_lastRTWidth; // 0xC
	private static int s_lastRTHeight; // 0x10
	private static bool s_lastHDR; // 0x14

	// Methods

	// RVA: 0x6FAD874 Offset: 0x6FAD874 VA: 0x6FAD874 Slot: 4
	protected override void Awake() { }

	// RVA: 0x6FAD8E4 Offset: 0x6FAD8E4 VA: 0x6FAD8E4
	private void OnEnable() { }

	// RVA: 0x6FADA10 Offset: 0x6FADA10 VA: 0x6FADA10
	private void Update() { }

	// RVA: 0x6FADA90 Offset: 0x6FADA90 VA: 0x6FADA90
	private void ReleaseRenderTextures() { }

	// RVA: 0x6FADC2C Offset: 0x6FADC2C VA: 0x6FADC2C
	private Camera CreateReflectionCamera(Camera cam) { }

	// RVA: 0x6FADD8C Offset: 0x6FADD8C VA: 0x6FADD8C
	private void HoldCameraSettings(Camera helperCam) { }

	// RVA: 0x6FADE44 Offset: 0x6FADE44 VA: 0x6FADE44
	private RenderTexture CreateTexture(Camera sourceCam) { }

	// RVA: 0x6FADF74 Offset: 0x6FADF74 VA: 0x6FADF74
	private bool NeedsRTRebuild(Camera cam) { }

	// RVA: 0x6FAE048 Offset: 0x6FAE048 VA: 0x6FAE048
	private void OnWillRenderObject() { }

	// RVA: 0x6FAE3D4 Offset: 0x6FAE3D4 VA: 0x6FAE3D4
	private void RenderReflection(Camera currentCam, Camera reflectCamera) { }

	// RVA: 0x6FAED58 Offset: 0x6FAED58 VA: 0x6FAED58
	private static Matrix4x4 CalculateObliqueMatrix(Matrix4x4 projection, Vector4 clipPlane) { }

	// RVA: 0x6FAEBAC Offset: 0x6FAEBAC VA: 0x6FAEBAC
	private Vector4 CameraSpacePlane(Camera cam, float planeY) { }

	// RVA: 0x6FAEEF8 Offset: 0x6FAEEF8 VA: 0x6FAEEF8 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x6FAF0DC Offset: 0x6FAF0DC VA: 0x6FAF0DC
	public void .ctor() { }
}

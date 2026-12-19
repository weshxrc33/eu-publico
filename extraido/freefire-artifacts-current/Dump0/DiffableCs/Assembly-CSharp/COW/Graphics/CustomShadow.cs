// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[RequireComponent]
public class CustomShadow : MonoBehaviour // TypeDefIndex: 32546
{

	// Fields
	public Light m_light; // 0x20
	public static Camera m_camera; // 0x0
	private RenderTexture m_depthRT; // 0x28
	private Shader m_shader; // 0x30
	private Transform m_lightTransform; // 0x38
	private Camera followingCam; // 0x40
	private bool m_bEnableRTShadow; // 0x48
	public float m_CameraHeight; // 0x4C
	private float m_CameraOffset; // 0x50
	private Vector3 m_LastAimTarget; // 0x54
	private Vector3 m_LastLightForward; // 0x60
	public float nearClipPlane; // 0x6C
	public float farClipPlane; // 0x70
	public int rtResolution; // 0x74
	public float shadowStrength; // 0x78
	private static readonly int s_MatPropIDRtName; // 0x8
	private static readonly int s_MatPropIDMatrixName; // 0xC
	private static List<Renderer> s_castShadowRendererCache; // 0x10
	[CompilerGenerated]
	private static CustomShadow <instance>k__BackingField; // 0x18

	// Properties
	public bool isEnabled { get; }
	public static CustomShadow instance { get; set; }

	// Methods

	// RVA: 0x5635F98 Offset: 0x5635F98 VA: 0x5635F98
	public bool get_isEnabled() { }

	[CompilerGenerated]
	// RVA: 0x5635FF8 Offset: 0x5635FF8 VA: 0x5635FF8
	public static CustomShadow get_instance() { }

	[CompilerGenerated]
	// RVA: 0x5636074 Offset: 0x5636074 VA: 0x5636074
	private static void set_instance(CustomShadow value) { }

	// RVA: 0x56360E0 Offset: 0x56360E0 VA: 0x56360E0
	public static void SetCastShadow(GameObject go, bool castShadow) { }

	// RVA: 0x5636358 Offset: 0x5636358 VA: 0x5636358
	public static void SetCastShadowInChildren(GameObject go, bool castShadow) { }

	// RVA: 0x5636A58 Offset: 0x5636A58 VA: 0x5636A58
	public static void SetCastShadowInChildrenInAllMaterials(GameObject go, bool castShadow) { }

	// RVA: 0x563718C Offset: 0x563718C VA: 0x563718C
	private void Awake() { }

	// RVA: 0x56372E0 Offset: 0x56372E0 VA: 0x56372E0
	private void Start() { }

	// RVA: 0x5637710 Offset: 0x5637710 VA: 0x5637710
	private void OnDestroy() { }

	// RVA: 0x5637A2C Offset: 0x5637A2C VA: 0x5637A2C
	public static void ResetShadowMatrix() { }

	// RVA: 0x5637AF4 Offset: 0x5637AF4 VA: 0x5637AF4
	public void SetFollowingCameraLight(Camera cam, Light light) { }

	// RVA: 0x5638000 Offset: 0x5638000 VA: 0x5638000
	public void ForceEnableShadow(bool enableShadow) { }

	// RVA: 0x56373B0 Offset: 0x56373B0 VA: 0x56373B0
	private void InitShadow() { }

	// RVA: 0x5638368 Offset: 0x5638368 VA: 0x5638368
	private void OnValidate() { }

	// RVA: 0x56380A0 Offset: 0x56380A0 VA: 0x56380A0
	private void UpdateCameraSizeAndOffset() { }

	// RVA: 0x563783C Offset: 0x563783C VA: 0x563783C
	private void DestroyShadow() { }

	// RVA: 0x56383C8 Offset: 0x56383C8 VA: 0x56383C8
	private void Update() { }

	// RVA: 0x5637C58 Offset: 0x5637C58 VA: 0x5637C58
	private void UpdateShadowMatrix() { }

	// RVA: 0x5638428 Offset: 0x5638428 VA: 0x5638428
	public void .ctor() { }

	// RVA: 0x56384E4 Offset: 0x56384E4 VA: 0x56384E4
	private static void .cctor() { }
}

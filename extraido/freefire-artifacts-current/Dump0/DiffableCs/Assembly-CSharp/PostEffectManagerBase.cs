// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("")]
public class PostEffectManagerBase : MonoBehaviour // TypeDefIndex: 552
{

	// Fields
	public const int LutSize = 32;
	public const int LutWidth = 1024;
	public const int LutHeight = 32;
	private const int DepthCurveLutRange = 1024;
	public List<Camera> extraCameras; // 0x20
	[SerializeField]
	private PostEffectProfile m_profile; // 0x28
	private PostEffectProfileOverrides m_profileOverrides; // 0x30
	private Camera ownerCamera; // 0x38
	private Texture2D defaultLut; // 0x40
	public CustomEffectBase[] customEffect; // 0x48
	private int enableEffectCount; // 0x50
	private float m_cameraDepth; // 0x54
	public float blendAmount; // 0x58
	private RenderTexture m_colorRT; // 0x60
	private RenderTexture m_depthRT; // 0x68
	private string m_depthRTName; // 0x70
	private RenderTexture m_activeRT; // 0x78
	private RenderTexture m_replacementRT; // 0x80
	private bool m_needRenderTexture; // 0x88
	[HideInInspector]
	[SerializeField]
	private string sharedInstanceID; // 0x90
	private bool silentError; // 0x98
	private bool isInit; // 0x99
	private bool skipDueToMSAA; // 0x9A
	private int m_RTWidth; // 0x9C
	private int m_RTHeight; // 0xA0
	public int RTWidth; // 0xA4
	public int RTHeight; // 0xA8
	public bool isLinear; // 0xAC
	private int m_enableMask; // 0xB0
	private int m_globalCtrlEnableMask; // 0xB4
	private bool m_changed; // 0xB8

	// Properties
	public PostEffectProfile Profile { get; set; }
	public PostEffectProfileOverrides ProfileOverride { get; }
	public Texture2D DefaultLut { get; }
	public string SharedInstanceID { get; }
	public RenderTexture ReplacementRT { get; set; }
	public RenderTexture CameraColorTarget { get; }
	public RenderTexture CameraDepthTarget { get; }
	public bool IsActive { get; }
	public Camera OwnerCamera { get; }

	// Methods

	// RVA: 0x3FB0254 Offset: 0x3FB0254 VA: 0x3FB0254
	public void set_Profile(PostEffectProfile value) { }

	// RVA: 0x3FB03D0 Offset: 0x3FB03D0 VA: 0x3FB03D0
	public PostEffectProfile get_Profile() { }

	// RVA: 0x3FB03D8 Offset: 0x3FB03D8 VA: 0x3FB03D8
	public PostEffectProfileOverrides get_ProfileOverride() { }

	// RVA: 0x3FB0460 Offset: 0x3FB0460 VA: 0x3FB0460
	public Texture2D get_DefaultLut() { }

	// RVA: 0x3FB071C Offset: 0x3FB071C VA: 0x3FB071C
	public string get_SharedInstanceID() { }

	// RVA: 0x3FB0724 Offset: 0x3FB0724 VA: 0x3FB0724
	public void UpdateProfileData() { }

	// RVA: 0x3FB0730 Offset: 0x3FB0730 VA: 0x3FB0730
	public RenderTexture get_ReplacementRT() { }

	// RVA: 0x3FB07B4 Offset: 0x3FB07B4 VA: 0x3FB07B4
	public void set_ReplacementRT(RenderTexture value) { }

	// RVA: 0x3FB086C Offset: 0x3FB086C VA: 0x3FB086C
	public RenderTexture get_CameraColorTarget() { }

	// RVA: 0x3FB09B8 Offset: 0x3FB09B8 VA: 0x3FB09B8
	public RenderTexture get_CameraDepthTarget() { }

	// RVA: 0x3FB0AB8 Offset: 0x3FB0AB8 VA: 0x3FB0AB8
	public bool get_IsActive() { }

	// RVA: 0x3FB0BAC Offset: 0x3FB0BAC VA: 0x3FB0BAC
	public Camera get_OwnerCamera() { }

	// RVA: 0x3FB0BB4 Offset: 0x3FB0BB4 VA: 0x3FB0BB4
	public void NewSharedInstanceID() { }

	// RVA: 0x3FB0C00 Offset: 0x3FB0C00 VA: 0x3FB0C00
	private void ReportNotSupported() { }

	// RVA: 0x3FB0C88 Offset: 0x3FB0C88 VA: 0x3FB0C88
	private bool CheckSupport() { }

	// RVA: 0x3FB0D28 Offset: 0x3FB0D28 VA: 0x3FB0D28
	private void OnEnable() { }

	// RVA: 0x3FB0E40 Offset: 0x3FB0E40 VA: 0x3FB0E40
	private void EnablePostEffect() { }

	// RVA: 0x3FB1AD0 Offset: 0x3FB1AD0 VA: 0x3FB1AD0
	private void OnDisable() { }

	// RVA: 0x3FB1AD4 Offset: 0x3FB1AD4 VA: 0x3FB1AD4
	private void DisablePostEffect() { }

	// RVA: 0x3FB1DE8 Offset: 0x3FB1DE8 VA: 0x3FB1DE8
	private void Cleanup() { }

	// RVA: 0x3FB19EC Offset: 0x3FB19EC VA: 0x3FB19EC
	private void CheckCamera() { }

	// RVA: 0x3FB0FE0 Offset: 0x3FB0FE0 VA: 0x3FB0FE0
	private void Init() { }

	// RVA: 0x3FB2484 Offset: 0x3FB2484 VA: 0x3FB2484
	private void Start() { }

	// RVA: 0x3FB25D8 Offset: 0x3FB25D8 VA: 0x3FB25D8
	private void Update() { }

	// RVA: 0x3FB2798 Offset: 0x3FB2798 VA: 0x3FB2798
	private void LateUpdate() { }

	// RVA: 0x3FB2C10 Offset: 0x3FB2C10 VA: 0x3FB2C10
	private void OnDestroy() { }

	// RVA: 0x3FB20A8 Offset: 0x3FB20A8 VA: 0x3FB20A8
	private void UpdateEnableState() { }

	// RVA: 0x3FB0510 Offset: 0x3FB0510 VA: 0x3FB0510
	private Texture2D CreateDefaultLut() { }

	// RVA: 0x3FB2888 Offset: 0x3FB2888 VA: 0x3FB2888
	private void UpdateEffectCount() { }

	// RVA: 0x3FB37C0 Offset: 0x3FB37C0 VA: 0x3FB37C0
	private void OnPreRender() { }

	// RVA: 0x3FB39DC Offset: 0x3FB39DC VA: 0x3FB39DC
	private void OnPostRender() { }

	// RVA: 0x3FB3ED0 Offset: 0x3FB3ED0 VA: 0x3FB3ED0
	public void ResetCameraDepth() { }

	// RVA: 0x3FB3F8C Offset: 0x3FB3F8C VA: 0x3FB3F8C
	private void RefreshData() { }

	// RVA: 0x3FB0328 Offset: 0x3FB0328 VA: 0x3FB0328
	private void RefreshData(object[] data) { }

	// RVA: 0x3FB2D54 Offset: 0x3FB2D54 VA: 0x3FB2D54
	private int ValidateEnable(int mask) { }

	// RVA: 0x3FB3040 Offset: 0x3FB3040 VA: 0x3FB3040
	public bool IsEffectEnable(EffectType type) { }

	// RVA: 0x3FB4298 Offset: 0x3FB4298 VA: 0x3FB4298
	public bool IsAnyEffectEnabled() { }

	// RVA: 0x3FB3128 Offset: 0x3FB3128 VA: 0x3FB3128
	private bool NeedUseDepth() { }

	// RVA: 0x3FB31A0 Offset: 0x3FB31A0 VA: 0x3FB31A0
	private void CheckRenderTexture() { }

	// RVA: 0x3FB42A8 Offset: 0x3FB42A8 VA: 0x3FB42A8
	public void SetEnable(EffectType type, bool enable) { }

	// RVA: 0x3FB44D4 Offset: 0x3FB44D4 VA: 0x3FB44D4
	public void DisableDistortEffectOverride() { }

	// RVA: 0x3FB45B8 Offset: 0x3FB45B8 VA: 0x3FB45B8
	public void GetDistortParam(out Vector4 ctrl, out Texture tex) { }

	// RVA: 0x3FB40F8 Offset: 0x3FB40F8 VA: 0x3FB40F8
	private bool IsOverrideDistortEffectEnable() { }

	// RVA: 0x3FB4734 Offset: 0x3FB4734 VA: 0x3FB4734
	public void OverrideDistort(float overrideWeight, ref DistortOverrideSettings outerOverrideDistortSetting) { }

	// RVA: 0x3FB49B8 Offset: 0x3FB49B8 VA: 0x3FB49B8
	public void OverrideBlackWhite(float overrideWeight, ref BlackWhiteOverrideSettings outerOverrideBlackWhiteSetting) { }

	// RVA: 0x3FB4C20 Offset: 0x3FB4C20 VA: 0x3FB4C20
	public void DisableBlackWhiteEffectOverride() { }

	// RVA: 0x3FB3F90 Offset: 0x3FB3F90 VA: 0x3FB3F90
	private bool IsOverrideBlackWhiteEffectEnable() { }

	// RVA: 0x3FB4D30 Offset: 0x3FB4D30 VA: 0x3FB4D30
	public void GetBlackWhiteParam(out bool outTint, out float outMinInput, out float outMaxInput) { }

	// RVA: 0x3FB0124 Offset: 0x3FB0124 VA: 0x3FB0124
	public void .ctor() { }
}

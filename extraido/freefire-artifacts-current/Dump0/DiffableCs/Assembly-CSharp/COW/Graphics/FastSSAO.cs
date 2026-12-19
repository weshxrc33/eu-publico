// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class FastSSAO : CustomEffectBase // TypeDefIndex: 32514
{

	// Fields
	private const CameraEvent AO_CAMERA_EVENT = 16;
	private static readonly int s_AOTexID; // 0x0
	private static readonly int s_BlurTex1ID; // 0x4
	private static readonly int s_BlurTex2ID; // 0x8
	private bool m_isInit; // 0x19
	private bool m_UseCommandBuffer; // 0x1A
	private Shader m_Shader; // 0x20
	private Material m_Material; // 0x28
	private int m_Width; // 0x30
	private int m_Height; // 0x34
	private Camera m_Camera; // 0x38
	private CommandBuffer m_CommandBuffer; // 0x40
	private bool m_IsRecorded; // 0x48
	private RenderTexture m_RecordedColorTarget; // 0x50
	private RenderTexture m_RecordedDepthTarget; // 0x58
	private Vector3 m_RayRotRads; // 0x60

	// Methods

	// RVA: 0x562EF54 Offset: 0x562EF54 VA: 0x562EF54
	public void Init() { }

	// RVA: 0x562F23C Offset: 0x562F23C VA: 0x562F23C
	private void UpdateCommandBuffer() { }

	// RVA: 0x562F3FC Offset: 0x562F3FC VA: 0x562F3FC
	private void RecordCommandBuffer(RenderTexture colorTarget, RenderTexture depthTarget) { }

	// RVA: 0x562F8DC Offset: 0x562F8DC VA: 0x562F8DC
	public void Release() { }

	// RVA: 0x562FABC Offset: 0x562FABC VA: 0x562FABC Slot: 8
	public override void OnEnable() { }

	// RVA: 0x562FF14 Offset: 0x562FF14 VA: 0x562FF14 Slot: 9
	public override void OnDisable() { }

	// RVA: 0x562FF80 Offset: 0x562FF80 VA: 0x562FF80 Slot: 5
	protected override void Update() { }

	// RVA: 0x562FFDC Offset: 0x562FFDC VA: 0x562FFDC Slot: 6
	protected override void PreRender() { }

	// RVA: 0x563003C Offset: 0x563003C VA: 0x563003C Slot: 7
	protected override void Render(RenderTexture src, RenderTexture dest) { }

	// RVA: 0x562FBCC Offset: 0x562FBCC VA: 0x562FBCC
	private void UpdateMaterialParams() { }

	// RVA: 0x56303A8 Offset: 0x56303A8 VA: 0x56303A8 Slot: 10
	public override void RefreshData() { }

	// RVA: 0x56305DC Offset: 0x56305DC VA: 0x56305DC Slot: 11
	public override bool NeedCallRender() { }

	// RVA: 0x5630644 Offset: 0x5630644 VA: 0x5630644
	public void .ctor() { }

	// RVA: 0x56306B4 Offset: 0x56306B4 VA: 0x56306B4
	private static void .cctor() { }

	// RVA: 0x5630788 Offset: 0x5630788 VA: 0x5630788
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x5630790 Offset: 0x5630790 VA: 0x5630790
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x5630798 Offset: 0x5630798 VA: 0x5630798
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x56307A0 Offset: 0x56307A0 VA: 0x56307A0
	public void <>iFixBaseProxy_PreRender() { }

	// RVA: 0x56307A8 Offset: 0x56307A8 VA: 0x56307A8
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }

	// RVA: 0x56307B0 Offset: 0x56307B0 VA: 0x56307B0
	public void <>iFixBaseProxy_RefreshData() { }

	// RVA: 0x56307B8 Offset: 0x56307B8 VA: 0x56307B8
	public bool <>iFixBaseProxy_NeedCallRender() { }
}

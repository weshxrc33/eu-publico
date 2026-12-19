// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public sealed class UGCHud3DRenderTargetTextureContainer : MonoBehaviour // TypeDefIndex: 33562
{

	// Fields
	public const int RenderLayer = 5;
	public const int DefaultResolution = 150;
	public const int MaxResolution = 512;
	public Transform m_PositionNode; // 0x20
	public Transform m_ScaleNode; // 0x28
	public Transform m_RotationNode; // 0x30
	public Transform m_LayerNode; // 0x38
	public Camera m_Camera; // 0x40
	private UITexture m_Output; // 0x48
	private RenderTexture m_Target; // 0x50
	private Vector2Int m_Resolution; // 0x58
	private bool m_Initialized; // 0x60
	private bool m_Disposed; // 0x61
	private bool m_Dirty; // 0x62
	private bool m_RealtimeRender; // 0x63
	private bool m_ContentReady; // 0x64
	private bool m_NeedRefreshLayer; // 0x65
	private bool m_AllocationFailed; // 0x66
	private bool m_RenderFailed; // 0x67
	private int m_LastRenderFrame; // 0x68
	private UIRoot m_UIRoot; // 0x70
	private bool m_SearchedUIRoot; // 0x78
	[CompilerGenerated]
	private Action Disposing; // 0x80

	// Properties
	public RenderTexture Target { get; }
	public Vector2Int Resolution { get; }
	public bool IsDisposed { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59C9AB0 Offset: 0x59C9AB0 VA: 0x59C9AB0
	public void add_Disposing(Action value) { }

	[CompilerGenerated]
	// RVA: 0x59C9B54 Offset: 0x59C9B54 VA: 0x59C9B54
	public void remove_Disposing(Action value) { }

	// RVA: 0x59C9BF8 Offset: 0x59C9BF8 VA: 0x59C9BF8
	public RenderTexture get_Target() { }

	// RVA: 0x59C9C58 Offset: 0x59C9C58 VA: 0x59C9C58
	public Vector2Int get_Resolution() { }

	// RVA: 0x59C9CB8 Offset: 0x59C9CB8 VA: 0x59C9CB8
	public bool get_IsDisposed() { }

	// RVA: 0x59C9D18 Offset: 0x59C9D18 VA: 0x59C9D18
	public bool Initialize() { }

	// RVA: 0x59CA0AC Offset: 0x59CA0AC VA: 0x59CA0AC
	public void BindOutput(UITexture output) { }

	// RVA: 0x59CA370 Offset: 0x59CA370 VA: 0x59CA370
	public static Vector2Int NormalizeResolution(Vector2 resolution) { }

	// RVA: 0x59CA410 Offset: 0x59CA410 VA: 0x59CA410
	private static int NormalizeDimension(float value) { }

	// RVA: 0x59CA5B4 Offset: 0x59CA5B4 VA: 0x59CA5B4
	public void SetResolution(Vector2 resolution) { }

	// RVA: 0x59CA704 Offset: 0x59CA704 VA: 0x59CA704
	public void SetPosition(Vector3 position) { }

	// RVA: 0x59CA8B8 Offset: 0x59CA8B8 VA: 0x59CA8B8
	public void SetRotation(Vector3 rotation) { }

	// RVA: 0x59CAAB0 Offset: 0x59CAAB0 VA: 0x59CAAB0
	public void SetScale(Vector3 scale) { }

	// RVA: 0x59CAC64 Offset: 0x59CAC64 VA: 0x59CAC64
	public void SetRealtimeRender(bool realtimeRender) { }

	// RVA: 0x59CAD30 Offset: 0x59CAD30 VA: 0x59CAD30
	public bool CreateTarget() { }

	// RVA: 0x59CB36C Offset: 0x59CB36C VA: 0x59CB36C
	public void SetContentReady(bool ready) { }

	// RVA: 0x59CB434 Offset: 0x59CB434 VA: 0x59CB434
	public void ClearContent() { }

	// RVA: 0x59CA308 Offset: 0x59CA308 VA: 0x59CA308
	public void MarkDirty() { }

	// RVA: 0x59CB620 Offset: 0x59CB620 VA: 0x59CB620
	public void SetInstanceLayer(int originalLayer) { }

	// RVA: 0x59CB7D4 Offset: 0x59CB7D4 VA: 0x59CB7D4
	public void OnContentChanged() { }

	// RVA: 0x59CB868 Offset: 0x59CB868 VA: 0x59CB868
	private float CalcOrthographicSize() { }

	// RVA: 0x59CBA40 Offset: 0x59CBA40 VA: 0x59CBA40
	private void RefreshCameraProjection() { }

	// RVA: 0x59CBBEC Offset: 0x59CBBEC VA: 0x59CBBEC
	private void UpdateAnchors() { }

	// RVA: 0x59CBC4C Offset: 0x59CBC4C VA: 0x59CBC4C
	private void OnEnable() { }

	// RVA: 0x59CBCAC Offset: 0x59CBCAC VA: 0x59CBCAC
	private void OnTransformParentChanged() { }

	// RVA: 0x59CBD58 Offset: 0x59CBD58 VA: 0x59CBD58
	internal void RenderFrame() { }

	// RVA: 0x59CADB4 Offset: 0x59CADB4 VA: 0x59CADB4
	private bool EnsureTarget() { }

	// RVA: 0x59CC0A0 Offset: 0x59CC0A0 VA: 0x59CC0A0
	private static void ReleaseTarget(RenderTexture target) { }

	// RVA: 0x59CC1A4 Offset: 0x59CC1A4 VA: 0x59CC1A4
	private void OnApplicationPause(bool paused) { }

	// RVA: 0x59CC260 Offset: 0x59CC260 VA: 0x59CC260
	public void Dispose() { }

	// RVA: 0x59CC58C Offset: 0x59CC58C VA: 0x59CC58C
	private void OnDestroy() { }

	// RVA: 0x59CC5EC Offset: 0x59CC5EC VA: 0x59CC5EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlanarShadowManager : MonoSingleton<PlanarShadowManager> // TypeDefIndex: 818
{

	// Fields
	private const CameraEvent CAMERA_EVENT = 11;
	private Material mainShadowMat; // 0x20
	private int centerPoint; // 0x28
	private int planeNormal; // 0x2C
	private int mainLightDir; // 0x30
	private HashSet<RenderNode_Shadow> m_rendererList; // 0x38
	private HashSet<LightNode_Shadow> m_lightList; // 0x40
	private List<PlaneNode_Shadow> m_planeList; // 0x48
	private LightNode_Shadow m_mainLight; // 0x50
	private Camera m_camera; // 0x58
	private Transform m_shadowPlane; // 0x60
	private Renderer m_shadowPlaneRenderer; // 0x68
	private ShadowResolution originalShadowResolution; // 0x70

	// Methods

	// RVA: 0x6FBBD00 Offset: 0x6FBBD00 VA: 0x6FBBD00 Slot: 5
	public override void Init() { }

	// RVA: 0x6FBBEA4 Offset: 0x6FBBEA4 VA: 0x6FBBEA4
	public void UpdatePlanarShadow(Renderer[] renderers, Camera camera, GameObject avatarLightGo, Transform shadowPlane) { }

	// RVA: 0x6FBC5C0 Offset: 0x6FBC5C0 VA: 0x6FBC5C0
	public void UpdatePlanarShadow(Renderer renderer, Camera camera, GameObject avatarLightGo, Transform shadowPlane) { }

	// RVA: 0x6FBC334 Offset: 0x6FBC334 VA: 0x6FBC334
	public void UpdateRenderer(Renderer[] renderers) { }

	// RVA: 0x6FBC618 Offset: 0x6FBC618 VA: 0x6FBC618
	public void UpdateRenderer(Renderer renderer) { }

	// RVA: 0x6FBC394 Offset: 0x6FBC394 VA: 0x6FBC394
	public void UpdateAvatarLight(GameObject avatarLightGo) { }

	// RVA: 0x6FBC10C Offset: 0x6FBC10C VA: 0x6FBC10C
	public void UpdateReceivedShadowPlane(Transform lobbyShadowParent) { }

	// RVA: 0x6FBBF30 Offset: 0x6FBBF30 VA: 0x6FBBF30
	public void UpdateCamera(Camera camera) { }

	// RVA: 0x6FBD0E0 Offset: 0x6FBD0E0 VA: 0x6FBD0E0
	private void FindMainLight(LightNode_Shadow lightNode, bool isActive) { }

	// RVA: 0x6FBD734 Offset: 0x6FBD734 VA: 0x6FBD734
	private void UpdateMainLight() { }

	// RVA: 0x6FBD8A0 Offset: 0x6FBD8A0 VA: 0x6FBD8A0
	private bool CheckShadowCondition(RenderNode_Shadow node) { }

	// RVA: 0x6FBCD54 Offset: 0x6FBCD54 VA: 0x6FBCD54
	private void InitCommandBuffer(Renderer renderer, CommandBuffer commandBuffer) { }

	// RVA: 0x6FBD4C8 Offset: 0x6FBD4C8 VA: 0x6FBD4C8
	private void RefreshCommandBuffer() { }

	// RVA: 0x6FBDEC0 Offset: 0x6FBDEC0 VA: 0x6FBDEC0
	private void RefreshCommandBuffer(RenderNode_Shadow node, bool isActive) { }

	// RVA: 0x6FBDC84 Offset: 0x6FBDC84 VA: 0x6FBDC84
	private void MainCameraController(int mode, CommandBuffer commandBuffer) { }

	// RVA: 0x6FBE060 Offset: 0x6FBE060 VA: 0x6FBE060
	public void OnRendererStateChanged(RenderNode_Shadow rnode, bool isActive) { }

	// RVA: 0x6FBE190 Offset: 0x6FBE190 VA: 0x6FBE190
	public void OnLightStateChanged(LightNode_Shadow lnode, bool isActive) { }

	// RVA: 0x6FBE280 Offset: 0x6FBE280 VA: 0x6FBE280
	public void OnPlaneStateChanged(PlaneNode_Shadow pnode, bool isActive) { }

	// RVA: 0x6FBE59C Offset: 0x6FBE59C VA: 0x6FBE59C
	public void OnCameraStateChanged(CameraNode_Shadow cnode, bool isActive) { }

	// RVA: 0x6FBBD2C Offset: 0x6FBBD2C VA: 0x6FBBD2C
	private void InitMainShadowMaterial() { }

	// RVA: 0x6FBE5F4 Offset: 0x6FBE5F4 VA: 0x6FBE5F4 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x6FBDF28 Offset: 0x6FBDF28 VA: 0x6FBDF28
	private void SwithShadowState(bool drawingPlanarShadow) { }

	// RVA: 0x6FBE668 Offset: 0x6FBE668 VA: 0x6FBE668
	private void ChangeShadowmapSize(bool drawingPlanarShadow) { }

	// RVA: 0x6FBCCD0 Offset: 0x6FBCCD0 VA: 0x6FBCCD0
	private bool IsSkinnedMeshRenderer(Renderer renderer) { }

	// RVA: 0x6FBE684 Offset: 0x6FBE684 VA: 0x6FBE684
	private void RefreshReceiveShadowPlane(PlaneNode_Shadow pnode) { }

	// RVA: 0x6FBE418 Offset: 0x6FBE418 VA: 0x6FBE418
	private void RefreshReceiver(PlaneNode_Shadow pnode) { }

	// RVA: 0x6FBE830 Offset: 0x6FBE830 VA: 0x6FBE830
	private bool IsVisableInCurCamera(Vector3 pos) { }

	// RVA: 0x6FBC984 Offset: 0x6FBC984 VA: 0x6FBC984
	private bool DontCastShadow(Renderer renderer) { }

	// RVA: 0x6FBDAC4 Offset: 0x6FBDAC4 VA: 0x6FBDAC4
	private bool DontCastShadow(Renderer renderer, int matIndex) { }

	// RVA: 0x6FBE990 Offset: 0x6FBE990 VA: 0x6FBE990
	public void .ctor() { }
}

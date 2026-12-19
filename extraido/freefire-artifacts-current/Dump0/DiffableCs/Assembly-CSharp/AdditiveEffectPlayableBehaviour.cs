// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdditiveEffectPlayableBehaviour : PlayableBehaviour // TypeDefIndex: 740
{

	// Fields
	public Material OverideMaterial; // 0x10
	public GameObject BoundObject; // 0x18
	public bool IsTransparent; // 0x20
	public bool EnableTweenMaterialProperty; // 0x21
	private List<TweenMaterialPropertyConfig> m_TweenConfigs; // 0x28
	private List<int> m_TweenPropertyIDs; // 0x30
	private int m_EffectIndex; // 0x38
	private Player m_TargetPlayer; // 0x40
	private UIMaleAvatar m_TargetUIAvatar; // 0x48
	private bool m_IsBoundToUIAvatar; // 0x50
	private SkinnedMeshRenderer m_TargetRenderer; // 0x58
	private SkinnedMeshRenderer[] m_TransformRenderers; // 0x60
	private bool m_EffectsHidden; // 0x68
	private bool m_TransformEffectHidden; // 0x69
	private List<SkinnedMeshRenderer> m_EffectHeadRenderers; // 0x70
	private List<MeshRenderer> m_FaceMaskCollectScratch; // 0x78
	private List<MeshRenderer> m_HiddenFaceMaskRenderers; // 0x80
	private List<bool> m_OriginalFaceMaskForceRenderingOff; // 0x88
	private bool m_BodyHideUsedForceRenderingOff; // 0x90
	private bool m_OriginalUpdateWhenOffscreen; // 0x91
	private Bounds m_OriginalLocalBounds; // 0x94
	private List<bool> m_OriginalTransformUpdateWhenOffscreen; // 0xB0
	private List<Bounds> m_OriginalTransformLocalBounds; // 0xB8
	private List<bool> m_OriginalEffectHeadUpdateWhenOffscreen; // 0xC0
	private List<Bounds> m_OriginalEffectHeadLocalBounds; // 0xC8
	private Animator m_TargetAnimator; // 0xD0
	private AnimatorCullingMode m_OriginalAnimatorCullingMode; // 0xD8
	private List<Material> m_OriginalMaterials; // 0xE0
	private List<int> m_OriginalRenderQueues; // 0xE8
	private static Dictionary<PlayableGraph, int> s_GraphExecuteCount; // 0x0

	// Methods

	// RVA: 0x62C1CE0 Offset: 0x62C1CE0 VA: 0x62C1CE0
	public void SetTweenConfigs(List<TweenMaterialPropertyConfig> configs) { }

	// RVA: 0x62C1FDC Offset: 0x62C1FDC VA: 0x62C1FDC
	private bool ShouldHideBodyViaForceRenderingOff() { }

	// RVA: 0x62C20A4 Offset: 0x62C20A4 VA: 0x62C20A4 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x62C3804 Offset: 0x62C3804 VA: 0x62C3804
	private Camera GetCurrentLobbyCamera() { }

	// RVA: 0x62C467C Offset: 0x62C467C VA: 0x62C467C Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x62C4EAC Offset: 0x62C4EAC VA: 0x62C4EAC Slot: 14
	public override void OnGraphStop(Playable playable) { }

	// RVA: 0x62C52D8 Offset: 0x62C52D8 VA: 0x62C52D8 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x62C56F8 Offset: 0x62C56F8 VA: 0x62C56F8
	private void ApplyTweenValue(TweenMaterialPropertyConfig config, int propertyID, float progress) { }

	// RVA: 0x62C592C Offset: 0x62C592C VA: 0x62C592C
	private void OnPriorityRejected(int effectIndex) { }

	// RVA: 0x62C4AAC Offset: 0x62C4AAC VA: 0x62C4AAC
	private void RestoreRendererVisibility() { }

	// RVA: 0x62C5A08 Offset: 0x62C5A08 VA: 0x62C5A08
	private void RestoreClothEffectsVisibility() { }

	// RVA: 0x62C3A70 Offset: 0x62C3A70 VA: 0x62C3A70
	private void ApplyForceRenderingOff(SkinnedMeshRenderer renderer, int unused) { }

	// RVA: 0x62C5CE0 Offset: 0x62C5CE0 VA: 0x62C5CE0
	private void RestoreForceRenderingOff(SkinnedMeshRenderer renderer) { }

	// RVA: 0x62C3E64 Offset: 0x62C3E64 VA: 0x62C3E64
	private void ApplyForceRenderingOffTransform(SkinnedMeshRenderer renderer, int index) { }

	// RVA: 0x62C5DD8 Offset: 0x62C5DD8 VA: 0x62C5DD8
	private void RestoreForceRenderingOffTransform(SkinnedMeshRenderer renderer, int index) { }

	// RVA: 0x62C4360 Offset: 0x62C4360 VA: 0x62C4360
	private void ApplyForceRenderingOffEffectHead(SkinnedMeshRenderer renderer, int index) { }

	// RVA: 0x62C5F4C Offset: 0x62C5F4C VA: 0x62C5F4C
	private void RestoreForceRenderingOffEffectHead(SkinnedMeshRenderer renderer, int index) { }

	// RVA: 0x62C641C Offset: 0x62C641C VA: 0x62C641C
	private void ApplyForceRenderingOffMesh(MeshRenderer renderer) { }

	// RVA: 0x62C4180 Offset: 0x62C4180 VA: 0x62C4180
	private void HideFaceMaskRenderers(List<MeshRenderer> renderers) { }

	// RVA: 0x62C60C0 Offset: 0x62C60C0 VA: 0x62C60C0
	private void RestoreFaceMaskForceRenderingOff() { }

	// RVA: 0x62C3C00 Offset: 0x62C3C00 VA: 0x62C3C00
	private void CollectAndModifyRenderQueues(Renderer renderer, int newQueue) { }

	// RVA: 0x62C6288 Offset: 0x62C6288 VA: 0x62C6288
	private void RestoreRenderQueues() { }

	// RVA: 0x62C6564 Offset: 0x62C6564 VA: 0x62C6564
	public void .ctor() { }

	// RVA: 0x62C681C Offset: 0x62C681C VA: 0x62C681C
	private static void .cctor() { }
}

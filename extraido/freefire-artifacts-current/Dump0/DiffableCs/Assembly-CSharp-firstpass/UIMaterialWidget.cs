// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[RequireComponent]
[ExecuteInEditMode]
public class UIMaterialWidget : UIWidget, ICustomRenderQueueWidget // TypeDefIndex: 41800
{

	// Fields
	public MaterialWidgetRendererType rendererType; // 0x168
	public int materialIndex; // 0x16C
	public bool changeSharedMaterial; // 0x170
	public bool isTrailMaterial; // 0x171
	[SerializeField]
	[HideInInspector]
	protected int mSubDepth; // 0x174
	private Renderer cachedRenderer; // 0x178
	private Material cachedMaterial; // 0x180
	private Material[] cachedMaterials; // 0x188
	private ParticleSystemRenderer cachedParticleRenderer; // 0x190
	private SkeletonRenderer cachedSkeletonRenderer; // 0x198
	private int lastSetRenderQueue; // 0x1A0
	private int lastSetSortingOrder; // 0x1A4
	private bool mSuspended; // 0x1A8
	private readonly Dictionary<Material, Material> spineMaterialCopies; // 0x1B0
	private SkeletonDataAsset spineCopiesSource; // 0x1B8
	private static readonly List<Material> s_TempMaterialList; // 0x0

	// Properties
	public int subDepth { get; set; }
	public override bool hasVertices { get; }
	private Renderer CachedRenderer { get; }
	public override Vector3[] worldCorners { get; }

	// Methods

	// RVA: 0x13ED294 Offset: 0x13ED294 VA: 0x13ED294 Slot: 53
	public int get_subDepth() { }

	// RVA: 0x13ED29C Offset: 0x13ED29C VA: 0x13ED29C
	public void set_subDepth(int value) { }

	// RVA: 0x13ED420 Offset: 0x13ED420 VA: 0x13ED420 Slot: 31
	public override bool get_hasVertices() { }

	// RVA: 0x13ED428 Offset: 0x13ED428 VA: 0x13ED428
	private Renderer get_CachedRenderer() { }

	// RVA: 0x13ED508 Offset: 0x13ED508 VA: 0x13ED508 Slot: 15
	public override Vector3[] get_worldCorners() { }

	// RVA: 0x13ED5EC Offset: 0x13ED5EC VA: 0x13ED5EC Slot: 35
	public override void GetWorldCorners(Vector3[] dst) { }

	// RVA: 0x13ED668 Offset: 0x13ED668 VA: 0x13ED668 Slot: 20
	protected override void OnEnable() { }

	// RVA: 0x13EE23C Offset: 0x13EE23C VA: 0x13EE23C
	private void OnDestroy() { }

	// RVA: 0x13EE698 Offset: 0x13EE698 VA: 0x13EE698 Slot: 22
	protected override void OnDisable() { }

	// RVA: 0x13ED7B8 Offset: 0x13ED7B8 VA: 0x13ED7B8
	private void SubscribeSpineCallback() { }

	// RVA: 0x13EE700 Offset: 0x13EE700 VA: 0x13EE700
	private void UnsubscribeSpineCallback() { }

	// RVA: 0x13EE804 Offset: 0x13EE804 VA: 0x13EE804
	private void OnSpineMaterialsUpdated(SkeletonRenderer sr) { }

	// RVA: 0x13EDE70 Offset: 0x13EDE70 VA: 0x13EDE70
	private void ApplyRenderQueueToSpineMaterials(int renderQueue) { }

	// RVA: 0x13EE85C Offset: 0x13EE85C VA: 0x13EE85C
	private void SetSpineMaterialRenderQueue(Material mat, int renderQueue) { }

	// RVA: 0x13ED928 Offset: 0x13ED928 VA: 0x13ED928
	private void EnsureSpineMaterialCopies() { }

	// RVA: 0x13EEB78 Offset: 0x13EEB78 VA: 0x13EEB78
	private void AddSpineMaterialCopies(SkeletonRenderer skeletonRenderer, List<BlendModeMaterials.ReplacementMaterial> replacements) { }

	// RVA: 0x13EE9B0 Offset: 0x13EE9B0 VA: 0x13EE9B0
	private void AddSpineMaterialCopy(SkeletonRenderer skeletonRenderer, Material original) { }

	// RVA: 0x13EEC48 Offset: 0x13EEC48 VA: 0x13EEC48
	private void ReplaceRendererMaterialsWithCopies() { }

	// RVA: 0x13EE264 Offset: 0x13EE264 VA: 0x13EE264
	private void ReleaseSpineMaterialCopies() { }

	// RVA: 0x13EEF40 Offset: 0x13EEF40 VA: 0x13EEF40
	private void RestoreRendererOriginalMaterials() { }

	// RVA: 0x13ED6D0 Offset: 0x13ED6D0 VA: 0x13ED6D0
	private void CacheMaterial() { }

	// RVA: 0x13EF370 Offset: 0x13EF370 VA: 0x13EF370
	private void CacheParticleMaterial(Renderer renderer) { }

	// RVA: 0x13EF4CC Offset: 0x13EF4CC VA: 0x13EF4CC
	private void CacheRegularMaterial(Renderer renderer) { }

	// RVA: 0x13EF59C Offset: 0x13EF59C VA: 0x13EF59C Slot: 55
	public void SetRenderQueue(int renderQueue, int sortingOrder) { }

	// RVA: 0x13EF79C Offset: 0x13EF79C VA: 0x13EF79C Slot: 56
	public void Suspend() { }

	// RVA: 0x13EF8AC Offset: 0x13EF8AC VA: 0x13EF8AC Slot: 57
	public void Resume() { }

	// RVA: 0x13EF9BC Offset: 0x13EF9BC VA: 0x13EF9BC
	public void .ctor() { }

	// RVA: 0x13EFA84 Offset: 0x13EFA84 VA: 0x13EFA84
	private static void .cctor() { }
}

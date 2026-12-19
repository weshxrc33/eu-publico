// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class IngameAvatarClothEffectComponent : MonoBehaviour // TypeDefIndex: 13552
{

	// Fields
	private IUmaAvatar m_Avatar; // 0x20
	public bool AsyncLoading; // 0x28
	private bool PoolDynamicEffects; // 0x29
	private const bool AllowsAnimationInDynamicEffects = false;
	public bool CastShadow; // 0x2A
	private GameObject m_TempBackpack; // 0x30
	public List<GameObject> m_FootPrints; // 0x38
	private LazyDictionary<ResourceID, GameObject> m_OwnershipPool; // 0x40
	private AvatarManager m_AvatarManager; // 0x48
	private bool m_FootPrintsPausedByStealth; // 0x50
	private bool m_FootPrintsPausedByMoveEmote; // 0x51
	private bool m_FootPrintsPausedByPlayerStatus; // 0x52
	private Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> m_ClothEffects; // 0x58
	private Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> m_ClothSkeletonEffects; // 0x60
	private List<IngameAvatarClothEffectComponent.DynamicEffectData> m_DynamicEffects; // 0x68
	private static List<IngameAvatarClothEffectComponent.DynamicEffectData> s_DynamicEffectsPool; // 0x0
	private Action<uint, bool, Object> m_CachedOnAsyncLoadDynamicEffectFromPool; // 0x70
	private Action<uint, bool, Object> m_CachedOnAsyncLoadDynamicEffect; // 0x78
	private static List<ParticleSystem> s_SharedTmpParticlesList; // 0x8
	private static List<Renderer> s_SharedTmpRenderList; // 0x10
	private static List<Animator> s_SharedTmpAnimatorList; // 0x18
	private static List<TweenProperty> s_SharedTmpTweenList; // 0x20
	private static List<MeshRenderer> s_SharedTmpMeshRenderers; // 0x28
	private static List<UMATweenProperty> s_SharedTmpUMATweenList; // 0x30

	// Methods

	// RVA: 0x6058BF0 Offset: 0x6058BF0 VA: 0x6058BF0
	private void Start() { }

	// RVA: 0x6058DF0 Offset: 0x6058DF0 VA: 0x6058DF0
	private void OnDestroy() { }

	// RVA: 0x6059450 Offset: 0x6059450 VA: 0x6059450
	private bool ShouldEnableHighResFallbackForEffect() { }

	// RVA: 0x6059600 Offset: 0x6059600 VA: 0x6059600
	public void PlayIngameAnimEffect(GameObject prefab, UIModelAvatarBase.EWardrobeType wType, bool isPrefab = true, List<GameObject> gos, bool transformEffect = false, bool needRecover = false, bool isEffectHead = false, bool effectForceShow = false, IngameAvatarClothEffectComponent.ClothEffectObject effectData) { }

	// RVA: 0x605A0F8 Offset: 0x605A0F8 VA: 0x605A0F8
	private void ProcessBoneNameRefsIngame(GameObject go, UIModelAvatarBase.EWardrobeType wType, List<GameObject> gos, bool transformEffect = false, bool needRecover = false) { }

	// RVA: 0x605AB1C Offset: 0x605AB1C VA: 0x605AB1C
	public void ProcessBoneNameRefsIngameWithGos(GameObject go, UIModelAvatarBase.EWardrobeType wType, List<GameObject> gos, bool transformEffect = false, bool needRecover = false) { }

	// RVA: 0x605B2EC Offset: 0x605B2EC VA: 0x605B2EC
	public void RecoverBoneNameRefsIngame(List<GameObject> gos) { }

	// RVA: 0x605B6BC Offset: 0x605B6BC VA: 0x605B6BC
	public void SetShowBackpack(GameObject obj) { }

	// RVA: 0x605B724 Offset: 0x605B724 VA: 0x605B724
	public void UneuqippedBackPack() { }

	// RVA: 0x605B784 Offset: 0x605B784 VA: 0x605B784
	public void ShowFootPrints() { }

	// RVA: 0x605B964 Offset: 0x605B964 VA: 0x605B964
	public void HideFootPrints() { }

	// RVA: 0x605BB44 Offset: 0x605BB44 VA: 0x605BB44
	public void PauseFootPrintsByPlayerStatus() { }

	// RVA: 0x605BC88 Offset: 0x605BC88 VA: 0x605BC88
	public void ResumeFootPrintsByPlayerStatus() { }

	// RVA: 0x605BD48 Offset: 0x605BD48 VA: 0x605BD48
	public void PauseFootPrintsByStealth() { }

	// RVA: 0x605BE08 Offset: 0x605BE08 VA: 0x605BE08
	public void ResumeFootPrintsByStealth() { }

	// RVA: 0x605BEC8 Offset: 0x605BEC8 VA: 0x605BEC8
	public void PauseFootPrintsByMoveEmote() { }

	// RVA: 0x605BF88 Offset: 0x605BF88 VA: 0x605BF88
	public void ResumeFootPrintsByMoveEmote() { }

	// RVA: 0x605BC04 Offset: 0x605BC04 VA: 0x605BC04
	private void UpdateFootPrintsVisibility() { }

	// RVA: 0x605A9AC Offset: 0x605A9AC VA: 0x605A9AC
	private static bool ScaleInLocalSpace(GameObject o) { }

	[IDTag(1)]
	// RVA: 0x605C048 Offset: 0x605C048 VA: 0x605C048
	public void ChangeMeshLayer(int layer) { }

	// RVA: 0x605C5FC Offset: 0x605C5FC VA: 0x605C5FC
	private void CancelEffectLoading(IngameAvatarClothEffectComponent.EffectDataBase data, bool pool) { }

	[IDTag(0)]
	// RVA: 0x605C3C0 Offset: 0x605C3C0 VA: 0x605C3C0
	private void ChangeMeshLayer(IngameAvatarClothEffectComponent.EffectDataBase data, int layer) { }

	// RVA: 0x605C70C Offset: 0x605C70C VA: 0x605C70C
	public Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> GetClothEffects() { }

	// RVA: 0x605C764 Offset: 0x605C764 VA: 0x605C764
	public void CollectFaceMaskRenderers(List<MeshRenderer> results) { }

	// RVA: 0x605C7D4 Offset: 0x605C7D4 VA: 0x605C7D4
	public Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> GetClothSkeletonEffects() { }

	// RVA: 0x605C82C Offset: 0x605C82C VA: 0x605C82C
	public IngameAvatarClothEffectComponent.ClothEffectObject GetClothesEffectData(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x605C8E8 Offset: 0x605C8E8 VA: 0x605C8E8
	public IngameAvatarClothEffectComponent.ClothEffectObject GetClothesSkeletonEffectData(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x605C9A4 Offset: 0x605C9A4 VA: 0x605C9A4
	private IngameAvatarClothEffectComponent.ClothEffectObject GetClothesEffectDataByTicket(uint ticket) { }

	// RVA: 0x6058E70 Offset: 0x6058E70 VA: 0x6058E70
	private void CancelClothesEffectLoadings() { }

	// RVA: 0x6059070 Offset: 0x6059070 VA: 0x6059070
	private void CancelClothesSkeletonEffectLoadings() { }

	// RVA: 0x605CCD8 Offset: 0x605CCD8 VA: 0x605CCD8
	public IngameAvatarClothEffectComponent.ClothEffectObject PlayEffect(UIModelAvatarBase.EWardrobeType type, ResourceID res, bool forceSyncLoading = false, bool isSkeletonEffect = false, bool extraEffect = false, bool effectForceShow = false, bool isMultiStateSkeletonEffect = false, bool isFaceMask = false) { }

	[IDTag(1)]
	// RVA: 0x605D3A8 Offset: 0x605D3A8 VA: 0x605D3A8
	private void OnEffectDataLoaded(uint ticket, bool ok, Object obj) { }

	[IDTag(0)]
	// RVA: 0x605D1C8 Offset: 0x605D1C8 VA: 0x605D1C8
	private void OnEffectDataLoaded(IngameAvatarClothEffectComponent.ClothEffectObject effectData, Object obj, bool async) { }

	// RVA: 0x605D540 Offset: 0x605D540 VA: 0x605D540
	public void UpdateEffectVisibility(IngameAvatarClothEffectComponent.ClothEffectObject effectData) { }

	// RVA: 0x605DA00 Offset: 0x605DA00 VA: 0x605DA00
	public void SetEffectsVisibility(uint flag, bool v) { }

	// RVA: 0x605DD10 Offset: 0x605DD10 VA: 0x605DD10
	public void SetEffectVisibility(UIModelAvatarBase.EWardrobeType wardrobeType, uint flag, bool v) { }

	// RVA: 0x605DE14 Offset: 0x605DE14 VA: 0x605DE14
	public void RemoveAnimEffect(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x605E154 Offset: 0x605E154 VA: 0x605E154
	public bool StartDynamicEffect(int id, ResourceID res, bool isVisible) { }

	[IDTag(1)]
	// RVA: 0x605E900 Offset: 0x605E900 VA: 0x605E900
	public void StopDynamicEffect(int id, ResourceID res) { }

	[IDTag(1)]
	// RVA: 0x605F01C Offset: 0x605F01C VA: 0x605F01C
	public void SetDynamicEffectVisibility(int id, bool visible) { }

	// RVA: 0x605F1D4 Offset: 0x605F1D4 VA: 0x605F1D4
	public void RemapDynamicEffectIndexes(Dictionary<int, int> indexes) { }

	[IDTag(1)]
	// RVA: 0x605F3C4 Offset: 0x605F3C4 VA: 0x605F3C4
	private void StartEffects(List<GameObject> list, bool start) { }

	// RVA: 0x605F7DC Offset: 0x605F7DC VA: 0x605F7DC
	private bool StopEffects(GameObject go) { }

	[IDTag(0)]
	// RVA: 0x605F54C Offset: 0x605F54C VA: 0x605F54C
	private void StartEffects(GameObject go, bool start) { }

	// RVA: 0x605FC84 Offset: 0x605FC84 VA: 0x605FC84
	private void StartAnims(List<GameObject> list, bool start) { }

	[IDTag(1)]
	// RVA: 0x605FF40 Offset: 0x605FF40 VA: 0x605FF40
	private void EnableRenderers(List<GameObject> list, bool enable) { }

	[IDTag(0)]
	// RVA: 0x60600C8 Offset: 0x60600C8 VA: 0x60600C8
	private void EnableRenderers(GameObject go, bool enable) { }

	// RVA: 0x60603C8 Offset: 0x60603C8 VA: 0x60603C8
	private void EnableAnimators(List<GameObject> list, bool enable) { }

	// RVA: 0x605E494 Offset: 0x605E494 VA: 0x605E494
	private IngameAvatarClothEffectComponent.DynamicEffectData GetDynamicEffectData(int id, bool remove = false) { }

	// RVA: 0x60607B8 Offset: 0x60607B8 VA: 0x60607B8
	private IngameAvatarClothEffectComponent.DynamicEffectData GetDynamicEffectDataByTicket(uint ticket) { }

	// RVA: 0x6059270 Offset: 0x6059270 VA: 0x6059270
	private void CancelDynamicEffectLoadings() { }

	// RVA: 0x605E5D8 Offset: 0x605E5D8 VA: 0x605E5D8
	private void LoadAndPlayDynamicEffect(IngameAvatarClothEffectComponent.DynamicEffectData data) { }

	// RVA: 0x6060CFC Offset: 0x6060CFC VA: 0x6060CFC
	private void OnAsyncLoadDynamicEffectFromPool(uint ticket, bool ok, Object obj) { }

	// RVA: 0x6060EB4 Offset: 0x6060EB4 VA: 0x6060EB4
	private void OnAsyncLoadDynamicEffect(uint ticket, bool ok, Object obj) { }

	// RVA: 0x6060DF0 Offset: 0x6060DF0 VA: 0x6060DF0
	private void PlayDynamicEffectOnAsyncLoad(uint ticket, bool ok, Object obj, bool isPrefab) { }

	// RVA: 0x6060A68 Offset: 0x6060A68 VA: 0x6060A68
	private void PlayDynamicEffect(IngameAvatarClothEffectComponent.DynamicEffectData data, Object obj, bool isPrefab) { }

	[IDTag(0)]
	// RVA: 0x605EB2C Offset: 0x605EB2C VA: 0x605EB2C
	private void StopDynamicEffect(IngameAvatarClothEffectComponent.DynamicEffectData data) { }

	// RVA: 0x6060FA8 Offset: 0x6060FA8 VA: 0x6060FA8
	private void RecyleResToOwner(ResourceID resID, GameObject obj) { }

	// RVA: 0x6060968 Offset: 0x6060968 VA: 0x6060968
	private GameObject TryGetOwnerPoolEffect(ResourceID resId) { }

	[IDTag(0)]
	// RVA: 0x605F0AC Offset: 0x605F0AC VA: 0x605F0AC
	private void SetDynamicEffectVisibility(IngameAvatarClothEffectComponent.DynamicEffectData data, bool isVisible, bool force) { }

	// RVA: 0x60611D4 Offset: 0x60611D4 VA: 0x60611D4
	public bool ReversePlayDymanicEffect(int id, bool vis, ref List<ParticleSystem> particleSystems) { }

	// RVA: 0x6061AE8 Offset: 0x6061AE8 VA: 0x6061AE8
	public void ResetDymanicEffectBeforeRecyle(int id, List<ParticleSystem> particleSystems) { }

	// RVA: 0x60621E4 Offset: 0x60621E4 VA: 0x60621E4
	public void .ctor() { }

	// RVA: 0x6062278 Offset: 0x6062278 VA: 0x6062278
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EffectDataBase // TypeDefIndex: 13549
{

	// Fields
	public ResourceID ResId; // 0x10
	public bool IsLoaded; // 0x14
	public uint LoadingTicket; // 0x18
	public List<GameObject> GameObjects; // 0x20

	// Properties
	public bool IsLoading { get; }

	// Methods

	// RVA: 0x605CC78 Offset: 0x605CC78 VA: 0x605CC78
	public bool get_IsLoading() { }

	// RVA: 0x60624B4 Offset: 0x60624B4 VA: 0x60624B4 Slot: 4
	public virtual void Reset() { }

	// RVA: 0x6062564 Offset: 0x6062564 VA: 0x6062564
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClothEffectObject : IngameAvatarClothEffectComponent.EffectDataBase // TypeDefIndex: 13550
{

	// Fields
	public UIModelAvatarBase.EWardrobeType Type; // 0x28
	public BitArrayBoolean IsVisible; // 0x30
	public GameObject EffectGo; // 0x38
	public SkinnedMeshRenderer[] effectHeadRenderers; // 0x40
	public bool extraEffect; // 0x48
	public bool isSkeletonEffect; // 0x49
	public bool isMultiStateSkeletonEffect; // 0x4A
	public bool effectForceShow; // 0x4B
	public bool isFaceMask; // 0x4C
	public List<GameObject> faceMaskHiddenGos; // 0x50

	// Methods

	// RVA: 0x605D13C Offset: 0x605D13C VA: 0x605D13C
	public void .ctor(UIModelAvatarBase.EWardrobeType type) { }

	// RVA: 0x606256C Offset: 0x606256C VA: 0x606256C Slot: 4
	public override void Reset() { }

	// RVA: 0x6062600 Offset: 0x6062600 VA: 0x6062600
	public void <>iFixBaseProxy_Reset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DynamicEffectData : IngameAvatarClothEffectComponent.EffectDataBase // TypeDefIndex: 13551
{

	// Fields
	public int Id; // 0x28
	public bool IsVisible; // 0x2C

	// Methods

	// RVA: 0x605E5D0 Offset: 0x605E5D0 VA: 0x605E5D0
	public void .ctor() { }
}

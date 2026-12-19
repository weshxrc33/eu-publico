// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCSkeletonAvatarSystem // TypeDefIndex: 33107
{

	// Fields
	public static string FFEmotePrefix; // 0x0
	private UGCAnimationController m_animController; // 0x10
	private GameObject m_avatarParent; // 0x18
	private GameObject m_boneOwnerObject; // 0x20
	private GameObject m_skeletonObject; // 0x28
	private uint m_runtimeFFAvatarID; // 0x30
	private UGCResOneAvatar m_resAvatar; // 0x38
	private bool m_resAvatarOwnedRef; // 0x40
	private string m_loadingAvatarResUUID; // 0x48
	private int m_avatarLoadGeneration; // 0x50
	private UGCResAnimationClip m_currentUGCEmoteClipRes; // 0x58
	private string m_currentUGCEmoteClipUUID; // 0x60
	private Dictionary<string, Transform> m_boneNameMap; // 0x68
	public Action<GameObject, bool> OnSkeletonBuilt; // 0x70
	public Action<string, string, Renderer> OnPartCreated; // 0x78
	internal Func<SkinnedMeshRenderer, int, Material> MaterialOverrideLookup; // 0x80
	private bool m_combineDirty; // 0x88
	private UGCSkeletonAvatarSystem.PartBitRuntimeData[] m_allPartByRepBit; // 0x90
	private int m_partCountByRepBit; // 0x98
	public BaseLevelObject m_ownerLevelObject; // 0xA0
	private bool m_isEditMode; // 0xA8
	private MonoBehaviour m_editorMonoObj; // 0xB0
	private bool m_isAnimationControllerInited; // 0xB8
	private bool m_isCacheAvatarPartVisableMask1; // 0xB9
	private bool m_isCacheAvatarPartVisableMask2; // 0xBA
	private bool m_isCacheAvatarPartVisableMask3; // 0xBB
	private bool m_isCacheAvatarPartVisableMask4; // 0xBC
	private int m_cacheAvatarPartVisableMask1; // 0xC0
	private int m_cacheAvatarPartVisableMask2; // 0xC4
	private int m_cacheAvatarPartVisableMask3; // 0xC8
	private int m_cacheAvatarPartVisableMask4; // 0xCC
	private UGCSkeletonAvatarSystem.OnAvatarLoaded m_onLoadCallback; // 0xD0
	private Dictionary<string, Transform> m_forceNeedBones; // 0xD8
	private bool m_enableExtraRenderLayer; // 0xE0
	private int m_extraRenderLayer; // 0xE4
	private BaseLevelObjectRendererCollection m_extraRenderCollection; // 0xE8
	private Player m_ownerPlayer; // 0xF0
	private int m_curffAvatarGender; // 0xF8
	private bool m_isAvatarManagerLoaded; // 0xFC
	private AvatarManager m_AvatarManager; // 0x100
	private AvatarManager m_AvatarManagerForPlayerCallTransform; // 0x108
	private UGCSimulateAvatarEntity m_ffSimulateAvatar; // 0x110
	private EmotionManager m_ffEmotionManager; // 0x118
	private uint m_ffWeaponItemID; // 0x120
	private uint m_ffBagItemID; // 0x124
	private uint m_ffPetID; // 0x128
	private uint m_ffAvatarID; // 0x12C
	private bool m_ffAvatarIsFemale; // 0x130
	private uint m_ffPetSkinID; // 0x134
	private GameObject m_ffPetObj; // 0x138
	private PetAnimComponent m_ffPetAnim; // 0x140
	private Transform m_ffUMARenderer; // 0x148
	private string m_ffUMARendererName; // 0x150
	private IEnumerator m_corRepeatPlayCustomAnimInEditor; // 0x158
	private AvatarManager.GPLKFKCPKLO m_tempFFAvatarData; // 0x160
	private Dictionary<int, int> m_userSetClothType2ClothIDMap; // 0x168
	private int m_userSetWeaponSkinID; // 0x170
	private int m_userSetBagSkinID; // 0x174
	private IEnumerator m_corDelaySyncFFAvatar; // 0x178
	private AvatarManager.GPLKFKCPKLO m_curFFAvatarData; // 0x180
	private Dictionary<int, bool> m_showingPartListForFFAvatar; // 0x188
	private List<int> m_tempDisablePartBitList; // 0x190
	public EOENLOIIPOC m_FFUGCPlayerAnimPort; // 0x198
	private UGCSkeletonBoneOwner m_skeletonBoneOwner; // 0x1A0
	private bool m_isLoadingFFAvatar; // 0x1A8
	private List<SkinnedMeshRenderer> m_needCombineMeshRenderer; // 0x1B0
	private GameObject m_combinedMeshObj; // 0x1B8
	private Dictionary<int, int> m_usedBonesDictionary; // 0x1C0

	// Properties
	public Transform SkeletonRoot { get; }
	public GameObject AnimatorObject { get; }
	private bool IsValid { get; }
	public bool IsFFAvatar { get; }
	public bool IsFFPet { get; }
	internal NDMHIHLBPPG AvatarData { get; }
	internal bool IsCombineDirty { get; }

	// Methods

	// RVA: 0x582B95C Offset: 0x582B95C VA: 0x582B95C
	public Transform get_SkeletonRoot() { }

	// RVA: 0x582BB10 Offset: 0x582BB10 VA: 0x582BB10
	public GameObject get_AnimatorObject() { }

	// RVA: 0x582BD40 Offset: 0x582BD40 VA: 0x582BD40
	private bool get_IsValid() { }

	// RVA: 0x582BED0 Offset: 0x582BED0 VA: 0x582BED0
	public bool get_IsFFAvatar() { }

	// RVA: 0x582BF74 Offset: 0x582BF74 VA: 0x582BF74
	public uint GetEffectiveFFAvatarID() { }

	// RVA: 0x582C010 Offset: 0x582C010 VA: 0x582C010
	public void SetFFAvatarID(int avatarId) { }

	// RVA: 0x582C098 Offset: 0x582C098 VA: 0x582C098
	private void TryApplyRuntimeFFAvatarID() { }

	// RVA: 0x582C8C0 Offset: 0x582C8C0 VA: 0x582C8C0
	public bool get_IsFFPet() { }

	// RVA: 0x582C95C Offset: 0x582C95C VA: 0x582C95C
	internal NDMHIHLBPPG get_AvatarData() { }

	// RVA: 0x582C9E8 Offset: 0x582C9E8 VA: 0x582C9E8
	private void ReleaseCurrentUGCEmoteClipRes() { }

	// RVA: 0x582CA74 Offset: 0x582CA74 VA: 0x582CA74
	public void .ctor(GameObject objParent, GameObject boneOwnerGameObject) { }

	// RVA: 0x582CC1C Offset: 0x582CC1C VA: 0x582CC1C
	public void EnableEditMode(bool isEditMode, MonoBehaviour editorMonoObj) { }

	// RVA: 0x582CCA8 Offset: 0x582CCA8 VA: 0x582CCA8
	public void SetAnimationController(UGCAnimationController value) { }

	// RVA: 0x582CF54 Offset: 0x582CF54 VA: 0x582CF54
	private void clearAnimationControllerState() { }

	// RVA: 0x582CD20 Offset: 0x582CD20 VA: 0x582CD20
	private void InitAnimationController() { }

	// RVA: 0x582CFB4 Offset: 0x582CFB4 VA: 0x582CFB4
	public void PreSetPartVisableBeforeLoad(int mask, int baseIndex) { }

	// RVA: 0x582D0B0 Offset: 0x582D0B0 VA: 0x582D0B0
	public void SetAvatarLoadedCallback(UGCSkeletonAvatarSystem.OnAvatarLoaded callback) { }

	// RVA: 0x582D120 Offset: 0x582D120 VA: 0x582D120
	private void applyExtraRenderLayer(GameObject obj) { }

	// RVA: 0x582D328 Offset: 0x582D328 VA: 0x582D328
	public void SetExtraRenderLayer(int layer, BaseLevelObjectRendererCollection renderCollecter) { }

	// RVA: 0x582D604 Offset: 0x582D604 VA: 0x582D604
	public void SetPlayer(Player player) { }

	// RVA: 0x582D674 Offset: 0x582D674 VA: 0x582D674
	private void SyncUGCGenderFlagFromFFAvatar() { }

	[IDTag(2)]
	// RVA: 0x582D75C Offset: 0x582D75C VA: 0x582D75C
	public void LoadAvatar(string avatarResUUID, UGCSkeletonAvatarSystem.OnAvatarLoaded onLoaded, Dictionary<string, Transform> forceNeedBones) { }

	// RVA: 0x582D928 Offset: 0x582D928 VA: 0x582D928
	public void LoadAvatarForCustomPlayer(string avatarResUUID, Dictionary<string, Transform> forceNeedBones) { }

	[IDTag(1)]
	// RVA: 0x582DADC Offset: 0x582DADC VA: 0x582DADC
	public void LoadAvatar(UGCResOneAvatar resAvatar, Dictionary<string, Transform> forceNeedBones) { }

	// RVA: 0x582E5F0 Offset: 0x582E5F0 VA: 0x582E5F0
	public static void GetAllViewablePart(NDMHIHLBPPG data, int partViewMask1, int partViewMask2, int partViewMask3, int partViewMask4, List<POGJOIMIDAM> OutPartList) { }

	// RVA: 0x582E8BC Offset: 0x582E8BC VA: 0x582E8BC
	public bool RefreshAllPartViewable(int partViewMask, int baseIndex = 0, bool tryCombine = false) { }

	// RVA: 0x582F004 Offset: 0x582F004 VA: 0x582F004
	public bool EnableAvatarPartByRepBit(int repBit, bool isEnable) { }

	// RVA: 0x582F6CC Offset: 0x582F6CC VA: 0x582F6CC
	private bool EnableAvatarPart(UGCSkeletonAvatarSystem.PartRuntimeData runtimePart) { }

	// RVA: 0x58301D8 Offset: 0x58301D8 VA: 0x58301D8
	internal bool TryGetPartRendererAny(string group, string part, out Renderer renderer) { }

	// RVA: 0x5830428 Offset: 0x5830428 VA: 0x5830428
	internal bool TryGetPartCombineState(string group, string part, out bool isCombined) { }

	// RVA: 0x58305F4 Offset: 0x58305F4 VA: 0x58305F4
	internal bool TryFindPartByRenderer(SkinnedMeshRenderer renderer, out string group, out string part) { }

	// RVA: 0x5830850 Offset: 0x5830850 VA: 0x5830850
	internal bool get_IsCombineDirty() { }

	// RVA: 0x58308B0 Offset: 0x58308B0 VA: 0x58308B0
	internal void MarkRecombineDirty() { }

	// RVA: 0x5830A0C Offset: 0x5830A0C VA: 0x5830A0C
	internal void TickRecombineIfDirty() { }

	// RVA: 0x582F980 Offset: 0x582F980 VA: 0x582F980
	private bool DisableAvatarPart(UGCSkeletonAvatarSystem.PartRuntimeData runtimePart) { }

	// RVA: 0x582FAD8 Offset: 0x582FAD8 VA: 0x582FAD8
	public GameObject CreateAvatarPart(UGCResOneAvatar.AvatarPart avatarPart, out SkinnedMeshRenderer skinnedMeshRenderer, out Renderer renderer) { }

	// RVA: 0x5830A88 Offset: 0x5830A88 VA: 0x5830A88
	private void cleanAvatarManager() { }

	// RVA: 0x5830D68 Offset: 0x5830D68 VA: 0x5830D68
	private void RemoveUGCAvatarCharacterControllerForPlayer() { }

	// RVA: 0x5830F00 Offset: 0x5830F00 VA: 0x5830F00
	private void cleanFFPet() { }

	// RVA: 0x58310A0 Offset: 0x58310A0 VA: 0x58310A0
	public void Cleanup(bool isCleanSkeletonObject = true, bool preserveBoneAttachments = true) { }

	// RVA: 0x582DC48 Offset: 0x582DC48 VA: 0x582DC48
	public void DestroyAvatar() { }

	// RVA: 0x58316A0 Offset: 0x58316A0 VA: 0x58316A0
	private void rebuildBoneMapFromTransform(Transform t) { }

	// RVA: 0x582EAD0 Offset: 0x582EAD0 VA: 0x582EAD0
	private void refreshFFPetAvatar(bool playDefaultAnim = false) { }

	// RVA: 0x58318C8 Offset: 0x58318C8 VA: 0x58318C8
	private void calcVisablePartList(List<POGJOIMIDAM> OutPartList) { }

	// RVA: 0x5832A58 Offset: 0x5832A58 VA: 0x5832A58
	private List<POGJOIMIDAM> calcFFClothList(AvatarManager.GPLKFKCPKLO retFFAvatarData, out uint bagItemID, out uint weaponItemID) { }

	[IteratorStateMachine]
	// RVA: 0x5833170 Offset: 0x5833170 VA: 0x5833170
	private IEnumerator repeatPlayCustomAnimInEditor(AnimationClip clip) { }

	[IteratorStateMachine]
	// RVA: 0x5833270 Offset: 0x5833270 VA: 0x5833270
	private IEnumerator delayLoadPlayerCloth(AvatarManager.GPLKFKCPKLO pAvatarData) { }

	// RVA: 0x5829CB8 Offset: 0x5829CB8 VA: 0x5829CB8
	public void SetUserSetClothType2ClothIDMap(Dictionary<int, int> map) { }

	// RVA: 0x5829D28 Offset: 0x5829D28 VA: 0x5829D28
	public void SetUserSetWeaponSkinID(int userSetWeaponSkinID) { }

	// RVA: 0x5829D90 Offset: 0x5829D90 VA: 0x5829D90
	public void SetUserSetBagSkinID(int userSetBagSkinID) { }

	// RVA: 0x582A24C Offset: 0x582A24C VA: 0x582A24C
	public void PostFFClothUserChanged(bool refreshLinkPart = false) { }

	// RVA: 0x5833484 Offset: 0x5833484 VA: 0x5833484
	private void syncFFAvatar() { }

	// RVA: 0x5833370 Offset: 0x5833370 VA: 0x5833370
	private void startSyncFFAvatar() { }

	[IteratorStateMachine]
	// RVA: 0x58338E8 Offset: 0x58338E8 VA: 0x58338E8
	private IEnumerator Cor_DelaySyncFFAvatar() { }

	// RVA: 0x58336FC Offset: 0x58336FC VA: 0x58336FC
	private void refreshFFAvatarBag(uint bagItemID, bool force = false) { }

	// RVA: 0x58337E4 Offset: 0x58337E4 VA: 0x58337E4
	private void refreshFFAvatarWeapon(uint weaponItemID) { }

	// RVA: 0x582C1EC Offset: 0x582C1EC VA: 0x582C1EC
	private void refreshFFAvatar(bool playDefaultAnim = false) { }

	// RVA: 0x58339BC Offset: 0x58339BC VA: 0x58339BC
	private void validatePartListByBit() { }

	// RVA: 0x58324B8 Offset: 0x58324B8 VA: 0x58324B8
	private void linkAllPartForFFPart(List<POGJOIMIDAM> curVisablePrtList) { }

	// RVA: 0x5833D34 Offset: 0x5833D34 VA: 0x5833D34
	private void PlayFFPetDefaultAnim() { }

	// RVA: 0x5834044 Offset: 0x5834044 VA: 0x5834044
	private EOENLOIIPOC validatePlayerAnimPort(NewPlayerAnimationSystemComponent myAvatarAnimComponent) { }

	// RVA: 0x58341C0 Offset: 0x58341C0 VA: 0x58341C0
	private bool playEmoteOrClipForFFPlayer(AnimationClip clip, NewPlayerAnimationSystemComponent myAvatarAnimComponent, bool isLoop, bool overrideGamePlayControl) { }

	// RVA: 0x58342B0 Offset: 0x58342B0 VA: 0x58342B0
	public void StopFFPlayerEmote() { }

	// RVA: 0x5834350 Offset: 0x5834350 VA: 0x5834350
	public void StopCharacterAnimationClip() { }

	// RVA: 0x58343E0 Offset: 0x58343E0 VA: 0x58343E0
	public void PauseCharacterAnimationClip() { }

	// RVA: 0x583446C Offset: 0x583446C VA: 0x583446C
	public void ResumeCharacterAnimationClip() { }

	// RVA: 0x58344F8 Offset: 0x58344F8 VA: 0x58344F8
	public void ResetCharacterAnimationClip() { }

	// RVA: 0x5834584 Offset: 0x5834584 VA: 0x5834584
	private void clearAvatarEmoteEffect() { }

	// RVA: 0x58346E0 Offset: 0x58346E0 VA: 0x58346E0
	public void PlayEmoteOrClipForFFPlayer(string emoteOrClipUUID, bool isLoop, bool overrideGamePlayControl = false, bool isClearAvatarEffectOnEmoteEnd = false) { }

	// RVA: 0x5831EF4 Offset: 0x5831EF4 VA: 0x5831EF4
	private void PlayDefaultAnim() { }

	// RVA: 0x5831A1C Offset: 0x5831A1C VA: 0x5831A1C
	private void applyBonesScale() { }

	// RVA: 0x5834A8C Offset: 0x5834A8C VA: 0x5834A8C
	private bool loadFFClothAvatar(UGCResOneAvatar resAvatar) { }

	// RVA: 0x5834B6C Offset: 0x5834B6C VA: 0x5834B6C
	private void OnFFAvatarLoaded(UMAData data) { }

	[IDTag(0)]
	// RVA: 0x582DE0C Offset: 0x582DE0C VA: 0x582DE0C
	private void LoadAvatar(UGCResOneAvatar resAvatar) { }

	// RVA: 0x58356C0 Offset: 0x58356C0 VA: 0x58356C0
	private void OnSkeletonTransformChanged(UGCResource res) { }

	// RVA: 0x58357C0 Offset: 0x58357C0 VA: 0x58357C0
	private void OnAvatarChanged(UGCResource res) { }

	// RVA: 0x58329DC Offset: 0x58329DC VA: 0x58329DC
	private void onSkeletonAndMeshLoaded() { }

	// RVA: 0x5830CF4 Offset: 0x5830CF4 VA: 0x5830CF4
	private void PreserveStaticMountPoints() { }

	// RVA: 0x5831540 Offset: 0x5831540 VA: 0x5831540
	private void PreserveBoneAttachedEntities() { }

	// RVA: 0x583564C Offset: 0x583564C VA: 0x583564C
	public void ClearStaticMountPoints() { }

	// RVA: 0x5831BE8 Offset: 0x5831BE8 VA: 0x5831BE8
	private void RefreshStaticMountPoints() { }

	// RVA: 0x582F1F8 Offset: 0x582F1F8 VA: 0x582F1F8
	private void TryCombineAvatarPart() { }

	// RVA: 0x5835974 Offset: 0x5835974 VA: 0x5835974
	private void CombineAsOneMesh(List<SkinnedMeshRenderer> srcMeshRendererList, GameObject combineGameObject) { }

	// RVA: 0x58351F8 Offset: 0x58351F8 VA: 0x58351F8
	private void TryOverrideHitBox() { }

	// RVA: 0x5837628 Offset: 0x5837628 VA: 0x5837628
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PartRuntimeData // TypeDefIndex: 33097
{

	// Fields
	public GameObject partMesh; // 0x10
	public SkinnedMeshRenderer skinnedMeshRenderer; // 0x18
	public Renderer m_renderer; // 0x20
	public UGCResOneAvatar.AvatarPart partRes; // 0x28
	public bool isCombined; // 0x30
	public UGCSkeletonAvatarSystem ownerAvatar; // 0x38

	// Properties
	public bool IsShow { get; }
	public bool NeedCombine { get; }

	// Methods

	// RVA: 0x582F618 Offset: 0x582F618 VA: 0x582F618
	public bool get_IsShow() { }

	// RVA: 0x5830044 Offset: 0x5830044 VA: 0x5830044
	public bool get_NeedCombine() { }

	// RVA: 0x58376A4 Offset: 0x58376A4 VA: 0x58376A4
	public void OnResGameObjectChanged(UGCResource res) { }

	// RVA: 0x582FF60 Offset: 0x582FF60 VA: 0x582FF60
	public void AddChangedCallback() { }

	// RVA: 0x58315B4 Offset: 0x58315B4 VA: 0x58315B4
	public void RemoveChangedCallback() { }

	// RVA: 0x5833D2C Offset: 0x5833D2C VA: 0x5833D2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PartBitRuntimeData // TypeDefIndex: 33098
{

	// Fields
	public List<UGCSkeletonAvatarSystem.PartRuntimeData> m_partList; // 0x10
	public bool m_isEnable; // 0x18

	// Methods

	// RVA: 0x5833D24 Offset: 0x5833D24 VA: 0x5833D24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnAvatarLoaded : MulticastDelegate // TypeDefIndex: 33099
{

	// Methods

	// RVA: 0x5837A28 Offset: 0x5837A28 VA: 0x5837A28
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x5837AC8 Offset: 0x5837AC8 VA: 0x5837AC8 Slot: 13
	public virtual void Invoke();

	// RVA: 0x5837ADC Offset: 0x5837ADC VA: 0x5837ADC Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x5837B34 Offset: 0x5837B34 VA: 0x5837B34 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CombineSubMeshInfo // TypeDefIndex: 33100
{

	// Fields
	public int[] triangles; // 0x10
	public Material sharedMaterial; // 0x18

	// Methods

	// RVA: 0x5837314 Offset: 0x5837314 VA: 0x5837314
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass141_0 // TypeDefIndex: 33101
{

	// Fields
	public UGCSkeletonAvatarSystem <>4__this; // 0x10
	public bool isLoop; // 0x18
	public bool isClearAvatarEffectOnEmoteEnd; // 0x19
	public bool overrideGamePlayControl; // 0x1A
	public string emoteOrClipUUID; // 0x20

	// Methods

	// RVA: 0x5834A84 Offset: 0x5834A84 VA: 0x5834A84
	public void .ctor() { }

	// RVA: 0x5837B40 Offset: 0x5837B40 VA: 0x5837B40
	internal void <PlayEmoteOrClipForFFPlayer>b__1(uint tid, bool ret, Object res) { }

	// RVA: 0x5837EE0 Offset: 0x5837EE0 VA: 0x5837EE0
	internal void <PlayEmoteOrClipForFFPlayer>b__0(bool succ, UGCResAnimationClip resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 33102
{

	// Fields
	public int generation; // 0x10
	public UGCSkeletonAvatarSystem <>4__this; // 0x18
	public string avatarResUUID; // 0x20

	// Methods

	// RVA: 0x582D920 Offset: 0x582D920 VA: 0x582D920
	public void .ctor() { }

	// RVA: 0x5838110 Offset: 0x5838110 VA: 0x5838110
	internal void <LoadAvatar>b__0(bool succ, UGCResOneAvatar resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 33103
{

	// Fields
	public int generation; // 0x10
	public UGCSkeletonAvatarSystem <>4__this; // 0x18
	public string avatarResUUID; // 0x20

	// Methods

	// RVA: 0x582DAD4 Offset: 0x582DAD4 VA: 0x582DAD4
	public void .ctor() { }

	// RVA: 0x5838300 Offset: 0x5838300 VA: 0x5838300
	internal void <LoadAvatarForCustomPlayer>b__0(bool succ, UGCResOneAvatar resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Cor_DelaySyncFFAvatar>d__122 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33104
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCSkeletonAvatarSystem <>4__this; // 0x20
	private int <waitCount>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5833990 Offset: 0x5833990 VA: 0x5833990
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5838488 Offset: 0x5838488 VA: 0x5838488 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x583848C Offset: 0x583848C VA: 0x583848C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5838700 Offset: 0x5838700 VA: 0x5838700 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5838708 Offset: 0x5838708 VA: 0x5838708 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5838748 Offset: 0x5838748 VA: 0x5838748 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <delayLoadPlayerCloth>d__110 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33105
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCSkeletonAvatarSystem <>4__this; // 0x20
	public AvatarManager.GPLKFKCPKLO pAvatarData; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5833344 Offset: 0x5833344 VA: 0x5833344
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5838750 Offset: 0x5838750 VA: 0x5838750 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5838754 Offset: 0x5838754 VA: 0x5838754 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5838B60 Offset: 0x5838B60 VA: 0x5838B60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5838B68 Offset: 0x5838B68 VA: 0x5838B68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5838BA8 Offset: 0x5838BA8 VA: 0x5838BA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <repeatPlayCustomAnimInEditor>d__109 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33106
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AnimationClip clip; // 0x20
	public UGCSkeletonAvatarSystem <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5833244 Offset: 0x5833244 VA: 0x5833244
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5838BB0 Offset: 0x5838BB0 VA: 0x5838BB0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5838BB4 Offset: 0x5838BB4 VA: 0x5838BB4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5838D58 Offset: 0x5838D58 VA: 0x5838D58 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5838D60 Offset: 0x5838D60 VA: 0x5838D60 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5838DA0 Offset: 0x5838DA0 VA: 0x5838DA0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

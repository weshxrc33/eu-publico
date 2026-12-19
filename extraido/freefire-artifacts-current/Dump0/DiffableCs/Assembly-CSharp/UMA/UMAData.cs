// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class UMAData : MonoBehaviour // TypeDefIndex: 1127
{

	// Fields
	public static bool OptimizeMeshMemory; // 0x0
	public SkinnedMeshRenderer myRenderer; // 0x20
	public HashSet<Renderer> EffectForceShowRenderers; // 0x28
	public uint avatarId; // 0x30
	public bool isSharedModel; // 0x34
	public bool isUsingSharedTex; // 0x35
	public bool isUsingSharedMesh; // 0x36
	public bool firstBake; // 0x37
	public bool GenerateMeshSkipped; // 0x38
	public bool SkipBuildIfNoVisibleChangedSlots; // 0x39
	public UMAGeneratorBase umaGenerator; // 0x40
	public UMAData.GeneratedMaterials generatedMaterials; // 0x48
	private LinkedListNode<UMAData> listNode; // 0x50
	public float atlasResolutionScale; // 0x58
	public bool atlasRelease; // 0x5C
	public bool meshRelease; // 0x5D
	public bool isMeshDirty; // 0x5E
	public bool isShapeDirty; // 0x5F
	public bool isTextureDirty; // 0x60
	public bool isAtlasDirty; // 0x61
	public HMGPJFPFGNN playerid; // 0x68
	public bool isLocalPlayer; // 0x80
	public bool isTeammate; // 0x81
	public bool isCastShadow; // 0x82
	private bool _isHideHead; // 0x83
	private bool _isHideHeadChanged; // 0x84
	public bool noTextureMerge; // 0x85
	public bool noClothTextureMerge; // 0x86
	public bool noSkinMergeWithCondition; // 0x87
	public bool updateTextureSizeByType; // 0x88
	public bool isBone2; // 0x89
	public UMAData.DynamicBoneType dynamicBoneType; // 0x8C
	public bool dynamicBoneAnimatePhysicsMode; // 0x90
	public HangString.StringType hangStringType; // 0x94
	public bool ignoreBlendShapes; // 0x98
	public bool updateWhenOffsceen; // 0x99
	public UMAData.EffectType effectType; // 0x9C
	public string m_OverrideShaderName; // 0xA0
	private PLHPGKLDALK m_OverrideMaterialPropertyInfo; // 0xA8
	private Dictionary<int, PLHPGKLDALK> m_DefaultMaterialPropertyInfo; // 0xB0
	private Nullable<int> m_OverrideRenderQ; // 0xB8
	private bool m_OverrideRenderQIgnoreTransparentLimit; // 0xC0
	private Dictionary<int, int> m_DefaultRenderQ; // 0xC8
	public RuntimeAnimatorController animationController; // 0xD0
	private Dictionary<int, int> animatedBonesTable; // 0xD8
	public Animator mAnimator; // 0xE0
	public bool m_IsLocalPlayerUma; // 0xE8
	public bool m_EnableLocalPlayerCullingModeAlwaysAnim; // 0xE9
	public bool m_ForceAnimatorAlwaysAnimate; // 0xEA
	public bool isThermalView; // 0xEB
	public bool isPlanarShadow; // 0xEC
	public bool isManuallyTickAnimator; // 0xED
	[CompilerGenerated]
	private bool <cancelled>k__BackingField; // 0xEE
	public bool dirty; // 0xEF
	public bool breakUpdate; // 0xF0
	private bool isOfficiallyCreated; // 0xF1
	public UMAData.CharacterUpdatedDelgate OnCharacterUpdatedFixed; // 0xF8
	public UMAData.CharacterBeginCreationDelgate OnCharacterBeginCreation; // 0x100
	public UMADataEvent CharacterCreated; // 0x108
	public UMADataEvent CharacterDestroyed; // 0x110
	public UMADataEvent CharacterUpdated; // 0x118
	public GameObject umaRoot; // 0x120
	public UMAData.UMARecipe umaRecipe; // 0x128
	public Animator animator; // 0x130
	public UMASkeleton skeleton; // 0x138
	public float characterHeight; // 0x140
	public float characterRadius; // 0x144
	public float characterMass; // 0x148
	private bool textureReady; // 0x14C
	private bool meshReady; // 0x14D
	public bool enableMipmap; // 0x14E
	public bool usingRendertargetPool; // 0x14F
	public int textureScale; // 0x150
	public float normalSpecTexScale; // 0x154
	private bool mIsPausedDuringGenerating; // 0x158
	public bool needGenerateMesh; // 0x159
	public bool usingRGB565; // 0x15A
	public static int PauseFrameCount; // 0x4
	public bool isUseSpecialAnimCtrl; // 0x15B
	public bool isRed; // 0x15C
	private List<Texture> backUpTexture; // 0x160
	public Color[] maskColors; // 0x168
	public Color[] maskAdditiveColors; // 0x170
	private bool m_Hide; // 0x178
	private bool m_releaseResource; // 0x179
	private bool m_HasPendingDirtyData; // 0x17A
	private static int m_ColorEffectParamID; // 0x8
	private static List<Material> m_ChangeShaderMaterialsCached; // 0x10
	private static List<Material> m_MaterialsCache; // 0x18

	// Properties
	public bool isHideHead { get; set; }
	public bool isHideHeadChanged { get; }
	public bool cancelled { get; set; }

	// Methods

	// RVA: 0x19AD900 Offset: 0x19AD900 VA: 0x19AD900
	public void SetRendererEnable(bool enable) { }

	// RVA: 0x19ADAE4 Offset: 0x19ADAE4 VA: 0x19ADAE4
	public void MoveToList(LinkedList<UMAData> list) { }

	// RVA: 0x19ADB80 Offset: 0x19ADB80 VA: 0x19ADB80
	public bool get_isHideHead() { }

	// RVA: 0x19ADB88 Offset: 0x19ADB88 VA: 0x19ADB88
	public void set_isHideHead(bool value) { }

	// RVA: 0x19ADBA4 Offset: 0x19ADBA4 VA: 0x19ADBA4
	public bool get_isHideHeadChanged() { }

	// RVA: 0x19ADBAC Offset: 0x19ADBAC VA: 0x19ADBAC
	public void resetHideHeadChanged() { }

	// RVA: 0x19ADBB4 Offset: 0x19ADBB4 VA: 0x19ADBB4
	public void ResetAnimatedBones() { }

	// RVA: 0x19ADC58 Offset: 0x19ADC58 VA: 0x19ADC58
	public void RegisterAnimatedBone(int hash) { }

	// RVA: 0x19ADD20 Offset: 0x19ADD20 VA: 0x19ADD20
	public void RegisterAnimatedBoneHierarchy(int hash) { }

	[CompilerGenerated]
	// RVA: 0x19ADDE8 Offset: 0x19ADDE8 VA: 0x19ADDE8
	public bool get_cancelled() { }

	[CompilerGenerated]
	// RVA: 0x19ADDF0 Offset: 0x19ADDF0 VA: 0x19ADDF0
	private void set_cancelled(bool value) { }

	// RVA: 0x19ADDF8 Offset: 0x19ADDF8 VA: 0x19ADDF8
	public void add_OnCharacterCreated(Action<UMAData> value) { }

	// RVA: 0x19ADEEC Offset: 0x19ADEEC VA: 0x19ADEEC
	public void remove_OnCharacterCreated(Action<UMAData> value) { }

	// RVA: 0x19ADFA0 Offset: 0x19ADFA0 VA: 0x19ADFA0
	public void add_OnCharacterDestroyed(Action<UMAData> value) { }

	// RVA: 0x19AE094 Offset: 0x19AE094 VA: 0x19AE094
	public void remove_OnCharacterDestroyed(Action<UMAData> value) { }

	// RVA: 0x19AE148 Offset: 0x19AE148 VA: 0x19AE148
	public void .ctor() { }

	// RVA: 0x19AE354 Offset: 0x19AE354 VA: 0x19AE354
	private void Awake() { }

	// RVA: 0x19AE4BC Offset: 0x19AE4BC VA: 0x19AE4BC
	private void EnsureGenerator() { }

	// RVA: 0x19AE67C Offset: 0x19AE67C VA: 0x19AE67C
	public void SetupOnAwake() { }

	// RVA: 0x19AE6FC Offset: 0x19AE6FC VA: 0x19AE6FC
	public bool Validate() { }

	// RVA: 0x19AEAA0 Offset: 0x19AEAA0 VA: 0x19AEAA0
	public bool UMAReady() { }

	// RVA: 0x19AEEC0 Offset: 0x19AEEC0 VA: 0x19AEEC0
	public void FireUpdatedEvent(bool cancelled) { }

	// RVA: 0x19AF358 Offset: 0x19AF358 VA: 0x19AF358 Slot: 4
	public virtual void Dirty() { }

	// RVA: 0x19AF38C Offset: 0x19AF38C VA: 0x19AF38C Slot: 5
	public virtual void Dirty(bool highPriority) { }

	// RVA: 0x19AF3E8 Offset: 0x19AF3E8 VA: 0x19AF3E8
	private void AddToDirtyUMA(bool highPriority = false) { }

	// RVA: 0x19AF4E8 Offset: 0x19AF4E8 VA: 0x19AF4E8
	public bool NeedGenerateCombinedMesh() { }

	// RVA: 0x19AF5C4 Offset: 0x19AF5C4 VA: 0x19AF5C4
	public bool IsVisible() { }

	// RVA: 0x19AF5D4 Offset: 0x19AF5D4 VA: 0x19AF5D4
	public void VisibilitySwitch(bool v, bool releaseResource = false) { }

	// RVA: 0x19AFC30 Offset: 0x19AFC30 VA: 0x19AFC30
	public void SetUMARendererActive(bool active) { }

	// RVA: 0x19AFCFC Offset: 0x19AFCFC VA: 0x19AFCFC
	public void SetUMARendererMaterial(Material material) { }

	// RVA: 0x19AFEB4 Offset: 0x19AFEB4 VA: 0x19AFEB4
	private void OnDestroy() { }

	// RVA: 0x19B0404 Offset: 0x19B0404 VA: 0x19B0404
	public void ClearSlotOverlays() { }

	// RVA: 0x19B0138 Offset: 0x19B0138 VA: 0x19B0138
	public void ClearGeneratedMaterialsForUnload() { }

	// RVA: 0x19B0260 Offset: 0x19B0260 VA: 0x19B0260
	public void CleanAvatar() { }

	// RVA: 0x19B048C Offset: 0x19B048C VA: 0x19B048C
	public void CleanTextureSingle(Texture tempTexture) { }

	// RVA: 0x19AFA20 Offset: 0x19AFA20 VA: 0x19AFA20
	public void CleanTextures() { }

	// RVA: 0x19B06DC Offset: 0x19B06DC VA: 0x19B06DC
	public void ClearImplicitTextureRefsBeforeUnload() { }

	// RVA: 0x19AB220 Offset: 0x19AB220 VA: 0x19AB220
	public void CleanMesh(bool destroyRenderer) { }

	// RVA: 0x19AF81C Offset: 0x19AF81C VA: 0x19AF81C
	public void ReleaseMesh() { }

	// RVA: 0x19A9A58 Offset: 0x19A9A58 VA: 0x19A9A58
	public void SetMaskColors(Color[] mask, Color[] additive) { }

	// RVA: 0x19B09E0 Offset: 0x19B09E0 VA: 0x19B09E0
	public void backUpTextures() { }

	// RVA: 0x19AAD1C Offset: 0x19AAD1C VA: 0x19AAD1C
	public void CleanBackUpTextures() { }

	// RVA: 0x19A8998 Offset: 0x19A8998 VA: 0x19A8998
	public void Dirty(bool dnaDirty, bool textureDirty, bool meshDirty) { }

	// RVA: 0x19A8A8C Offset: 0x19A8A8C VA: 0x19A8A8C
	public void Dirty(bool dnaDirty, bool textureDirty, bool meshDirty, bool highPriority) { }

	// RVA: 0x19B0C44 Offset: 0x19B0C44 VA: 0x19B0C44
	public SlotData GetSlot(int index) { }

	// RVA: 0x19B0CD4 Offset: 0x19B0CD4 VA: 0x19B0CD4
	public int GetSlotArraySize() { }

	// RVA: 0x19B0D18 Offset: 0x19B0D18 VA: 0x19B0D18
	public void GotoTPose() { }

	// RVA: 0x19B0FB0 Offset: 0x19B0FB0 VA: 0x19B0FB0
	public void FireCharacterBegunEvents() { }

	// RVA: 0x19AF088 Offset: 0x19AF088 VA: 0x19AF088
	public void FireCharacterCompletedEvents() { }

	// RVA: 0x19B0FD0 Offset: 0x19B0FD0 VA: 0x19B0FD0
	public void AddAdditionalRecipes(UMARecipeBase[] umaAdditionalRecipes, UMAContext context) { }

	// RVA: 0x19B1554 Offset: 0x19B1554 VA: 0x19B1554
	public void SetMeshReady() { }

	// RVA: 0x19B1568 Offset: 0x19B1568 VA: 0x19B1568
	public void SetTextureReady() { }

	// RVA: 0x19B1578 Offset: 0x19B1578 VA: 0x19B1578
	private void OnApplicationPause(bool paused) { }

	// RVA: 0x19B1728 Offset: 0x19B1728 VA: 0x19B1728
	public void SetAnimator(Animator amtr, bool isLocalPlayer = false, bool Enable1PCullingmodeAlwaysAnim = false) { }

	// RVA: 0x19B1768 Offset: 0x19B1768 VA: 0x19B1768
	public void SetForceAnimatorAlwaysAnimate(bool force) { }

	// RVA: 0x19AF08C Offset: 0x19AF08C VA: 0x19AF08C
	public void UpdateRenderVisible(bool visible) { }

	// RVA: 0x19A90A4 Offset: 0x19A90A4 VA: 0x19A90A4
	public void SetUpdateWhenOffSceen(bool flag) { }

	// RVA: 0x19B1820 Offset: 0x19B1820 VA: 0x19B1820
	public void SwitchEffect(UMAData.EffectType effect) { }

	// RVA: 0x19B19AC Offset: 0x19B19AC VA: 0x19B19AC
	public static void ChangeRenderEffect(SkinnedMeshRenderer renderer, UMAData.EffectType effect) { }

	// RVA: 0x19B1F00 Offset: 0x19B1F00 VA: 0x19B1F00
	public void SetAvatartColor(Color color) { }

	// RVA: 0x19B2004 Offset: 0x19B2004 VA: 0x19B2004
	public bool GetMeshBounds(ref Bounds bound) { }

	// RVA: 0x19AEDF8 Offset: 0x19AEDF8 VA: 0x19AEDF8
	private void OverrideShaderAfterUMAReady() { }

	// RVA: 0x19B20EC Offset: 0x19B20EC VA: 0x19B20EC
	public void SetShader(string shaderPath, PLHPGKLDALK overrideProperty, bool force = false, Shader overrideShader) { }

	// RVA: 0x19B4F24 Offset: 0x19B4F24 VA: 0x19B4F24
	public void RevertToDefaultShader() { }

	// RVA: 0x19B424C Offset: 0x19B424C VA: 0x19B424C
	public void RevertToDefaultShaderInternal(bool clearOverrideShaderInfo) { }

	// RVA: 0x19B3508 Offset: 0x19B3508 VA: 0x19B3508
	public void SetRenderQ(int renderQ, bool force = false, bool ignoreTransparentLimit = false) { }

	// RVA: 0x19B4F2C Offset: 0x19B4F2C VA: 0x19B4F2C
	public void RevertToDefaultRenderQ() { }

	// RVA: 0x19B3C94 Offset: 0x19B3C94 VA: 0x19B3C94
	public void RevertToDefaultRenderQInternal(bool clearOverrideInfo) { }

	// RVA: 0x19B4F34 Offset: 0x19B4F34 VA: 0x19B4F34
	public void ClearCallbacks() { }

	// RVA: 0x19B4F9C Offset: 0x19B4F9C VA: 0x19B4F9C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EffectType // TypeDefIndex: 1118
{

	// Fields
	public int value__; // 0x0
	public const UMAData.EffectType EFFECTTYPE_NONE = 0;
	public const UMAData.EffectType EFFECTTYPE_GOD = 1;
	public const UMAData.EffectType EFFECTTYPE_FROZEN = 2;
	public const UMAData.EffectType EFFECTTYPE_FREESTYLE = 3;
	public const UMAData.EffectType EFFECTTYPE_SNOWBALLFROZEN = 4;
	public const UMAData.EffectType EFFECTTYPE_ICEFESTIVAL = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DynamicBoneType // TypeDefIndex: 1119
{

	// Fields
	public int value__; // 0x0
	public const UMAData.DynamicBoneType None = 0;
	public const UMAData.DynamicBoneType DynamicBone = 1;
	public const UMAData.DynamicBoneType Flux = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CharacterUpdatedDelgate : MulticastDelegate // TypeDefIndex: 1120
{

	// Methods

	// RVA: 0x19AA588 Offset: 0x19AA588 VA: 0x19AA588
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x19B52E4 Offset: 0x19B52E4 VA: 0x19B52E4 Slot: 13
	public virtual void Invoke(UMAData umaData);

	// RVA: 0x19B52F8 Offset: 0x19B52F8 VA: 0x19B52F8 Slot: 14
	public virtual IAsyncResult BeginInvoke(UMAData umaData, AsyncCallback callback, object object);

	// RVA: 0x19B5348 Offset: 0x19B5348 VA: 0x19B5348 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CharacterBeginCreationDelgate : MulticastDelegate // TypeDefIndex: 1121
{

	// Methods

	// RVA: 0x19B55CC Offset: 0x19B55CC VA: 0x19B55CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x19B56F0 Offset: 0x19B56F0 VA: 0x19B56F0 Slot: 13
	public virtual void Invoke(UMAData umaData);

	// RVA: 0x19B5704 Offset: 0x19B5704 VA: 0x19B5704 Slot: 14
	public virtual IAsyncResult BeginInvoke(UMAData umaData, AsyncCallback callback, object object);

	// RVA: 0x19B5754 Offset: 0x19B5754 VA: 0x19B5754 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GeneratedMaterials // TypeDefIndex: 1122
{

	// Fields
	public List<UMAData.GeneratedMaterial> materials; // 0x10
	public static List<UMAData.GeneratedMaterial> EmptyMaterials; // 0x0

	// Methods

	// RVA: 0x19AE2C8 Offset: 0x19AE2C8 VA: 0x19AE2C8
	public void .ctor() { }

	// RVA: 0x19B5760 Offset: 0x19B5760 VA: 0x19B5760
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GeneratedMaterial // TypeDefIndex: 1123
{

	// Fields
	public UMAMaterial umaMaterial; // 0x10
	public Material material; // 0x18
	public List<UMAData.MaterialFragment> materialFragments; // 0x20
	public Texture[] resultingAtlasList; // 0x28
	public Vector2 cropResolution; // 0x30
	public float resolutionScale; // 0x38
	public string[] textureNameList; // 0x40
	public float normalHeightRatio; // 0x48
	public float normalWidthRatio; // 0x4C
	public float textureHeightRatio; // 0x50
	public float textureWidthRatio; // 0x54
	public bool noMerge; // 0x58

	// Methods

	// RVA: 0x19B57F4 Offset: 0x19B57F4 VA: 0x19B57F4
	public void Reset() { }

	// RVA: 0x19B58F4 Offset: 0x19B58F4 VA: 0x19B58F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MaterialFragment // TypeDefIndex: 1124
{

	// Fields
	public int size; // 0x10
	public Color baseColor; // 0x14
	public UMAMaterial umaMaterial; // 0x28
	public Rect[] rects; // 0x30
	public UMAData.textureData[] overlays; // 0x38
	public Color32[] overlayColors; // 0x40
	public Color[][] channelMask; // 0x48
	public Color[][] channelAdditiveMask; // 0x50
	public SlotData slotData; // 0x58
	public OverlayData[] overlayData; // 0x60
	public Rect atlasRegion; // 0x68
	public bool isRectShared; // 0x78
	public List<OverlayData> overlayList; // 0x80
	public UMAData.MaterialFragment rectFragment; // 0x88
	public UMAData.textureData baseOverlay; // 0x90
	public int width; // 0x98
	public int height; // 0x9C
	public float channelTypeNormalWidthRatio; // 0xA0
	public float channelTypeNormalHeightRatio; // 0xA4
	public float channelTypeTextureWidthRatio; // 0xA8
	public float channelTypeTextureHeightRatio; // 0xAC

	// Methods

	// RVA: 0x19A4BB0 Offset: 0x19A4BB0 VA: 0x19A4BB0
	public Color GetMultiplier(int overlay, int textureType) { }

	// RVA: 0x19A4B14 Offset: 0x19A4B14 VA: 0x19A4B14
	public Color32 GetAdditive(int overlay, int textureType) { }

	// RVA: 0x19B5980 Offset: 0x19B5980 VA: 0x19B5980
	public void Reset() { }

	// RVA: 0x19B5AA4 Offset: 0x19B5AA4 VA: 0x19B5AA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class textureData // TypeDefIndex: 1125
{

	// Fields
	public Texture[] textureList; // 0x10
	public Texture alphaTexture; // 0x18
	public OverlayDataAsset.OverlayType overlayType; // 0x20

	// Methods

	// RVA: 0x19B5AAC Offset: 0x19B5AAC VA: 0x19B5AAC
	public void Reset() { }

	// RVA: 0x19B5AE8 Offset: 0x19B5AE8 VA: 0x19B5AE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class UMARecipe // TypeDefIndex: 1126
{

	// Fields
	public RaceData raceData; // 0x10
	protected Dictionary<string, int> mergedSharedColors; // 0x18
	public SlotData[] slotDataList; // 0x20
	public OverlayColorData[] sharedColors; // 0x28

	// Methods

	// RVA: 0x19AE830 Offset: 0x19AE830 VA: 0x19AE830
	public bool Validate() { }

	// RVA: 0x19B5AF0 Offset: 0x19B5AF0 VA: 0x19B5AF0
	public void SetRace(RaceData raceData) { }

	// RVA: 0x19B5AF8 Offset: 0x19B5AF8 VA: 0x19B5AF8
	public RaceData GetRace() { }

	// RVA: 0x19B5B00 Offset: 0x19B5B00 VA: 0x19B5B00
	public void SetSlot(int index, SlotData slot) { }

	// RVA: 0x19B5BFC Offset: 0x19B5BFC VA: 0x19B5BFC
	public void SetSlots(SlotData[] slots) { }

	// RVA: 0x19B5C04 Offset: 0x19B5C04 VA: 0x19B5C04
	public void MergeSlot(SlotData slot, bool dontSerialize) { }

	// RVA: 0x19B0C90 Offset: 0x19B0C90 VA: 0x19B0C90
	public SlotData GetSlot(int index) { }

	// RVA: 0x19B6810 Offset: 0x19B6810 VA: 0x19B6810
	public SlotData[] GetAllSlots() { }

	// RVA: 0x19B0CFC Offset: 0x19B0CFC VA: 0x19B0CFC
	public int GetSlotArraySize() { }

	// RVA: 0x19B6818 Offset: 0x19B6818 VA: 0x19B6818
	public static bool OverlayListsMatch(List<OverlayData> list1, List<OverlayData> list2) { }

	// RVA: 0x19B62D8 Offset: 0x19B62D8 VA: 0x19B62D8
	public void MergeMatchingOverlays() { }

	// RVA: 0x19B6980 Offset: 0x19B6980 VA: 0x19B6980
	public UMAData.UMARecipe Mirror() { }

	// RVA: 0x19B1058 Offset: 0x19B1058 VA: 0x19B1058
	public void Merge(UMAData.UMARecipe recipe, bool dontSerialize) { }

	// RVA: 0x19AE5F0 Offset: 0x19AE5F0 VA: 0x19AE5F0
	public void .ctor() { }
}

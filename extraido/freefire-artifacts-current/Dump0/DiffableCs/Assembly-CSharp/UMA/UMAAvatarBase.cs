// Dll : Assembly-CSharp.dll
// Namespace: UMA
public abstract class UMAAvatarBase : MonoBehaviour, IUmaAvatarBase // TypeDefIndex: 1114
{

	// Fields
	public UMAContext context; // 0x20
	public UMAData umaData; // 0x28
	public UMARecipeBase umaRecipe; // 0x30
	public UMARecipeBase[] mUmaAdditionalRecipes; // 0x38
	public UMAGeneratorBase umaGenerator; // 0x40
	public RuntimeAnimatorController animationController; // 0x48
	protected RaceData umaRace; // 0x50
	public UMADataEvent CharacterCreated; // 0x58
	public UMADataEvent CharacterDestroyed; // 0x60
	public UMADataEvent CharacterUpdated; // 0x68
	[Tooltip("If true the existing skeleton is cleared and then rebuilt when the race is changed. Turn this off if you experience animation issues.")]
	public bool rebuildSkeleton; // 0x70
	public static bool ReleaseDataOnRaceChange; // 0x0
	public string override1PSlotName; // 0x78
	public UMAMaterial source1PMaterial; // 0x80
	public UMAMaterial override1PMaterial; // 0x88
	public bool m_IsForceChangeRace; // 0x90
	private string overrideDecalPropertyName; // 0x98
	protected Texture overrideDecalTexture; // 0xA0
	protected uint overrideDecalClothId; // 0xA8
	protected int overrideDecalRecipeHash; // 0xAC
	protected JerseyCaptureHandle m_JerseyHandle; // 0xB0
	private bool m_JerseyTextureRebuildPending; // 0xB8
	protected bool m_UpdateWeaponFlag; // 0xB9

	// Properties
	public UMAData UmaData { get; }
	public RaceData[] AvailableRaces { get; }
	public OverlayColorData[] CurrentSharedColors { get; }

	// Methods

	// RVA: 0x19A8360 Offset: 0x19A8360 VA: 0x19A8360 Slot: 23
	public void SetForceChangeRace() { }

	// RVA: 0x19A836C Offset: 0x19A836C VA: 0x19A836C Slot: 24
	public void SetUpdateWeaponFlag(bool flag) { }

	// RVA: 0x19A8370 Offset: 0x19A8370 VA: 0x19A8370 Slot: 25
	public bool GetUpdateWeaponFlag() { }

	// RVA: 0x19A8378 Offset: 0x19A8378 VA: 0x19A8378 Slot: 26
	public virtual void Awake() { }

	// RVA: 0x19A83AC Offset: 0x19A83AC VA: 0x19A83AC Slot: 27
	public virtual void Initialize() { }

	// RVA: 0x19A8744 Offset: 0x19A8744 VA: 0x19A8744 Slot: 28
	public virtual UMAContextIndividual UseIndividualContextCache(SlotOverlayAssetCache cache) { }

	// RVA: 0x19A8928 Offset: 0x19A8928 VA: 0x19A8928 Slot: 4
	public GameObject GetGameObject() { }

	// RVA: 0x19A8930 Offset: 0x19A8930 VA: 0x19A8930 Slot: 5
	public UMAData get_UmaData() { }

	// RVA: 0x19A8938 Offset: 0x19A8938 VA: 0x19A8938 Slot: 29
	public void ForceUpdate(bool DnaDirty, bool TextureDirty = false, bool MeshDirty = false) { }

	// RVA: 0x19A89F0 Offset: 0x19A89F0 VA: 0x19A89F0
	public void UpdateSameRace() { }

	// RVA: 0x19A8A3C Offset: 0x19A8A3C VA: 0x19A8A3C
	public void UpdateSameRace(bool highPriority) { }

	// RVA: 0x19A8AE8 Offset: 0x19A8AE8 VA: 0x19A8AE8
	public void UpdateNewRace() { }

	// RVA: 0x19A8AF0 Offset: 0x19A8AF0 VA: 0x19A8AF0
	public void UpdateNewRace(bool highPriority) { }

	// RVA: 0x19A8C00 Offset: 0x19A8C00 VA: 0x19A8C00
	public RaceData[] get_AvailableRaces() { }

	// RVA: 0x19A8C40 Offset: 0x19A8C40 VA: 0x19A8C40
	public OverlayColorData[] get_CurrentSharedColors() { }

	// RVA: 0x19A8C68 Offset: 0x19A8C68 VA: 0x19A8C68 Slot: 6
	public void SetEnableMipMap(bool enableMipMap) { }

	// RVA: 0x19A8D24 Offset: 0x19A8D24 VA: 0x19A8D24 Slot: 7
	public void SetEnableRenderTexturePool(bool flag) { }

	// RVA: 0x19A8DE0 Offset: 0x19A8DE0 VA: 0x19A8DE0 Slot: 8
	public void SetTextureScaleFactor(int scale) { }

	// RVA: 0x19A8E9C Offset: 0x19A8E9C VA: 0x19A8E9C Slot: 9
	public void SetNormalSpecTexScale(float scale) { }

	// RVA: 0x19A8F64 Offset: 0x19A8F64 VA: 0x19A8F64 Slot: 10
	public void SetUpdateWhenOffSceen(bool flag) { }

	// RVA: 0x19A916C Offset: 0x19A916C VA: 0x19A916C Slot: 11
	public void SetNeedGenerateMesh(bool needMesh) { }

	// RVA: 0x19A9228 Offset: 0x19A9228 VA: 0x19A9228 Slot: 12
	public void SetUsingRGB565(bool needMesh) { }

	// RVA: 0x19A92E4 Offset: 0x19A92E4 VA: 0x19A92E4 Slot: 13
	public void SetAtlasResolutionScale(float scale) { }

	// RVA: 0x19A93AC Offset: 0x19A93AC VA: 0x19A93AC Slot: 14
	public void SetNoMergeTexture(bool noMerge) { }

	// RVA: 0x19A9468 Offset: 0x19A9468 VA: 0x19A9468 Slot: 15
	public void SetNoClothMergeTexture(bool noMerge) { }

	// RVA: 0x19A9524 Offset: 0x19A9524 VA: 0x19A9524 Slot: 16
	public void SetNoSkinMergeWithCondition(bool noMerge) { }

	// RVA: 0x19A95E0 Offset: 0x19A95E0 VA: 0x19A95E0 Slot: 17
	public void SetUpdateTextureSizeByChannelType(bool update) { }

	// RVA: 0x19A969C Offset: 0x19A969C VA: 0x19A969C
	protected void SetBaseOverlayLimitSize(RaceData racedata) { }

	// RVA: 0x19A971C Offset: 0x19A971C VA: 0x19A971C
	protected void SetOverlayLimitSize(int limitSize, UMAData.UMARecipe cachedRecipe, bool ignoreSkin = false) { }

	// RVA: 0x19A9798 Offset: 0x19A9798 VA: 0x19A9798
	public static void SetOverlayLimitSize(int limitSize, SlotData s, bool ignoreSkin = false) { }

	// RVA: 0x19A99C0 Offset: 0x19A99C0 VA: 0x19A99C0 Slot: 30
	public virtual void EnableDebugLog(bool enable) { }

	// RVA: 0x19A99C4 Offset: 0x19A99C4 VA: 0x19A99C4 Slot: 31
	public virtual void SetVisible(bool visible) { }

	// RVA: 0x19A99C8 Offset: 0x19A99C8 VA: 0x19A99C8 Slot: 32
	public void SetMaskColors(Color[] mask, Color[] additive, bool updateTexture = false) { }

	// RVA: 0x19A9A90 Offset: 0x19A9A90 VA: 0x19A9A90
	protected void Override1PSlotMaterials() { }

	// RVA: 0x19A9CE0 Offset: 0x19A9CE0 VA: 0x19A9CE0 Slot: 21
	public void SetOverrideDecalTexture(Texture tex, uint clothId, int recipeHash) { }

	// RVA: 0x19A9D1C Offset: 0x19A9D1C VA: 0x19A9D1C
	protected void ApplyDecalOverrideIfAny(IList<SlotData> slots, int slotStart, int slotEnd, uint recipeId) { }

	// RVA: 0x19A9F60 Offset: 0x19A9F60 VA: 0x19A9F60
	private void SetDecalOverride(IList<SlotData> slots, int slotStart, int slotEnd, Texture decalTexture, bool bindDirectly) { }

	// RVA: 0x19AA298 Offset: 0x19AA298 VA: 0x19AA298 Slot: 22
	public bool SetJerseyNumberInfo(JerseyCaptureInfo info) { }

	// RVA: 0x19A9F20 Offset: 0x19A9F20 VA: 0x19A9F20
	private bool IsJerseyRecipe(uint recipeId) { }

	// RVA: 0x19AA6AC Offset: 0x19AA6AC VA: 0x19AA6AC
	private void OnJerseyCaptured(JerseyCaptureHandle handle) { }

	// RVA: 0x19AA8F4 Offset: 0x19AA8F4 VA: 0x19AA8F4
	private bool IsJerseyDecalCopiedIntoAtlas(Texture decal) { }

	// RVA: 0x19AAB4C Offset: 0x19AAB4C VA: 0x19AAB4C
	private void OnJerseyTextureRebuilt(UMAData data) { }

	// RVA: 0x19AAE60 Offset: 0x19AAE60 VA: 0x19AAE60
	protected void CleanMeshForRebuildSkeleton() { }

	// RVA: 0x19AB4EC Offset: 0x19AB4EC VA: 0x19AB4EC
	protected void RemoveUGCHidenSlots() { }

	// RVA: 0x19AB7B8 Offset: 0x19AB7B8 VA: 0x19AB7B8
	protected void .ctor() { }
}

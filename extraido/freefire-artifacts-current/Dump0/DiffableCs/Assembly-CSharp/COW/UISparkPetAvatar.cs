// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISparkPetAvatar : Entity // TypeDefIndex: 15990
{

	// Fields
	private SparkPetConfig m_SparkPetConfig; // 0x68
	private Animator m_Animator; // 0x70
	private UISparkPetInputHandler m_InputHandler; // 0x78
	private BoxCollider m_BoxCollider; // 0x80
	private ESparkAvatarType m_SparkAvatarType; // 0x88
	private ESparkAvatarOrigin m_SparkAvatarOrigin; // 0x8C
	private EFriend.SparkState m_SparkState; // 0x90
	private SparkPetCosmeticManager m_CosmeticManager; // 0x98
	private SparkPetAvatarInfoComponent m_SparkPetAvatarInfoComponent; // 0xA0
	private SparkPetEffect m_SparkPetEffect; // 0xA8
	private UISparkPetSocialAreaLightAdjuster m_SparkPetSocialAreaLightAdjuster; // 0xB0
	private float m_BuddySpacing; // 0xB8
	private float m_AnimLoopTimer; // 0xBC
	private string m_CurrentAnimTrigger; // 0xC0
	private bool m_IsAnimLoopInit; // 0xC8
	private bool m_IsAnimLoopEnabled; // 0xC9
	private bool m_IsExternalAnimLoopPaused; // 0xCA
	private bool m_IsPlayingLoopAnim; // 0xCB
	private static readonly string[] BABY_ANIM_TRIGGERS; // 0x0
	private static readonly string[] EVOLUTION_ANIM_TRIGGERS; // 0x8
	private static readonly string[] ULTIMATE_ANIM_TRIGGERS; // 0x10
	private UIModelSparkPet m_ModelSparkPet; // 0xD0
	private GameObject m_AnimSoundObj; // 0xD8
	private GameObject m_DyeVFXObject; // 0xE0
	private BoneNameRefManager m_DyeVFXBoneNameRefManager; // 0xE8
	private uint m_DyeVFXStageID; // 0xF0
	private uint m_ColorID; // 0xF4
	private int m_ColorResourceIndex; // 0xF8
	private bool m_HasColorResource; // 0xFC
	private const float VFX_LEVELUP_LIFETIME = 3;
	private VisualInstanceHolder m_LevelUpVFXHolder; // 0x100

	// Properties
	public float BuddySpacing { get; set; }
	public BoxCollider SparkPetBoxCollider { get; }
	public UISparkPetInputHandler InputHandler { get; }
	public uint StageID { get; }

	// Methods

	// RVA: 0x1B9A5DC Offset: 0x1B9A5DC VA: 0x1B9A5DC
	public float get_BuddySpacing() { }

	// RVA: 0x1B9A634 Offset: 0x1B9A634 VA: 0x1B9A634
	public void set_BuddySpacing(float value) { }

	// RVA: 0x1B9A6A0 Offset: 0x1B9A6A0 VA: 0x1B9A6A0
	public BoxCollider get_SparkPetBoxCollider() { }

	// RVA: 0x1B9A6F8 Offset: 0x1B9A6F8 VA: 0x1B9A6F8
	public UISparkPetInputHandler get_InputHandler() { }

	// RVA: 0x1B9A750 Offset: 0x1B9A750 VA: 0x1B9A750
	public uint get_StageID() { }

	// RVA: 0x1B9A7C0 Offset: 0x1B9A7C0 VA: 0x1B9A7C0
	public void InitSparkPetAvatar(uint ticket, GameObject petGo, SparkPetConfig sparkPetConfig, Action<uint, UISparkPetAvatar, uint> sparkPetAvatarCreatedCallback, ESparkAvatarType eSparkAvatarType, ESparkAvatarOrigin eSparkAvatarOrigin, uint[] appearanceItemIds, EFriend.SparkState sparkState = 1, bool showBeSummonedAnim = false) { }

	// RVA: 0x1B9C068 Offset: 0x1B9C068 VA: 0x1B9C068
	public void PlaySparkPetIdleAnim() { }

	// RVA: 0x1B9C2A0 Offset: 0x1B9C2A0 VA: 0x1B9C2A0
	public void SetAnimLoopEnabled(bool enable) { }

	// RVA: 0x1B9C52C Offset: 0x1B9C52C VA: 0x1B9C52C
	public void ChangeInputHandleEnable(bool isShow) { }

	// RVA: 0x1B9C6E0 Offset: 0x1B9C6E0 VA: 0x1B9C6E0
	public void SwitchToRecoveryActiveState() { }

	// RVA: 0x1B9C7C0 Offset: 0x1B9C7C0 VA: 0x1B9C7C0
	public void ReplaceMaterial(EFriend.SparkState sparkState) { }

	// RVA: 0x1B9C910 Offset: 0x1B9C910 VA: 0x1B9C910
	public void UpdateBoxCollider(EFriend.SparkState sparkState) { }

	// RVA: 0x1B9B264 Offset: 0x1B9B264 VA: 0x1B9B264
	private void InitSparkPetAnimator(Animator sparkPetAnimator, ResourceID sparkPetAnimatorRes) { }

	// RVA: 0x1B9D3D4 Offset: 0x1B9D3D4 VA: 0x1B9D3D4
	public void SetTriggetAnim(string triggerName) { }

	// RVA: 0x1B9D630 Offset: 0x1B9D630 VA: 0x1B9D630
	public void PlaySharePose() { }

	// RVA: 0x1B9D720 Offset: 0x1B9D720 VA: 0x1B9D720
	public void PlaySharePoseFirstFrame(string animName = "Share") { }

	// RVA: 0x1B9C438 Offset: 0x1B9C438 VA: 0x1B9C438
	public void PlayAnim(string name) { }

	// RVA: 0x1B9D4C8 Offset: 0x1B9D4C8 VA: 0x1B9D4C8
	public void ResetTriggers() { }

	// RVA: 0x1B9D830 Offset: 0x1B9D830 VA: 0x1B9D830
	public void SetOverrideAnim(AnimationClip clip, string clipName) { }

	// RVA: 0x1B9DACC Offset: 0x1B9DACC VA: 0x1B9DACC
	private AnimationClip GetAnimClip(RuntimeAnimatorController controller, bool baseClip, string clipName) { }

	// RVA: 0x1B9B544 Offset: 0x1B9B544 VA: 0x1B9B544
	public void InitSparkPetAnimClip() { }

	// RVA: 0x1B9DF48 Offset: 0x1B9DF48 VA: 0x1B9DF48
	private void OverrideSparkAnim(ResourceID sparkPetAnimRes, string animationName) { }

	// RVA: 0x1B9E138 Offset: 0x1B9E138 VA: 0x1B9E138
	public void OverrideSummonAnim() { }

	// RVA: 0x1B9C3A8 Offset: 0x1B9C3A8 VA: 0x1B9C3A8
	public void OverrideBeSummonedAnim() { }

	// RVA: 0x1B9E1C8 Offset: 0x1B9E1C8 VA: 0x1B9E1C8 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x1B9E224 Offset: 0x1B9E224 VA: 0x1B9E224 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x1B9E280 Offset: 0x1B9E280 VA: 0x1B9E280 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x1B9E684 Offset: 0x1B9E684 VA: 0x1B9E684
	public ESparkAvatarType GetSparkAvatarType() { }

	// RVA: 0x1B9E6DC Offset: 0x1B9E6DC VA: 0x1B9E6DC
	public ESparkAvatarOrigin GetSparkAvatarOrigin() { }

	// RVA: 0x1B9E734 Offset: 0x1B9E734 VA: 0x1B9E734
	public void ApplyDyeColor(uint colorID) { }

	// RVA: 0x1B9E814 Offset: 0x1B9E814 VA: 0x1B9E814
	public void SetDyeColor(uint colorID) { }

	// RVA: 0x1B9E968 Offset: 0x1B9E968 VA: 0x1B9E968
	public void UpdateCosmetics(SparkPetCosmeticData cosmeticData) { }

	// RVA: 0x1B9B7BC Offset: 0x1B9B7BC VA: 0x1B9B7BC
	public void LoadCosmeticsFromAppearanceItems(uint[] appearanceItemIds) { }

	// RVA: 0x1B9EA4C Offset: 0x1B9EA4C VA: 0x1B9EA4C
	public void UpdateCosmeticItem(ESparkPetCosmeticType cosmeticType, ResourceID resourceID) { }

	// RVA: 0x1B9EB3C Offset: 0x1B9EB3C VA: 0x1B9EB3C
	public void ClearCosmetics() { }

	[IDTag(1)]
	// RVA: 0x1B9E8E8 Offset: 0x1B9E8E8 VA: 0x1B9E8E8
	private void ApplyDyeMaterialColor(bool hasColorResource, int colorResourceIndex) { }

	[IDTag(0)]
	// RVA: 0x1B9D034 Offset: 0x1B9D034 VA: 0x1B9D034
	private void ApplyDyeMaterialColor(bool hasColorResource, int colorResourceIndex, EFriend.SparkState sparkState) { }

	// RVA: 0x1B9EBA8 Offset: 0x1B9EBA8 VA: 0x1B9EBA8
	private void SetMaterialColorIndex(Material material, bool hasColorResource, int colorResourceIndex) { }

	// RVA: 0x1B9CA6C Offset: 0x1B9CA6C VA: 0x1B9CA6C
	private void ApplyDyeVFXColor(bool hasColorResource, int colorResourceIndex, bool activeVfx = true) { }

	// RVA: 0x1B9B1F8 Offset: 0x1B9B1F8 VA: 0x1B9B1F8
	public void RefreshDressUpHiddenMaterials() { }

	// RVA: 0x1B9EE9C Offset: 0x1B9EE9C VA: 0x1B9EE9C
	private void ApplyDyeVFXBoneRef(GameObject vfxObject) { }

	// RVA: 0x1B9E5A4 Offset: 0x1B9E5A4 VA: 0x1B9E5A4
	private void ReleaseDyeVFXBoneNameRefManager() { }

	// RVA: 0x1B9F248 Offset: 0x1B9F248 VA: 0x1B9F248
	private void Update() { }

	// RVA: 0x1B9F2A8 Offset: 0x1B9F2A8 VA: 0x1B9F2A8
	private void UpdateAnimLoop() { }

	// RVA: 0x1B9F430 Offset: 0x1B9F430 VA: 0x1B9F430
	private void UpdateIdleStateDialogueLoop() { }

	// RVA: 0x1B9F6F4 Offset: 0x1B9F6F4 VA: 0x1B9F6F4
	private void InitAnimLoop() { }

	// RVA: 0x1B9F794 Offset: 0x1B9F794 VA: 0x1B9F794
	private void PlayRandomLoopAnim(ESparkPetStage stage) { }

	// RVA: 0x1B9FAB0 Offset: 0x1B9FAB0 VA: 0x1B9FAB0
	private string[] GetAnimTriggersForStage(ESparkPetStage stage) { }

	// RVA: 0x1B9C308 Offset: 0x1B9C308 VA: 0x1B9C308
	public void ResetAnimLoop() { }

	// RVA: 0x1B9FC20 Offset: 0x1B9FC20 VA: 0x1B9FC20
	public void OnAnimStateEnter(string stateName, AnimatorStateInfo stateInfo) { }

	// RVA: 0x1BA0030 Offset: 0x1BA0030 VA: 0x1BA0030
	public void OnAnimStateExit(string stateName, AnimatorStateInfo stateInfo) { }

	// RVA: 0x1B9CF4C Offset: 0x1B9CF4C VA: 0x1B9CF4C
	public void ClearAllSparkPetEffects() { }

	// RVA: 0x1B9F8F4 Offset: 0x1B9F8F4 VA: 0x1B9F8F4
	private void ShowDialogueAfterAnim(string stateName) { }

	// RVA: 0x1BA02E4 Offset: 0x1BA02E4 VA: 0x1BA02E4
	private static uint GetSurvivalStatus(EFriend.SparkState sparkState) { }

	[IDTag(0)]
	// RVA: 0x1BA085C Offset: 0x1BA085C VA: 0x1BA085C
	private static bool IsOptionalDialogueFieldMatch(string configValue, string currentValue) { }

	[IDTag(1)]
	// RVA: 0x1BA08E4 Offset: 0x1BA08E4 VA: 0x1BA08E4
	private static bool IsOptionalDialogueFieldMatch(uint configValue, uint currentValue) { }

	// RVA: 0x1BA0344 Offset: 0x1BA0344 VA: 0x1BA0344
	private SparkDialogueConfig FindMatchingDialogueConfig(string condition, uint temperID, uint stageID, uint survivalStatus) { }

	// RVA: 0x1BA094C Offset: 0x1BA094C VA: 0x1BA094C
	private List<SparkDialogueConfig> GetAllSparkDialogueConfigs() { }

	// RVA: 0x1BA09F8 Offset: 0x1BA09F8 VA: 0x1BA09F8
	public uint GetSparkStage() { }

	// RVA: 0x1BA0A68 Offset: 0x1BA0A68 VA: 0x1BA0A68
	public EFriend.SparkState GetSparkState() { }

	// RVA: 0x1B9FE18 Offset: 0x1B9FE18 VA: 0x1B9FE18
	private void PlayAnimSound(string stateName) { }

	// RVA: 0x1BA01D4 Offset: 0x1BA01D4 VA: 0x1BA01D4
	private void StopAnimSound() { }

	// RVA: 0x1BA0AC0 Offset: 0x1BA0AC0 VA: 0x1BA0AC0
	private void OnInGameFilterChanged() { }

	// RVA: 0x1B9B104 Offset: 0x1B9B104 VA: 0x1B9B104
	public void RefreshSocialAreaLight() { }

	// RVA: 0x1BA0B18 Offset: 0x1BA0B18 VA: 0x1BA0B18
	private bool IsCurrentNavigationProfile() { }

	// RVA: 0x1BA0C0C Offset: 0x1BA0C0C VA: 0x1BA0C0C
	public void UpdateCosmetic(uint cosmeticType, uint resourceIDValue) { }

	// RVA: 0x1BA0CCC Offset: 0x1BA0CCC VA: 0x1BA0CCC
	public void PlayLevelUpVFX() { }

	// RVA: 0x1BA0E6C Offset: 0x1BA0E6C VA: 0x1BA0E6C
	private void OnLevelUpVFXCreated(GameObject vfxInstance) { }

	// RVA: 0x1BA0FE4 Offset: 0x1BA0FE4 VA: 0x1BA0FE4
	public void .ctor() { }

	// RVA: 0x1BA109C Offset: 0x1BA109C VA: 0x1BA109C
	private static void .cctor() { }

	// RVA: 0x1BA1260 Offset: 0x1BA1260 VA: 0x1BA1260
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x1BA1268 Offset: 0x1BA1268 VA: 0x1BA1268
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x1BA1270 Offset: 0x1BA1270 VA: 0x1BA1270
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

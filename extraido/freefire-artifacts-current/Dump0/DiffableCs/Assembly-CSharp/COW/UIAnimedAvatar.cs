// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAnimedAvatar : UIAvatar, IPausable, IAvatarProvider // TypeDefIndex: 15975
{

	// Fields
	protected const string IDLE_ANIM_PATTERN = "lobby";
	protected const string CHANGE_CLOTHES_ANIM_PATTERN = "customanim";
	protected const string SHOW_POSE_PATTERN = "special01";
	protected const float PLAY_IDLE_DELTA_TIME = 3;
	protected const float PLAY_EMOTE_IDLE_DELTA_TIME = 7;
	protected const float PLAY_FINISH_MOVE_IDLE_DELTA_TIME = 3;
	private AvatarTakePhotoSetting m_AvatarTakePhotoSetting; // 0x138
	protected Animator m_PlayerAnimator; // 0x140
	protected AvatarPropManager m_AvatarPropManager; // 0x148
	protected AvatarDynamicEffectManager m_DynamicEffectManager; // 0x150
	private EmotionManager m_EmotionManager; // 0x158
	private PropertyData m_CurrentAvatarPropData; // 0x160
	private PropertyData m_CurrentClothPropData; // 0x168
	protected uint m_TransfromSoundTicket; // 0x170
	protected bool m_PlayingShowPose; // 0x174
	protected float m_ShowPoseTime; // 0x178
	protected float m_ShowPoseAnimInterval; // 0x17C
	protected float m_ShowPoseCoolDownSeconds; // 0x180
	protected bool m_IsCustomStandIdle; // 0x184
	protected bool m_IsPlayEmoteAnim; // 0x185
	protected bool m_IsPlayLobbyEmoteAnim; // 0x186
	public int TeamPosId; // 0x188
	protected BitArrayBoolean m_IsVisible; // 0x190
	public const uint ISVISIBLE_COMMON = 1;
	public const uint ISVISIBLE_ANIMATION = 2;
	public const uint ISVISIBLE_PREIVEW = 4;
	public const uint ISVISIBLE_ANIMATIONEVENT = 8;
	public const uint ISVISIBLE_TRANSFORMER = 16;
	public const uint ISVISIBLE_ENTERGROUPEFFECT = 32;
	public const uint ISVISIBLE_GROUPANIM = 64;
	public const uint ISVISIBLE_CUSTOM = 128;
	public Action AvatarCoLobbyFinishedCallback; // 0x198
	protected ReplaceAnimData m_ChangeClothesAnim; // 0x1A0
	protected ReplaceAnimData m_IdleAnim; // 0x1A8
	private Dictionary<int, float> m_GunShowTimeDic; // 0x1B0
	private UIAnimedAvatar.GunType m_UseGunType; // 0x1B8
	private bool m_NeedToPlayGun; // 0x1BC
	private float m_PlayGunTime; // 0x1C0
	private bool m_FirstPlayGunIdle; // 0x1C4
	private float m_ShowGunIdleSeconds; // 0x1C8
	private bool m_PreviewPlayGun; // 0x1CC
	protected ResourceID m_GunResId; // 0x1D0
	protected ResourceID m_GunDefaultResId; // 0x1D4
	private ResourceID m_GunParticleId; // 0x1D8
	private ResourceID m_GunFireEffectId; // 0x1DC
	private ResourceID m_MeleeRunEffectId; // 0x1E0
	protected ResourceID m_GunResIdSecond; // 0x1E4
	protected LEIDHOPHNBO m_CollectionResData; // 0x1E8
	private ResourceID m_GunFireSoundId; // 0x1F0
	private bool m_DualWield; // 0x1F4
	private bool m_FistUseForeArm; // 0x1F5
	private bool m_FistRightZScaleInverse; // 0x1F6
	private bool m_DoubleWeapon; // 0x1F7
	private bool m_FistDoubleWeapon; // 0x1F8
	protected AnimationClip m_IdleSpecialAnim; // 0x200
	private ResourceID m_StandIdleAnimRes; // 0x208
	private ResourceID m_ShowPoseAnimRes; // 0x20C
	private uint m_delayCallShowWeapon; // 0x210
	protected AvatarAbInfos m_AvatarAbInfos; // 0x218
	protected float m_PlayIdleTime; // 0x220
	protected bool m_CanRecordIdle; // 0x224
	protected bool m_CanPlaySpecialIdle; // 0x225
	protected bool m_RealPlaySpecialIdle; // 0x226
	protected float m_PlayIdleDeltaTime; // 0x228
	protected bool m_CanPlayIdleAlternative; // 0x22C
	protected bool m_RealPlayIdleAlternative; // 0x22D
	protected bool m_RootScaleAndSkinEnabled; // 0x22E
	protected bool m_IsPlayFacialAnim; // 0x22F
	private bool m_IsDoubleAnim; // 0x230
	private bool m_IsRecycleProp; // 0x231
	private bool m_SkipSpecailAnim; // 0x232
	private float m_RandomSpeicalIdleTime; // 0x234
	protected bool m_IsSkipCustom; // 0x238
	protected bool m_IsAvatarReady; // 0x239
	private float m_AvatarPosY; // 0x23C
	private BattleFlagConfigData m_BattleFlagConfigData; // 0x240
	protected GameObject m_OneShotObj; // 0x248
	public GameObject LightObj; // 0x250
	public ResourceID LightResID; // 0x258
	private Transform m_characterRoot; // 0x260
	private UIAvatarBoneNodeAdapter m_BoneNodeAdapter; // 0x268
	protected UIAvatarTransformer m_AvatarTransformer; // 0x270
	protected bool m_IsTransformed; // 0x278
	protected bool m_BackpackDirtyDuringTransform; // 0x279
	protected bool m_IsPlayingAvatarTransform; // 0x27A
	private uint m_PlayingAvatarTransformID; // 0x27C
	private EAvatarModelIngameType m_AvatarTransModelType; // 0x280
	[CompilerGenerated]
	private EAvatarModelIngameType <AvatarTransformSourceModelType>k__BackingField; // 0x284
	[CompilerGenerated]
	private EAvatarModelIngameType <AvatarTransformTargetModelType>k__BackingField; // 0x288
	public Nullable<ResourceID> EmoteEffectRes; // 0x28C
	private ResourceID m_CurEmoteSoundResID; // 0x294
	private int m_CurrentEmotionEffIdx; // 0x298
	private bool m_DoNotCallUpdateCallack; // 0x29C
	protected GameObject m_backpack; // 0x2A0
	[CompilerGenerated]
	private uint <EmoteID>k__BackingField; // 0x2A8
	protected EDuoEmoteStage DuoEmoteStage; // 0x2AC
	public bool IsEmotePreview; // 0x2B0
	private uint m_CooperateEmoteRandSeed; // 0x2B4
	[CompilerGenerated]
	private bool <IsFreezeEmote>k__BackingField; // 0x2B8
	[CompilerGenerated]
	private uint <GroupEmoteID>k__BackingField; // 0x2BC
	[CompilerGenerated]
	private EmoteExtralInfo <ExtralInfo>k__BackingField; // 0x2C0
	[CompilerGenerated]
	private int <SkillEffectSpecialMatIndex>k__BackingField; // 0x2C8
	private uint m_EmoteSoundTicket; // 0x2CC
	private uint m_FreezeLoopSoundTicket; // 0x2D0
	private uint m_GroupAnimLoadAsync; // 0x2D4
	protected GameObject m_MvpCamera; // 0x2D8
	protected CameraAnimationManager m_EmoteCameraAnimationManager; // 0x2E0
	protected uint m_DelayCallPlayExtraSound; // 0x2E8
	[CompilerGenerated]
	private bool <UsingClothProp>k__BackingField; // 0x2EC
	private bool m_UsingAvatarProp; // 0x2ED
	public double FistSpecialAnimTime; // 0x2F0
	public Action OnFistSpecialAnimEnd; // 0x2F8
	public int CurAnimationStateInfoHash; // 0x300
	private float CurAnimationStateInfoTime; // 0x304
	protected uint UMAMaterialAnimPackBagID; // 0x308
	protected uint UMAMaterialAnimPackBagLevel; // 0x30C
	private IEnumerator freezeEmoteEndCor; // 0x310
	private bool m_AnimPaused; // 0x318
	private GameObject m_transformerAvatar; // 0x320
	private IEnumerator playEmontionAnimCor; // 0x328
	private bool m_isBreakFFEmotePlay; // 0x330
	private IEnumerator m_ugcAnimCor; // 0x338
	private PreviewCustomCamera m_PreviewSuperEmote; // 0x340
	public float GachaHideModelSuperEmoteCameraDepth; // 0x348
	public float GachaSuperEmoteCameraDepth; // 0x34C
	public bool IsGachaHideModel; // 0x350
	private IEnumerator playLastKillAnimCor; // 0x358
	[CompilerGenerated]
	private bool <IsWeaponIdleAnimReplaced>k__BackingField; // 0x360
	protected AnimationClip CachedIdleAnimClip; // 0x368
	private ResourceID MaleCustomStandIdleResAnim; // 0x370
	private ResourceID FemaleCustomStandIdleResAnim; // 0x374
	private Dictionary<Transform, UIAnimedAvatar.TransCache> m_TmpDynamicBones; // 0x378
	private string doubleSpecialanim; // 0x380
	private string doubleIdleanim; // 0x388
	private LobbyAvatarLookAtComponent m_LookAtComponent; // 0x390
	private bool canShowWeapon; // 0x398
	private bool m_DynamicBonesActive; // 0x399
	private static List<DynamicBone> _dynamicBones; // 0x0
	private static List<HangManager> _hangManagers; // 0x8
	private PreviewCustomCamera m_PreviewFinishMove; // 0x3A0
	private PreviewCustomCamera m_PreviewClothAnim; // 0x3A8
	public float GachaHideModelFinishMoveCameraDepth; // 0x3B0
	public float GachaFinishMoveCameraDepth; // 0x3B4

	// Properties
	public uint WeaponSkinOnHand { get; }
	public bool RealPlaySpecialIdle { get; }
	public bool IsPlayFacialAnim { get; }
	protected UIAvatarTransformer AvatarTransformer { get; }
	public bool IsPlayingAvatarTransform { get; }
	public EAvatarModelIngameType AvatarTransModelType { get; }
	public EAvatarModelIngameType AvatarTransformSourceModelType { get; set; }
	public EAvatarModelIngameType AvatarTransformTargetModelType { get; set; }
	public bool IsTransformed { get; }
	public AvatarTransformData AvatarTransformingData { get; }
	public uint AvaterTransformingLevel { get; }
	public TransformData CurrentTransformData { get; }
	public int CurrentEmotionEffIdx { get; set; }
	public bool DoNotCallUpdateCallback { get; set; }
	public uint EmoteID { get; set; }
	public bool IsFreezeEmote { get; set; }
	public uint GroupEmoteID { get; set; }
	public EmoteExtralInfo ExtralInfo { get; set; }
	public int SkillEffectSpecialMatIndex { get; set; }
	public bool UsingClothProp { get; set; }
	public bool UsingAvatarProp { get; set; }
	public Animator PlayerAnimator { get; }
	public GameObject TransformerAvatar { get; }
	public PreviewCustomCamera CurPreviewSuperEmote { get; }
	private bool IsIdleAnimReplaced { get; }
	public bool IsWeaponIdleAnimReplaced { get; set; }
	private static List<DynamicBone> dynamicBones { get; }
	private static List<HangManager> hangManagers { get; }
	public PreviewCustomCamera CurPreviewFinishMove { get; }

	// Methods

	// RVA: 0x1B5CE74 Offset: 0x1B5CE74 VA: 0x1B5CE74
	public uint get_WeaponSkinOnHand() { }

	// RVA: 0x1B5CEE4 Offset: 0x1B5CEE4 VA: 0x1B5CEE4
	public bool get_RealPlaySpecialIdle() { }

	// RVA: 0x1B5CF3C Offset: 0x1B5CF3C VA: 0x1B5CF3C
	public bool get_IsPlayFacialAnim() { }

	// RVA: 0x1B5CF94 Offset: 0x1B5CF94 VA: 0x1B5CF94
	protected UIAvatarTransformer get_AvatarTransformer() { }

	// RVA: 0x1B5CFEC Offset: 0x1B5CFEC VA: 0x1B5CFEC
	public bool get_IsPlayingAvatarTransform() { }

	// RVA: 0x1B5D044 Offset: 0x1B5D044 VA: 0x1B5D044
	public EAvatarModelIngameType get_AvatarTransModelType() { }

	[CompilerGenerated]
	// RVA: 0x1B5D09C Offset: 0x1B5D09C VA: 0x1B5D09C
	public EAvatarModelIngameType get_AvatarTransformSourceModelType() { }

	[CompilerGenerated]
	// RVA: 0x1B5D0A4 Offset: 0x1B5D0A4 VA: 0x1B5D0A4
	private void set_AvatarTransformSourceModelType(EAvatarModelIngameType value) { }

	[CompilerGenerated]
	// RVA: 0x1B5D0AC Offset: 0x1B5D0AC VA: 0x1B5D0AC
	public EAvatarModelIngameType get_AvatarTransformTargetModelType() { }

	[CompilerGenerated]
	// RVA: 0x1B5D0B4 Offset: 0x1B5D0B4 VA: 0x1B5D0B4
	private void set_AvatarTransformTargetModelType(EAvatarModelIngameType value) { }

	// RVA: 0x1B5D0BC Offset: 0x1B5D0BC VA: 0x1B5D0BC
	public void MarkTransformTransition(EAvatarModelIngameType source, EAvatarModelIngameType target) { }

	// RVA: 0x1B5D134 Offset: 0x1B5D134 VA: 0x1B5D134
	public bool get_IsTransformed() { }

	// RVA: 0x1B5D18C Offset: 0x1B5D18C VA: 0x1B5D18C
	public SkinnedMeshRenderer[] GetTransformedRenderers() { }

	// RVA: 0x1B5D208 Offset: 0x1B5D208 VA: 0x1B5D208
	public void MakeTransformEffectVisible(bool flag) { }

	// RVA: 0x1B5D28C Offset: 0x1B5D28C VA: 0x1B5D28C
	public bool GetOriginalModelFemale() { }

	// RVA: 0x1B5D310 Offset: 0x1B5D310 VA: 0x1B5D310
	public AvatarTransformData get_AvatarTransformingData() { }

	// RVA: 0x1B5D388 Offset: 0x1B5D388 VA: 0x1B5D388
	public uint get_AvaterTransformingLevel() { }

	// RVA: 0x1B5D3F8 Offset: 0x1B5D3F8 VA: 0x1B5D3F8
	public TransformData get_CurrentTransformData() { }

	// RVA: 0x1B5D468 Offset: 0x1B5D468 VA: 0x1B5D468
	public void TryStopEmotionAndRebuildWeapon() { }

	// RVA: 0x1B5D688 Offset: 0x1B5D688 VA: 0x1B5D688
	protected Transform GetCharacterRoot() { }

	// RVA: 0x1B5D7AC Offset: 0x1B5D7AC VA: 0x1B5D7AC
	public void set_CurrentEmotionEffIdx(int value) { }

	// RVA: 0x1B5D978 Offset: 0x1B5D978 VA: 0x1B5D978
	public int get_CurrentEmotionEffIdx() { }

	// RVA: 0x1B5D9D0 Offset: 0x1B5D9D0 VA: 0x1B5D9D0
	public bool get_DoNotCallUpdateCallback() { }

	// RVA: 0x1B5DA28 Offset: 0x1B5DA28 VA: 0x1B5DA28
	public void set_DoNotCallUpdateCallback(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1B5DA88 Offset: 0x1B5DA88 VA: 0x1B5DA88
	public uint get_EmoteID() { }

	[CompilerGenerated]
	// RVA: 0x1B5DA90 Offset: 0x1B5DA90 VA: 0x1B5DA90
	public void set_EmoteID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1B5DA98 Offset: 0x1B5DA98 VA: 0x1B5DA98
	public bool get_IsFreezeEmote() { }

	[CompilerGenerated]
	// RVA: 0x1B5DAA0 Offset: 0x1B5DAA0 VA: 0x1B5DAA0
	public void set_IsFreezeEmote(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1B5DAA8 Offset: 0x1B5DAA8 VA: 0x1B5DAA8
	public uint get_GroupEmoteID() { }

	[CompilerGenerated]
	// RVA: 0x1B5DAB0 Offset: 0x1B5DAB0 VA: 0x1B5DAB0
	public void set_GroupEmoteID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1B5DAB8 Offset: 0x1B5DAB8 VA: 0x1B5DAB8
	public EmoteExtralInfo get_ExtralInfo() { }

	[CompilerGenerated]
	// RVA: 0x1B5DAC0 Offset: 0x1B5DAC0 VA: 0x1B5DAC0
	public void set_ExtralInfo(EmoteExtralInfo value) { }

	[CompilerGenerated]
	// RVA: 0x1B5DACC Offset: 0x1B5DACC VA: 0x1B5DACC
	public int get_SkillEffectSpecialMatIndex() { }

	[CompilerGenerated]
	// RVA: 0x1B5DAD4 Offset: 0x1B5DAD4 VA: 0x1B5DAD4
	public void set_SkillEffectSpecialMatIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x1B5DADC Offset: 0x1B5DADC VA: 0x1B5DADC
	public bool get_UsingClothProp() { }

	[CompilerGenerated]
	// RVA: 0x1B5DAE4 Offset: 0x1B5DAE4 VA: 0x1B5DAE4
	public void set_UsingClothProp(bool value) { }

	// RVA: 0x1B5DAEC Offset: 0x1B5DAEC VA: 0x1B5DAEC
	public bool get_UsingAvatarProp() { }

	// RVA: 0x1B5DB44 Offset: 0x1B5DB44 VA: 0x1B5DB44
	public void set_UsingAvatarProp(bool value) { }

	// RVA: 0x1B5DBA4 Offset: 0x1B5DBA4 VA: 0x1B5DBA4
	public bool GetAvatarReady() { }

	// RVA: 0x1B5DC04 Offset: 0x1B5DC04 VA: 0x1B5DC04
	public bool GetCollectionBackpackReady() { }

	// RVA: 0x1B5DC64 Offset: 0x1B5DC64 VA: 0x1B5DC64
	public Dictionary<uint, bool> GetAbClothesReady() { }

	// RVA: 0x1B5DD1C Offset: 0x1B5DD1C VA: 0x1B5DD1C
	public bool CHeckNoDiffFromClothes(Dictionary<uint, bool> temp) { }

	// RVA: 0x1B5DF40 Offset: 0x1B5DF40 VA: 0x1B5DF40
	public Animator get_PlayerAnimator() { }

	// RVA: 0x1B5DF98 Offset: 0x1B5DF98 VA: 0x1B5DF98 Slot: 34
	public override void InitAvatar(bool isLocal, bool isPreview = false, int textureScale = 1, FrontEndPreviewComponent frontEndPreviewComponent, bool isTeammate = false) { }

	// RVA: 0x1B5E0F0 Offset: 0x1B5E0F0 VA: 0x1B5E0F0 Slot: 44
	protected override void CharacterUpdateCallBack(UMAData umaData) { }

	// RVA: 0x1B5E6B8 Offset: 0x1B5E6B8 VA: 0x1B5E6B8
	private void SetUpDynamicEffect() { }

	// RVA: 0x1B5E7B8 Offset: 0x1B5E7B8 VA: 0x1B5E7B8
	private void ResetAnims() { }

	// RVA: 0x1B5F548 Offset: 0x1B5F548 VA: 0x1B5F548 Slot: 56
	protected override void OnSetAvatarDone(CSSharedAvatarData aData) { }

	// RVA: 0x1B5F9FC Offset: 0x1B5F9FC VA: 0x1B5F9FC Slot: 47
	protected override void ChangeRace(string race) { }

	// RVA: 0x1B5F68C Offset: 0x1B5F68C VA: 0x1B5F68C
	public void UpdatePropItem() { }

	// RVA: 0x1B5FB98 Offset: 0x1B5FB98 VA: 0x1B5FB98
	public bool CheckAvatarHasWeapon() { }

	// RVA: 0x1B5FC04 Offset: 0x1B5FC04 VA: 0x1B5FC04
	protected void Update() { }

	// RVA: 0x1B5FEB0 Offset: 0x1B5FEB0 VA: 0x1B5FEB0 Slot: 61
	protected virtual void DoUpdate() { }

	// RVA: 0x1B60814 Offset: 0x1B60814 VA: 0x1B60814
	private void CheckFistAnimEnd() { }

	// RVA: 0x1B60468 Offset: 0x1B60468 VA: 0x1B60468
	private void CheckEmoteAnimationEnd() { }

	// RVA: 0x1B608C4 Offset: 0x1B608C4 VA: 0x1B608C4
	public void SetLobbyTakePhotoEmoteExitCallBack(Action<float, bool> cb) { }

	// RVA: 0x1B60920 Offset: 0x1B60920 VA: 0x1B60920
	public void ResetLobbyTakePhotoEmoteExitCallBack() { }

	// RVA: 0x1B60978 Offset: 0x1B60978 VA: 0x1B60978 Slot: 57
	public override void ResetAvatar() { }

	// RVA: 0x1B618E4 Offset: 0x1B618E4 VA: 0x1B618E4
	public void ResetWeaponShow() { }

	// RVA: 0x1B619EC Offset: 0x1B619EC VA: 0x1B619EC
	protected GameObject BuildEffectsTriggerBackpackAndAttach(BackPackData backPackData, bool actualFemale) { }

	// RVA: 0x1B6241C Offset: 0x1B6241C VA: 0x1B6241C
	public void ClearBackpack() { }

	// RVA: 0x1B6255C Offset: 0x1B6255C VA: 0x1B6255C
	protected void DestroyBackpack(bool clearInternalState = true) { }

	// RVA: 0x1B626CC Offset: 0x1B626CC VA: 0x1B626CC
	public void ForceUpdateBackPackUma() { }

	// RVA: 0x1B61828 Offset: 0x1B61828 VA: 0x1B61828
	public void ClearBackPackSlot() { }

	// RVA: 0x1B62814 Offset: 0x1B62814 VA: 0x1B62814
	public void ClearBackPackPrefab() { }

	// RVA: 0x1B628F0 Offset: 0x1B628F0 VA: 0x1B628F0
	protected void ProcessPackbagMaterialAnimEffect(uint itemID, uint level) { }

	// RVA: 0x1B62D74 Offset: 0x1B62D74 VA: 0x1B62D74
	protected void SetPackbagMaterialAnimIDAndLevel(uint itemID, uint level) { }

	// RVA: 0x1B62738 Offset: 0x1B62738 VA: 0x1B62738
	protected void CleanPackbagMaterialAnimEffect() { }

	// RVA: 0x1B62A60 Offset: 0x1B62A60 VA: 0x1B62A60
	protected void LoadMaterialAnimEffect(uint itemID, int type, uint level) { }

	// RVA: 0x1B62E5C Offset: 0x1B62E5C VA: 0x1B62E5C
	public bool CheckLobbyEmoteAnim() { }

	// RVA: 0x1B62EB4 Offset: 0x1B62EB4 VA: 0x1B62EB4
	public void SetAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x1B62FC4 Offset: 0x1B62FC4 VA: 0x1B62FC4
	public Camera GetMvpCamera() { }

	// RVA: 0x1B630AC Offset: 0x1B630AC VA: 0x1B630AC
	public void CloseMvpCamera() { }

	// RVA: 0x1B631C4 Offset: 0x1B631C4 VA: 0x1B631C4
	public void PlayAnimClipAtLobby(ResourceID resId, bool needdelayshow = false, bool loop = false, bool playIdleAlternate = false, uint groupAnimID = 0, GroupAnimData groupAnimData, float playIdleDeltaTime = 7, bool async = false, bool isPlayLobbyEmoteAnim = true, bool showMvpAnim = false) { }

	// RVA: 0x1B63A48 Offset: 0x1B63A48 VA: 0x1B63A48
	public void RegisterCoAtLobbyCallback(Action callback) { }

	[IteratorStateMachine]
	// RVA: 0x1B63B74 Offset: 0x1B63B74 VA: 0x1B63B74
	private IEnumerator CoPlayAnimClipAtLobby(ResourceID resId, bool loop = false, bool playIdleAlternate = false, GroupAnimData groupAnimData, float playIdleDeltaTime = 7, bool showMvpAnim = false) { }

	[IteratorStateMachine]
	// RVA: 0x1B63CA4 Offset: 0x1B63CA4 VA: 0x1B63CA4
	private IEnumerator CoShowNewTagAfterFreeEmote(float time) { }

	[IteratorStateMachine]
	// RVA: 0x1B63D68 Offset: 0x1B63D68 VA: 0x1B63D68
	private IEnumerator WaitForSecondsWithPause(float waitTime) { }

	// RVA: 0x1B63E2C Offset: 0x1B63E2C VA: 0x1B63E2C Slot: 58
	public void Pause() { }

	// RVA: 0x1B63F44 Offset: 0x1B63F44 VA: 0x1B63F44 Slot: 59
	public void Resume() { }

	// RVA: 0x1B64058 Offset: 0x1B64058 VA: 0x1B64058
	public void StopGroupAnimAsyncCallBack() { }

	// RVA: 0x1B64110 Offset: 0x1B64110 VA: 0x1B64110 Slot: 62
	public virtual void UpdateSpotlight() { }

	// RVA: 0x1B64164 Offset: 0x1B64164 VA: 0x1B64164 Slot: 63
	public virtual void SetSpotLightVisible(bool isVisible) { }

	[SkipRename]
	// RVA: 0x1B641C0 Offset: 0x1B641C0 VA: 0x1B641C0
	public void PlayTransformeAfterSingleAnim() { }

	// RVA: 0x1B64278 Offset: 0x1B64278 VA: 0x1B64278
	public void PlayTransformerAtLobby(TransformData data, bool loop = true, bool isCheckLowestDisplay = true, int PlayAnimIndex = 0, bool isAutoPlayAfterSingleAnim = false) { }

	// RVA: 0x1B64BEC Offset: 0x1B64BEC VA: 0x1B64BEC
	public GameObject get_TransformerAvatar() { }

	// RVA: 0x1B64700 Offset: 0x1B64700 VA: 0x1B64700
	private void ShowTransformerByIndex(TransformData data, int PlayAnimIndex = 1) { }

	[IteratorStateMachine]
	// RVA: 0x1B6460C Offset: 0x1B6460C VA: 0x1B6460C
	private IEnumerator CoPlayTransformerAtLobby(TransformData data, bool loop, bool isAutoPlayAfterSingleAnim) { }

	// RVA: 0x1B64F4C Offset: 0x1B64F4C VA: 0x1B64F4C Slot: 29
	public override ITransformNode GetTransformNode(string name) { }

	// RVA: 0x1B64FDC Offset: 0x1B64FDC VA: 0x1B64FDC
	public void PlayTransformerAndSwitchAtLobby(TransformData data, EAvatarModelIngameType avatarModelIngameType, Action successAction, bool showSound = true, bool isFromProfile = false) { }

	[IteratorStateMachine]
	// RVA: 0x1B65208 Offset: 0x1B65208 VA: 0x1B65208
	private IEnumerator CoPlayTransformerAndSwitchAtLobby(TransformData data, EAvatarModelIngameType avatarModelIngameType, Action successAction, bool showSound = true, bool isFromProfile = false) { }

	// RVA: 0x1B6532C Offset: 0x1B6532C VA: 0x1B6532C
	public bool ApplyAvatarTransformer(TransformData data, int modelIndex = 1, bool failWithIsTransformed = false, bool enableInputHandle = true, bool isFromProfile = false, bool loadLobbyTransformVFX = true) { }

	// RVA: 0x1B61024 Offset: 0x1B61024 VA: 0x1B61024
	public bool QuitAvatarTransformer(bool force = false, bool isFromProfile = false) { }

	// RVA: 0x1B64C44 Offset: 0x1B64C44 VA: 0x1B64C44
	private void LoadLobbyTransformVFX(AvatarTransformData transformData, GameObject transformerObj, uint avatarTransformType) { }

	// RVA: 0x1B66AA4 Offset: 0x1B66AA4 VA: 0x1B66AA4
	public void TryUpdateShowingWepon() { }

	// RVA: 0x1B66B10 Offset: 0x1B66B10 VA: 0x1B66B10
	protected void TryQuitAvatarTransformerWhenUpdateState() { }

	// RVA: 0x1B66504 Offset: 0x1B66504 VA: 0x1B66504
	private void BindTransformerAnimator(Animator targetAnimator, bool needChangeGender = false, bool needSetRunTimeAnimator = true) { }

	// RVA: 0x1B66954 Offset: 0x1B66954 VA: 0x1B66954
	private void UpdateAvatarTransformIdle() { }

	// RVA: 0x1B6639C Offset: 0x1B6639C VA: 0x1B6639C
	private void SetCharacterRootVisible(bool visible) { }

	// RVA: 0x1B672E0 Offset: 0x1B672E0 VA: 0x1B672E0
	public void PlayWeaponAnimation(ResourceID animResId, ResourceID effectID, ResourceID soundID, bool loop = false, float emoteIdleDeltaTime = 0, bool effectLoop = false, bool playWeaponAnim = false, Nullable<ResourceID> extraSound, Nullable<ResourceID> endIdleAnim, bool endIdleAnimLoop = false) { }

	// RVA: 0x1B67698 Offset: 0x1B67698 VA: 0x1B67698
	public void PlayTriggerEffectAnim(ResourceID animationResourceID, bool isLoop, float idleTime) { }

	[IteratorStateMachine]
	// RVA: 0x1B67544 Offset: 0x1B67544 VA: 0x1B67544
	private IEnumerator CoPlayWeaponAnimationd(ResourceID animResId, ResourceID effectID, ResourceID soundID, bool loop = false, float emoteIdleDeltaTime = 0, bool effectLoop = false, bool playWeaponAnim = false, Nullable<ResourceID> extraSoundId, Nullable<ResourceID> endIdleResId, bool endIdleAnimLoop = false) { }

	// RVA: 0x1B678B8 Offset: 0x1B678B8 VA: 0x1B678B8
	public void CancelExtraSoundDelayCall() { }

	// RVA: 0x1B6796C Offset: 0x1B6796C VA: 0x1B6796C
	private void PlaySwitchAnimInWeapon() { }

	// RVA: 0x1B67A70 Offset: 0x1B67A70 VA: 0x1B67A70
	public void PlayEmotionAnimation(uint emotionID, bool loop = false, bool isCheckLowestDisplay = true, EDuoEmoteStage duoEmoteStage = 0, Nullable<ResourceID> emoteEffect, EmoteExtralInfo extralInfo, bool needResetPosition = true, uint cooperateEmoteRandSeed = 0) { }

	[IteratorStateMachine]
	// RVA: 0x1B67EFC Offset: 0x1B67EFC VA: 0x1B67EFC
	private IEnumerator CoPlayEmotionAnimationd(uint emotionID, bool loop = false, EDuoEmoteStage duoEmoteStage = 0, EmoteExtralInfo extralInfo) { }

	// RVA: 0x1B67FFC Offset: 0x1B67FFC VA: 0x1B67FFC
	public void PlayEmoteWhenPreview(uint emotionID, bool loop = false, bool isCheckLowestDisplay = true, bool playIdleAlternate = true, bool showEmoteCameraAnim = false, Camera camera) { }

	// RVA: 0x1B6824C Offset: 0x1B6824C VA: 0x1B6824C
	private float GetDuoEmoteBGMClipLength(EmoteData emotionData, EDuoEmoteStage duoEmoteStage) { }

	// RVA: 0x1B68390 Offset: 0x1B68390 VA: 0x1B68390
	public void UGCPlayAnimClipLoop(AnimationClip clip) { }

	// RVA: 0x1B6851C Offset: 0x1B6851C VA: 0x1B6851C
	public void UGCPlayAnimClipStop() { }

	[IteratorStateMachine]
	// RVA: 0x1B68444 Offset: 0x1B68444 VA: 0x1B68444
	private IEnumerator UGCPlayAnimClipLoopCo(AnimationClip clip, bool loop) { }

	[IteratorStateMachine]
	// RVA: 0x1B68134 Offset: 0x1B68134 VA: 0x1B68134
	private IEnumerator PlayEmoteWhenPreviewCo(uint emotionID, bool loop = false, bool playIdleInterval = true, bool showEmoteCameraAnim = false, Camera camera) { }

	// RVA: 0x1B67BA8 Offset: 0x1B67BA8 VA: 0x1B67BA8
	private bool PlayEmotePreHandle(uint emotionID, bool isCheckLowestDisplay, Nullable<ResourceID> emoteEffect, bool needResetPosition = true) { }

	// RVA: 0x1B6859C Offset: 0x1B6859C VA: 0x1B6859C
	public PreviewCustomCamera get_CurPreviewSuperEmote() { }

	// RVA: 0x1B685F4 Offset: 0x1B685F4 VA: 0x1B685F4
	public void PlaySuperEmoteWhenPreview(uint superEmoteId, bool loop = false, bool isCheckLowestDisplay = true, bool playIdleAlternate = true, PreviewCustomCamera previewSuperEmote) { }

	[IteratorStateMachine]
	// RVA: 0x1B689FC Offset: 0x1B689FC VA: 0x1B689FC
	private IEnumerator PlaySuperEmoteWhenPreviewCo(uint superEmoteId, bool loop = false, bool playIdleAlternate = true, PreviewCustomCamera previewSuperEmote) { }

	[IteratorStateMachine]
	// RVA: 0x1B68AFC Offset: 0x1B68AFC VA: 0x1B68AFC
	private IEnumerator PlaySuperEmoteCoInternal(uint superEmoteId, bool loop = false, PreviewCustomCamera previewSuperEmote) { }

	// RVA: 0x1B687C8 Offset: 0x1B687C8 VA: 0x1B687C8
	private bool PlaySuperEmotePreHandle(uint superEmoteId, bool isCheckLowestDisplay) { }

	// RVA: 0x1B68BF0 Offset: 0x1B68BF0 VA: 0x1B68BF0
	protected void ClearEmoteData() { }

	// RVA: 0x1B68748 Offset: 0x1B68748 VA: 0x1B68748
	protected void ClearSuperEmoteData() { }

	// RVA: 0x1B68E2C Offset: 0x1B68E2C VA: 0x1B68E2C
	protected void ClearSkillEffectMat() { }

	// RVA: 0x1B63AB0 Offset: 0x1B63AB0 VA: 0x1B63AB0
	protected void CleanLastAnimLegacy() { }

	// RVA: 0x1B69198 Offset: 0x1B69198 VA: 0x1B69198
	public void CleanupAnimationAttachedData() { }

	[IteratorStateMachine]
	// RVA: 0x1B6928C Offset: 0x1B6928C VA: 0x1B6928C
	private IEnumerator PlayEmoteCoInternal(uint emotionID, bool loop = false, EDuoEmoteStage duoEmoteStage = 0, EmoteExtralInfo extralInfo, bool isPreview = false, bool showEmoteCameraAnim = false, Camera camera) { }

	[IteratorStateMachine]
	// RVA: 0x1B677D0 Offset: 0x1B677D0 VA: 0x1B677D0
	private IEnumerator CoPlayTriggerEffectAnimationd(ResourceID animResId, bool isLoop, float idleTime) { }

	// RVA: 0x1B5D828 Offset: 0x1B5D828 VA: 0x1B5D828
	public void SetEmoteSoundWhenEmotionEffIdxChange() { }

	// RVA: 0x1B693C4 Offset: 0x1B693C4 VA: 0x1B693C4
	private void PlayLobbyEmoteSoundById(ResourceID soundId, bool loop, bool restrictToLocalOrPreviewAvatar) { }

	// RVA: 0x1B695D4 Offset: 0x1B695D4 VA: 0x1B695D4
	public void PlayEmoteSound(ResourceID resourceID, bool loop, float volumeRate = 1) { }

	// RVA: 0x1B6973C Offset: 0x1B6973C VA: 0x1B6973C
	public void PlayTransformSound(ResourceID soundID) { }

	// RVA: 0x1B69824 Offset: 0x1B69824 VA: 0x1B69824
	public bool IsPerformanceSoundPlaying() { }

	// RVA: 0x1B699A0 Offset: 0x1B699A0 VA: 0x1B699A0
	public bool IsPerformanceRunning() { }

	// RVA: 0x1B6906C Offset: 0x1B6906C VA: 0x1B6906C
	public void StopEmoteSound() { }

	// RVA: 0x1B69A1C Offset: 0x1B69A1C VA: 0x1B69A1C
	public void PlayLastKillAnimation(ResourceID lastKillAnimID, bool isLoop = false, float idleTime = 0, bool needGotoStandIdle = false) { }

	[IteratorStateMachine]
	// RVA: 0x1B69CA4 Offset: 0x1B69CA4 VA: 0x1B69CA4
	private IEnumerator CoPlayLastKillAnimation(ResourceID lastKillAnimID, bool isLoop = false, float idleTime = 0, bool needGotoStandIdle = false) { }

	// RVA: 0x1B69DA4 Offset: 0x1B69DA4 VA: 0x1B69DA4
	private void PlayLastKillAnimationInternal(ResourceID lastKillAnimID) { }

	// RVA: 0x1B6A4B8 Offset: 0x1B6A4B8 VA: 0x1B6A4B8
	private float GetLastKillAnimLength(ResourceID lastKillAnimID) { }

	// RVA: 0x1B69BA0 Offset: 0x1B69BA0 VA: 0x1B69BA0
	public void StopPlayLastKillAnim() { }

	// RVA: 0x1B69C20 Offset: 0x1B69C20 VA: 0x1B69C20
	public void StopLastKillAnim() { }

	// RVA: 0x1B6A670 Offset: 0x1B6A670 VA: 0x1B6A670
	public void SetActive(bool isShow) { }

	// RVA: 0x1B6A790 Offset: 0x1B6A790 VA: 0x1B6A790
	protected void ResetAvatarRoationInAvatarWnd() { }

	// RVA: 0x1B5D50C Offset: 0x1B5D50C VA: 0x1B5D50C
	public bool GetIsPlayEmotion() { }

	// RVA: 0x1B6AA1C Offset: 0x1B6AA1C VA: 0x1B6AA1C
	public bool GetFistUseForeArm() { }

	// RVA: 0x1B6AA74 Offset: 0x1B6AA74 VA: 0x1B6AA74
	public bool GetFistRightZScaleInverse() { }

	// RVA: 0x1B637E0 Offset: 0x1B637E0 VA: 0x1B637E0
	public void StopPlayEmotionAnim(bool needResetPosition = true) { }

	[IteratorStateMachine]
	// RVA: 0x1B5F484 Offset: 0x1B5F484 VA: 0x1B5F484
	private IEnumerator PlayGunCoroutine(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B5D618 Offset: 0x1B5D618 VA: 0x1B5D618
	public void StopEmotionAndRebuildWeapon() { }

	// RVA: 0x1B6AACC Offset: 0x1B6AACC VA: 0x1B6AACC
	public void StopEmotionAnimation(bool needResetPosition = true) { }

	// RVA: 0x1B5D564 Offset: 0x1B5D564 VA: 0x1B5D564
	public void RevertAvatarTansformerAndReset() { }

	// RVA: 0x1B6AF58 Offset: 0x1B6AF58 VA: 0x1B6AF58
	public uint GetPlayingAvatarTransformID() { }

	// RVA: 0x1B6AFB0 Offset: 0x1B6AFB0 VA: 0x1B6AFB0
	public void SuspendEmotionAnimation() { }

	// RVA: 0x1B64544 Offset: 0x1B64544 VA: 0x1B64544
	private void EnsureMotionManager() { }

	// RVA: 0x1B668A4 Offset: 0x1B668A4 VA: 0x1B668A4
	private void ForceEnsureMotionManager() { }

	// RVA: 0x1B6A3CC Offset: 0x1B6A3CC VA: 0x1B6A3CC
	protected void SetTrigger(string s) { }

	// RVA: 0x1B6B044 Offset: 0x1B6B044 VA: 0x1B6B044
	protected void ResetTrigger(string s) { }

	// RVA: 0x1B6006C Offset: 0x1B6006C VA: 0x1B6006C
	private void UpdateShowPoseAnim() { }

	// RVA: 0x1B6B250 Offset: 0x1B6B250 VA: 0x1B6B250
	public void SetSpecialIdeEnabled(bool flag) { }

	// RVA: 0x1B6019C Offset: 0x1B6019C VA: 0x1B6019C
	private void UpdateSpecialIdleAnim() { }

	// RVA: 0x1B603A8 Offset: 0x1B603A8 VA: 0x1B603A8
	private void UpdatePlayIdleAlternativeAnim() { }

	// RVA: 0x1B6B784 Offset: 0x1B6B784 VA: 0x1B6B784
	public bool GetIsRecylceProp() { }

	// RVA: 0x1B6B5A8 Offset: 0x1B6B5A8 VA: 0x1B6B5A8
	public void SetRecycleProp(bool flag) { }

	// RVA: 0x1B6B190 Offset: 0x1B6B190 VA: 0x1B6B190
	private void PlayShowPoseAnim() { }

	// RVA: 0x1B6B7DC Offset: 0x1B6B7DC VA: 0x1B6B7DC
	private void ForcePlayShowPoseAnim() { }

	[IteratorStateMachine]
	// RVA: 0x1B6B868 Offset: 0x1B6B868 VA: 0x1B6B868
	private IEnumerator SetPlayShowPos() { }

	// RVA: 0x1B5F398 Offset: 0x1B5F398 VA: 0x1B5F398
	private void StopShowPoseAnim(bool cleareffect = true) { }

	// RVA: 0x1B6B914 Offset: 0x1B6B914 VA: 0x1B6B914 Slot: 64
	public virtual void StartShowPose() { }

	// RVA: 0x1B6C040 Offset: 0x1B6C040 VA: 0x1B6C040
	public void ForceStartShowPose() { }

	// RVA: 0x1B6C108 Offset: 0x1B6C108 VA: 0x1B6C108
	public void UpdateWeaponOnHand(uint skinID, bool needPlayGunAnim = true) { }

	// RVA: 0x1B6C358 Offset: 0x1B6C358 VA: 0x1B6C358
	private bool IsDualWeild(WeaponSkinData data) { }

	// RVA: 0x1B6CA68 Offset: 0x1B6CA68 VA: 0x1B6CA68 Slot: 65
	public virtual void StopShowPose(bool cleareffect = true, bool stopForZoomIn = false) { }

	// RVA: 0x1B6BD0C Offset: 0x1B6BD0C VA: 0x1B6BD0C
	public void SetShowPosing(bool b) { }

	// RVA: 0x1B6CB30 Offset: 0x1B6CB30 VA: 0x1B6CB30
	protected void SetIsCustomStandle(bool b) { }

	// RVA: 0x1B6B130 Offset: 0x1B6B130 VA: 0x1B6B130
	private bool get_IsIdleAnimReplaced() { }

	[CompilerGenerated]
	// RVA: 0x1B6CB90 Offset: 0x1B6CB90 VA: 0x1B6CB90
	public bool get_IsWeaponIdleAnimReplaced() { }

	[CompilerGenerated]
	// RVA: 0x1B6CB98 Offset: 0x1B6CB98 VA: 0x1B6CB98
	public void set_IsWeaponIdleAnimReplaced(bool value) { }

	// RVA: 0x1B6CBA0 Offset: 0x1B6CBA0 VA: 0x1B6CBA0
	public bool IsShowSpecialIdle() { }

	// RVA: 0x1B5ED8C Offset: 0x1B5ED8C VA: 0x1B5ED8C
	private void UpdateClothesChangeAnim() { }

	// RVA: 0x1B5F034 Offset: 0x1B5F034 VA: 0x1B5F034
	private void TryPlayPreviewAvatarAnimation() { }

	// RVA: 0x1B5F110 Offset: 0x1B5F110 VA: 0x1B5F110
	private void TryChangeSpeicalAnimCtrl() { }

	// RVA: 0x1B6D664 Offset: 0x1B6D664 VA: 0x1B6D664
	private void PlayPreviewPose() { }

	// RVA: 0x1B6BC98 Offset: 0x1B6BC98 VA: 0x1B6BC98
	private bool IsSpecialPreviewOnlyAvatar() { }

	[IDTag(2)]
	// RVA: 0x1B6CDF4 Offset: 0x1B6CDF4 VA: 0x1B6CDF4
	private void OverrideClothesAnim(ReplaceAnimData data, bool changeClothes) { }

	[IDTag(1)]
	// RVA: 0x1B6DE4C Offset: 0x1B6DE4C VA: 0x1B6DE4C
	private void OverrideClothesAnim(ResourceID id, bool changeAnim) { }

	[IDTag(0)]
	// RVA: 0x1B6D7A4 Offset: 0x1B6D7A4 VA: 0x1B6D7A4
	private void OverrideClothesAnim(AnimationClip clip, bool changeAnim) { }

	// RVA: 0x1B6E564 Offset: 0x1B6E564 VA: 0x1B6E564
	protected void ResetOverrideWeaponIdleAnim() { }

	// RVA: 0x1B6D974 Offset: 0x1B6D974 VA: 0x1B6D974
	private string GetClothesAnimClipName(bool changeAnim) { }

	[IDTag(0)]
	// RVA: 0x1B6B608 Offset: 0x1B6B608 VA: 0x1B6B608
	private void PlayClothesChangeAnim(bool isAlternative) { }

	// RVA: 0x1B6E880 Offset: 0x1B6E880 VA: 0x1B6E880
	private void StopClothesChangeAnim(bool cleareffect = true) { }

	// RVA: 0x1B6EBB8 Offset: 0x1B6EBB8 VA: 0x1B6EBB8
	public void PlayCustomAnim(ResourceID rid) { }

	// RVA: 0x1B6EDC0 Offset: 0x1B6EDC0 VA: 0x1B6EDC0
	public void PlayAnimCustomAnim(ResourceID rid) { }

	// RVA: 0x1B6EF4C Offset: 0x1B6EF4C VA: 0x1B6EF4C
	public AnimationClip ReplaceAnimByName(ResourceID rid, string name) { }

	// RVA: 0x1B6F128 Offset: 0x1B6F128 VA: 0x1B6F128
	public void SetSkipCustomParm(bool flag) { }

	// RVA: 0x1B6F188 Offset: 0x1B6F188 VA: 0x1B6F188
	public void StopAvatarAnim(bool cleareffect, bool resetOverrideIdleAnim = true, bool stopForZoomIn = false) { }

	// RVA: 0x1B6F4CC Offset: 0x1B6F4CC VA: 0x1B6F4CC
	public ResourceID GetClothesChangeAnim(AvatarWardrobeData aData) { }

	// RVA: 0x1B6F5D4 Offset: 0x1B6F5D4 VA: 0x1B6F5D4
	public ResourceID GetClothesIdleAnim(AvatarWardrobeData aData) { }

	[IDTag(1)]
	// RVA: 0x1B6F6DC Offset: 0x1B6F6DC VA: 0x1B6F6DC
	public void PlayClothesAnims(uint wId, bool playChangeAnim, bool playIdleAnim, bool waitDirty = true, bool playIdleAlternative = false) { }

	[IDTag(0)]
	// RVA: 0x1B6F88C Offset: 0x1B6F88C VA: 0x1B6F88C
	internal bool PlayClothesAnims(AvatarWardrobeData aData, bool playChangeAnim, bool playIdleAnim, bool playIdleAlternative = false) { }

	// RVA: 0x1B6FC30 Offset: 0x1B6FC30 VA: 0x1B6FC30
	public void SetAvatarIdleAnim(ResourceID resID) { }

	[IDTag(1)]
	// RVA: 0x1B6FAF4 Offset: 0x1B6FAF4 VA: 0x1B6FAF4
	protected bool PlayClothesChangeAnim(ResourceID resId, ResourceID effectID) { }

	// RVA: 0x1B6FB74 Offset: 0x1B6FB74 VA: 0x1B6FB74
	protected bool PlayClothesIdleAnim(ResourceID resId) { }

	// RVA: 0x1B6F2B0 Offset: 0x1B6F2B0 VA: 0x1B6F2B0
	protected bool CheckAndOverrideAnim(ReplaceAnimData data, ResourceID id, ResourceID effectID) { }

	// RVA: 0x1B60C38 Offset: 0x1B60C38 VA: 0x1B60C38
	internal void StopClothesChangeAnims() { }

	// RVA: 0x1B5F778 Offset: 0x1B5F778 VA: 0x1B5F778
	protected void ResetClothesDefaultAnims() { }

	// RVA: 0x1B671EC Offset: 0x1B671EC VA: 0x1B671EC
	public void ResetClothesOverrideAnims() { }

	// RVA: 0x1B5FF38 Offset: 0x1B5FF38 VA: 0x1B5FF38
	private void UpdateGunAnimation() { }

	// RVA: 0x1B6FD34 Offset: 0x1B6FD34 VA: 0x1B6FD34
	private void PlayGunAnimation(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B701C4 Offset: 0x1B701C4 VA: 0x1B701C4
	private ResourceID DefaultStandIdleRes(bool isFemale) { }

	// RVA: 0x1B702A0 Offset: 0x1B702A0 VA: 0x1B702A0
	private ResourceID DefaultShowPoseRes(bool isFemale) { }

	// RVA: 0x1B66C4C Offset: 0x1B66C4C VA: 0x1B66C4C
	public void SetCustomStandIdleResAnim(ResourceID male, ResourceID female) { }

	// RVA: 0x1B66CC4 Offset: 0x1B66CC4 VA: 0x1B66CC4
	public void UpdateCustomAnimClip(CSSharedAvatarData aData, bool female, bool force = false) { }

	// RVA: 0x1B70640 Offset: 0x1B70640 VA: 0x1B70640
	public void ResetCustomAnimClip() { }

	// RVA: 0x1B7037C Offset: 0x1B7037C VA: 0x1B7037C
	private void SetOverrideAnim(AnimationClip clip, bool isBaseClip, string clipName) { }

	// RVA: 0x1B6FDFC Offset: 0x1B6FDFC VA: 0x1B6FDFC
	private ResourceID GetIdleAnimResByGunType(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B70810 Offset: 0x1B70810 VA: 0x1B70810
	private void ForcePlayAnim(UIAnimedAvatar.GunType type) { }

	[IteratorStateMachine]
	// RVA: 0x1B70100 Offset: 0x1B70100 VA: 0x1B70100
	private IEnumerator SetGunAnimTrigger(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B710D4 Offset: 0x1B710D4 VA: 0x1B710D4
	private void ResetAvatarOtherAnim() { }

	// RVA: 0x1B70D9C Offset: 0x1B70D9C VA: 0x1B70D9C
	protected string GetGunAnimTriggerName(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B711C4 Offset: 0x1B711C4 VA: 0x1B711C4
	public void StartShowAvatar() { }

	// RVA: 0x1B71218 Offset: 0x1B71218 VA: 0x1B71218
	public void SetRootFlagAndSkinEnabled(bool flag) { }

	// RVA: 0x1B712A0 Offset: 0x1B712A0 VA: 0x1B712A0
	public void ForceSetRootFlagAndSkinEnabled(bool flag) { }

	// RVA: 0x1B71310 Offset: 0x1B71310 VA: 0x1B71310
	public void ResetAvatarReady() { }

	// RVA: 0x1B71368 Offset: 0x1B71368 VA: 0x1B71368
	public void PlayDoubleSpecialAnim(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x1B717C0 Offset: 0x1B717C0 VA: 0x1B717C0
	public void SetSkipAnimParm(bool flag) { }

	// RVA: 0x1B71820 Offset: 0x1B71820 VA: 0x1B71820
	public void SaveAvatarPosY() { }

	// RVA: 0x1B71890 Offset: 0x1B71890 VA: 0x1B71890
	public void ShowProfileHideOrShow(bool flag) { }

	// RVA: 0x1B71A24 Offset: 0x1B71A24 VA: 0x1B71A24
	public void SetCharcterRootAndSkinVisble(bool enabled) { }

	// RVA: 0x1B71E6C Offset: 0x1B71E6C VA: 0x1B71E6C
	public void InitAvatarVisibleState() { }

	// RVA: 0x1B71EE0 Offset: 0x1B71EE0 VA: 0x1B71EE0
	public void ResetVisibleFlag() { }

	// RVA: 0x1B71F44 Offset: 0x1B71F44 VA: 0x1B71F44
	public bool IsSkinnedRendererActive() { }

	// RVA: 0x1B5E894 Offset: 0x1B5E894 VA: 0x1B5E894
	public void SetCharcterRootScaleAndSkinVisble(bool bVisible, uint flag = 1, bool setRootPosition = true) { }

	// RVA: 0x1B72210 Offset: 0x1B72210 VA: 0x1B72210
	public void ShowWeaponNotImmiately(bool show = true) { }

	// RVA: 0x1B7239C Offset: 0x1B7239C VA: 0x1B7239C
	public void SetAvatarTakePhotoSetting(bool IsShowBackpak, bool IsShowWeapon) { }

	// RVA: 0x1B72470 Offset: 0x1B72470 VA: 0x1B72470
	public void ClearAvatarTakePhotoSetting() { }

	// RVA: 0x1B6C5B4 Offset: 0x1B6C5B4 VA: 0x1B6C5B4
	public void ShowWeapon(bool show = true) { }

	[IDTag(1)]
	// RVA: 0x1B6C3D4 Offset: 0x1B6C3D4 VA: 0x1B6C3D4
	public void PlayWithGun(LEIDHOPHNBO data, ResourceID defaultid, bool rebind = true, bool dualWeild = false) { }

	// RVA: 0x1B72B9C Offset: 0x1B72B9C VA: 0x1B72B9C
	public LEIDHOPHNBO GetCollectionResData() { }

	[IDTag(0)]
	// RVA: 0x1B724D0 Offset: 0x1B724D0 VA: 0x1B724D0
	public void PlayWithGun(LEIDHOPHNBO data, ResourceID weaponresid, ResourceID weaponpaticleid, ResourceID weaponfireeffectid, ResourceID weaponfiresoundid, ResourceID weapondefaultid, ResourceID weaponMeleeRunEffectId, bool rebind = true, bool dualWeild = false) { }

	// RVA: 0x1B6BD6C Offset: 0x1B6BD6C VA: 0x1B6BD6C
	public AnimationClip[] GetAnimaitionclips() { }

	// RVA: 0x1B72BF4 Offset: 0x1B72BF4 VA: 0x1B72BF4
	private void InitGunShowTime() { }

	// RVA: 0x1B730C4 Offset: 0x1B730C4 VA: 0x1B730C4
	public void PlayMeleeRunEffect() { }

	// RVA: 0x1B73124 Offset: 0x1B73124 VA: 0x1B73124
	public void PlayFireEffect(bool right, bool effectOnly) { }

	// RVA: 0x1B73268 Offset: 0x1B73268 VA: 0x1B73268
	public void PlayWithSkyBoard(ResourceID skyboardid) { }

	// RVA: 0x1B6C860 Offset: 0x1B6C860 VA: 0x1B6C860
	public void PlayGunAnim(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B734E0 Offset: 0x1B734E0 VA: 0x1B734E0
	public void ForcePlayGunAnim(UIAnimedAvatar.GunType type) { }

	// RVA: 0x1B733E8 Offset: 0x1B733E8 VA: 0x1B733E8
	private void CalculateShowTime() { }

	// RVA: 0x1B5F7E8 Offset: 0x1B5F7E8 VA: 0x1B5F7E8
	public void SetAvatarShowPoseInterval(uint avatarid) { }

	// RVA: 0x1B73570 Offset: 0x1B73570 VA: 0x1B73570
	public void PlayDoubleIdleAnim() { }

	// RVA: 0x1B73658 Offset: 0x1B73658 VA: 0x1B73658
	public void PlayStandIdle() { }

	// RVA: 0x1B73748 Offset: 0x1B73748 VA: 0x1B73748
	public void PlayOnlyIdle() { }

	// RVA: 0x1B737D4 Offset: 0x1B737D4 VA: 0x1B737D4
	public void StopPlayGunCoroutine() { }

	// RVA: 0x1B7389C Offset: 0x1B7389C VA: 0x1B7389C
	public void ResetAnimAvatar() { }

	// RVA: 0x1B73A60 Offset: 0x1B73A60 VA: 0x1B73A60
	public void OnlyPlayFistIdle() { }

	// RVA: 0x1B60CC0 Offset: 0x1B60CC0 VA: 0x1B60CC0
	public void StopGunAnim(bool stopCortine = false) { }

	// RVA: 0x1B5E354 Offset: 0x1B5E354 VA: 0x1B5E354
	protected void UpdateShowingWepon() { }

	// RVA: 0x1B73AD0 Offset: 0x1B73AD0 VA: 0x1B73AD0
	private void ForceUpdateShowingWeapon() { }

	[SkipRename]
	// RVA: 0x1B73D3C Offset: 0x1B73D3C VA: 0x1B73D3C
	public void RequestSpawnBattleFlagOnHand() { }

	[SkipRename]
	// RVA: 0x1B73FAC Offset: 0x1B73FAC VA: 0x1B73FAC
	public void RequestSpawnBattleFlagOnGround() { }

	[SkipRename]
	// RVA: 0x1B74030 Offset: 0x1B74030 VA: 0x1B74030
	public void HideBattleFlagOnHand() { }

	// RVA: 0x1B63B14 Offset: 0x1B63B14 VA: 0x1B63B14
	public void ClearCachedBattleFlag() { }

	// RVA: 0x1B740D4 Offset: 0x1B740D4 VA: 0x1B740D4
	private void CacheTransforms(Transform tr, Dictionary<Transform, UIAnimedAvatar.TransCache> map, bool clearParent) { }

	// RVA: 0x1B5E538 Offset: 0x1B5E538 VA: 0x1B5E538
	protected void RebindPlayerAnimator() { }

	// RVA: 0x1B7448C Offset: 0x1B7448C VA: 0x1B7448C
	public void EnableLookAt(EFrontendUIType uiType, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x1B74860 Offset: 0x1B74860 VA: 0x1B74860
	public void DisableLookAt() { }

	// RVA: 0x1B5F8A0 Offset: 0x1B5F8A0 VA: 0x1B5F8A0
	private void UpdateSetLookAt(CSSharedAvatarData aData) { }

	// RVA: 0x1B747A4 Offset: 0x1B747A4 VA: 0x1B747A4
	private void InitLookAtComponentWithAvatarData(CSSharedAvatarData aData, AvatarLookAtData ldata, int uiType = -1, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x1B74934 Offset: 0x1B74934 VA: 0x1B74934 Slot: 66
	public virtual void UpdateAnimator(CSSharedAvatarData aData, bool female) { }

	// RVA: 0x1B6CC04 Offset: 0x1B6CC04 VA: 0x1B6CC04
	private bool CheckCanRandomAnimClip(ResourceID id) { }

	// RVA: 0x1B6D054 Offset: 0x1B6D054 VA: 0x1B6D054
	private AnimationClip GetSpeicalIdleAnimClip(ResourceID id) { }

	// RVA: 0x1B6D47C Offset: 0x1B6D47C VA: 0x1B6D47C
	private AnimationClip GetCommonIdleAnimClip(ResourceID id) { }

	// RVA: 0x1B6A1DC Offset: 0x1B6A1DC VA: 0x1B6A1DC
	protected AnimationClip LoadAnimClip(ResourceID id) { }

	// RVA: 0x1B70D48 Offset: 0x1B70D48 VA: 0x1B70D48
	public void ModifyAnimState() { }

	// RVA: 0x1B6E0EC Offset: 0x1B6E0EC VA: 0x1B6E0EC
	protected void OverrideAnimClip(AnimationClip clip, AnimationClip baseClip) { }

	// RVA: 0x1B6DED4 Offset: 0x1B6DED4 VA: 0x1B6DED4
	public void PlayEffect(ResourceID id, AvatarEffect.EEffectGroup group, bool fistAnim = false, Action fistCallBack) { }

	// RVA: 0x1B74D30 Offset: 0x1B74D30 VA: 0x1B74D30
	public void StartRecordIdle() { }

	// RVA: 0x1B6D604 Offset: 0x1B6D604 VA: 0x1B6D604
	public void ResetRecordIdle() { }

	// RVA: 0x1B74D94 Offset: 0x1B74D94 VA: 0x1B74D94
	public bool CanShowWeapon() { }

	[SkipRename]
	// RVA: 0x1B74DEC Offset: 0x1B74DEC VA: 0x1B74DEC
	public void OnAnimationVisibilityChanged(int visilbe) { }

	// RVA: 0x1B74E5C Offset: 0x1B74E5C VA: 0x1B74E5C
	public void OnAnimEvent(CPLBAGMIIEK e, object[] para) { }

	// RVA: 0x1B7528C Offset: 0x1B7528C VA: 0x1B7528C
	private void OnFreezeEmoteIdleEnter() { }

	// RVA: 0x1B69544 Offset: 0x1B69544 VA: 0x1B69544
	protected void StopFreezeLoopSound() { }

	// RVA: 0x1B754CC Offset: 0x1B754CC VA: 0x1B754CC
	private static List<DynamicBone> get_dynamicBones() { }

	// RVA: 0x1B755B8 Offset: 0x1B755B8 VA: 0x1B755B8
	private static List<HangManager> get_hangManagers() { }

	// RVA: 0x1B756A4 Offset: 0x1B756A4 VA: 0x1B756A4
	private void OnDisableDynamicBones() { }

	// RVA: 0x1B758CC Offset: 0x1B758CC VA: 0x1B758CC
	private void OnEnableDynamicBones() { }

	[SkipRename]
	// RVA: 0x1B75B00 Offset: 0x1B75B00 VA: 0x1B75B00
	public void OnDisableFlux() { }

	[SkipRename]
	// RVA: 0x1B75CF4 Offset: 0x1B75CF4 VA: 0x1B75CF4
	public void OnEnableFlux() { }

	// RVA: 0x1B75F0C Offset: 0x1B75F0C VA: 0x1B75F0C
	public void SetAnimatorStatus(bool acitve) { }

	[SkipRename]
	// RVA: 0x1B762B8 Offset: 0x1B762B8 VA: 0x1B762B8
	public void HideDynamicCharacter() { }

	[SkipRename]
	// RVA: 0x1B763B8 Offset: 0x1B763B8 VA: 0x1B763B8
	public void ShowDynamicCharacter() { }

	[SkipRename]
	// RVA: 0x1B76450 Offset: 0x1B76450 VA: 0x1B76450
	public void DisableCharacterRoate() { }

	// RVA: 0x1B76548 Offset: 0x1B76548 VA: 0x1B76548
	public void EnableAvatarInputHandlerComp(bool flag) { }

	[SkipRename]
	// RVA: 0x1B6EAC4 Offset: 0x1B6EAC4 VA: 0x1B6EAC4
	public void EnableCharacterRoate() { }

	[SkipRename]
	// RVA: 0x1B76658 Offset: 0x1B76658 VA: 0x1B76658
	public void KeepCharacterRotateState(int flag) { }

	[SkipRename]
	// RVA: 0x1B6AE64 Offset: 0x1B6AE64 VA: 0x1B6AE64
	public void ResetAvatarRotation() { }

	// RVA: 0x1B6ADB4 Offset: 0x1B6ADB4 VA: 0x1B6ADB4
	public void ResetAvatarPosition() { }

	[SkipRename]
	// RVA: 0x1B766C0 Offset: 0x1B766C0 VA: 0x1B766C0
	public void AnimationOver() { }

	[SkipRename]
	// RVA: 0x1B76778 Offset: 0x1B76778 VA: 0x1B76778
	public void PlayIdleSkipEffect(GameObject prefab) { }

	// RVA: 0x1B76DE4 Offset: 0x1B76DE4 VA: 0x1B76DE4
	private void DestoryPaticleEffect() { }

	// RVA: 0x1B77000 Offset: 0x1B77000 VA: 0x1B77000 Slot: 67
	public virtual void UpdateAnimationEvent(bool flag = true, bool effectFlag = true) { }

	// RVA: 0x1B76350 Offset: 0x1B76350 VA: 0x1B76350
	private void SetDynamicCharacterVisble(bool visble) { }

	// RVA: 0x1B68F60 Offset: 0x1B68F60 VA: 0x1B68F60
	public void StopAnimEfects(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x1B768B8 Offset: 0x1B768B8 VA: 0x1B768B8
	public void PlaySkipEffect(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x1B76AF0 Offset: 0x1B76AF0 VA: 0x1B76AF0
	public void PlayCommonIdleAnimEffect(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x1B6B2B4 Offset: 0x1B6B2B4 VA: 0x1B6B2B4
	public void PlaySpeicalIdleAnimEffect(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x1B77070 Offset: 0x1B77070 VA: 0x1B77070
	public void SaveDoubleAnims(string doublespecial, string doubleidle) { }

	// RVA: 0x1B71494 Offset: 0x1B71494 VA: 0x1B71494
	private void SetDoubleAnims(string doublespecial, string doubleidle) { }

	// RVA: 0x1B6D1E0 Offset: 0x1B6D1E0 VA: 0x1B6D1E0
	private void SetOverrideDoubleAnim(AnimationClip clip, string pattern) { }

	// RVA: 0x1B6DA34 Offset: 0x1B6DA34 VA: 0x1B6DA34
	private AnimationClip GetAnimClipByPattern(RuntimeAnimatorController controller, bool baseClip, string pattern) { }

	// RVA: 0x1B770FC Offset: 0x1B770FC VA: 0x1B770FC
	public void PlayFinishMoveWhenPreview(uint finishMoveId, bool loop = false, bool isCheckLowestDisplay = true, bool playIdleAlternate = true, PreviewCustomCamera previewFinishMove) { }

	// RVA: 0x1B772D0 Offset: 0x1B772D0 VA: 0x1B772D0
	private bool PlayFinishMovePreHandle(uint finishMoveId, bool isCheckLowestDisplay = true) { }

	[IteratorStateMachine]
	// RVA: 0x1B774A4 Offset: 0x1B774A4 VA: 0x1B774A4
	private IEnumerator PlayFinishMoveWhenPreviewCo(uint finishMoveId, bool loop = false, bool playIdleAlternate = true, PreviewCustomCamera previewFinishMove) { }

	[IteratorStateMachine]
	// RVA: 0x1B775A4 Offset: 0x1B775A4 VA: 0x1B775A4
	private IEnumerator PlayFinishMoveCoInternal(uint finishMoveId, bool loop = false, PreviewCustomCamera previewFinishMove) { }

	// RVA: 0x1B77694 Offset: 0x1B77694 VA: 0x1B77694
	public PreviewCustomCamera get_CurPreviewFinishMove() { }

	// RVA: 0x1B77250 Offset: 0x1B77250 VA: 0x1B77250
	private void ClearFinishMoveData() { }

	// RVA: 0x1B776EC Offset: 0x1B776EC VA: 0x1B776EC
	public void SetPreviewClothAnim(PreviewCustomCamera previewClothAnim) { }

	// RVA: 0x1B6A978 Offset: 0x1B6A978 VA: 0x1B6A978
	public void ClearPreviewClothAnim() { }

	// RVA: 0x1B77810 Offset: 0x1B77810 VA: 0x1B77810
	public EDuoEmoteStage GetDuoEmoteStage() { }

	// RVA: 0x1B77868 Offset: 0x1B77868 VA: 0x1B77868
	public void SetCooperateEmoteRandSeed(uint randomSeed) { }

	// RVA: 0x1B778C8 Offset: 0x1B778C8 VA: 0x1B778C8
	public uint GetCooperateEmoteRandSeed() { }

	// RVA: 0x1B77920 Offset: 0x1B77920 VA: 0x1B77920 Slot: 60
	public bool IsAvatarIdle() { }

	// RVA: 0x1B77998 Offset: 0x1B77998 VA: 0x1B77998
	public void .ctor() { }

	// RVA: 0x1B77B84 Offset: 0x1B77B84 VA: 0x1B77B84
	public void <>iFixBaseProxy_InitAvatar(bool P0, bool P1, int P2, FrontEndPreviewComponent P3, bool P4) { }

	// RVA: 0x1B77B8C Offset: 0x1B77B8C VA: 0x1B77B8C
	public void <>iFixBaseProxy_CharacterUpdateCallBack(UMAData P0) { }

	// RVA: 0x1B77B94 Offset: 0x1B77B94 VA: 0x1B77B94
	public void <>iFixBaseProxy_OnSetAvatarDone(CSSharedAvatarData P0) { }

	// RVA: 0x1B77B9C Offset: 0x1B77B9C VA: 0x1B77B9C
	public void <>iFixBaseProxy_ChangeRace(string P0) { }

	// RVA: 0x1B77BA4 Offset: 0x1B77BA4 VA: 0x1B77BA4
	public void <>iFixBaseProxy_ResetAvatar() { }

	// RVA: 0x1B77BAC Offset: 0x1B77BAC VA: 0x1B77BAC
	public ITransformNode <>iFixBaseProxy_GetTransformNode(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GunType // TypeDefIndex: 15949
{

	// Fields
	public int value__; // 0x0
	public const UIAnimedAvatar.GunType None = 0;
	public const UIAnimedAvatar.GunType ShortGun = 1;
	public const UIAnimedAvatar.GunType ShortGunIdle = 2;
	public const UIAnimedAvatar.GunType BigGun = 3;
	public const UIAnimedAvatar.GunType BigGunIdle = 4;
	public const UIAnimedAvatar.GunType SmallGun = 5;
	public const UIAnimedAvatar.GunType SmallGunIdle = 6;
	public const UIAnimedAvatar.GunType Grenade = 7;
	public const UIAnimedAvatar.GunType GrenadeIdle = 8;
	public const UIAnimedAvatar.GunType ShotGun = 9;
	public const UIAnimedAvatar.GunType ShotGunIdle = 10;
	public const UIAnimedAvatar.GunType Gatling = 11;
	public const UIAnimedAvatar.GunType GatlingIdle = 12;
	public const UIAnimedAvatar.GunType Fist = 13;
	public const UIAnimedAvatar.GunType FistAttack = 14;
	public const UIAnimedAvatar.GunType DoubleWeapon = 15;
	public const UIAnimedAvatar.GunType DoubleWeaponIdle = 16;
	public const UIAnimedAvatar.GunType Katana = 17;
	public const UIAnimedAvatar.GunType KatanaIdle = 18;
	public const UIAnimedAvatar.GunType Rifle = 19;
	public const UIAnimedAvatar.GunType RifleIdle = 20;
	public const UIAnimedAvatar.GunType HonorChallengeWin = 21;
	public const UIAnimedAvatar.GunType HonorChallengeWin01 = 22;
	public const UIAnimedAvatar.GunType HonorChallengeLose = 23;
	public const UIAnimedAvatar.GunType HonorChallengeLose01 = 24;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TransCache // TypeDefIndex: 15950
{

	// Fields
	public Transform Parent; // 0x10
	public Vector3 Pos; // 0x18
	public Vector3 Scale; // 0x24
	public Quaternion Rot; // 0x30

	// Methods

	// RVA: 0x1B7C998 Offset: 0x1B7C998 VA: 0x1B7C998
	public void .ctor(Transform tr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15951
{

	// Fields
	public static readonly UIAnimedAvatar.<>c <>9; // 0x0
	public static Predicate<AnimationClip> <>9__195_0; // 0x8
	public static Predicate<AnimationClip> <>9__195_1; // 0x10
	public static Predicate<AnimationClip> <>9__315_0; // 0x18
	public static Predicate<AnimationClip> <>9__395_0; // 0x20

	// Methods

	// RVA: 0x1B7CA20 Offset: 0x1B7CA20 VA: 0x1B7CA20
	private static void .cctor() { }

	// RVA: 0x1B7CA84 Offset: 0x1B7CA84 VA: 0x1B7CA84
	public void .ctor() { }

	// RVA: 0x1B7CA8C Offset: 0x1B7CA8C VA: 0x1B7CA8C
	internal bool <BuildEffectsTriggerBackpackAndAttach>b__195_0(AnimationClip clip) { }

	// RVA: 0x1B7CAF0 Offset: 0x1B7CAF0 VA: 0x1B7CAF0
	internal bool <BuildEffectsTriggerBackpackAndAttach>b__195_1(AnimationClip clip) { }

	// RVA: 0x1B7CB54 Offset: 0x1B7CB54 VA: 0x1B7CB54
	internal bool <StartShowPose>b__315_0(AnimationClip s) { }

	// RVA: 0x1B7CBB8 Offset: 0x1B7CBB8 VA: 0x1B7CBB8
	internal bool <InitGunShowTime>b__395_0(AnimationClip s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass211_0 // TypeDefIndex: 15952
{

	// Fields
	public UIAnimedAvatar <>4__this; // 0x10
	public uint flag; // 0x18
	public ResourceID resId; // 0x1C
	public bool loop; // 0x20
	public bool playIdleAlternate; // 0x21
	public GroupAnimData groupAnimData; // 0x28
	public float playIdleDeltaTime; // 0x30
	public bool showMvpAnim; // 0x34

	// Methods

	// RVA: 0x1B7CC40 Offset: 0x1B7CC40 VA: 0x1B7CC40
	public void .ctor() { }

	// RVA: 0x1B7CC48 Offset: 0x1B7CC48 VA: 0x1B7CC48
	internal void <PlayAnimClipAtLobby>b__0() { }

	// RVA: 0x1B7CC74 Offset: 0x1B7CC74 VA: 0x1B7CC74
	internal void <PlayAnimClipAtLobby>b__1(uint tid, bool ret, Object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_0 // TypeDefIndex: 15953
{

	// Fields
	public ResourceID soundId2; // 0x10

	// Methods

	// RVA: 0x1B7CD74 Offset: 0x1B7CD74 VA: 0x1B7CD74
	public void .ctor() { }

	// RVA: 0x1B7CD7C Offset: 0x1B7CD7C VA: 0x1B7CD7C
	internal void <CoPlayWeaponAnimationd>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_1 // TypeDefIndex: 15954
{

	// Fields
	public ResourceID soundId2; // 0x10

	// Methods

	// RVA: 0x1B7CE1C Offset: 0x1B7CE1C VA: 0x1B7CE1C
	public void .ctor() { }

	// RVA: 0x1B7CE24 Offset: 0x1B7CE24 VA: 0x1B7CE24
	internal void <CoPlayWeaponAnimationd>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass387_0 // TypeDefIndex: 15955
{

	// Fields
	public UIAnimedAvatar <>4__this; // 0x10
	public bool show; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x1B7CEC4 Offset: 0x1B7CEC4 VA: 0x1B7CEC4
	public void .ctor() { }

	// RVA: 0x1B7CECC Offset: 0x1B7CECC VA: 0x1B7CECC
	internal void <ShowWeaponNotImmiately>b__0() { }

	// RVA: 0x1B7D00C Offset: 0x1B7D00C VA: 0x1B7D00C
	internal void <ShowWeaponNotImmiately>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayAnimClipAtLobby>d__214 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15956
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public GroupAnimData groupAnimData; // 0x28
	public bool showMvpAnim; // 0x30
	public ResourceID resId; // 0x34
	public bool playIdleAlternate; // 0x38
	public bool loop; // 0x39
	public float playIdleDeltaTime; // 0x3C
	private int <waitedFrames>5__2; // 0x40
	private Animation <cameraAnimation>5__3; // 0x48
	private float <length>5__4; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7D03C Offset: 0x1B7D03C VA: 0x1B7D03C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7D068 Offset: 0x1B7D068 VA: 0x1B7D068 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7D06C Offset: 0x1B7D06C VA: 0x1B7D06C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B7DA24 Offset: 0x1B7DA24 VA: 0x1B7DA24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B7DA2C Offset: 0x1B7DA2C VA: 0x1B7DA2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B7DA6C Offset: 0x1B7DA6C VA: 0x1B7DA6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayEmotionAnimationd>d__248 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15957
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint emotionID; // 0x20
	public bool loop; // 0x24
	public UIAnimedAvatar <>4__this; // 0x28
	public EDuoEmoteStage duoEmoteStage; // 0x30
	public EmoteExtralInfo extralInfo; // 0x38
	private EmoteData <emotionData>5__2; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7DA74 Offset: 0x1B7DA74 VA: 0x1B7DA74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7DAA0 Offset: 0x1B7DAA0 VA: 0x1B7DAA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7DAA4 Offset: 0x1B7DAA4 VA: 0x1B7DAA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B7DD20 Offset: 0x1B7DD20 VA: 0x1B7DD20 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B7DD28 Offset: 0x1B7DD28 VA: 0x1B7DD28 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B7DD68 Offset: 0x1B7DD68 VA: 0x1B7DD68 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayLastKillAnimation>d__284 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15958
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public ResourceID lastKillAnimID; // 0x28
	public bool isLoop; // 0x2C
	public bool needGotoStandIdle; // 0x2D
	public float idleTime; // 0x30
	private int <waitedFrames>5__2; // 0x34
	private float <lengthNormalToLastKill>5__3; // 0x38
	private float <lengthLastKill>5__4; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7DD70 Offset: 0x1B7DD70 VA: 0x1B7DD70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7DD9C Offset: 0x1B7DD9C VA: 0x1B7DD9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7DDA0 Offset: 0x1B7DDA0 VA: 0x1B7DDA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B7E0A0 Offset: 0x1B7E0A0 VA: 0x1B7E0A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B7E0A8 Offset: 0x1B7E0A8 VA: 0x1B7E0A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B7E0E8 Offset: 0x1B7E0E8 VA: 0x1B7E0E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayTransformerAndSwitchAtLobby>d__232 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15959
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TransformData data; // 0x20
	public UIAnimedAvatar <>4__this; // 0x28
	public EAvatarModelIngameType avatarModelIngameType; // 0x30
	public bool showSound; // 0x34
	public bool isFromProfile; // 0x35
	public Action successAction; // 0x38
	private int <waitedFrames>5__2; // 0x40
	private float <animEndTime>5__3; // 0x44
	private EAvatarModelIngameType <beforeAvatarTransModelType>5__4; // 0x48
	private bool <normalModelIsFemale>5__5; // 0x4C
	private ResourceID <animResId>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7E0F0 Offset: 0x1B7E0F0 VA: 0x1B7E0F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7E11C Offset: 0x1B7E11C VA: 0x1B7E11C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7E120 Offset: 0x1B7E120 VA: 0x1B7E120 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B7E618 Offset: 0x1B7E618 VA: 0x1B7E618 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B7E620 Offset: 0x1B7E620 VA: 0x1B7E620 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B7E660 Offset: 0x1B7E660 VA: 0x1B7E660 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayTransformerAtLobby>d__229 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15960
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public TransformData data; // 0x28
	public bool isAutoPlayAfterSingleAnim; // 0x30
	public bool loop; // 0x31
	private int <waitedFrames>5__2; // 0x34
	private float <animEndTime>5__3; // 0x38
	private bool <normalModelIsFemale>5__4; // 0x3C
	private TransformAvatarEffect <transformAvatarEffect>5__5; // 0x40
	private Animator <transformerAnimator>5__6; // 0x48
	private EAvatarModelIngameType <sourceModelType>5__7; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7E668 Offset: 0x1B7E668 VA: 0x1B7E668
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7E694 Offset: 0x1B7E694 VA: 0x1B7E694 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7E698 Offset: 0x1B7E698 VA: 0x1B7E698 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B7F8F8 Offset: 0x1B7F8F8 VA: 0x1B7F8F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B7F900 Offset: 0x1B7F900 VA: 0x1B7F900 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B7F940 Offset: 0x1B7F940 VA: 0x1B7F940 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayTriggerEffectAnimationd>d__274 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15961
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public ResourceID animResId; // 0x28
	public bool isLoop; // 0x2C
	public float idleTime; // 0x30
	private int <waitedFrames>5__2; // 0x34
	private float <length>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7F948 Offset: 0x1B7F948 VA: 0x1B7F948
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7F974 Offset: 0x1B7F974 VA: 0x1B7F974 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7F978 Offset: 0x1B7F978 VA: 0x1B7F978 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B7FC48 Offset: 0x1B7FC48 VA: 0x1B7FC48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B7FC50 Offset: 0x1B7FC50 VA: 0x1B7FC50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B7FC90 Offset: 0x1B7FC90 VA: 0x1B7FC90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayWeaponAnimationd>d__243 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15962
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public ResourceID effectID; // 0x28
	public ResourceID animResId; // 0x2C
	public bool playWeaponAnim; // 0x30
	public ResourceID soundID; // 0x34
	public Nullable<ResourceID> extraSoundId; // 0x38
	public bool loop; // 0x40
	public float emoteIdleDeltaTime; // 0x44
	public bool effectLoop; // 0x48
	public Nullable<ResourceID> endIdleResId; // 0x4C
	public bool endIdleAnimLoop; // 0x54
	private int <waitedFrames>5__2; // 0x58
	private float <length>5__3; // 0x5C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B7FC98 Offset: 0x1B7FC98 VA: 0x1B7FC98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B7FCC4 Offset: 0x1B7FCC4 VA: 0x1B7FCC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B7FCC8 Offset: 0x1B7FCC8 VA: 0x1B7FCC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B80754 Offset: 0x1B80754 VA: 0x1B80754 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B8075C Offset: 0x1B8075C VA: 0x1B8075C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B8079C Offset: 0x1B8079C VA: 0x1B8079C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowNewTagAfterFreeEmote>d__215 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15963
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public float time; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B807A4 Offset: 0x1B807A4 VA: 0x1B807A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B807D0 Offset: 0x1B807D0 VA: 0x1B807D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B807D4 Offset: 0x1B807D4 VA: 0x1B807D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B80954 Offset: 0x1B80954 VA: 0x1B80954 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B8095C Offset: 0x1B8095C VA: 0x1B8095C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B8099C Offset: 0x1B8099C VA: 0x1B8099C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayEmoteCoInternal>d__273 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15964
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint emotionID; // 0x20
	public UIAnimedAvatar <>4__this; // 0x28
	public bool isPreview; // 0x30
	public EDuoEmoteStage duoEmoteStage; // 0x34
	public EmoteExtralInfo extralInfo; // 0x38
	public bool loop; // 0x40
	public bool showEmoteCameraAnim; // 0x41
	public Camera camera; // 0x48
	private EmoteData <emotionData>5__2; // 0x50
	private int <waitedFrames>5__3; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B809A4 Offset: 0x1B809A4 VA: 0x1B809A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B809D0 Offset: 0x1B809D0 VA: 0x1B809D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B809D4 Offset: 0x1B809D4 VA: 0x1B809D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B815DC Offset: 0x1B815DC VA: 0x1B815DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B815E4 Offset: 0x1B815E4 VA: 0x1B815E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B81624 Offset: 0x1B81624 VA: 0x1B81624 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayEmoteWhenPreviewCo>d__256 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15965
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint emotionID; // 0x20
	public bool loop; // 0x24
	public bool playIdleInterval; // 0x25
	public UIAnimedAvatar <>4__this; // 0x28
	public bool showEmoteCameraAnim; // 0x30
	public Camera camera; // 0x38
	private EmoteData <emotionData>5__2; // 0x40
	private float <danceEmoteDistanceValue>5__3; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B8162C Offset: 0x1B8162C VA: 0x1B8162C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B81658 Offset: 0x1B81658 VA: 0x1B81658 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B8165C Offset: 0x1B8165C VA: 0x1B8165C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82064 Offset: 0x1B82064 VA: 0x1B82064 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B8206C Offset: 0x1B8206C VA: 0x1B8206C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B820AC Offset: 0x1B820AC VA: 0x1B820AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayFinishMoveCoInternal>d__479 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15966
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint finishMoveId; // 0x20
	public UIAnimedAvatar <>4__this; // 0x28
	public PreviewCustomCamera previewFinishMove; // 0x30
	private LJFBECKELBP <finishMoveData>5__2; // 0x38
	private int <waitedFrames>5__3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B820B4 Offset: 0x1B820B4 VA: 0x1B820B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B820E0 Offset: 0x1B820E0 VA: 0x1B820E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B820E4 Offset: 0x1B820E4 VA: 0x1B820E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82424 Offset: 0x1B82424 VA: 0x1B82424 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B8242C Offset: 0x1B8242C VA: 0x1B8242C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B8246C Offset: 0x1B8246C VA: 0x1B8246C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayFinishMoveWhenPreviewCo>d__478 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15967
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint finishMoveId; // 0x20
	public UIAnimedAvatar <>4__this; // 0x28
	public bool loop; // 0x30
	public PreviewCustomCamera previewFinishMove; // 0x38
	public bool playIdleAlternate; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B82474 Offset: 0x1B82474 VA: 0x1B82474
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B824A0 Offset: 0x1B824A0 VA: 0x1B824A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B824A4 Offset: 0x1B824A4 VA: 0x1B824A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82638 Offset: 0x1B82638 VA: 0x1B82638 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B82640 Offset: 0x1B82640 VA: 0x1B82640 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B82680 Offset: 0x1B82680 VA: 0x1B82680 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayGunCoroutine>d__295 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15968
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public UIAnimedAvatar.GunType type; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B82688 Offset: 0x1B82688 VA: 0x1B82688
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B826B4 Offset: 0x1B826B4 VA: 0x1B826B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B826B8 Offset: 0x1B826B8 VA: 0x1B826B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82740 Offset: 0x1B82740 VA: 0x1B82740 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B82748 Offset: 0x1B82748 VA: 0x1B82748 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B82788 Offset: 0x1B82788 VA: 0x1B82788 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlaySuperEmoteCoInternal>d__266 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15969
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint superEmoteId; // 0x20
	public UIAnimedAvatar <>4__this; // 0x28
	public bool loop; // 0x30
	public PreviewCustomCamera previewSuperEmote; // 0x38
	private CollectionSuperEmote <superEmoteData>5__2; // 0x40
	private int <waitedFrames>5__3; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B82790 Offset: 0x1B82790 VA: 0x1B82790
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B827BC Offset: 0x1B827BC VA: 0x1B827BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B827C0 Offset: 0x1B827C0 VA: 0x1B827C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82A98 Offset: 0x1B82A98 VA: 0x1B82A98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B82AA0 Offset: 0x1B82AA0 VA: 0x1B82AA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B82AE0 Offset: 0x1B82AE0 VA: 0x1B82AE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlaySuperEmoteWhenPreviewCo>d__265 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15970
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint superEmoteId; // 0x20
	public UIAnimedAvatar <>4__this; // 0x28
	public bool loop; // 0x30
	public PreviewCustomCamera previewSuperEmote; // 0x38
	public bool playIdleAlternate; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B82AE8 Offset: 0x1B82AE8 VA: 0x1B82AE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B82B14 Offset: 0x1B82B14 VA: 0x1B82B14 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B82B18 Offset: 0x1B82B18 VA: 0x1B82B18 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82CAC Offset: 0x1B82CAC VA: 0x1B82CAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B82CB4 Offset: 0x1B82CB4 VA: 0x1B82CB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B82CF4 Offset: 0x1B82CF4 VA: 0x1B82CF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetGunAnimTrigger>d__371 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15971
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public UIAnimedAvatar.GunType type; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B82CFC Offset: 0x1B82CFC VA: 0x1B82CFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B82D28 Offset: 0x1B82D28 VA: 0x1B82D28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B82D2C Offset: 0x1B82D2C VA: 0x1B82D2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B82E20 Offset: 0x1B82E20 VA: 0x1B82E20 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B82E28 Offset: 0x1B82E28 VA: 0x1B82E28 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B82E68 Offset: 0x1B82E68 VA: 0x1B82E68 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPlayShowPos>d__313 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15972
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B82E70 Offset: 0x1B82E70 VA: 0x1B82E70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B82E9C Offset: 0x1B82E9C VA: 0x1B82E9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B82EA0 Offset: 0x1B82EA0 VA: 0x1B82EA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B83028 Offset: 0x1B83028 VA: 0x1B83028 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B83030 Offset: 0x1B83030 VA: 0x1B83030 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B83070 Offset: 0x1B83070 VA: 0x1B83070 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UGCPlayAnimClipLoopCo>d__255 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15973
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public AnimationClip clip; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B83078 Offset: 0x1B83078 VA: 0x1B83078
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B830A4 Offset: 0x1B830A4 VA: 0x1B830A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B830A8 Offset: 0x1B830A8 VA: 0x1B830A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B831C0 Offset: 0x1B831C0 VA: 0x1B831C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B831C8 Offset: 0x1B831C8 VA: 0x1B831C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B83208 Offset: 0x1B83208 VA: 0x1B83208 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForSecondsWithPause>d__217 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15974
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAnimedAvatar <>4__this; // 0x20
	public float waitTime; // 0x28
	private float <elapsedTime>5__2; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B83210 Offset: 0x1B83210 VA: 0x1B83210
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B8323C Offset: 0x1B8323C VA: 0x1B8323C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B83240 Offset: 0x1B83240 VA: 0x1B83240 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B832F8 Offset: 0x1B832F8 VA: 0x1B832F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B83300 Offset: 0x1B83300 VA: 0x1B83300 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B83340 Offset: 0x1B83340 VA: 0x1B83340 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

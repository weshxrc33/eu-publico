// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal class UGCPlayerBridge : IBridgingEntity, IUIModelDataChangeObserver // TypeDefIndex: 38524
{

	// Fields
	private UGCEntityDataStore m_DataStore; // 0x10
	private Player m_Player; // 0x18
	private UGCAimAssistEntityRepItem m_AssistEntityRepItem; // 0x20
	private UGCAnimationControllerAbleRepItem m_animationAbleRepItem; // 0x28
	private UGCVisibilityRepItem visibilityRepItem; // 0x30
	public UGCTransformClothInfoEntity m_transformClothEntity; // 0x38
	private UGCPlayerAvatarInfoRepItem m_PlayerAvatarInfoRepItem; // 0x40
	private bool m_IsWardrobeOutfitDirty; // 0x48
	private UIModelOptionalDownload m_WardrobeDownloadModel; // 0x50
	private readonly List<ResourceID> m_WardrobeNeedDownloadRes; // 0x58
	private UGCPlayerRepItem m_PlayerCmpt; // 0x60
	private UGCPlayerBehaviorRepItem m_PlayerBehaviorCmpt; // 0x68
	private UGCEntityRepItem m_EntityCmpt; // 0x70
	public string BehaviorEntityID; // 0x78
	protected int m_lastSpawnOrReviveTime; // 0x80
	private UGCHardCodeManager m_UGCHardCodeMgr; // 0x88
	private bool m_HasCameraSensitivityOverride; // 0x90
	private float m_CameraSensitivityOverride; // 0x94
	private int m_ugcGenderFlag; // 0x98
	private UGCCustomPlayerAvatar m_playerAvatar; // 0xA0
	private string m_curUGCResPlayerUUID; // 0xA8
	public bool m_isCacheAvatarPartVisableMask1; // 0xB0
	public bool m_isCacheAvatarPartVisableMask2; // 0xB1
	public bool m_isCacheAvatarPartVisableMask3; // 0xB2
	public bool m_isCacheAvatarPartVisableMask4; // 0xB3
	public int m_cacheAvatarPartVisableMask1; // 0xB4
	public int m_cacheAvatarPartVisableMask2; // 0xB8
	public int m_cacheAvatarPartVisableMask3; // 0xBC
	public int m_cacheAvatarPartVisableMask4; // 0xC0
	public bool m_isCacheFFAvatarID; // 0xC4
	public int m_cacheFFAvatarID; // 0xC8
	private string chatChannelOldValue; // 0xD0
	private CommonParticleEffect m_CheckPointEffect; // 0xD8
	private const int CONST_FirstCheckPointID = 1;
	private UGCFactionRepItem m_FactionEntity; // 0xE0
	private UGCTeamRepItem m_TeamEntity; // 0xE8
	private string factionEntityOldValue; // 0xF0
	private bool factionShowQuickMessageOldValue; // 0xF8
	private bool factionShowTagOldValue; // 0xF9
	private string teamEntityOldValue; // 0x100
	private int factionIdxOldValue; // 0x108
	private List<int> m_ugcDisablePickUpItems; // 0x110
	private string m_currentUGCEmoteClipUUID; // 0x118
	private UGCResAnimationClip m_currentUGCEmoteClipRes; // 0x120
	private UGCCameraConfigRepItem m_CameraConfig; // 0x128
	private UGCBasicCameraEntity m_UGCBasicCameraEntity; // 0x130
	private string m_UGCBasicCameraEntityID; // 0x138
	private static Dictionary<int, string> ms_partType2BoneNameMap; // 0x0
	protected UGCSkeletonBoneOwner m_skeletonBoneOwner; // 0x140
	public EOENLOIIPOC m_UGCPlayerAnimPort; // 0x148
	private bool m_UGCEnableAnimReplace; // 0x150
	protected string m_AnimationControllerEntityID; // 0x158
	private UGCAnimationControllerEntity m_ugcAnimationControllerEntity; // 0x160
	private UGCAnimationController m_ugcCacheAC; // 0x168
	private string m_ugcCacheACResUUID; // 0x170
	private Dictionary<uint, string> m_WeaponTypeOverrideAnimCtrlsDic; // 0x178
	[CompilerGenerated]
	private bool <IsPlayerdataAnimationControllerActive>k__BackingField; // 0x180
	private GameObject m_ugcCacheAnimationObject; // 0x188
	private bool m_isFFPlayerUMAInited; // 0x190
	private bool m_lazyCallUMAChanged; // 0x191
	private UGCPlayerBridge.UGCPlayerSkeleton m_Skeleton; // 0x198
	private bool m_IsZombieLowBlood; // 0x1A0
	private GameObject m_ZombieLowBloodVFX; // 0x1A8
	private int m_constantMoveFrameCnt; // 0x1B0
	private int m_constantIdleFrameCnt; // 0x1B4
	private bool m_isLastFrameMoving; // 0x1B8
	private const float MOVEMENT_THRESHOLD = 0.000001;
	private string m_PrevAimLogicEntityID; // 0x1C0
	private string m_CurAimLogicEntityID; // 0x1C8
	private object[] m_EventArgs1; // 0x1D0
	private object[] m_EventArgs2; // 0x1D8

	// Properties
	public UGCPlayerRepItem PlayerCmpt { get; }
	public UGCPlayerBehaviorRepItem PlayerBehaviorCmpt { get; }
	public Player OwnerPlayer { get; }
	internal UGCSkeletonAvatarSystem CurrentAvatarSystem { get; }
	internal NDMHIHLBPPG CurrentAvatarData { get; }
	public bool IsUGCCustomPlayerAvatar { get; }
	public int UGCFactionIndex { get; }
	public UGCFactionRepItem UGCFactionEntity { get; set; }
	public UGCTeamRepItem UGCTeamEntity { get; set; }
	public UGCCameraConfigRepItem CurrentCameraConfig { get; set; }
	public UGCBasicCameraEntity CurrentUGCCamera { get; set; }
	public bool UGCEnableAnimReplace { set; }
	public bool IsPlayerdataAnimationControllerActive { get; set; }
	public GameObject UGCCacheAnimationObject { get; }
	public bool UGCIsUsePetAvatar { get; }
	public bool UGCIsUsingNewAnimComponent { get; }
	public bool LazyCallUMAChange { get; set; }

	// Methods

	// RVA: 0x701FAD4 Offset: 0x701FAD4 VA: 0x701FAD4
	public UGCPlayerRepItem get_PlayerCmpt() { }

	// RVA: 0x701FB2C Offset: 0x701FB2C VA: 0x701FB2C
	public UGCPlayerBehaviorRepItem get_PlayerBehaviorCmpt() { }

	// RVA: 0x701FB84 Offset: 0x701FB84 VA: 0x701FB84
	public bool IsUGCFemale() { }

	// RVA: 0x701FC0C Offset: 0x701FC0C VA: 0x701FC0C
	public void SetUGCGenderFlag(int flag) { }

	// RVA: 0x701FC74 Offset: 0x701FC74 VA: 0x701FC74
	public void .ctor(Player player) { }

	// RVA: 0x701FE74 Offset: 0x701FE74 VA: 0x701FE74
	public Player get_OwnerPlayer() { }

	// RVA: 0x701FED4 Offset: 0x701FED4 VA: 0x701FED4
	public float GetCameraSensitivity() { }

	// RVA: 0x701FF8C Offset: 0x701FF8C VA: 0x701FF8C
	public void SetCameraSensitivity(float value) { }

	// RVA: 0x7020008 Offset: 0x7020008 VA: 0x7020008
	private void ClearCameraSensitivityOverride() { }

	// RVA: 0x702006C Offset: 0x702006C VA: 0x702006C
	public void InitEntityInfo() { }

	// RVA: 0x7021D88 Offset: 0x7021D88 VA: 0x7021D88
	public void Update() { }

	// RVA: 0x7022CF8 Offset: 0x7022CF8 VA: 0x7022CF8
	public void OnRecycle() { }

	// RVA: 0x70204A8 Offset: 0x70204A8 VA: 0x70204A8 Slot: 6
	public void OnLogicEntityCreated(string entityID) { }

	// RVA: 0x7021988 Offset: 0x7021988 VA: 0x7021988
	public void OnLogicPlayerBehaviorCreated(string entityID) { }

	// RVA: 0x7023930 Offset: 0x7023930 VA: 0x7023930
	private void OnPlayerBagSkinIDChanged(int value) { }

	// RVA: 0x7023A04 Offset: 0x7023A04 VA: 0x7023A04
	private void OnSightingStateChanged(GEvent evt) { }

	// RVA: 0x7023BFC Offset: 0x7023BFC VA: 0x7023BFC
	private void OnUGCInteractWithHUD(string data0) { }

	// RVA: 0x7023D10 Offset: 0x7023D10 VA: 0x7023D10
	private void OnKnockDownFlagChange(uint playerId, bool state) { }

	// RVA: 0x7023854 Offset: 0x7023854 VA: 0x7023854
	internal UGCSkeletonAvatarSystem get_CurrentAvatarSystem() { }

	// RVA: 0x7023E98 Offset: 0x7023E98 VA: 0x7023E98
	internal NDMHIHLBPPG get_CurrentAvatarData() { }

	// RVA: 0x7023F10 Offset: 0x7023F10 VA: 0x7023F10
	internal void OnAvatarSystemChanged(UGCCustomPlayerAvatar source, UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x7023334 Offset: 0x7023334 VA: 0x7023334
	private void LinkCurrentAvatarSystem(UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x7023FC0 Offset: 0x7023FC0 VA: 0x7023FC0
	public bool get_IsUGCCustomPlayerAvatar() { }

	// RVA: 0x7024024 Offset: 0x7024024 VA: 0x7024024
	public void OnItemEquipedOrUnEquiped(LGDPEFPFOBK item, bool isEquip) { }

	// RVA: 0x702414C Offset: 0x702414C VA: 0x702414C
	private void OnResPlayerUUIDChanged(string resPlayerUUID) { }

	// RVA: 0x702431C Offset: 0x702431C VA: 0x702431C
	public void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x7024824 Offset: 0x7024824 VA: 0x7024824
	private void OnVisibilityChanged(bool visible) { }

	// RVA: 0x7024AE4 Offset: 0x7024AE4 VA: 0x7024AE4
	private void OnVisibilityLayerChanged(int layer) { }

	// RVA: 0x7023710 Offset: 0x7023710 VA: 0x7023710
	private void ProcessPlayerMuteVoiceChange(bool newValue) { }

	// RVA: 0x7024B4C Offset: 0x7024B4C VA: 0x7024B4C
	private void ProcessPlayerMuteQuickChatChange(bool newValue) { }

	// RVA: 0x7024C54 Offset: 0x7024C54 VA: 0x7024C54
	public void ProcessChatChannelChange(string newValue) { }

	// RVA: 0x702513C Offset: 0x702513C VA: 0x702513C
	private void ProcessAttackStatusChange(int newValue) { }

	// RVA: 0x7025228 Offset: 0x7025228 VA: 0x7025228
	private void ProcessJumpStatusChange(int newValue) { }

	// RVA: 0x7025330 Offset: 0x7025330 VA: 0x7025330
	private void OnDrivingStatusChangeEvent(int newValue) { }

	// RVA: 0x7025438 Offset: 0x7025438 VA: 0x7025438
	private void OnGetOffVehicleStatusChangeEvent(int newValue) { }

	// RVA: 0x7025540 Offset: 0x7025540 VA: 0x7025540
	private void OnGetOnAsPassengerStatusChangeEvent(int newValue) { }

	// RVA: 0x7025648 Offset: 0x7025648 VA: 0x7025648
	private void OnGetOnAsDriverStatusChangeEvent(int newValue) { }

	// RVA: 0x7025750 Offset: 0x7025750 VA: 0x7025750
	public void ProcessPlayerCurCheckPointIDChange(int oldID, int newID) { }

	// RVA: 0x7025A98 Offset: 0x7025A98 VA: 0x7025A98
	public void PlayerTriggerCheckPointEffect() { }

	// RVA: 0x702597C Offset: 0x702597C VA: 0x702597C
	private UGCLevelCheckPoint GetCheckPoint(int id) { }

	// RVA: 0x7025EA0 Offset: 0x7025EA0 VA: 0x7025EA0
	public void ProcessPlayerNextCheckPointIDChange(int oldID, int newID) { }

	// RVA: 0x7026350 Offset: 0x7026350 VA: 0x7026350
	public int get_UGCFactionIndex() { }

	// RVA: 0x70263C8 Offset: 0x70263C8 VA: 0x70263C8
	public UGCFactionRepItem get_UGCFactionEntity() { }

	// RVA: 0x7026428 Offset: 0x7026428 VA: 0x7026428
	public void set_UGCFactionEntity(UGCFactionRepItem value) { }

	// RVA: 0x70264B0 Offset: 0x70264B0 VA: 0x70264B0
	public UGCTeamRepItem get_UGCTeamEntity() { }

	// RVA: 0x7026508 Offset: 0x7026508 VA: 0x7026508
	public void set_UGCTeamEntity(UGCTeamRepItem value) { }

	// RVA: 0x7026588 Offset: 0x7026588 VA: 0x7026588
	private void ProcessFactionEntityChange(string newValue) { }

	// RVA: 0x70275C0 Offset: 0x70275C0 VA: 0x70275C0
	private void ProcessFactionIsShowHudNameChange(bool newValue) { }

	// RVA: 0x702775C Offset: 0x702775C VA: 0x702775C
	private void ProcessFactionIsShowMapInfoChange(bool newValue) { }

	// RVA: 0x7027958 Offset: 0x7027958 VA: 0x7027958
	private void ProcessFactionIsShowQuickMessageChange(bool newValue) { }

	// RVA: 0x7027B64 Offset: 0x7027B64 VA: 0x7027B64
	private void ProcessFactionIsShowTagChange(bool newValue) { }

	// RVA: 0x7027E64 Offset: 0x7027E64 VA: 0x7027E64
	public void ProcessTeamEntityChange(string newValue) { }

	// RVA: 0x702814C Offset: 0x702814C VA: 0x702814C
	private void ProcessTeamIsShowHudNameChange(bool newValue) { }

	// RVA: 0x70282D0 Offset: 0x70282D0 VA: 0x70282D0
	private void ProcessFactionIdxChange(int newValue) { }

	// RVA: 0x7028770 Offset: 0x7028770 VA: 0x7028770
	private void OnCustomClothRepItemChanged(int newValue) { }

	// RVA: 0x70225D4 Offset: 0x70225D4 VA: 0x70225D4
	private void ApplyPendingWardrobeOutfit() { }

	// RVA: 0x70287DC Offset: 0x70287DC VA: 0x70287DC
	private static void RemoveReplicatedWardrobeSlots(List<uint> clothes) { }

	// RVA: 0x7028920 Offset: 0x7028920 VA: 0x7028920
	private bool AddReplicatedClothOrReportPending(List<uint> clothes, int clothID, UIModelAvatarBase.EWardrobeType expectedType) { }

	// RVA: 0x7023570 Offset: 0x7023570 VA: 0x7023570
	private void SetWardrobeDownloadObserverActive(bool active) { }

	// RVA: 0x7028C78 Offset: 0x7028C78 VA: 0x7028C78 Slot: 9
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x7028D30 Offset: 0x7028D30 VA: 0x7028D30 Slot: 10
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x7028C08 Offset: 0x7028C08 VA: 0x7028C08
	private static bool IsReplicatedWardrobeType(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x7028A98 Offset: 0x7028A98 VA: 0x7028A98
	private static bool HasSameClothes(List<uint> currentClothes, List<uint> targetClothes) { }

	// RVA: 0x7028E10 Offset: 0x7028E10 VA: 0x7028E10
	private void OnWeaponSkinIDChangeEvent(List<object> newValue) { }

	// RVA: 0x7029460 Offset: 0x7029460 VA: 0x7029460
	private void OnVehicleSkinIDsChangeEvent(List<object> newValue) { }

	// RVA: 0x7029700 Offset: 0x7029700 VA: 0x7029700
	private void OnDisablePickUpItemsChanged(List<object> disableList) { }

	// RVA: 0x7029A08 Offset: 0x7029A08 VA: 0x7029A08
	public bool IsDisablePickUp(int itemID) { }

	// RVA: 0x7029AB4 Offset: 0x7029AB4 VA: 0x7029AB4
	private void OnAnimSkipFallingLandChangeEvent(bool newValue) { }

	// RVA: 0x7029C54 Offset: 0x7029C54 VA: 0x7029C54
	private void OnBonesChangeEvent(string skeletonID) { }

	// RVA: 0x70234EC Offset: 0x70234EC VA: 0x70234EC
	private void ReleaseCurrentUGCEmoteClipRes() { }

	// RVA: 0x702A3AC Offset: 0x702A3AC VA: 0x702A3AC
	private void OnCurrentEmoteClipChanged(string emoteClipUUID) { }

	// RVA: 0x702A7BC Offset: 0x702A7BC VA: 0x702A7BC
	private void OnIsCurrentEmoteLoopChanged(bool v) { }

	// RVA: 0x702A83C Offset: 0x702A83C VA: 0x702A83C
	private string ResolvePlayerEmoteClipUUID(string emoteClipUUID) { }

	// RVA: 0x702A428 Offset: 0x702A428 VA: 0x702A428
	public void PlayUGCEmoteClip(string emoteClipUUID, bool isLooping, bool overrideGamePlayControl = false) { }

	// RVA: 0x702A990 Offset: 0x702A990 VA: 0x702A990
	public void StopUGCEmoteClip() { }

	// RVA: 0x702AB4C Offset: 0x702AB4C VA: 0x702AB4C
	public void PauseUGCEmoteClip() { }

	// RVA: 0x702AC90 Offset: 0x702AC90 VA: 0x702AC90
	public void ResumeUGCEmoteClip() { }

	// RVA: 0x702ADD4 Offset: 0x702ADD4 VA: 0x702ADD4
	public void ResetUGCEmoteClip() { }

	// RVA: 0x702AF18 Offset: 0x702AF18 VA: 0x702AF18
	private void OnBindedCustomPlayerChange(string newEntityID) { }

	// RVA: 0x702B46C Offset: 0x702B46C VA: 0x702B46C
	private void SwitchCollidersForBindedCustomPlayer(bool val) { }

	[IDTag(0)]
	// RVA: 0x702B5CC Offset: 0x702B5CC VA: 0x702B5CC
	public void OnCameraTypeChanged(int old_type, int new_type) { }

	// RVA: 0x702C41C Offset: 0x702C41C VA: 0x702C41C
	public UGCCameraConfigRepItem get_CurrentCameraConfig() { }

	// RVA: 0x702C524 Offset: 0x702C524 VA: 0x702C524
	public void set_CurrentCameraConfig(UGCCameraConfigRepItem value) { }

	// RVA: 0x702C4CC Offset: 0x702C4CC VA: 0x702C4CC
	public UGCBasicCameraEntity get_CurrentUGCCamera() { }

	// RVA: 0x702CEA0 Offset: 0x702CEA0 VA: 0x702CEA0
	public void set_CurrentUGCCamera(UGCBasicCameraEntity value) { }

	// RVA: 0x702D108 Offset: 0x702D108 VA: 0x702D108
	public void DeBugModifyCameraType(CBNBAFLENJK cameraType) { }

	// RVA: 0x702D1A0 Offset: 0x702D1A0 VA: 0x702D1A0
	public void RefreshCameraState() { }

	// RVA: 0x702D3F4 Offset: 0x702D3F4 VA: 0x702D3F4
	private void ProcessCameraConfigChange(string newValue) { }

	// RVA: 0x702D67C Offset: 0x702D67C VA: 0x702D67C
	private void ProcessNewUGCCameraChange(string newValue) { }

	// RVA: 0x702DC3C Offset: 0x702DC3C VA: 0x702DC3C
	private void OnBasicCameraCreated(GameObject obj) { }

	// RVA: 0x702DD48 Offset: 0x702DD48 VA: 0x702DD48
	private void OnBasicCameraRemoved(GameObject obj) { }

	[IDTag(1)]
	// RVA: 0x702D00C Offset: 0x702D00C VA: 0x702D00C
	public void OnCameraTypeChanged(int newValue) { }

	// RVA: 0x702488C Offset: 0x702488C VA: 0x702488C
	public void OnCameraCullingMaskChanged() { }

	// RVA: 0x702DDB4 Offset: 0x702DDB4 VA: 0x702DDB4
	public void OnCullingMaskChanged(int newValue) { }

	// RVA: 0x702E3AC Offset: 0x702E3AC VA: 0x702E3AC
	private static string SkeletonPartType2BoneName(UGCSkeletonPartType type) { }

	// RVA: 0x702E744 Offset: 0x702E744 VA: 0x702E744
	public void set_UGCEnableAnimReplace(bool value) { }

	// RVA: 0x702E7B8 Offset: 0x702E7B8 VA: 0x702E7B8
	public EOENLOIIPOC GetOrCreateUGCPlayerAnimPort(GameObject aniObject) { }

	[CompilerGenerated]
	// RVA: 0x702EAE8 Offset: 0x702EAE8 VA: 0x702EAE8
	public bool get_IsPlayerdataAnimationControllerActive() { }

	[CompilerGenerated]
	// RVA: 0x702EAF0 Offset: 0x702EAF0 VA: 0x702EAF0
	private void set_IsPlayerdataAnimationControllerActive(bool value) { }

	// RVA: 0x702EAF8 Offset: 0x702EAF8 VA: 0x702EAF8
	public void InitOverrideAnimationControllers(ADPCHCPEOEL overrideAnimCtrlsConfig) { }

	// RVA: 0x702EDD4 Offset: 0x702EDD4 VA: 0x702EDD4
	public void SwitchUGCOverrideAnimationController() { }

	// RVA: 0x702F1BC Offset: 0x702F1BC VA: 0x702F1BC
	public void OnUGCComplexControllerReady() { }

	// RVA: 0x702EA6C Offset: 0x702EA6C VA: 0x702EA6C
	public UGCAnimationControllerComplex GetUGCAnimationPlayable(bool isCreated = false) { }

	// RVA: 0x702F228 Offset: 0x702F228 VA: 0x702F228
	public UGCAnimationController GetUGCAnimationController(bool isCreated = false) { }

	// RVA: 0x702F2B4 Offset: 0x702F2B4 VA: 0x702F2B4
	public UGCAnimationController GetActivePlayerdataAnimationController() { }

	[IDTag(1)]
	// RVA: 0x702F154 Offset: 0x702F154 VA: 0x702F154
	public void UGCOnAnimationControllerResUUIDChanged(string acResUUID) { }

	[IDTag(0)]
	// RVA: 0x702F03C Offset: 0x702F03C VA: 0x702F03C
	public void UGCOnAnimationControllerResUUIDChanged(string acResUUID, bool isPlayerdataAC) { }

	// RVA: 0x702F334 Offset: 0x702F334 VA: 0x702F334
	private void UGCOnAnimationControllerChanged(string acEntityID) { }

	// RVA: 0x702F774 Offset: 0x702F774 VA: 0x702F774
	public GameObject get_UGCCacheAnimationObject() { }

	// RVA: 0x702F7D4 Offset: 0x702F7D4 VA: 0x702F7D4
	public bool get_UGCIsUsePetAvatar() { }

	// RVA: 0x702F4E0 Offset: 0x702F4E0 VA: 0x702F4E0
	private void UGCAttachAnimationController(GameObject mayAnimObject, bool isInit = false) { }

	// RVA: 0x702F8E0 Offset: 0x702F8E0 VA: 0x702F8E0
	public bool get_UGCIsUsingNewAnimComponent() { }

	// RVA: 0x702F9E4 Offset: 0x702F9E4 VA: 0x702F9E4
	public void UGCOnPlayerMeshChangedOrLoaded(bool isLoaded, GameObject mayAnimObject, Transform skeletonObject) { }

	// RVA: 0x702FD20 Offset: 0x702FD20 VA: 0x702FD20
	public bool get_LazyCallUMAChange() { }

	// RVA: 0x702FD80 Offset: 0x702FD80 VA: 0x702FD80
	public void set_LazyCallUMAChange(bool value) { }

	// RVA: 0x702241C Offset: 0x702241C VA: 0x702241C
	private void UGCTryLazyCallUMAChanged() { }

	// RVA: 0x702FDE8 Offset: 0x702FDE8 VA: 0x702FDE8 Slot: 4
	public int BridgingTypeID() { }

	// RVA: 0x70236A8 Offset: 0x70236A8 VA: 0x70236A8 Slot: 5
	public string UGCEntityID() { }

	// RVA: 0x702FE48 Offset: 0x702FE48 VA: 0x702FE48 Slot: 7
	public IUGCValue BridgingPropGetter(long bridgingProp) { }

	// RVA: 0x7030C28 Offset: 0x7030C28 VA: 0x7030C28 Slot: 8
	public bool BridgingPropSetter(long bridgingProp, UGCSimpleValue value) { }

	// RVA: 0x7021E54 Offset: 0x7021E54 VA: 0x7021E54
	public void CheckInfectionZombieLowBlood() { }

	// RVA: 0x7022978 Offset: 0x7022978 VA: 0x7022978
	private void CheckUGCMovementEvent() { }

	// RVA: 0x7031194 Offset: 0x7031194 VA: 0x7031194
	public void OnUpdateUGCAim(float gameTime, float deltaTime) { }

	// RVA: 0x70316A0 Offset: 0x70316A0 VA: 0x70316A0
	private void CalUGCAimTarget() { }

	// RVA: 0x7031960 Offset: 0x7031960 VA: 0x7031960
	private void HandleAimHighlight() { }

	// RVA: 0x70319FC Offset: 0x70319FC VA: 0x70319FC
	public Vector3 GetAttackableOffset() { }

	// RVA: 0x7031ACC Offset: 0x7031ACC VA: 0x7031ACC
	public bool CanAssistByUGC(float camDistance) { }

	// RVA: 0x7031B6C Offset: 0x7031B6C VA: 0x7031B6C
	public void DispatchPhysXStateEvent(JKLBHBEFFAI prevPose, JKLBHBEFFAI newPose) { }

	[CompilerGenerated]
	// RVA: 0x7032098 Offset: 0x7032098 VA: 0x7032098
	private void <OnLogicPlayerBehaviorCreated>b__35_0(int newValue) { }

	[CompilerGenerated]
	// RVA: 0x70320E8 Offset: 0x70320E8 VA: 0x70320E8
	private void <OnLogicPlayerBehaviorCreated>b__35_1(int newValue) { }

	[CompilerGenerated]
	// RVA: 0x70321D0 Offset: 0x70321D0 VA: 0x70321D0
	private void <set_CurrentCameraConfig>b__137_0(float _1) { }

	[CompilerGenerated]
	// RVA: 0x70321D4 Offset: 0x70321D4 VA: 0x70321D4
	private void <set_CurrentCameraConfig>b__137_1(string _1) { }

	[CompilerGenerated]
	// RVA: 0x70321D8 Offset: 0x70321D8 VA: 0x70321D8
	private void <set_CurrentCameraConfig>b__137_2(string _1) { }

	[CompilerGenerated]
	// RVA: 0x70321DC Offset: 0x70321DC VA: 0x70321DC
	private void <set_CurrentCameraConfig>b__137_3(Vector3 _1) { }

	[CompilerGenerated]
	// RVA: 0x70321E0 Offset: 0x70321E0 VA: 0x70321E0
	private void <set_CurrentCameraConfig>b__137_4(Vector3 _1) { }

	[CompilerGenerated]
	// RVA: 0x70321E4 Offset: 0x70321E4 VA: 0x70321E4
	private void <set_CurrentCameraConfig>b__137_5(float _1) { }

	[CompilerGenerated]
	// RVA: 0x70321E8 Offset: 0x70321E8 VA: 0x70321E8
	private void <set_CurrentCameraConfig>b__137_6(float _1) { }

	[CompilerGenerated]
	// RVA: 0x70321EC Offset: 0x70321EC VA: 0x70321EC
	private void <set_CurrentCameraConfig>b__137_7(int _1) { }

	[CompilerGenerated]
	// RVA: 0x70321F0 Offset: 0x70321F0 VA: 0x70321F0
	private void <set_CurrentCameraConfig>b__137_8(int _1) { }

	[CompilerGenerated]
	// RVA: 0x70321F4 Offset: 0x70321F4 VA: 0x70321F4
	private void <set_CurrentCameraConfig>b__137_9(int _1) { }

	[CompilerGenerated]
	// RVA: 0x70321F8 Offset: 0x70321F8 VA: 0x70321F8
	private void <set_CurrentCameraConfig>b__137_10(int _1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCPlayerSkeleton // TypeDefIndex: 38521
{

	// Fields
	private UGCSkeletonBone[] m_SkeletonParts; // 0x10
	private UGCSkeletonRepItem m_RepItem; // 0x18
	public Player Owner; // 0x20
	public bool IgnorePlayerOldScale; // 0x28

	// Methods

	// RVA: 0x7029E90 Offset: 0x7029E90 VA: 0x7029E90
	public void .ctor(Player player, string entityID) { }

	// RVA: 0x70321FC Offset: 0x70321FC VA: 0x70321FC
	private void OnSkeletonPartChangeEvent(UGCSkeletonPartType type, string partEntityID) { }

	[CompilerGenerated]
	// RVA: 0x7032414 Offset: 0x7032414 VA: 0x7032414
	private void <.ctor>b__4_0(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032420 Offset: 0x7032420 VA: 0x7032420
	private void <.ctor>b__4_1(string s) { }

	[CompilerGenerated]
	// RVA: 0x703242C Offset: 0x703242C VA: 0x703242C
	private void <.ctor>b__4_2(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032438 Offset: 0x7032438 VA: 0x7032438
	private void <.ctor>b__4_3(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032444 Offset: 0x7032444 VA: 0x7032444
	private void <.ctor>b__4_4(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032450 Offset: 0x7032450 VA: 0x7032450
	private void <.ctor>b__4_5(string s) { }

	[CompilerGenerated]
	// RVA: 0x703245C Offset: 0x703245C VA: 0x703245C
	private void <.ctor>b__4_6(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032468 Offset: 0x7032468 VA: 0x7032468
	private void <.ctor>b__4_7(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032474 Offset: 0x7032474 VA: 0x7032474
	private void <.ctor>b__4_8(string s) { }

	[CompilerGenerated]
	// RVA: 0x7032480 Offset: 0x7032480 VA: 0x7032480
	private void <.ctor>b__4_9(string s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38522
{

	// Fields
	public static readonly UGCPlayerBridge.<>c <>9; // 0x0
	public static Converter<object, uint> <>9__113_0; // 0x8
	public static Converter<object, uint> <>9__114_0; // 0x10

	// Methods

	// RVA: 0x703248C Offset: 0x703248C VA: 0x703248C
	private static void .cctor() { }

	// RVA: 0x70324F0 Offset: 0x70324F0 VA: 0x70324F0
	public void .ctor() { }

	// RVA: 0x70324F8 Offset: 0x70324F8 VA: 0x70324F8
	internal uint <OnWeaponSkinIDChangeEvent>b__113_0(object value) { }

	// RVA: 0x703256C Offset: 0x703256C VA: 0x703256C
	internal uint <OnVehicleSkinIDsChangeEvent>b__114_0(object value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 38523
{

	// Fields
	public UGCPlayerBridge <>4__this; // 0x10
	public bool overrideGamePlayControl; // 0x18
	public string resolvedEmoteClipUUID; // 0x20

	// Methods

	// RVA: 0x702A988 Offset: 0x702A988 VA: 0x702A988
	public void .ctor() { }

	// RVA: 0x70325E0 Offset: 0x70325E0 VA: 0x70325E0
	internal void <PlayUGCEmoteClip>b__0(bool succ, UGCResAnimationClip resObj) { }
}

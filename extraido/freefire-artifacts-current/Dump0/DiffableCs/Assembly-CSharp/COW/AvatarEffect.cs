// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarEffect : MonoBehaviour // TypeDefIndex: 11192
{

	// Fields
	private Renderer m_renderer; // 0x20
	private SkinnedMeshRenderer m_UMARenderer; // 0x28
	private List<Material> m_UMARendererMat; // 0x30
	private bool m_FindRenderFlag; // 0x38
	private List<int> m_avatarMatIDList; // 0x40
	private List<uint> m_asyncLoadingList; // 0x48
	private bool m_foundSpecialEffect; // 0x50
	private Player m_owner; // 0x58
	private GameObject m_MultiFlightMovePreviewGo; // 0x60
	private PreviewTeamFlightView m_MultiFlightMovePreviewFlightView; // 0x68
	private static readonly int s_MatPropIDStretchRatio; // 0x0
	private UIMaleAvatar m_LobbyAvatar; // 0x70
	private GameObject m_BackpackTemp; // 0x78
	private LazyDictionary<int, List<AvatarEffect.AnimEffectPooledInfo>> m_AnimEffectsPoolGet; // 0x80
	private LazyDictionary<int, List<GameObject>> m_animEffects; // 0x88
	private Transform m_TransformerEffect; // 0x90
	private LazyDictionary<int, List<string>> m_animEffectsNameDict; // 0x98
	private Dictionary<ResourceID, List<GameObject>> m_lobbyAnimEffectDict; // 0xA0
	private uint m_CooperateRandomEffectCallCount; // 0xA8
	private IUmaAvatar m_Avatar; // 0xB0
	[CompilerGenerated]
	private Entity <OwnerPlayer>k__BackingField; // 0xB8
	private Transform m_CachedTransform; // 0xC0
	private GameObject m_FinishMoveUIEffect; // 0xC8
	[CompilerGenerated]
	private Camera <ClothPreviewCamera>k__BackingField; // 0xD0
	[CompilerGenerated]
	private static Action<FrontEndPreviewComponent> ClothPreviewCameraChanged; // 0x8
	private bool m_isEnableUGCAnimEffectScale; // 0xD8
	private Vector3 m_UGCAnimEffectScale; // 0xDC
	private List<ResourceID> m_PrivilegeList; // 0xE8
	private List<GameObject> m_TriggerObjs; // 0xF0
	private ClothesVFXEffectChange m_Script; // 0xF8
	private const uint MULTI_STATE_TRIGGER_ID_KILL = 3;
	private const uint MULTI_STATE_TRIGGER_ID_BE_KILLED = 31;
	private const uint MULTI_STATE_TRIGGER_ID_KILL_AND_BE_KILLED = 37;
	private const uint MULTI_STATE_BEHAVIOR_KILL = 3;
	private const uint MULTI_STATE_BEHAVIOR_USE_MEDKIT = 12;
	private const uint MULTI_STATE_BEHAVIOR_BE_KILLED = 18;
	private uint m_MultiStateSkeletonClothId; // 0x100
	private bool m_MultiStateHasLastPreviewState; // 0x104
	private bool m_LastMultiStateUseSecondaryState; // 0x105
	private uint[] m_MultiStateSpecialStateIDs; // 0x108
	private uint[] m_MultiStateSpecial1StateIDs; // 0x110
	private Dictionary<uint, List<GameObject>> m_MultiStatePrivilegeTriggerObjs; // 0x118

	// Properties
	private LazyDictionary<int, List<GameObject>> m_AnimEffects { get; }
	public Transform TransformerEffect { get; }
	private LazyDictionary<int, List<string>> m_AnimEffectsNameDict { get; }
	private Dictionary<ResourceID, List<GameObject>> m_LobbyAnimEffectDict { get; }
	public IUmaAvatar Avatar { get; }
	public Entity OwnerPlayer { get; set; }
	public Transform CachedTransform { get; }
	public Camera ClothPreviewCamera { get; set; }

	// Methods

	// RVA: 0x41BDBE4 Offset: 0x41BDBE4 VA: 0x41BDBE4
	public void SetInGamePlayer(Entity p) { }

	// RVA: 0x41BDD14 Offset: 0x41BDD14 VA: 0x41BDD14
	public void ClearMultiFlightMovePreview() { }

	// RVA: 0x41BDEDC Offset: 0x41BDEDC VA: 0x41BDEDC
	private LazyDictionary<int, List<GameObject>> get_m_AnimEffects() { }

	// RVA: 0x41BDF34 Offset: 0x41BDF34 VA: 0x41BDF34
	public Transform get_TransformerEffect() { }

	// RVA: 0x41BDF8C Offset: 0x41BDF8C VA: 0x41BDF8C
	private LazyDictionary<int, List<string>> get_m_AnimEffectsNameDict() { }

	// RVA: 0x41BDFE4 Offset: 0x41BDFE4 VA: 0x41BDFE4
	private Dictionary<ResourceID, List<GameObject>> get_m_LobbyAnimEffectDict() { }

	// RVA: 0x41BE0B0 Offset: 0x41BE0B0 VA: 0x41BE0B0
	public void ResetCooperateRandomEffectCallCount() { }

	// RVA: 0x41BE108 Offset: 0x41BE108 VA: 0x41BE108
	public IUmaAvatar get_Avatar() { }

	[CompilerGenerated]
	// RVA: 0x41BE220 Offset: 0x41BE220 VA: 0x41BE220
	public Entity get_OwnerPlayer() { }

	[CompilerGenerated]
	// RVA: 0x41BE228 Offset: 0x41BE228 VA: 0x41BE228
	public void set_OwnerPlayer(Entity value) { }

	// RVA: 0x41BE230 Offset: 0x41BE230 VA: 0x41BE230
	public Transform get_CachedTransform() { }

	[SkipRename]
	// RVA: 0x41BE32C Offset: 0x41BE32C VA: 0x41BE32C
	public void PlayFistAttack(int right) { }

	[IDTag(1)]
	// RVA: 0x41BE58C Offset: 0x41BE58C VA: 0x41BE58C
	public void PlayLobbyAnimEffect(ResourceID id, GIEBCJDKJJF quality = 5) { }

	[SkipRename]
	// RVA: 0x41BF8A4 Offset: 0x41BF8A4 VA: 0x41BF8A4
	public void PlayEmoteAnimEffect(string ResourceIDName) { }

	// RVA: 0x41BFD0C Offset: 0x41BFD0C VA: 0x41BFD0C
	private void PushAsyncLoadingTicket(uint ticket) { }

	[SkipRename]
	// RVA: 0x41C3B9C Offset: 0x41C3B9C VA: 0x41C3B9C
	public void Recover3DLobbyBG() { }

	[SkipRename]
	// RVA: 0x41C3E9C Offset: 0x41C3E9C VA: 0x41C3E9C
	public void PlayAnimEffectByName(string ResourceIDName) { }

	[SkipRename]
	// RVA: 0x41C41EC Offset: 0x41C41EC VA: 0x41C41EC
	public void CooperateRandomEffect(AnimationEvent evt) { }

	[SkipRename]
	// RVA: 0x41C5744 Offset: 0x41C5744 VA: 0x41C5744
	public void PlayCollectionActionEffectByName(string ResourceIDName) { }

	[SkipRename]
	// RVA: 0x41C58F8 Offset: 0x41C58F8 VA: 0x41C58F8
	public void PlayAnimEffectCreateOnce(AnimationEvent evt) { }

	[IDTag(0)]
	[SkipRename]
	// RVA: 0x41C67D0 Offset: 0x41C67D0 VA: 0x41C67D0
	public void PlayAnimEffect(AnimationEvent evt) { }

	// RVA: 0x41C5960 Offset: 0x41C5960 VA: 0x41C5960
	private void PlayAnimEffectInternal(AnimationEvent evt, bool createEffectOnlyOnce) { }

	// RVA: 0x41C6838 Offset: 0x41C6838 VA: 0x41C6838
	public void PlayAnimEffectWithPrefab(GameObject prefab) { }

	[SkipRename]
	// RVA: 0x41C68D0 Offset: 0x41C68D0 VA: 0x41C68D0
	public void PlayIdleAnimEffect(GameObject prefab) { }

	[SkipRename]
	// RVA: 0x41C6B3C Offset: 0x41C6B3C VA: 0x41C6B3C
	public void PlayAnimEffectKeepWorldPositionDelayDelete(GameObject prefab) { }

	[CompilerGenerated]
	// RVA: 0x41C6C54 Offset: 0x41C6C54 VA: 0x41C6C54
	public Camera get_ClothPreviewCamera() { }

	[CompilerGenerated]
	// RVA: 0x41C6C5C Offset: 0x41C6C5C VA: 0x41C6C5C
	private void set_ClothPreviewCamera(Camera value) { }

	[CompilerGenerated]
	// RVA: 0x41C6C64 Offset: 0x41C6C64 VA: 0x41C6C64
	public static void add_ClothPreviewCameraChanged(Action<FrontEndPreviewComponent> value) { }

	[CompilerGenerated]
	// RVA: 0x41C6D78 Offset: 0x41C6D78 VA: 0x41C6D78
	public static void remove_ClothPreviewCameraChanged(Action<FrontEndPreviewComponent> value) { }

	// RVA: 0x41C6E8C Offset: 0x41C6E8C VA: 0x41C6E8C
	private void CopyCameraPanZoomSettings(Camera sourceCamera, GameObject targetGameObject, AvatarEffect.EEffectType type) { }

	// RVA: 0x41C73E8 Offset: 0x41C73E8 VA: 0x41C73E8
	private bool NeedApplyCameraChangeHelper(AvatarEffect.EEffectType type, bool fistAnim) { }

	// RVA: 0x41C747C Offset: 0x41C747C VA: 0x41C747C
	private void TryApplyCameraChangeHelper(GameObject go) { }

	// RVA: 0x41C7718 Offset: 0x41C7718 VA: 0x41C7718
	private void AddBgCameraToClothesVFXPostEffect(GameObject targetGameObject) { }

	// RVA: 0x41C7A44 Offset: 0x41C7A44 VA: 0x41C7A44
	private ResourceID GetEmotePreviewEffectResID(EmoteData emotionData, bool isFemale) { }

	// RVA: 0x41C45A4 Offset: 0x41C45A4 VA: 0x41C45A4
	private ResourceID GetResourceIDByType(AvatarEffect.EEffectType type, int iID, ref Transform tr, float animFloatParam = 0) { }

	// RVA: 0x41C7BA8 Offset: 0x41C7BA8 VA: 0x41C7BA8
	private AvatarEffect.EEffectType ResolveDuoEmoteEffectType(AvatarEffect.EEffectType type) { }

	// RVA: 0x41C7C28 Offset: 0x41C7C28 VA: 0x41C7C28
	private AvatarEffect.EEffectType ResolveCooperateEmoteEffectType(AvatarEffect.EEffectType type, int iID) { }

	// RVA: 0x41C7E18 Offset: 0x41C7E18 VA: 0x41C7E18
	private EDuoEmoteStage GetCurrentDuoEmoteStage() { }

	// RVA: 0x41C7FF4 Offset: 0x41C7FF4 VA: 0x41C7FF4
	public void SetUGCAnimEffectScale(Vector3 scale) { }

	[IDTag(1)]
	// RVA: 0x41BFE64 Offset: 0x41BFE64 VA: 0x41BFE64
	public void PlayAnimEffect(GameObject prefab, AvatarEffect.EEffectGroup group, int iID = 0, AvatarEffect.EEffectType type = 0, bool needSkip = false, bool keepWorldPosition = false, Transform tr, bool createEffectOnlyOnece = false, float animFloat = 0, bool fistAnim = false, Action fistCallBack) { }

	// RVA: 0x41C8AD0 Offset: 0x41C8AD0 VA: 0x41C8AD0
	private bool TryHandleMultiFlightMovePreviewEffect(GameObject go, AvatarEffect.EEffectGroup group) { }

	// RVA: 0x41C999C Offset: 0x41C999C VA: 0x41C999C
	private void BindMultiFlightMovePreviewAvatar(UIMaleAvatar avatar, PreviewTeamFlightView flightView, GameObject vfxGo) { }

	// RVA: 0x41C9C30 Offset: 0x41C9C30 VA: 0x41C9C30
	private static Transform GetMultiFlightMovePreviewVfxParent(UIMaleAvatar avatar, string boneName) { }

	// RVA: 0x41BDD6C Offset: 0x41BDD6C VA: 0x41BDD6C
	private void ClearMultiFlightMovePreviewGo() { }

	// RVA: 0x41C9728 Offset: 0x41C9728 VA: 0x41C9728
	private bool IsMultiFlightMovePreviewContext() { }

	// RVA: 0x41C9874 Offset: 0x41C9874 VA: 0x41C9874
	private void EnsureLobbyAvatar() { }

	// RVA: 0x41C8664 Offset: 0x41C8664 VA: 0x41C8664
	private void ProcessLastKillCustomGo(uint ID, ResourceID resID, GameObject go) { }

	[IDTag(0)]
	// RVA: 0x41BE864 Offset: 0x41BE864 VA: 0x41BE864
	public void PlayLobbyAnimEffect(GameObject prefab, ResourceID resId, AvatarEffect.EEffectGroup group, int iID = 0, AvatarEffect.EEffectType type = 0, int objIdx = 0) { }

	// RVA: 0x41C9E94 Offset: 0x41C9E94 VA: 0x41C9E94
	private void ProcessBoneNameRefsWithNoSave(GameObject go, ResourceID resId) { }

	// RVA: 0x41CA928 Offset: 0x41CA928 VA: 0x41CA928
	public void SetBackpackObj(GameObject obj) { }

	// RVA: 0x41C8D0C Offset: 0x41C8D0C VA: 0x41C8D0C
	private void ProcessBoneNameRefsWhenPoolGet(ResourceID resId, AvatarEffect.AnimEffectPooledInfo pooledInfo, AvatarEffect.EEffectGroup group, string prefabName, bool keepWorldPosition = false) { }

	// RVA: 0x41C9008 Offset: 0x41C9008 VA: 0x41C9008
	private void ProcessBoneNameRefs(GameObject go, AvatarEffect.EEffectGroup group, string prefabName, bool keepWorldPosition = false, AvatarEffect.EEffectType type = 0) { }

	// RVA: 0x41CA990 Offset: 0x41CA990 VA: 0x41CA990
	private bool ProcessOneBoneNameRefInternal(GameObject go, BoneNameRef bf, bool keepWorldPosition) { }

	// RVA: 0x41C88A0 Offset: 0x41C88A0 VA: 0x41C88A0
	private void ProcessCastShadow(GameObject go, ShadowCastingMode shadowCastingMode) { }

	// RVA: 0x41CA79C Offset: 0x41CA79C VA: 0x41CA79C
	public bool ScaleInLocalSpace(GameObject o) { }

	// RVA: 0x41CAEFC Offset: 0x41CAEFC VA: 0x41CAEFC
	public bool HasEmoteEffect(AvatarEffect.EEffectGroup group) { }

	[IDTag(1)]
	// RVA: 0x41CB07C Offset: 0x41CB07C VA: 0x41CB07C
	public void SetEmoteEffectActive(bool active) { }

	[IDTag(0)]
	// RVA: 0x41CB0F4 Offset: 0x41CB0F4 VA: 0x41CB0F4
	private void SetEmoteEffectActive(AvatarEffect.EEffectGroup group, bool active) { }

	// RVA: 0x41C8088 Offset: 0x41C8088 VA: 0x41C8088
	public void ClearEffects(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x41CB434 Offset: 0x41CB434 VA: 0x41CB434
	public void CopyFrom(AvatarEffect raw) { }

	// RVA: 0x41CB860 Offset: 0x41CB860 VA: 0x41CB860
	public void ResetTransformerEffectParent(Transform parent) { }

	// RVA: 0x41CB94C Offset: 0x41CB94C VA: 0x41CB94C
	public void ClearLobbyAnimeEffect() { }

	// RVA: 0x41CBCE0 Offset: 0x41CBCE0 VA: 0x41CBCE0
	public bool DoesLobbyAnimEffectAlreadyExisted(ResourceID resId) { }

	// RVA: 0x41CC068 Offset: 0x41CC068 VA: 0x41CC068
	public List<GameObject> GetEffectsByType(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x41CC15C Offset: 0x41CC15C VA: 0x41CC15C
	public void EnableSpecialEffect(bool bEnable) { }

	// RVA: 0x41CC1CC Offset: 0x41CC1CC VA: 0x41CC1CC
	private void StartSpecialEffect() { }

	// RVA: 0x41CC468 Offset: 0x41CC468 VA: 0x41CC468
	private void StopSpecialEffect() { }

	// RVA: 0x41CC6DC Offset: 0x41CC6DC VA: 0x41CC6DC
	private void FindSpecialEffect() { }

	// RVA: 0x41CCB34 Offset: 0x41CCB34 VA: 0x41CCB34
	private void FindUMARendererChild() { }

	// RVA: 0x41CCE74 Offset: 0x41CCE74 VA: 0x41CCE74
	public void BrightnessStretchEffect(float stretchRatio) { }

	// RVA: 0x41CD040 Offset: 0x41CD040 VA: 0x41CD040
	public void ShowPrivilegeTriggerEffect() { }

	// RVA: 0x41CDDC0 Offset: 0x41CDDC0 VA: 0x41CDDC0
	private bool IsNeedShowNormalTriggerEffect(uint effTriggerId, uint triggerEffectAnimID) { }

	// RVA: 0x41CDED8 Offset: 0x41CDED8 VA: 0x41CDED8
	public void PlayTriggerEffect() { }

	// RVA: 0x41CE2FC Offset: 0x41CE2FC VA: 0x41CE2FC
	private void TraverseClothesAndInstantTriggerEffect(List<uint> clothes, bool isFemale, FrontEndPreviewComponent comp) { }

	// RVA: 0x41CF6F8 Offset: 0x41CF6F8 VA: 0x41CF6F8
	private List<GameObject> ProcessSkeletonEffect(ResourceID res, AvatarEffect.EEffectGroup group, string slotStr, bool playTriggerImmediately = true) { }

	[SkipRename]
	// RVA: 0x41D0278 Offset: 0x41D0278 VA: 0x41D0278
	public void SendFollowDanceEmoteToGroup(int emoteID) { }

	[SkipRename]
	// RVA: 0x41D0514 Offset: 0x41D0514 VA: 0x41D0514
	public void StopEmoteByEvent(int emoteID) { }

	// RVA: 0x41D0708 Offset: 0x41D0708 VA: 0x41D0708
	private void OnDestroy() { }

	[SkipRename]
	// RVA: 0x41D08F0 Offset: 0x41D08F0 VA: 0x41D08F0
	public void PlayTreasureHuntEffect() { }

	// RVA: 0x41D0C88 Offset: 0x41D0C88 VA: 0x41D0C88
	public void ProcessSpectatorSkyEffect(ResourceID res) { }

	// RVA: 0x41D13B0 Offset: 0x41D13B0 VA: 0x41D13B0
	public void ChangeSpectatorSkyEffectColor(Color color) { }

	// RVA: 0x41D1874 Offset: 0x41D1874 VA: 0x41D1874
	public void HideSpectatorSkyEffect() { }

	[IDTag(1)]
	// RVA: 0x41D1AA4 Offset: 0x41D1AA4 VA: 0x41D1AA4
	public bool PrepareMultiStateSkeletonEffectForPrivilegePreview() { }

	// RVA: 0x41D269C Offset: 0x41D269C VA: 0x41D269C
	public bool TryHandleMultiStatePrivilegeStopAnimEffects(AvatarEffect.EEffectGroup group) { }

	// RVA: 0x41CE180 Offset: 0x41CE180 VA: 0x41CE180
	private bool TryPlayMultiStatePrivilegeTrigger(List<uint> clothes, bool isFemale, FrontEndPreviewComponent comp) { }

	[IDTag(0)]
	// RVA: 0x41D1C7C Offset: 0x41D1C7C VA: 0x41D1C7C
	private bool PrepareMultiStateSkeletonEffectForPrivilegePreview(List<uint> clothes, bool isFemale) { }

	// RVA: 0x41D2BBC Offset: 0x41D2BBC VA: 0x41D2BBC
	private void ApplyMultiStatePrivilegePreviewConfig(bool useSecondaryState) { }

	// RVA: 0x41D29D8 Offset: 0x41D29D8 VA: 0x41D29D8
	private bool TryGetCurrentMultiStatePrivilegeUseSecondaryState(out bool useSecondaryState) { }

	// RVA: 0x41D2CB0 Offset: 0x41D2CB0 VA: 0x41D2CB0
	private bool TryGetMultiStatePrivilegeUseSecondaryState(List<uint> clothes, FrontEndPreviewComponent comp, out bool useSecondaryState) { }

	// RVA: 0x41D27F8 Offset: 0x41D27F8 VA: 0x41D27F8
	private bool IsMultiStatePrivilegePreviewReady() { }

	// RVA: 0x41D3280 Offset: 0x41D3280 VA: 0x41D3280
	private List<uint> BuildMultiStatePreviewClothesTempList(List<uint> clothes) { }

	// RVA: 0x41D3934 Offset: 0x41D3934 VA: 0x41D3934
	private bool IsMultiStateEventEffectMatchedCurrentPreview(EventClothEffectsData eff, uint effectItemID, FrontEndPreviewComponent comp) { }

	// RVA: 0x41D3A0C Offset: 0x41D3A0C VA: 0x41D3A0C
	private bool IsMultiStateSpecialPreviewTrigger(uint triggerID) { }

	// RVA: 0x41D3AC0 Offset: 0x41D3AC0 VA: 0x41D3AC0
	private bool IsMultiStateSpecial1PreviewTrigger(uint triggerID) { }

	// RVA: 0x41D3B28 Offset: 0x41D3B28 VA: 0x41D3B28
	private bool MultiStateEventTriggerContainsBehavior(uint triggerID, uint behaviorType) { }

	// RVA: 0x41D35AC Offset: 0x41D35AC VA: 0x41D35AC
	private bool ContainsMultiStateID(uint[] ids, uint id) { }

	// RVA: 0x41D365C Offset: 0x41D365C VA: 0x41D365C
	private void AddMultiStateTriggerObjects(uint stateID, List<GameObject> objects) { }

	// RVA: 0x41D3530 Offset: 0x41D3530 VA: 0x41D3530
	private void ClearMultiStateSkeletonPreviewIfNeeded() { }

	// RVA: 0x41D3C28 Offset: 0x41D3C28 VA: 0x41D3C28
	public bool TryResetMultiStatePrivilegeSkeletonToDefault() { }

	// RVA: 0x41D3D1C Offset: 0x41D3D1C VA: 0x41D3D1C
	public void .ctor() { }

	// RVA: 0x41D3F80 Offset: 0x41D3F80 VA: 0x41D3F80
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x41D3FF4 Offset: 0x41D3FF4 VA: 0x41D3FF4
	private void <PlayEmoteAnimEffect>b__48_0(uint tid, bool ret, Object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEffectGroup // TypeDefIndex: 11181
{

	// Fields
	public int value__; // 0x0
	public const AvatarEffect.EEffectGroup Default = 0;
	public const AvatarEffect.EEffectGroup External = 1;
	public const AvatarEffect.EEffectGroup IdleSpecial = 2;
	public const AvatarEffect.EEffectGroup TriggerEffect = 3;
	public const AvatarEffect.EEffectGroup SkeletonEffect = 4;
	public const AvatarEffect.EEffectGroup SkeletonTriggerEffect = 5;
	public const AvatarEffect.EEffectGroup WeaponAnimEffect = 6;
	public const AvatarEffect.EEffectGroup SpectatorSkyEffect = 7;
	public const AvatarEffect.EEffectGroup DelayDelete = 8;
	public const AvatarEffect.EEffectGroup LoopRandomEffect = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEffectType // TypeDefIndex: 11182
{

	// Fields
	public int value__; // 0x0
	public const AvatarEffect.EEffectType None = 0;
	public const AvatarEffect.EEffectType Emotion = 1;
	public const AvatarEffect.EEffectType GroupAnim = 2;
	public const AvatarEffect.EEffectType Transform = 3;
	public const AvatarEffect.EEffectType LastKillCustom = 4;
	public const AvatarEffect.EEffectType WeaponFire = 5;
	public const AvatarEffect.EEffectType SuperEmote = 6;
	public const AvatarEffect.EEffectType AvatarPose = 7;
	public const AvatarEffect.EEffectType DuoEmotePreview = 8;
	public const AvatarEffect.EEffectType DuoEmote = 9;
	public const AvatarEffect.EEffectType DuoEmoteIdle = 10;
	public const AvatarEffect.EEffectType CollectionAction = 11;
	public const AvatarEffect.EEffectType SkillEffect = 12;
	public const AvatarEffect.EEffectType ClothesVFXPose = 13;
	public const AvatarEffect.EEffectType FlightActionVFX = 14;
	public const AvatarEffect.EEffectType FinishMove = 15;
	public const AvatarEffect.EEffectType CooperateEmotePreview = 16;
	public const AvatarEffect.EEffectType CooperateRandomEffect = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPlayerLastKillState // TypeDefIndex: 11183
{

	// Fields
	public int value__; // 0x0
	public const AvatarEffect.EPlayerLastKillState None = 0;
	public const AvatarEffect.EPlayerLastKillState TeamLastKill = 1;
	public const AvatarEffect.EPlayerLastKillState MatchLastKill = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BoneNameRefOriginalInfo // TypeDefIndex: 11184
{

	// Fields
	public BoneNameRef BoneNameRef; // 0x10
	public Transform BoneNameRefTrans; // 0x18
	public Transform OriginalParent; // 0x20
	public Vector3 OriginalLocalPos; // 0x28
	public Quaternion OriginalLocalRot; // 0x34
	public Vector3 OriginalLocalScale; // 0x44

	// Methods

	// RVA: 0x42D0244 Offset: 0x42D0244 VA: 0x42D0244
	public static AvatarEffect.BoneNameRefOriginalInfo Create(GameObject go, BoneNameRef bf) { }

	// RVA: 0x42D0404 Offset: 0x42D0404 VA: 0x42D0404
	public void RecoverToOriginal() { }

	// RVA: 0x42D03FC Offset: 0x42D03FC VA: 0x42D03FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AnimEffectPooledInfo // TypeDefIndex: 11185
{

	// Fields
	public GameObject Go; // 0x10
	public BoneNameRef[] CachedBoneNameRefs; // 0x18
	private ResourceID ResId; // 0x20
	private PlayableDirector Director; // 0x28
	private Vector3 OriLocalPos; // 0x30
	private Quaternion OriLocalRot; // 0x3C
	private Vector3 OriLocalScale; // 0x4C
	private List<AvatarEffect.BoneNameRefOriginalInfo> BoneNameRefOriginalInfos; // 0x58
	private ReusableObject ReuseableScript; // 0x60
	private bool ReuseableScriptEnableState; // 0x68
	public bool HasChangedInVerticalCameraMode; // 0x69

	// Methods

	// RVA: 0x42D05FC Offset: 0x42D05FC VA: 0x42D05FC
	public static AvatarEffect.AnimEffectPooledInfo Acquire(ResourceID resId, Transform parent) { }

	// RVA: 0x42D0A04 Offset: 0x42D0A04 VA: 0x42D0A04
	public void Release() { }

	// RVA: 0x42D1024 Offset: 0x42D1024 VA: 0x42D1024
	private bool IsBeingDelayDestroyed() { }

	// RVA: 0x42D11DC Offset: 0x42D11DC VA: 0x42D11DC
	private void CleanupRefsAndDestroy() { }

	// RVA: 0x42D09FC Offset: 0x42D09FC VA: 0x42D09FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 11186
{

	// Fields
	public GameObject effct; // 0x10

	// Methods

	// RVA: 0x42D1614 Offset: 0x42D1614 VA: 0x42D1614
	public void .ctor() { }

	// RVA: 0x42D161C Offset: 0x42D161C VA: 0x42D161C
	internal bool <TraverseClothesAndInstantTriggerEffect>b__0(GameObject x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 11187
{

	// Fields
	public GameObject effct; // 0x10

	// Methods

	// RVA: 0x42D1670 Offset: 0x42D1670 VA: 0x42D1670
	public void .ctor() { }

	// RVA: 0x42D1678 Offset: 0x42D1678 VA: 0x42D1678
	internal bool <ProcessSkeletonEffect>b__0(GameObject x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 11188
{

	// Fields
	public GameObject effct; // 0x10

	// Methods

	// RVA: 0x42D1754 Offset: 0x42D1754 VA: 0x42D1754
	public void .ctor() { }

	// RVA: 0x42D175C Offset: 0x42D175C VA: 0x42D175C
	internal bool <ProcessSpectatorSkyEffect>b__0(GameObject x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 11189
{

	// Fields
	public AvatarEffect <>4__this; // 0x10
	public int emoteID; // 0x18

	// Methods

	// RVA: 0x42D17B0 Offset: 0x42D17B0 VA: 0x42D17B0
	public void .ctor() { }

	// RVA: 0x42D17B8 Offset: 0x42D17B8 VA: 0x42D17B8
	internal void <CooperateRandomEffect>b__0(uint tid, bool ret, Object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 11190
{

	// Fields
	public AvatarEffect <>4__this; // 0x10
	public AnimationEvent evt; // 0x18
	public AvatarEffect.EEffectType type; // 0x20
	public bool needSkip; // 0x24
	public bool createEffectOnlyOnce; // 0x25
	public Transform tr; // 0x28

	// Methods

	// RVA: 0x42D1948 Offset: 0x42D1948 VA: 0x42D1948
	public void .ctor() { }

	// RVA: 0x42D1950 Offset: 0x42D1950 VA: 0x42D1950
	internal void <PlayAnimEffectInternal>b__0(uint tid, bool ret, Object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 11191
{

	// Fields
	public GameObject sourceCameraGo; // 0x10

	// Methods

	// RVA: 0x42D1AFC Offset: 0x42D1AFC VA: 0x42D1AFC
	public void .ctor() { }

	// RVA: 0x42D1B04 Offset: 0x42D1B04 VA: 0x42D1B04
	internal void <CopyCameraPanZoomSettings>b__0(bool show) { }
}

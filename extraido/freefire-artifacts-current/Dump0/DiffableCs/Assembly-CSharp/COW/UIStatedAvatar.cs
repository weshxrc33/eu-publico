// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIStatedAvatar : UIAnimedAvatar // TypeDefIndex: 15983
{

	// Fields
	protected UIStatedAvatar.InternalState m_InternalState; // 0x3B8
	protected UIAvatarState m_CurrentState; // 0x3C0
	protected Transform m_HeadTF; // 0x3C8
	protected Transform m_HipTF; // 0x3D0
	protected Transform m_RootTF; // 0x3D8
	private bool m_IsMatchResult; // 0x3E0
	public bool IsMatchResultPosterAvatar; // 0x3E1
	private List<uint> m_TriggerInNormalEffects; // 0x3E8
	private Dictionary<int, EffectObject> m_TriggerEffectToRedisentEffect; // 0x3F0
	private List<uint> m_TriggerWithSkeletonInNormalEffects; // 0x3F8
	private Dictionary<uint, EffectObject> m_ResidentEffectForSkeleton; // 0x400
	private Dictionary<uint, List<EffectObject>> m_TriggerEffectForSkeleton; // 0x408
	private Dictionary<uint, EventClothEffectsData> m_IdtoLobbyShowClothEffectDic; // 0x410
	protected uint m_delayCallIDShow; // 0x418
	protected uint m_delayCallIDHide; // 0x41C
	private uint m_AvatarEffectShowTime; // 0x420
	private uint m_AvatarEffectHideTime; // 0x424
	protected bool m_currentEventEffectsVisibility; // 0x428
	private bool m_IsShowSpecialIdle; // 0x429
	private bool m_IsPlayingSpecial; // 0x42A
	private bool m_IsPlayEmoteOrGroupAnim; // 0x42B
	private bool m_LockState; // 0x42C
	protected GameObject JerseyNumberCustomGO; // 0x430
	private CaptureCustomToMaterial JerseyNumberCustomComponent; // 0x438
	public uint LastCustomCloth; // 0x440
	public Dictionary<uint, RenderTexture> JerseyNumberTextureDic; // 0x448
	private bool m_JerseyNumberApplied; // 0x450
	protected GameObject m_GoFootHalo; // 0x458
	protected GameObject m_SpotlightGO; // 0x460

	// Properties
	private bool IsMatchResult { get; set; }
	public bool HasEventEffectsIntervals { get; }
	public bool IsPlayingSpecial { get; set; }
	public bool IsPlayEmoteOrGroupAnim { get; set; }

	// Methods

	// RVA: 0x1B84AD0 Offset: 0x1B84AD0 VA: 0x1B84AD0
	private bool get_IsMatchResult() { }

	// RVA: 0x1B84B28 Offset: 0x1B84B28 VA: 0x1B84B28
	protected void set_IsMatchResult(bool value) { }

	// RVA: 0x1B84B88 Offset: 0x1B84B88 VA: 0x1B84B88
	public UIAvatarState GetCurrentState() { }

	// RVA: 0x1B84BFC Offset: 0x1B84BFC VA: 0x1B84BFC
	public void ClearAvatarCustomData() { }

	// RVA: 0x1B84CB8 Offset: 0x1B84CB8 VA: 0x1B84CB8
	public bool IsCustomDataDirty() { }

	// RVA: 0x1B85044 Offset: 0x1B85044 VA: 0x1B85044
	public void ClearInternalState() { }

	// RVA: 0x1B850CC Offset: 0x1B850CC VA: 0x1B850CC Slot: 34
	public override void InitAvatar(bool isLocal, bool isPreview = false, int textureScale = 1, FrontEndPreviewComponent frontEndPreviewComponent, bool isTeammate = false) { }

	// RVA: 0x1B85194 Offset: 0x1B85194 VA: 0x1B85194 Slot: 42
	protected override void CharacterCreatedCallback(UMAData umaData) { }

	// RVA: 0x1B855B8 Offset: 0x1B855B8 VA: 0x1B855B8
	public Vector3 GetRightLegWorldPos() { }

	// RVA: 0x1B8563C Offset: 0x1B8563C VA: 0x1B8563C Slot: 43
	protected override void OnInitAvatarAfterBuild(bool isLocal) { }

	// RVA: 0x1B85714 Offset: 0x1B85714 VA: 0x1B85714 Slot: 44
	protected override void CharacterUpdateCallBack(UMAData umaData) { }

	// RVA: 0x1B860B0 Offset: 0x1B860B0 VA: 0x1B860B0 Slot: 66
	public override void UpdateAnimator(CSSharedAvatarData aData, bool female) { }

	// RVA: 0x1B85AE8 Offset: 0x1B85AE8 VA: 0x1B85AE8
	public void ProcessBackpackModelAndEffect() { }

	// RVA: 0x1B85890 Offset: 0x1B85890 VA: 0x1B85890
	public void ProcessClothEffect() { }

	// RVA: 0x1B86CB8 Offset: 0x1B86CB8 VA: 0x1B86CB8
	public void StopClothEffects() { }

	// RVA: 0x1B86D18 Offset: 0x1B86D18 VA: 0x1B86D18
	public void StopAnimEffectsWithoutMandatoryDisplay() { }

	// RVA: 0x1B85990 Offset: 0x1B85990 VA: 0x1B85990
	protected void ProcessMaterialAnimEffect() { }

	// RVA: 0x1B873D0 Offset: 0x1B873D0 VA: 0x1B873D0
	public void ChangeLayer(int layer) { }

	// RVA: 0x1B86D78 Offset: 0x1B86D78 VA: 0x1B86D78
	protected void LoadMaterialAnimEffect() { }

	// RVA: 0x1B874D0 Offset: 0x1B874D0 VA: 0x1B874D0
	public void LoadClothEffectIfNeed() { }

	// RVA: 0x1B875B0 Offset: 0x1B875B0 VA: 0x1B875B0
	protected void PlayLobbyAnimEffect(EEffectType eEffectType, ResourceID effectResID, bool isLoop, bool isTailor, uint clothID, bool clothWithExtraEffect = false, bool vfxMandatoryDisplay = false, bool isSoloEffectTrigger = false, uint multiEffectTrigerType = 0, bool controlBySkeleton = false, uint effectsTriggerID = 0, uint showTime = 0, bool isFaceMask = false) { }

	// RVA: 0x1B87A80 Offset: 0x1B87A80 VA: 0x1B87A80
	protected bool GetNeedCheckTailorUnlock(bool previewEffect) { }

	// RVA: 0x1B86150 Offset: 0x1B86150 VA: 0x1B86150
	private void LoadClothesEffect() { }

	// RVA: 0x1B87E38 Offset: 0x1B87E38 VA: 0x1B87E38
	public EffectObject GetResidentEffectByTriggerEffectName(int hashVal) { }

	// RVA: 0x1B87EFC Offset: 0x1B87EFC VA: 0x1B87EFC
	public EffectObject GetResidentEffectControlBySkeletonByClothId(uint id) { }

	// RVA: 0x1B87FB8 Offset: 0x1B87FB8 VA: 0x1B87FB8
	public List<EffectObject> GetTriggerEffectControlBySkeletonByClothId(uint id) { }

	// RVA: 0x1B88074 Offset: 0x1B88074 VA: 0x1B88074
	private void ClearMultiStateSkeletonEffectCache(uint clothId, ClothesTriggerData skeletonData) { }

	// RVA: 0x1B8817C Offset: 0x1B8817C VA: 0x1B8817C
	private void RemoveTriggerInNormalEffects(uint[] triggerIDs) { }

	// RVA: 0x1B88260 Offset: 0x1B88260 VA: 0x1B88260 Slot: 68
	protected virtual bool ShouldShowClothEffects() { }

	// RVA: 0x1B88310 Offset: 0x1B88310 VA: 0x1B88310 Slot: 69
	protected virtual ResourceID GetClothEffectResource(AvatarWardrobeData data, bool female) { }

	// RVA: 0x1B883AC Offset: 0x1B883AC VA: 0x1B883AC Slot: 70
	protected virtual ResourceID GetSkeletonEffectResource(ClothesTriggerData data, bool female) { }

	// RVA: 0x1B88440 Offset: 0x1B88440 VA: 0x1B88440 Slot: 71
	protected virtual ResourceID GetEventEffectResource(EventClothEffectsData data, bool female, bool inGame = false) { }

	// RVA: 0x1B88500 Offset: 0x1B88500 VA: 0x1B88500 Slot: 72
	protected virtual bool HasLoopingEventEffect(EventClothEffectsData data, bool female) { }

	// RVA: 0x1B88580 Offset: 0x1B88580 VA: 0x1B88580 Slot: 73
	protected virtual void LoadClothEffect(AvatarWardrobeData wd, bool needCheckUnlock, bool forceLoadAllTriggerEffect) { }

	// RVA: 0x1B8A004 Offset: 0x1B8A004 VA: 0x1B8A004
	private void ProcessSkeletonEffect(AvatarWardrobeData wd, string slotStr) { }

	// RVA: 0x1B8A23C Offset: 0x1B8A23C VA: 0x1B8A23C
	public bool ResetMultiStatePrivilegeSkeletonToDefault() { }

	// RVA: 0x1B8A30C Offset: 0x1B8A30C VA: 0x1B8A30C
	public bool PrepareMultiStatePrivilegeSkeletonEffectForPrivilegePreview() { }

	// RVA: 0x1B88AA0 Offset: 0x1B88AA0 VA: 0x1B88AA0
	private void ProcessNormalEffect(AvatarWardrobeData wd, string slotStr, bool isTailorCloth, bool needCheckUnlock, bool controlBySkeleton = false) { }

	// RVA: 0x1B88EF0 Offset: 0x1B88EF0 VA: 0x1B88EF0
	private void ProcessEventEffect(AvatarWardrobeData wd, string slotStr, bool isTailorCloth, bool needCheckUnlock, bool forceLoadAll, bool hasSkeleton = false) { }

	// RVA: 0x1B8A4E0 Offset: 0x1B8A4E0 VA: 0x1B8A4E0
	private HashSet<ResourceID> BuildMultiStateSkeletonTriggerResources(List<EventClothEffectsData> eventClothesEffects, ClothesTriggerData skeletonData, bool hasSkeleton, bool currentModelFemale) { }

	// RVA: 0x1B8A788 Offset: 0x1B8A788 VA: 0x1B8A788
	private bool ShouldSkipMultiStateSkeletonNormalTriggerEffect(ResourceID res, HashSet<ResourceID> multiStateSkeletonTriggerResources) { }

	// RVA: 0x1B8A888 Offset: 0x1B8A888 VA: 0x1B8A888
	private bool IsMultiStateSkeletonTriggerID(ClothesTriggerData skeletonData, uint stateID) { }

	// RVA: 0x1B8AAF8 Offset: 0x1B8AAF8 VA: 0x1B8AAF8
	private bool ContainsTriggerID(uint[] triggerIDs, uint stateID) { }

	// RVA: 0x1B8A9FC Offset: 0x1B8A9FC VA: 0x1B8A9FC
	private void AddValidResource(HashSet<ResourceID> resources, ResourceID res) { }

	// RVA: 0x1B8ABA8 Offset: 0x1B8ABA8 VA: 0x1B8ABA8
	public bool get_HasEventEffectsIntervals() { }

	// RVA: 0x1B87CBC Offset: 0x1B87CBC VA: 0x1B87CBC
	public void ShowLobbyEffectIntervals(bool needResetIntervals = false) { }

	// RVA: 0x1B8AC20 Offset: 0x1B8AC20 VA: 0x1B8AC20
	private void _ShowLobbyEffectInterval() { }

	// RVA: 0x1B8ADBC Offset: 0x1B8ADBC VA: 0x1B8ADBC
	private void _HideLobbyEffectInterval() { }

	// RVA: 0x1B8AF58 Offset: 0x1B8AF58 VA: 0x1B8AF58
	public void ResetAnimAndEffect() { }

	// RVA: 0x1B87B8C Offset: 0x1B87B8C VA: 0x1B87B8C
	public void ResetLobbyAvatarEffect() { }

	// RVA: 0x1B8B290 Offset: 0x1B8B290 VA: 0x1B8B290
	public void ResetChangeIdle() { }

	// RVA: 0x1B8AFE8 Offset: 0x1B8AFE8 VA: 0x1B8AFE8
	public void ResetIdle() { }

	// RVA: 0x1B8A3FC Offset: 0x1B8A3FC VA: 0x1B8A3FC
	protected void AddAvatarLobbyEffect(EventClothEffectsData data) { }

	// RVA: 0x1B8B308 Offset: 0x1B8B308 VA: 0x1B8B308
	public bool get_IsPlayingSpecial() { }

	// RVA: 0x1B8B360 Offset: 0x1B8B360 VA: 0x1B8B360
	public void set_IsPlayingSpecial(bool value) { }

	// RVA: 0x1B8B3C0 Offset: 0x1B8B3C0 VA: 0x1B8B3C0
	public bool get_IsPlayEmoteOrGroupAnim() { }

	// RVA: 0x1B8B418 Offset: 0x1B8B418 VA: 0x1B8B418
	public void set_IsPlayEmoteOrGroupAnim(bool value) { }

	// RVA: 0x1B8B478 Offset: 0x1B8B478 VA: 0x1B8B478
	public void SetEventEffectsVisibilityIfNeed(bool isVisible, bool disableByAvatarAnim = false) { }

	// RVA: 0x1B8B56C Offset: 0x1B8B56C VA: 0x1B8B56C
	public void ReProcessMultiStateBoneNameRefsWhenVisibleChange(bool visible) { }

	// RVA: 0x1B8B658 Offset: 0x1B8B658 VA: 0x1B8B658
	public void ResetMultiStateSkeletonRuntimeStateBeforeInvisible() { }

	// RVA: 0x1B8B728 Offset: 0x1B8B728 VA: 0x1B8B728
	public void HideMultiStateSkeletonForSpecialAnim() { }

	// RVA: 0x1B8B820 Offset: 0x1B8B820 VA: 0x1B8B820
	public void ShowMultiStateSkeletonForSpecialAnim() { }

	// RVA: -1 Offset: -1
	protected void CallbackOnce<T>(ref Action<T> callback, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E8258 Offset: 0x79E8258 VA: 0x79E8258
	|-UIStatedAvatar.CallbackOnce<bool>
	|
	|-RVA: 0x79E82E8 Offset: 0x79E82E8 VA: 0x79E82E8
	|-UIStatedAvatar.CallbackOnce<object>
	|
	|-RVA: 0x79E8378 Offset: 0x79E8378 VA: 0x79E8378
	|-UIStatedAvatar.CallbackOnce<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1B8B910 Offset: 0x1B8B910 VA: 0x1B8B910 Slot: 57
	public override void ResetAvatar() { }

	// RVA: 0x1B8BA24 Offset: 0x1B8BA24 VA: 0x1B8BA24
	public void LockAvatarState() { }

	// RVA: 0x1B8BA80 Offset: 0x1B8BA80 VA: 0x1B8BA80
	public void ReleaseAvatarStateLock() { }

	// RVA: 0x1B8BAD8 Offset: 0x1B8BAD8 VA: 0x1B8BAD8
	public bool GetLockState() { }

	[IDTag(1)]
	// RVA: 0x1B85464 Offset: 0x1B85464 VA: 0x1B85464
	public void UpdateState(UIAvatarState s, bool force = false) { }

	// RVA: 0x1B8BCC4 Offset: 0x1B8BCC4 VA: 0x1B8BCC4
	public void ForceUpdateState(UIAvatarState s) { }

	// RVA: 0x1B8BD88 Offset: 0x1B8BD88 VA: 0x1B8BD88
	public void ClearSlotsTextures() { }

	// RVA: 0x1B8C148 Offset: 0x1B8C148 VA: 0x1B8C148
	public void RefreshJerseyNumber(string name, int jerseyNumber, uint clothId, bool isForSharer = false) { }

	// RVA: 0x1B8C524 Offset: 0x1B8C524 VA: 0x1B8C524
	private void RefreshJerseyNumberInUMA(string name, int jerseyNumber, uint clothId) { }

	// RVA: 0x1B8C97C Offset: 0x1B8C97C VA: 0x1B8C97C
	private void ReleaseJerseyNumberIfNotApplied() { }

	// RVA: 0x1B8CB34 Offset: 0x1B8CB34 VA: 0x1B8CB34
	public void SetJerseyNumberTexture(RenderTexture texture, uint clothId, bool cache = false, bool isForSharer = false) { }

	// RVA: 0x1B8CF44 Offset: 0x1B8CF44 VA: 0x1B8CF44
	public void ClearJerseyNumber() { }

	[SkipRename]
	// RVA: 0x1B8D160 Offset: 0x1B8D160 VA: 0x1B8D160
	public void PlayAnimOneShotEvt(string animationResID) { }

	[IDTag(1)]
	// RVA: 0x1B8D328 Offset: 0x1B8D328 VA: 0x1B8D328
	public static void UpdateClothes(uint wId, List<uint> cs, ulong accountID, AvatarCustomData avatarCustomData) { }

	[IDTag(0)]
	// RVA: 0x1B8D3B4 Offset: 0x1B8D3B4 VA: 0x1B8D3B4
	public static void UpdateClothes(AvatarWardrobeData wData, List<uint> cs, ulong accountID, AvatarCustomData avatarCustomData) { }

	[IDTag(2)]
	// RVA: 0x1B8D744 Offset: 0x1B8D744 VA: 0x1B8D744
	public static void UpdateClothes(AvatarWardrobeData wData, UIAvatarState cs, bool removeConflictSlot, bool considerHidingTarget) { }

	// RVA: 0x1B8D9AC Offset: 0x1B8D9AC VA: 0x1B8D9AC
	public static AvatarWardrobeData FindClothesWithAnimOrEffect(IEnumerable<uint> cs) { }

	// RVA: 0x1B8E018 Offset: 0x1B8E018 VA: 0x1B8E018
	public AvatarWardrobeData GetCurrentSlot(string slot) { }

	// RVA: 0x1B8BB30 Offset: 0x1B8BB30 VA: 0x1B8BB30
	protected void CheckAndUpdateState(UIStatedAvatar.InternalState dst, UIAvatarState src, bool isForce = false) { }

	// RVA: 0x1B8EAA0 Offset: 0x1B8EAA0 VA: 0x1B8EAA0
	private bool IsForceChangeRace() { }

	// RVA: 0x1B85E30 Offset: 0x1B85E30 VA: 0x1B85E30
	protected void UpdateSpotLightAndFootHalo() { }

	[IDTag(0)]
	// RVA: 0x1B8EBCC Offset: 0x1B8EBCC VA: 0x1B8EBCC
	protected void UpdateState(UIStatedAvatar.InternalState dst, bool faceDirty, bool colorDirty, bool clothesDirty, bool bagDirty, bool avatarAnimDirty, out bool hidingSet, out string hidingSlot, bool forceUpdate = false) { }

	// RVA: 0x1B90E70 Offset: 0x1B90E70 VA: 0x1B90E70
	private void AddDefaultClothesIfNeeded(CSSharedAvatarData aData, uint avatarId, bool faceDirty, bool hasHair, bool hasFace, bool hasHeadAdditive, bool hasChest, bool hasLegs, bool hasFeet, bool hasSet, bool isforce = false, bool forceDefault = false, bool forceDefaultSetNotReady = false) { }

	// RVA: 0x1B8E0DC Offset: 0x1B8E0DC VA: 0x1B8E0DC
	private void CheckAndUpdateFaceClothes(UIStatedAvatar.InternalState dst, UIAvatarState src, ref bool faceDirty, ref bool colorDirty, ref bool clothesDirty, ref bool bagDirty, ref bool animDirty, bool isForce = false) { }

	// RVA: 0x1B9134C Offset: 0x1B9134C VA: 0x1B9134C
	private bool CheckClothesCustomData(uint cloth, UIAvatarState src, UIStatedAvatar.InternalState dst) { }

	[IDTag(2)]
	// RVA: 0x1B915EC Offset: 0x1B915EC VA: 0x1B915EC
	private bool CheckAndUpdateField(ref bool dst, bool src) { }

	[IDTag(0)]
	// RVA: 0x1B91684 Offset: 0x1B91684 VA: 0x1B91684
	private bool CheckAndUpdateField(ref uint dst, uint src) { }

	[IDTag(1)]
	// RVA: 0x1B914D8 Offset: 0x1B914D8 VA: 0x1B914D8
	private bool CheckAndUpdateField(ref uint dst, UIAvatarStateTriggerValue<uint> src) { }

	// RVA: 0x1B90BE0 Offset: 0x1B90BE0 VA: 0x1B90BE0
	private int OriginalClothesAbNotReadyCount(uint avatarId, bool hasSet, bool hasHair, bool hasFace, bool hasHeadAdditive, bool hasChest, bool hasLegs, bool hasFeet) { }

	// RVA: 0x1B905BC Offset: 0x1B905BC VA: 0x1B905BC
	public void UpdateLobbyFootHalo() { }

	// RVA: 0x1B8B088 Offset: 0x1B8B088 VA: 0x1B8B088
	public void ClearFootHalo() { }

	// RVA: 0x1B9171C Offset: 0x1B9171C VA: 0x1B9171C Slot: 62
	public override void UpdateSpotlight() { }

	// RVA: 0x1B91E68 Offset: 0x1B91E68 VA: 0x1B91E68
	private bool _CheckSpotLightOrder(ref int curOrder, byte checkType) { }

	// RVA: 0x1B8B18C Offset: 0x1B8B18C VA: 0x1B8B18C
	public void ClearSpotlight() { }

	// RVA: 0x1B91FAC Offset: 0x1B91FAC VA: 0x1B91FAC Slot: 63
	public override void SetSpotLightVisible(bool isVisible) { }

	// RVA: 0x1B921A8 Offset: 0x1B921A8 VA: 0x1B921A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B924C8 Offset: 0x1B924C8 VA: 0x1B924C8
	private void <_ShowLobbyEffectInterval>b__66_0() { }

	[CompilerGenerated]
	// RVA: 0x1B92564 Offset: 0x1B92564 VA: 0x1B92564
	private void <_HideLobbyEffectInterval>b__67_0() { }

	// RVA: 0x1B92600 Offset: 0x1B92600 VA: 0x1B92600
	public void <>iFixBaseProxy_InitAvatar(bool P0, bool P1, int P2, FrontEndPreviewComponent P3, bool P4) { }

	// RVA: 0x1B92608 Offset: 0x1B92608 VA: 0x1B92608
	public void <>iFixBaseProxy_CharacterUpdateCallBack(UMAData P0) { }

	// RVA: 0x1B92610 Offset: 0x1B92610 VA: 0x1B92610
	public void <>iFixBaseProxy_CharacterCreatedCallback(UMAData P0) { }

	// RVA: 0x1B92614 Offset: 0x1B92614 VA: 0x1B92614
	public void <>iFixBaseProxy_OnInitAvatarAfterBuild(bool P0) { }

	// RVA: 0x1B92670 Offset: 0x1B92670 VA: 0x1B92670
	public void <>iFixBaseProxy_UpdateAnimator(CSSharedAvatarData P0, bool P1) { }

	// RVA: 0x1B92678 Offset: 0x1B92678 VA: 0x1B92678
	public void <>iFixBaseProxy_ResetAvatar() { }

	// RVA: 0x1B92680 Offset: 0x1B92680 VA: 0x1B92680
	public void <>iFixBaseProxy_UpdateSpotlight() { }

	// RVA: 0x1B92688 Offset: 0x1B92688 VA: 0x1B92688
	public void <>iFixBaseProxy_SetSpotLightVisible(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class InternalState : UIAvatarStateBase // TypeDefIndex: 15981
{

	// Fields
	public bool CurrentStateDirty; // 0x81
	public uint LastSelectClothes; // 0x84
	public bool LastPlayClothesChangeAnim; // 0x88
	public bool LastPlayClothesIdleAnim; // 0x89
	public Dictionary<string, AvatarWardrobeData> SlotClothes; // 0x90

	// Methods

	// RVA: 0x1B92690 Offset: 0x1B92690 VA: 0x1B92690
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 15982
{

	// Fields
	public EffectObject e; // 0x10

	// Methods

	// RVA: 0x1B9271C Offset: 0x1B9271C VA: 0x1B9271C
	public void .ctor() { }

	// RVA: 0x1B92724 Offset: 0x1B92724 VA: 0x1B92724
	internal bool <PlayLobbyAnimEffect>b__0(EffectObject x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewAvatarCreator : FrontEndPreviewBaseCreator // TypeDefIndex: 24132
{

	// Fields
	protected UIMaleAvatar m_PreviewCachedAvatar; // 0xA8
	protected UIMaleAvatar m_PreviewAvatar; // 0xB0
	protected UIMaleAvatar m_PreviewAvatar2P; // 0xB8
	protected UIMaleAvatar m_PreviewSpecialAvatar; // 0xC0
	protected FrontEndPreviewAvatarParams m_PreviewAvatarParams; // 0xC8
	[CompilerGenerated]
	private uint <CurrentAvatarID>k__BackingField; // 0xD0
	[CompilerGenerated]
	private uint <CurrentSelectedClothID>k__BackingField; // 0xD4
	public const float PLAY_ACTION_IDLE_DELTA_TIME = 4;
	private const uint HALLOWEEN26_FLYMOVE_ITEM_ID = 272488268;
	private UIMaleAvatar m_MultiFlightMovePreviewDriverAvatar; // 0xD8
	private bool m_GachaEmoteOverrideApplied; // 0xE0

	// Properties
	public UIMaleAvatar PreviewCachedAvatar { get; }
	public UIMaleAvatar PreviewAvatar { get; }
	public UIMaleAvatar PreviewAvatar2P { get; }
	public UIMaleAvatar PreviewSpecialAvatar { get; }
	public uint CurrentAvatarID { get; set; }
	public uint CurrentSelectedClothID { get; set; }

	// Methods

	// RVA: 0x4287C60 Offset: 0x4287C60 VA: 0x4287C60
	public UIMaleAvatar get_PreviewCachedAvatar() { }

	// RVA: 0x4287CB8 Offset: 0x4287CB8 VA: 0x4287CB8
	public UIMaleAvatar get_PreviewAvatar() { }

	// RVA: 0x4287D10 Offset: 0x4287D10 VA: 0x4287D10
	public UIMaleAvatar get_PreviewAvatar2P() { }

	// RVA: 0x4287D68 Offset: 0x4287D68 VA: 0x4287D68
	public UIMaleAvatar get_PreviewSpecialAvatar() { }

	[CompilerGenerated]
	// RVA: 0x4287DC8 Offset: 0x4287DC8 VA: 0x4287DC8
	public uint get_CurrentAvatarID() { }

	[CompilerGenerated]
	// RVA: 0x4287DD0 Offset: 0x4287DD0 VA: 0x4287DD0
	private void set_CurrentAvatarID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4287DD8 Offset: 0x4287DD8 VA: 0x4287DD8
	public uint get_CurrentSelectedClothID() { }

	[CompilerGenerated]
	// RVA: 0x4287DE0 Offset: 0x4287DE0 VA: 0x4287DE0
	private void set_CurrentSelectedClothID(uint value) { }

	// RVA: 0x4287DE8 Offset: 0x4287DE8 VA: 0x4287DE8 Slot: 4
	public override void Init(FrontEndPreviewComponent comp, UIBaseController parentCtrl, FrontEndPreviewContentCreator creator, GameObject groundShadow) { }

	// RVA: 0x4288288 Offset: 0x4288288 VA: 0x4288288 Slot: 6
	public override void OnTempHidePreview() { }

	// RVA: 0x4288B98 Offset: 0x4288B98 VA: 0x4288B98 Slot: 7
	public override void OnClosePreview() { }

	// RVA: 0x42892F8 Offset: 0x42892F8 VA: 0x42892F8 Slot: 8
	protected override FrontEndPreviewComponent.Cameratype GetPreviewCameratype() { }

	// RVA: 0x42890D8 Offset: 0x42890D8 VA: 0x42890D8
	public void ClearCache(bool clearPreviewCachedAvatar = false, bool clearPreviewAvatar = true) { }

	// RVA: 0x428997C Offset: 0x428997C VA: 0x428997C
	public void ClearPreview3DItem() { }

	// RVA: 0x4289358 Offset: 0x4289358 VA: 0x4289358
	private void ClearPreviewCachedAvatar() { }

	// RVA: 0x42894BC Offset: 0x42894BC VA: 0x42894BC
	public void ClearPreviewAvatar() { }

	// RVA: 0x42895C0 Offset: 0x42895C0 VA: 0x42895C0
	public void ClearSpecialAvatar() { }

	// RVA: 0x4289724 Offset: 0x4289724 VA: 0x4289724
	private void ResetAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x42899E0 Offset: 0x42899E0 VA: 0x42899E0
	public void ResetPreviewCachedAvatarDir() { }

	// RVA: 0x4289894 Offset: 0x4289894 VA: 0x4289894
	private void HideAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x4289A8C Offset: 0x4289A8C VA: 0x4289A8C
	public void SkipSpecialAnim() { }

	// RVA: 0x4289DB4 Offset: 0x4289DB4 VA: 0x4289DB4
	public void ShowAvatarByClothList(uint avatarID, List<uint> clothList, FrontEndPreviewComponent.AvatarType type = 0, bool playanim = true, uint weaponID = 0, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x428BA1C Offset: 0x428BA1C VA: 0x428BA1C
	public void ShowWeaponSkinWithAvatar(List<uint> idlist, uint weaponSkinid) { }

	// RVA: 0x428C7C0 Offset: 0x428C7C0 VA: 0x428C7C0
	public void ShowPreviewAvatarWithCar(List<uint> idlist, GameObject carGo) { }

	// RVA: 0x428CE14 Offset: 0x428CE14 VA: 0x428CE14
	private void ModifyAvatarTransToFitCar(UIMaleAvatar avatar, GameObject carGo) { }

	// RVA: 0x428D05C Offset: 0x428D05C VA: 0x428D05C
	public void SetDoubleCharcterRootScaleAndSkinVisble(uint avatarIndex) { }

	// RVA: 0x428D254 Offset: 0x428D254 VA: 0x428D254
	public void ShowAvatarWithItem(uint id, CSSharedItemData itemData, ECollectionLevel level = 3, bool needAddLobbyCloth = false) { }

	// RVA: 0x428E3D8 Offset: 0x428E3D8 VA: 0x428E3D8
	public void ShowTransformerWithAnimAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool loop = true, int animIndex = 0, bool isAutoPlayAfterSingleAnim = false) { }

	// RVA: 0x428E220 Offset: 0x428E220 VA: 0x428E220
	public void ShowGroupAnimWithAnimAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true, bool forceNotPlayIdleAlternate = false, bool showMvpAnim = false) { }

	// RVA: 0x428DCCC Offset: 0x428DCCC VA: 0x428DCCC
	public void ShowEmoteWithAnimAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true, bool showEmoteCameraAnim = false) { }

	// RVA: 0x428F82C Offset: 0x428F82C VA: 0x428F82C
	private void ApplyGachaEmoteCameraOverride(uint emoteId) { }

	// RVA: 0x428DFA0 Offset: 0x428DFA0 VA: 0x428DFA0
	public void ShowSuperEmoteWithAnimAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x428F084 Offset: 0x428F084 VA: 0x428F084
	public void ShowFinishMoveWithAnimAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x428F930 Offset: 0x428F930 VA: 0x428F930
	private void RefreshCameraShow(bool show) { }

	// RVA: 0x428EA2C Offset: 0x428EA2C VA: 0x428EA2C
	public void ShowMotionWithAnimAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true, bool playIdleAlternate = true) { }

	// RVA: 0x428FA20 Offset: 0x428FA20 VA: 0x428FA20
	public void ShowEmotionAnimationWithAnimAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x428FC18 Offset: 0x428FC18 VA: 0x428FC18
	public void ShowParachuteAnimWithAnimAvatar(ResourceID[] resid, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true, bool playIdleAlternate = true) { }

	// RVA: 0x428FEC4 Offset: 0x428FEC4 VA: 0x428FEC4
	public void ShowFootHaloAnimWithAnimAvatar(ResourceID[] resid, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true, bool playIdleAlternate = true) { }

	// RVA: 0x428ED98 Offset: 0x428ED98 VA: 0x428ED98
	public void ShowSkillEffectWithAnimAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x428F304 Offset: 0x428F304 VA: 0x428F304
	public void ShowFlyMoveWithAnimAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x428891C Offset: 0x428891C VA: 0x428891C
	private void ClearMultiFlightMovePreview() { }

	// RVA: 0x4290170 Offset: 0x4290170 VA: 0x4290170
	private bool ShouldDisableMultiFlightMovePreviewInput() { }

	// RVA: 0x428F608 Offset: 0x428F608 VA: 0x428F608
	private void ShowAnimAvatar() { }

	// RVA: 0x42901EC Offset: 0x42901EC VA: 0x42901EC
	public void ShowAvatarWithLobbyClothes(FrontEndPreviewComponent.AvatarType type = 2) { }

	// RVA: 0x428D76C Offset: 0x428D76C VA: 0x428D76C
	private void ShowWeaponSkinWithAnimAvatar(uint weaponSkinID) { }

	// RVA: 0x428D8B4 Offset: 0x428D8B4 VA: 0x428D8B4
	private void ShowFinalShotWithAnimAvatar(uint finalShotID) { }

	// RVA: 0x428C258 Offset: 0x428C258 VA: 0x428C258
	private void SetWeaponSkinToAvatar(UIMaleAvatar targetavatar, uint weaponSkinID) { }

	// RVA: 0x4290820 Offset: 0x4290820 VA: 0x4290820
	private void FistAnimCallBack(UIMaleAvatar targetavatar, WeaponSkinData lData, LEIDHOPHNBO cData) { }

	// RVA: 0x428B964 Offset: 0x428B964 VA: 0x428B964
	public bool CheckIsDualWield(uint weaponid) { }

	// RVA: 0x428B52C Offset: 0x428B52C VA: 0x428B52C
	private void RefreshRuntimeAnimatorCtrl(UIMaleAvatar avatar) { }

	// RVA: 0x428B294 Offset: 0x428B294 VA: 0x428B294
	private void CreatePreviewAvatarWithCache(uint avatarID, List<uint> clothList, bool playanim, uint clothEffectItemID, HashSet<uint> unLockClothEffectItemIds, bool needAddLobbyCloth, uint selectedCloth, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountId = 0) { }

	// RVA: 0x428AFFC Offset: 0x428AFFC VA: 0x428AFFC
	private void CreatePreviewAvatarWithNoCache(uint avatarID, List<uint> clothList, bool playAnimation, uint clothEffectItemID, HashSet<uint> unLockClothEffectItemIds, bool needAddLobbyCloth, uint selectedCloth, PreviewBackpackParams backpackParams, Nullable<uint> skinColor) { }

	// RVA: 0x428B68C Offset: 0x428B68C VA: 0x428B68C
	private void CreatePreviewSpecialAvatar(uint avatarID, List<uint> clothList, bool playAnimation, uint clothEffectItemID, HashSet<uint> unLockClothEffectItemIds, bool needAddLobbyCloth, uint selectedCloth, PreviewBackpackParams backpackParams, Nullable<uint> skinColor) { }

	// RVA: 0x428CA4C Offset: 0x428CA4C VA: 0x428CA4C
	private UIMaleAvatar CreateAvatar(List<uint> idlist, Vector3 scale, Vector3 pos, bool playSpecial, bool changanim = true, int doubleAnimid = 0, string resSpecial = "", string resIdle = "", bool uselight = true, uint avatarIndex = 1, bool playIdleAlternative = false, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, Vector3 roation, bool needAddLobbyCloth = false, uint selectedCloth = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x428AE5C Offset: 0x428AE5C VA: 0x428AE5C
	private void PreviewClothes(uint avatarId, List<uint> clothIDList, uint selectedClothID, UIMaleAvatar avatarmodel, bool playanim, uint clothEffectItemID, HashSet<uint> unlockClothEffectItemIDList, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, PreviewBackpackParams backpackParams, Nullable<uint> skinColor) { }

	// RVA: 0x428E5E4 Offset: 0x428E5E4 VA: 0x428E5E4
	public void ShowBackPackWithAvatar(uint backPackID, ECollectionLevel level = 3) { }

	// RVA: 0x4290A18 Offset: 0x4290A18 VA: 0x4290A18
	private void CreateAvatarWithBackPack(List<uint> idlist, uint backPackID, ECollectionLevel level) { }

	// RVA: 0x4290CE4 Offset: 0x4290CE4 VA: 0x4290CE4
	private void ProcessAvatarWithBackpack(ref UIMaleAvatar avatar) { }

	// RVA: 0x4290E84 Offset: 0x4290E84 VA: 0x4290E84
	public void CreatePreviewDoubleAvatarAnim(FullScreenAnimParams animParams) { }

	// RVA: 0x4291AB0 Offset: 0x4291AB0 VA: 0x4291AB0
	public void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, bool needCheckClothEffectUnlock) { }

	// RVA: 0x4292190 Offset: 0x4292190 VA: 0x4292190
	public void PlayPreviewDoubleAvatarAnim() { }

	// RVA: 0x4291EE4 Offset: 0x4291EE4 VA: 0x4291EE4
	private UIMaleAvatar CreatePreview2PAvatar(List<uint> idlist, Vector3 scale, Vector3 pos, Vector3 quater, int doubleAnimid, string specialAnimid, string idleAnimid, bool uselight, uint avatarIndex, HashSet<uint> unlockEffectItemIds) { }

	// RVA: 0x42902D0 Offset: 0x42902D0 VA: 0x42902D0
	public List<uint> GetLobbyClothesList() { }

	// RVA: 0x428C0FC Offset: 0x428C0FC VA: 0x428C0FC
	public UIMaleAvatar GetCreatedAvatar() { }

	// RVA: 0x4292358 Offset: 0x4292358 VA: 0x4292358
	public void SetAllPreviewAvatarSpecialIdle() { }

	// RVA: 0x429249C Offset: 0x429249C VA: 0x429249C
	public void StopAvatarAnim(bool resetOverrideIdleAnim = true, bool stopForZoomIn = false) { }

	// RVA: 0x4292600 Offset: 0x4292600 VA: 0x4292600
	public void SetPreviewAvatarLightVisble(bool flag) { }

	// RVA: 0x42928A8 Offset: 0x42928A8 VA: 0x42928A8 Slot: 9
	public override void OnSwitchCamera(FrontEndPreviewComponent.Cameratype type) { }

	// RVA: 0x42929D4 Offset: 0x42929D4 VA: 0x42929D4
	public void CacheAvatarAnimtorSwitch(bool enabled) { }

	// RVA: 0x4288A78 Offset: 0x4288A78 VA: 0x4288A78
	private void ResetCameraRotation() { }

	// RVA: 0x4292B0C Offset: 0x4292B0C VA: 0x4292B0C
	public float GetBoostCameraPosX(Vector3 cameraStartPos, bool isBelow = false) { }

	// RVA: 0x4292D88 Offset: 0x4292D88 VA: 0x4292D88 Slot: 11
	protected override void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY, bool calcaulateCenterPriviewAnchorPoint = true, float offsetX = 0) { }

	// RVA: 0x4293374 Offset: 0x4293374 VA: 0x4293374
	public void AutoModifyModelOnPreviewBorderChange() { }

	// RVA: 0x4293480 Offset: 0x4293480 VA: 0x4293480
	private void ForceAutoModifyAvatarPosOnPreviewBorderChange() { }

	[IDTag(0)]
	// RVA: 0x4293780 Offset: 0x4293780 VA: 0x4293780
	public void ForceAutoModifyDoubleAvatarPos() { }

	[IDTag(1)]
	// RVA: 0x4293924 Offset: 0x4293924 VA: 0x4293924
	public void ForceAutoModifyDoubleAvatarPos(Vector3 left, Vector3 right) { }

	// RVA: 0x4293B04 Offset: 0x4293B04 VA: 0x4293B04
	protected void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, float scaley, Vector3 pos) { }

	// RVA: 0x428AB84 Offset: 0x428AB84 VA: 0x428AB84
	private void RefreshSpecialBgEffect(List<uint> clothesId) { }

	// RVA: 0x4293E74 Offset: 0x4293E74 VA: 0x4293E74
	public void .ctor() { }

	// RVA: 0x4293E7C Offset: 0x4293E7C VA: 0x4293E7C
	public void <>iFixBaseProxy_Init(FrontEndPreviewComponent P0, UIBaseController P1, FrontEndPreviewContentCreator P2, GameObject P3) { }

	// RVA: 0x4293E84 Offset: 0x4293E84 VA: 0x4293E84
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x4293E8C Offset: 0x4293E8C VA: 0x4293E8C
	public void <>iFixBaseProxy_OnClosePreview() { }

	// RVA: 0x4293E94 Offset: 0x4293E94 VA: 0x4293E94
	public FrontEndPreviewComponent.Cameratype <>iFixBaseProxy_GetPreviewCameratype() { }

	// RVA: 0x4293E9C Offset: 0x4293E9C VA: 0x4293E9C
	public void <>iFixBaseProxy_OnSwitchCamera(FrontEndPreviewComponent.Cameratype P0) { }

	// RVA: 0x4293EA4 Offset: 0x4293EA4 VA: 0x4293EA4
	public void <>iFixBaseProxy_AutoShift3DPreview(ref GameObject P0, float P1, float P2, bool P3, bool P4, float P5) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 24131
{

	// Fields
	public FrontEndPreviewAvatarCreator <>4__this; // 0x10
	public UIMaleAvatar targetavatar; // 0x18
	public WeaponSkinData lData; // 0x20
	public LEIDHOPHNBO cData; // 0x28

	// Methods

	// RVA: 0x42AE31C Offset: 0x42AE31C VA: 0x42AE31C
	public void .ctor() { }

	// RVA: 0x42AE324 Offset: 0x42AE324 VA: 0x42AE324
	internal void <SetWeaponSkinToAvatar>b__0() { }
}

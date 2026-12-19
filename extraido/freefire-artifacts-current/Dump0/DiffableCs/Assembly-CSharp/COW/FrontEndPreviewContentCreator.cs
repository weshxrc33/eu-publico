// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewContentCreator // TypeDefIndex: 24175
{

	// Fields
	protected UIBaseController m_ParentController; // 0x10
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x18
	private FrontEndPreviewAvatarCreator m_AvatarCreator; // 0x20
	private FrontEndPreviewItemCreator m_ItemCreator; // 0x28
	protected GameObject m_GroundShadow; // 0x30
	protected FrontEndPreviewConfigData m_FrontEndPreviewConfigData; // 0x38
	protected FrontEndPreviewUIConfigData m_FrontEndPreviewUIConfigData; // 0x40
	protected static FrontEndPreviewConfig m_Preconfig; // 0x0
	protected FrontEndPreviewAvatarParams m_PreviewAvatarParams; // 0x48
	protected FrontEndPreviewComponent.Cameratype m_CurrentCameraType; // 0x50
	[CompilerGenerated]
	private Camera <BgCamera>k__BackingField; // 0x58

	// Properties
	public FrontEndPreviewComponent.Cameratype CurrentCameraType { get; }
	public Camera MixCamera { get; }
	public GameObject MixCameraGo { get; }
	public Camera ItemCamera { get; }
	public GameObject ItemCameraGo { get; }
	public Camera BgCamera { get; set; }
	public GameObject Preview3DItem { get; }
	public UIFrontEndPreview2DItemController Preview2DController { get; }
	public UIPetAvatar PetAvatar { get; }
	public GameObject PreviewCG { get; }
	public Quaternion WeaponOriginQuatertion { get; }
	public UIMaleAvatar PreviewCachedAvatar { get; }
	public UIMaleAvatar PreviewAvatar { get; }
	public UIMaleAvatar PreviewAvatar2P { get; }
	public GameObject GroundShadow { get; }

	// Methods

	// RVA: 0x42B9BEC Offset: 0x42B9BEC VA: 0x42B9BEC
	public FrontEndPreviewComponent.Cameratype get_CurrentCameraType() { }

	// RVA: 0x42B481C Offset: 0x42B481C VA: 0x42B481C
	public Camera get_MixCamera() { }

	// RVA: 0x42B9C44 Offset: 0x42B9C44 VA: 0x42B9C44
	public GameObject get_MixCameraGo() { }

	// RVA: 0x42B9CD4 Offset: 0x42B9CD4 VA: 0x42B9CD4
	public Camera get_ItemCamera() { }

	// RVA: 0x42B9D64 Offset: 0x42B9D64 VA: 0x42B9D64
	public GameObject get_ItemCameraGo() { }

	[CompilerGenerated]
	// RVA: 0x42B9DF4 Offset: 0x42B9DF4 VA: 0x42B9DF4
	public Camera get_BgCamera() { }

	[CompilerGenerated]
	// RVA: 0x42B9DFC Offset: 0x42B9DFC VA: 0x42B9DFC
	private void set_BgCamera(Camera value) { }

	// RVA: 0x42B9E04 Offset: 0x42B9E04 VA: 0x42B9E04
	public GameObject get_Preview3DItem() { }

	// RVA: 0x42B9E94 Offset: 0x42B9E94 VA: 0x42B9E94
	public UIFrontEndPreview2DItemController get_Preview2DController() { }

	// RVA: 0x42B9F94 Offset: 0x42B9F94 VA: 0x42B9F94
	public UIPetAvatar get_PetAvatar() { }

	// RVA: 0x42B4BF4 Offset: 0x42B4BF4 VA: 0x42B4BF4
	public GameObject get_PreviewCG() { }

	// RVA: 0x42BA0EC Offset: 0x42BA0EC VA: 0x42BA0EC
	public Quaternion get_WeaponOriginQuatertion() { }

	// RVA: 0x42BA178 Offset: 0x42BA178 VA: 0x42BA178
	public UIMaleAvatar get_PreviewCachedAvatar() { }

	// RVA: 0x42B4E90 Offset: 0x42B4E90 VA: 0x42B4E90
	public UIMaleAvatar get_PreviewAvatar() { }

	// RVA: 0x42B4EFC Offset: 0x42B4EFC VA: 0x42B4EFC
	public UIMaleAvatar get_PreviewAvatar2P() { }

	// RVA: 0x42BA1EC Offset: 0x42BA1EC VA: 0x42BA1EC
	public GameObject get_GroundShadow() { }

	// RVA: 0x42BA244 Offset: 0x42BA244 VA: 0x42BA244
	public void Init(FrontEndPreviewComponent comp, UIBaseController parentCtrl) { }

	// RVA: 0x42BAA1C Offset: 0x42BAA1C VA: 0x42BAA1C
	public void SetPreviewMoveBg(UITexture tex) { }

	// RVA: 0x42BABE8 Offset: 0x42BABE8 VA: 0x42BABE8
	public void SetPreviewBorder(UIWidget border) { }

	// RVA: 0x42BACD4 Offset: 0x42BACD4 VA: 0x42BACD4
	public void SetModelPos(float x, float y) { }

	// RVA: 0x42BAD68 Offset: 0x42BAD68 VA: 0x42BAD68
	public void SetExamplePreviewModelPosX(float x) { }

	// RVA: 0x42BAE90 Offset: 0x42BAE90 VA: 0x42BAE90
	public void ResetExamplePreviewState() { }

	// RVA: 0x42BAE18 Offset: 0x42BAE18 VA: 0x42BAE18
	public void SetItemCreatorExamplePreviewModelPosX(float x) { }

	// RVA: 0x42BAF0C Offset: 0x42BAF0C VA: 0x42BAF0C
	public void SetDefaultPetSkin(uint petID, uint skinID) { }

	// RVA: 0x42BB040 Offset: 0x42BB040 VA: 0x42BB040
	public void OnTempHidePreview() { }

	// RVA: 0x42BB258 Offset: 0x42BB258 VA: 0x42BB258
	public void OnClosePreview() { }

	// RVA: 0x42BB3A4 Offset: 0x42BB3A4 VA: 0x42BB3A4
	public void ClearCache(bool closeCG = false, bool clearPreviewCachedAvatar = false, bool clearPreviewAvatar = true) { }

	// RVA: 0x42BB85C Offset: 0x42BB85C VA: 0x42BB85C
	public void ClearItemOnly(bool closeCG = false) { }

	// RVA: 0x42BB8C4 Offset: 0x42BB8C4 VA: 0x42BB8C4
	public void Clear3DModel() { }

	// RVA: 0x42BB930 Offset: 0x42BB930 VA: 0x42BB930
	public void ClearResourceRefCache() { }

	// RVA: 0x42BB738 Offset: 0x42BB738 VA: 0x42BB738
	public void SwitchCamera(FrontEndPreviewComponent.Cameratype camType) { }

	// RVA: 0x42BBA34 Offset: 0x42BBA34 VA: 0x42BBA34
	public void ResetAllCamera() { }

	// RVA: 0x42BBCCC Offset: 0x42BBCCC VA: 0x42BBCCC
	public void ResetCameraForCameraChangeHelper() { }

	// RVA: 0x42BC0A8 Offset: 0x42BC0A8 VA: 0x42BC0A8
	public void ForceSetCameraType(FrontEndPreviewComponent.Cameratype camType) { }

	// RVA: 0x42BC110 Offset: 0x42BC110 VA: 0x42BC110
	public void CloseAllCamera() { }

	// RVA: 0x42BC1A4 Offset: 0x42BC1A4 VA: 0x42BC1A4
	public void CloseMixCamera() { }

	// RVA: 0x42BC21C Offset: 0x42BC21C VA: 0x42BC21C
	public void FocusItemCameraBg() { }

	// RVA: 0x42BC368 Offset: 0x42BC368 VA: 0x42BC368
	public void ReStoreMixcamera() { }

	// RVA: 0x42BC4CC Offset: 0x42BC4CC VA: 0x42BC4CC
	public void ShowAvatar(uint avatarID, List<uint> clothList, FrontEndPreviewComponent.AvatarType type = 0, bool playanim = true, uint weaponID = 0, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x42BC74C Offset: 0x42BC74C VA: 0x42BC74C
	public void ShowAvatarTransform(uint TransformDataID, int animIndex, bool needShowAnimAvatar = true, bool isAutoPlayAfterSingleAnim = false) { }

	// RVA: 0x42BC894 Offset: 0x42BC894 VA: 0x42BC894
	public void ShowBackPackWithAvatar(uint backpackID, ECollectionLevel level = 3) { }

	// RVA: 0x42BC938 Offset: 0x42BC938 VA: 0x42BC938
	public void ShowWeaponSkinWithAvatar(List<uint> idList, uint weaponSkinID) { }

	// RVA: 0x42BCA5C Offset: 0x42BCA5C VA: 0x42BCA5C
	public void CacheAvatarAnimtorSwitch(bool enable) { }

	// RVA: 0x42BCAC8 Offset: 0x42BCAC8 VA: 0x42BCAC8
	public void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, bool needCheckClothEffectUnlock) { }

	// RVA: 0x42BCDA8 Offset: 0x42BCDA8 VA: 0x42BCDA8
	public void CreatePreviewDoubleAvatarAnim(FullScreenAnimParams animParams, bool clearPool = true) { }

	// RVA: 0x42BCF80 Offset: 0x42BCF80 VA: 0x42BCF80
	public void PlayPreviewDoubleAvatarAnim() { }

	// RVA: 0x42BCFE0 Offset: 0x42BCFE0 VA: 0x42BCFE0
	public void StopAvatarAnim(bool resetOverrideIdleAnim = true, bool stopForZoomIn = false) { }

	// RVA: 0x42BD148 Offset: 0x42BD148 VA: 0x42BD148
	public void SetDoubleCharcterRootScaleAndSkinVisble(uint avatarIndex) { }

	// RVA: 0x42BD1B4 Offset: 0x42BD1B4 VA: 0x42BD1B4
	public void SetPreviewAvatarLightVisble(bool flag) { }

	// RVA: 0x42BD228 Offset: 0x42BD228 VA: 0x42BD228
	public UIMaleAvatar GetCreatedAvatar() { }

	// RVA: 0x42BD288 Offset: 0x42BD288 VA: 0x42BD288
	public void ShowBoostAvatar(BoostState state, ShowBoostAvatarParams showBoostAvatarParams, bool isBelow = false) { }

	// RVA: 0x42BD794 Offset: 0x42BD794 VA: 0x42BD794
	public void Show3DHairStyleModel(uint avatarId, uint hairID) { }

	// RVA: 0x42BD9C4 Offset: 0x42BD9C4 VA: 0x42BD9C4
	public void ShowEpicClothModel(uint clothID, int level) { }

	// RVA: 0x42BDE84 Offset: 0x42BDE84 VA: 0x42BDE84
	public void ShowEmoteWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true, bool showEmoteCameraAnim = false) { }

	// RVA: 0x42BDF40 Offset: 0x42BDF40 VA: 0x42BDF40
	public void ShowSuperEmoteWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42BDFF0 Offset: 0x42BDFF0 VA: 0x42BDFF0
	public void ShowMotionWitchCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42BE0A0 Offset: 0x42BE0A0 VA: 0x42BE0A0
	public void ShowEmotionAnimationWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true) { }

	// RVA: 0x42BE138 Offset: 0x42BE138 VA: 0x42BE138
	public void ShowParachuteAnimWitchCurrentAvatar(ResourceID[] resid, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42BE1E8 Offset: 0x42BE1E8 VA: 0x42BE1E8
	public void ShowFootHaloAnimWitchCurrentAvatar(ResourceID[] resid, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42BE298 Offset: 0x42BE298 VA: 0x42BE298
	public void ShowSkillEffectWitchCurrentAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x42BE330 Offset: 0x42BE330 VA: 0x42BE330
	public void ShowFlyMoveWithCurrentAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x42BE3C8 Offset: 0x42BE3C8 VA: 0x42BE3C8
	public void ShowGroupAnimWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true, bool forceNotPlayIdleAlternate = false, bool showMvpAnim = false) { }

	// RVA: 0x42BE4AC Offset: 0x42BE4AC VA: 0x42BE4AC
	public void ShowTransformerWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool loop = true, bool isAutoPlayAfterSingleAnim = false) { }

	// RVA: 0x42BE564 Offset: 0x42BE564 VA: 0x42BE564
	public void ShowFinishMoveWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42BE614 Offset: 0x42BE614 VA: 0x42BE614
	public void ShowVechicleSkinWithPreviewAvatar(List<uint> idList, uint carId) { }

	// RVA: 0x42BECA4 Offset: 0x42BECA4 VA: 0x42BECA4
	public void SetPetCreateCallback(Action<GameObject> c) { }

	// RVA: 0x42BEDC4 Offset: 0x42BEDC4 VA: 0x42BEDC4
	public void ShowItems(List<uint> idlist, bool special = false, ECollectionLevel level = 3, bool playClothAnimation = true, bool needResetAvatarDiretion = false, bool playPetLoopIdleSound = false, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, bool needAddLobbyCloth = false, bool needWeaponAutoChange = false, bool needSkipKillNotify = false) { }

	// RVA: 0x42BF8D8 Offset: 0x42BF8D8 VA: 0x42BF8D8
	public void SetShow3DItemCallback(Action callback) { }

	// RVA: 0x42BFA20 Offset: 0x42BFA20 VA: 0x42BFA20
	public void ClearShow3DItemCallback() { }

	// RVA: 0x42BFB2C Offset: 0x42BFB2C VA: 0x42BFB2C
	public void TransferToAvatarCreator(uint id, CSSharedItemData itemData, ECollectionLevel level = 3, bool needAddLobbyCloth = false) { }

	// RVA: 0x42BFBE0 Offset: 0x42BFBE0 VA: 0x42BFBE0
	public void SetTouchAreaEnable(bool enable) { }

	// RVA: 0x42BFC48 Offset: 0x42BFC48 VA: 0x42BFC48
	public void Show2DIcon(uint id, bool needBoost = false) { }

	[IDTag(0)]
	// RVA: 0x42BFE4C Offset: 0x42BFE4C VA: 0x42BFE4C
	public void ShowSpecial2DIcon(BaseItemInfo itemInfo, bool needSetDepth = false) { }

	[IDTag(1)]
	// RVA: 0x42BFFD0 Offset: 0x42BFFD0 VA: 0x42BFFD0
	public void ShowSpecial2DIcon(AwardDesc awardDesc) { }

	// RVA: 0x42C0178 Offset: 0x42C0178 VA: 0x42C0178
	public void ClearPrevie2DItem() { }

	// RVA: 0x42C02B4 Offset: 0x42C02B4 VA: 0x42C02B4
	public void CreatePreviewWeaponSkin(WeaponSkinData skinData, bool need360DegreeRotation, bool needAutoChange = false, bool skipAnim = false, bool forceSync = false) { }

	// RVA: 0x42C1060 Offset: 0x42C1060 VA: 0x42C1060
	public void CreatePreview3dModelInternal(ResourceID resID, FrontEndPreviewComponent.CollectionPreviewType type, bool skipAnim = false, WeaponSkinData skinData, uint weaponID = 0, bool need360DegreeRotation = false) { }

	// RVA: 0x42C13D4 Offset: 0x42C13D4 VA: 0x42C13D4
	public void CreateDoubleWeapon(uint weapon1, uint weapon2, PlayDoubleWeaponParams param1, PlayDoubleWeaponParams param2) { }

	// RVA: 0x42C16E4 Offset: 0x42C16E4 VA: 0x42C16E4
	public void SkipModelAnim(bool needSkipKillNotify = false) { }

	// RVA: 0x42C1750 Offset: 0x42C1750 VA: 0x42C1750
	public void Set3DItemTouchEnable(bool enable) { }

	// RVA: 0x42C18D8 Offset: 0x42C18D8 VA: 0x42C18D8
	public void Show3DVehicleSkin(uint id) { }

	// RVA: 0x42C1954 Offset: 0x42C1954 VA: 0x42C1954
	public void Show3DBackPackModel(uint id, ECollectionLevel level) { }

	// RVA: 0x42C1C0C Offset: 0x42C1C0C VA: 0x42C1C0C
	public void EnablePetRotate(bool enabled) { }

	// RVA: 0x42C1D9C Offset: 0x42C1D9C VA: 0x42C1D9C
	public void SkipSpecialAnim() { }

	// RVA: 0x42C2194 Offset: 0x42C2194 VA: 0x42C2194
	public void SetPreviewCGRatotable(bool enable) { }

	// RVA: 0x42C235C Offset: 0x42C235C VA: 0x42C235C
	public void CreatePreviewStoryCG(ResourceID cgid, uint uitype, bool isHas = false, bool showFuncBtn = true) { }

	// RVA: 0x42C2704 Offset: 0x42C2704 VA: 0x42C2704
	public void CreatePreviewSkinAnim(uint uitype, ResourceID resid) { }

	// RVA: 0x42C2B94 Offset: 0x42C2B94 VA: 0x42C2B94
	public bool GetCurrentCgSkip() { }

	// RVA: 0x42C2D54 Offset: 0x42C2D54 VA: 0x42C2D54
	public void SetCGVisible(bool visible) { }

	// RVA: 0x42C2EA8 Offset: 0x42C2EA8 VA: 0x42C2EA8
	public bool HasCG() { }

	// RVA: 0x42C2FB8 Offset: 0x42C2FB8 VA: 0x42C2FB8
	public void SetCGLightVisible(bool visible) { }

	// RVA: 0x42C3274 Offset: 0x42C3274 VA: 0x42C3274
	public void ReplayCg() { }

	// RVA: 0x42C35B8 Offset: 0x42C35B8 VA: 0x42C35B8
	public void CloseCG() { }

	// RVA: 0x42C3794 Offset: 0x42C3794 VA: 0x42C3794
	public void RrefreshWeaponTimeLine() { }

	// RVA: 0x42C39D8 Offset: 0x42C39D8 VA: 0x42C39D8
	public float GetCurCGTimeStamp() { }

	// RVA: 0x42C3CD8 Offset: 0x42C3CD8 VA: 0x42C3CD8
	public void CGCameraChange() { }

	// RVA: 0x42C3D70 Offset: 0x42C3D70 VA: 0x42C3D70
	public void ShowVideo(PreviewVideoParams videoParasms) { }

	// RVA: 0x42C3F50 Offset: 0x42C3F50 VA: 0x42C3F50
	public bool IsVideoPlaying() { }

	// RVA: 0x42C407C Offset: 0x42C407C VA: 0x42C407C
	public void StopVideo() { }

	// RVA: 0x42BCC68 Offset: 0x42BCC68 VA: 0x42BCC68
	public void SetGroundShadowPos(Vector3 pos) { }

	// RVA: 0x42C41BC Offset: 0x42C41BC VA: 0x42C41BC
	public void SetGroundShadowRoation(Vector3 roation) { }

	// RVA: 0x42C4320 Offset: 0x42C4320 VA: 0x42C4320
	public void SetGroundShadowShow(bool show) { }

	// RVA: 0x42B61E0 Offset: 0x42B61E0 VA: 0x42B61E0 Slot: 4
	protected virtual FrontEndPreviewItemCreator CreateItemCreator() { }

	// RVA: 0x42C4420 Offset: 0x42C4420 VA: 0x42C4420 Slot: 5
	protected virtual FrontEndPreviewAvatarCreator CreateAvatarCreator() { }

	// RVA: 0x42BBB68 Offset: 0x42BBB68 VA: 0x42BBB68
	public PreviewCameraMove GetUI3DCameraMoveComp() { }

	// RVA: 0x42BD6C8 Offset: 0x42BD6C8 VA: 0x42BD6C8
	private void ChangePreviewCameraEnable(PreviewCameraMove mixcameraComp, PreviewCameraMove avatarcameraComp, bool enabled) { }

	[IDTag(0)]
	// RVA: 0x42BEBA8 Offset: 0x42BEBA8 VA: 0x42BEBA8
	public void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool calculateYPos = false, float scaley = 0.5, bool isAvatar = false, bool calcaulateCenterPriviewAnchorPoint = true, float offsetX = 0) { }

	[IDTag(1)]
	// RVA: 0x42C44B4 Offset: 0x42C44B4 VA: 0x42C44B4
	public void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, GameObject boxGo, bool calculateYPos = false, float scaley = 0.5, bool isAvatar = false, bool calcaulateCenterPriviewAnchorPoint = true) { }

	// RVA: 0x42C45B8 Offset: 0x42C45B8 VA: 0x42C45B8
	public void AutoModifyModelOnPreviewBorderChange() { }

	[IDTag(0)]
	// RVA: 0x42C4C08 Offset: 0x42C4C08 VA: 0x42C4C08
	public void ForceAutoModifyDoubleAvatarPos() { }

	[IDTag(1)]
	// RVA: 0x42C4C68 Offset: 0x42C4C68 VA: 0x42C4C68
	public void ForceAutoModifyDoubleAvatarPos(Vector3 left, Vector3 right) { }

	// RVA: 0x42B61D4 Offset: 0x42B61D4 VA: 0x42B61D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24174
{

	// Fields
	public static readonly FrontEndPreviewContentCreator.<>c <>9; // 0x0
	public static ShowBoostAvatarParams.CheckBoostStateDelegate <>9__78_0; // 0x8

	// Methods

	// RVA: 0x42C4D3C Offset: 0x42C4D3C VA: 0x42C4D3C
	private static void .cctor() { }

	// RVA: 0x42C4DA0 Offset: 0x42C4DA0 VA: 0x42C4DA0
	public void .ctor() { }

	// RVA: 0x42C4DA8 Offset: 0x42C4DA8 VA: 0x42C4DA8
	internal BoostState <ShowEpicClothModel>b__78_0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinLobbyMainController : UIPreviewNavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23861
{

	// Fields
	private UIWeaponSkinLobbyMainController.PropertyType m_PropertyType; // 0x14C
	private CollectionDataManager.ECollectionWeaponType m_WeaponTypeInternal; // 0x150
	private uint m_WeaponIdInternal; // 0x154
	private uint m_WeaponIdForKillNotificaton; // 0x158
	private uint m_WeaponSkinIdInternal; // 0x15C
	private uint m_DelayCallShow; // 0x160
	private bool m_IsFirstShowed; // 0x164
	private bool m_IsSightReskinEnabled; // 0x165
	private WeaponSkinBaseInfo m_WeaponSkinDataInternal; // 0x168
	private UIWeaponSkinLobbyMainController.PreviewType m_PreviewType; // 0x170
	private BoxCollider m_WeaponSkinBtnBoxCollider; // 0x178
	private Vector3 m_ToggleButtonCenterPos; // 0x180
	private Vector3 m_WeaponDetailPos1; // 0x18C
	private Vector3 m_WeaponDetailPos2; // 0x198
	private uint m_TargetWeaponSkinId; // 0x1A4
	private const string m_Parenta = "FirstGrid";
	private const string m_Parentb = "SecondGrid";
	private const string m_Parentc = "ThirdGrid";
	private const string m_AutoPlayWeaponSkinAnimOnceEveryday = "AutoPlayWeaponSkinAnimOnceEveryday{0}-{1}";
	private UIModelCollection m_ModelCollection; // 0x1A8
	private UIModelRandomCollection m_ModelRandomCollection; // 0x1B0
	private UIModelInventory m_ModelInventory; // 0x1B8
	private UIModelEvoPass m_ModelEvoPass; // 0x1C0
	private UIModelWeaponSkinCustom m_ModelWeaponSkinCustom; // 0x1C8
	private UIModelWishList m_ModelWishList; // 0x1D0
	private UIModelUser m_ModelUser; // 0x1D8
	private UIModelGoPos m_ModelGoPos; // 0x1E0
	private UIWeaponSkinLobbyMainView m_View; // 0x1E8
	private UIWeaponKillNotificationItemController m_KillNotification; // 0x1F0
	private UIWeaponSkillItemController m_skillItem; // 0x1F8
	private uint m_WeaponScoreOpen; // 0x200
	private GameObject m_ItemCameraGo; // 0x208
	private Camera m_ItemCamera; // 0x210
	private GameObject m_MixCameraGo; // 0x218
	private Camera m_MixCamera; // 0x220
	private GameObject m_ShareCamera; // 0x228
	private ResourceID m_CurrentWeaponResourceId; // 0x230
	private GameObject m_PreviewWeaponObj; // 0x238
	private UIItemInputHandler m_ItemInputHandler; // 0x240
	private const float m_RotateRate = 0.5;
	private GameObject m_PreviewShareWeaponObj; // 0x248
	private uint m_LastClickWpID; // 0x250
	private bool m_HasClickedFirstType; // 0x254
	private Vector3 m_PreviewSavePos; // 0x258
	private Vector3 m_PreviewAvatarSavePos; // 0x264
	private Quaternion m_PreviewSaveRotation; // 0x270
	private Vector3 m_PreviewSaveScale; // 0x280
	private UIFrontEndPreviewWeaponZoomInController m_ZoomInController; // 0x290
	private UIFrontEndPreviewWeaponProgressBarController m_WeaponProgressBarController; // 0x298
	private UIWishListBtnController m_WishListBtnController; // 0x2A0
	private UIWeaponSkinNewbieRecommendEntryController m_WeaponSkinNewbieEntry; // 0x2A8
	private UIMaleAvatar m_PreviewAvatar; // 0x2B0
	private UIWeaponSkinLobbyMainController.SwitchType m_Swithtype; // 0x2B8
	private bool m_HasInit; // 0x2BC
	private bool m_HasRefreshMainSkin; // 0x2BD
	private ItemStateInWishList m_WishListNodeState; // 0x2C0
	private uint m_SkinIdToRefresh; // 0x2C4
	private bool m_SelectDefault; // 0x2C8
	private Quaternion m_StopPos; // 0x2CC
	private bool m_NeedRefreshAllWhenNavigationShow; // 0x2DC
	public Dictionary<uint, bool> m_DictCollctionTypeToTips; // 0x2E0
	public Dictionary<uint, bool> m_DictWeaponIdToTips; // 0x2E8
	public Dictionary<uint, bool> m_DictWeaponSkinIdToTips; // 0x2F0
	private UIWeaponSkinLobbyMainShareController m_ShareCtrl; // 0x2F8
	private UINewDownloadInfoController m_DownloadCtrl; // 0x300
	private UIEvoGunKillCountController m_EvoGunKillCountCtrl; // 0x308
	private string m_ItemDescration; // 0x310
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x318
	private List<UIPrivilegeItemIconController> m_PrivilegeItemIconControllers; // 0x320
	private UIHudInventoryTagController m_PrivilegeWeaponTagController; // 0x328
	private GameObject m_WeaponAudio; // 0x330
	private uint m_DelayHideLabelId; // 0x338
	private uint m_DelayHidePveSkinLabelId; // 0x33C
	private float m_DelayHideLabelTime; // 0x340
	private bool m_IsItemABReady; // 0x344
	private const float PREVIEW_AVATAR_SHARE_OFFSET_X = 0.35;
	private const float PREVIEW_WEAPON_SHARE_OFFSET_X = -0.16;
	private const float EVO_KILL_COUNT_OFFSET_X = 32;
	private const float SHAREBTN_OFFSET_Y = 12;
	private const uint WEAPON_PROPERTY_CHANGE_BUTTON_GOPOS_ID = 9071;
	private UIChangeWeaponSkinStatsController m_ChangeWeaponSkinAppearanceCtrl; // 0x348
	private const int CUSTOM_BG_WIDTH = 1750;
	private const int CUSTOM_BG_HEIGHT = 1070;
	private UIWeaponSkinLobbyMainController.EBgType m_CurBgType; // 0x350
	private uint m_LastWeaponSkinIdForBg; // 0x354
	private UIFrontEndPreviewWeaponPropertyPanelBaseController m_weaponPropertyCtrl; // 0x358
	private bool m_DataReady; // 0x360
	private bool m_NeedRefreshCurSecondTab; // 0x361
	private bool m_NeedRefreshCurThirdTab; // 0x362
	private int m_GuideStep; // 0x364
	private int m_GuideNewBieStep; // 0x368
	private uint m_ClipSoundDelayCall; // 0x36C
	private UIWeaponDetailPopController m_WeaponDetailPopCtrl; // 0x370
	private uint m_DelayShowKillNotify; // 0x378
	private UIHUDFeedbackItemBaseController m_KillNotifyCtrl; // 0x380
	private UIWeaponSkinLobbyMainController.SoundType m_SoundType; // 0x388
	private ResourceID m_PreviewFireMultiSound; // 0x38C
	private CameraChangeHelper m_CameraChangeHelper; // 0x390
	private WeaponSkinBaseInfo m_CacheLastChooseShowWeaponSkinData; // 0x398
	private EWeaponSkinAppearance m_CacheSelectApperance; // 0x3A0
	private uint m_CacheSelectID; // 0x3A4
	private bool m_IsWeaponAnimShowing; // 0x3A8
	private uint m_LastSelectAppearanceSkinId; // 0x3AC
	public static readonly List<Type> InterestedModels; // 0x0
	private const string SHOW_MULTI_GUIDE_KEY = "SHOW_MULTI_GUIDE_KEY";

	// Properties
	private CollectionDataManager.ECollectionWeaponType m_WeaponType { get; set; }
	private uint m_WeaponId { get; set; }
	private uint m_WeaponSkinId { get; set; }
	private WeaponSkinBaseInfo m_WeaponSkinData { get; set; }

	// Methods

	// RVA: 0x413F74C Offset: 0x413F74C VA: 0x413F74C Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x413F7AC Offset: 0x413F7AC VA: 0x413F7AC Slot: 97
	protected override bool NeedUseFrontEndPreviewComponent() { }

	// RVA: 0x413F868 Offset: 0x413F868 VA: 0x413F868 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x413F8D0 Offset: 0x413F8D0 VA: 0x413F8D0 Slot: 101
	public override UIFrontEndPreviewController GetFrontEndPreviewUIController() { }

	// RVA: 0x413F9C4 Offset: 0x413F9C4 VA: 0x413F9C4 Slot: 116
	protected override bool RecoverPreviewNeedSkipAnim() { }

	// RVA: 0x413FA24 Offset: 0x413FA24 VA: 0x413FA24 Slot: 117
	protected override bool RecoverPreviewNeedSkipKillNotify() { }

	// RVA: 0x413FA84 Offset: 0x413FA84 VA: 0x413FA84
	private CollectionDataManager.ECollectionWeaponType get_m_WeaponType() { }

	// RVA: 0x413FAE4 Offset: 0x413FAE4 VA: 0x413FAE4
	private void set_m_WeaponType(CollectionDataManager.ECollectionWeaponType value) { }

	// RVA: 0x413FB4C Offset: 0x413FB4C VA: 0x413FB4C
	private uint get_m_WeaponId() { }

	// RVA: 0x413FBAC Offset: 0x413FBAC VA: 0x413FBAC
	private void set_m_WeaponId(uint value) { }

	// RVA: 0x413FC14 Offset: 0x413FC14 VA: 0x413FC14
	private uint get_m_WeaponSkinId() { }

	// RVA: 0x413FC74 Offset: 0x413FC74 VA: 0x413FC74
	private void set_m_WeaponSkinId(uint value) { }

	// RVA: 0x413FCDC Offset: 0x413FCDC VA: 0x413FCDC
	private WeaponSkinBaseInfo get_m_WeaponSkinData() { }

	// RVA: 0x413FD3C Offset: 0x413FD3C VA: 0x413FD3C
	private void set_m_WeaponSkinData(WeaponSkinBaseInfo value) { }

	// RVA: 0x413FDAC Offset: 0x413FDAC VA: 0x413FDAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x413FE58 Offset: 0x413FE58 VA: 0x413FE58
	public CollectionDataManager.ECollectionWeaponType GetWeaponType() { }

	// RVA: 0x413FEE0 Offset: 0x413FEE0 VA: 0x413FEE0
	public uint GetWeaponId() { }

	// RVA: 0x413FF68 Offset: 0x413FF68 VA: 0x413FF68
	private void RefreshLobbyWeaponTips() { }

	// RVA: 0x4140130 Offset: 0x4140130 VA: 0x4140130
	public void RefreshDictTips() { }

	// RVA: 0x414049C Offset: 0x414049C VA: 0x414049C
	private bool TryClearTipsDictBySecondWeaponType(uint wpId) { }

	// RVA: 0x41407F4 Offset: 0x41407F4 VA: 0x41407F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41427E0 Offset: 0x41427E0 VA: 0x41427E0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4142930 Offset: 0x4142930 VA: 0x4142930
	public static void BeforeInit() { }

	// RVA: 0x4142B1C Offset: 0x4142B1C VA: 0x4142B1C
	private void OnDownloadBtnClick() { }

	// RVA: 0x4142DD8 Offset: 0x4142DD8 VA: 0x4142DD8
	public void SetHotFixTextShow(bool show) { }

	// RVA: 0x414340C Offset: 0x414340C VA: 0x414340C
	public void SetFinalShotHotFixTextShow(bool show) { }

	// RVA: 0x4143470 Offset: 0x4143470 VA: 0x4143470 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x4143F58 Offset: 0x4143F58 VA: 0x4143F58 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x41442E8 Offset: 0x41442E8 VA: 0x41442E8
	private void OnLevelUpClick() { }

	// RVA: 0x41444E0 Offset: 0x41444E0 VA: 0x41444E0
	private void OnPokedexBtnClick() { }

	// RVA: 0x4142498 Offset: 0x4142498 VA: 0x4142498
	private void SetWishListNodeActive(bool v) { }

	// RVA: 0x414462C Offset: 0x414462C VA: 0x414462C
	private void CreateSharePreviewModel() { }

	// RVA: 0x41453C8 Offset: 0x41453C8 VA: 0x41453C8
	private void OnShareClick() { }

	// RVA: 0x4145744 Offset: 0x4145744 VA: 0x4145744
	protected void Ondraging(GameObject go, Vector2 delta) { }

	// RVA: 0x41458C8 Offset: 0x41458C8 VA: 0x41458C8
	private void ClearPreviewWeaponModel() { }

	// RVA: 0x41459E8 Offset: 0x41459E8 VA: 0x41459E8
	private void OndragStart(GameObject gameObject) { }

	// RVA: 0x4145A54 Offset: 0x4145A54 VA: 0x4145A54
	private void OndragEnd(GameObject gameObject) { }

	// RVA: 0x4145B80 Offset: 0x4145B80 VA: 0x4145B80
	private void OnBtnSwitchClick() { }

	// RVA: 0x414708C Offset: 0x414708C VA: 0x414708C
	public void SetSwithBtnVisble(bool need_show, UIWeaponSkinLobbyMainController.SwitchType type = 0) { }

	// RVA: 0x4146750 Offset: 0x4146750 VA: 0x4146750
	private void SwithChange(UIWeaponSkinLobbyMainController.SwitchType type) { }

	[IteratorStateMachine]
	// RVA: 0x4145ACC Offset: 0x4145ACC VA: 0x4145ACC
	private IEnumerator ResetWeapon() { }

	// RVA: 0x4147148 Offset: 0x4147148 VA: 0x4147148
	private void OnWeaponSkillClick() { }

	// RVA: 0x4147224 Offset: 0x4147224 VA: 0x4147224
	private void SetPreviewWeaponItemInputEnable(bool isEnabled) { }

	// RVA: 0x4147314 Offset: 0x4147314 VA: 0x4147314
	private void OnBtnZoomClick() { }

	// RVA: 0x41479E0 Offset: 0x41479E0 VA: 0x41479E0
	private void OnShowIconBtnClick() { }

	// RVA: 0x4147C0C Offset: 0x4147C0C VA: 0x4147C0C
	private void SetPreviewObjVisible() { }

	// RVA: 0x41480D4 Offset: 0x41480D4 VA: 0x41480D4
	public void ShowIPTag() { }

	// RVA: 0x41482D8 Offset: 0x41482D8 VA: 0x41482D8
	private void ShowNotReachRankItemUseLevelTips(uint itemID) { }

	// RVA: 0x4148590 Offset: 0x4148590 VA: 0x4148590
	private void OnEquipBtnClick() { }

	// RVA: 0x4148A34 Offset: 0x4148A34 VA: 0x4148A34
	private void RequestChooseCacheShowWeaponSkin() { }

	// RVA: 0x4148EAC Offset: 0x4148EAC VA: 0x4148EAC
	private void ClearLobbyShowChooseCacheAfterToggleOff() { }

	// RVA: 0x4148F5C Offset: 0x4148F5C VA: 0x4148F5C
	private void OnShownBtnClick() { }

	// RVA: 0x4149458 Offset: 0x4149458 VA: 0x4149458
	private void OnBtnNotificationClick() { }

	// RVA: 0x414965C Offset: 0x414965C VA: 0x414965C
	private void SetEquipPveSkinStatus() { }

	// RVA: 0x41498E8 Offset: 0x41498E8 VA: 0x41498E8
	protected void SetEquipBtnStatus(bool isIgoreMultiSelect = false) { }

	// RVA: 0x414A448 Offset: 0x414A448 VA: 0x414A448
	protected void SetShowBtnStatus(bool canBeShowed, bool isShowed) { }

	// RVA: 0x414AA48 Offset: 0x414AA48 VA: 0x414AA48
	public void SetNotificationBtnVisble(bool need_show) { }

	// RVA: 0x414AB68 Offset: 0x414AB68 VA: 0x414AB68
	private void RrefreshToDefault() { }

	// RVA: 0x414AD18 Offset: 0x414AD18 VA: 0x414AD18
	private void RefreshToTarget(CollectionDataManager.ECollectionWeaponType targetWeaponType, uint targetWeaponId, uint targetWeaponSkinId, WeaponSkinBaseInfo targetWeaponSkinData) { }

	// RVA: 0x414C4A8 Offset: 0x414C4A8 VA: 0x414C4A8
	private void RefreshToTargetSkinId(uint targetSkinId, bool selectDefault = false) { }

	// RVA: 0x414CDA8 Offset: 0x414CDA8 VA: 0x414CDA8
	private int CalAllWeaponSkins() { }

	// RVA: 0x414CF48 Offset: 0x414CF48 VA: 0x414CF48
	private void ForeceRefreshWeaponData() { }

	// RVA: 0x414D09C Offset: 0x414D09C VA: 0x414D09C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x414EA18 Offset: 0x414EA18 VA: 0x414EA18 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x4142434 Offset: 0x4142434 VA: 0x4142434
	private void InitAllModelResource() { }

	// RVA: 0x414FC0C Offset: 0x414FC0C VA: 0x414FC0C
	private void EnsureItemCamera() { }

	// RVA: 0x414FE78 Offset: 0x414FE78 VA: 0x414FE78
	private void EnsureMixCamera() { }

	// RVA: 0x41500AC Offset: 0x41500AC VA: 0x41500AC
	private void ReSetItemCamera() { }

	// RVA: 0x414F874 Offset: 0x414F874 VA: 0x414F874
	private void ClearAllModelResource() { }

	// RVA: 0x4150300 Offset: 0x4150300 VA: 0x4150300 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x41504FC Offset: 0x41504FC VA: 0x41504FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4150878 Offset: 0x4150878 VA: 0x4150878
	private void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x41511C0 Offset: 0x41511C0 VA: 0x41511C0
	private void OnWeaponSkinTimelineRefresh() { }

	// RVA: 0x4151348 Offset: 0x4151348 VA: 0x4151348
	private void OnWeaponSkinNeedRefresh() { }

	// RVA: 0x41513AC Offset: 0x41513AC VA: 0x41513AC Slot: 120
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x415141C Offset: 0x415141C VA: 0x415141C
	private void OnGridListItemSelected(UiWeaponskinGridlistItemSelectContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x414AC64 Offset: 0x414AC64 VA: 0x414AC64
	private IEnumerator InitDelay() { }

	// RVA: 0x414C768 Offset: 0x414C768 VA: 0x414C768
	private int GetFirstTabItemSelectIndex(uint weaponID, bool selectDefault) { }

	// RVA: 0x414C9E0 Offset: 0x414C9E0 VA: 0x414C9E0
	private int GetSecondTabItemSelectIndex(uint weaponID) { }

	// RVA: 0x414CBB4 Offset: 0x414CBB4 VA: 0x414CBB4
	private int GetThirdTabItemSelectIndex(uint weaponSkinId, bool selectDefault) { }

	// RVA: 0x41515C0 Offset: 0x41515C0 VA: 0x41515C0
	private int GetEquipWeaponIndex(uint weaponId) { }

	// RVA: 0x414E49C Offset: 0x414E49C VA: 0x414E49C
	private void RefreshSecondGridAndSelectDefaultItem(CollectionDataManager.ECollectionWeaponType curWeaponType, bool needSelectDefaultItem) { }

	// RVA: 0x414C31C Offset: 0x414C31C VA: 0x414C31C
	private void RefreshThirdGridAndSelectDefaultItem(uint curWeaponID, bool needSelectDefaultItem) { }

	// RVA: 0x415207C Offset: 0x415207C VA: 0x415207C
	public WeaponSkinBaseInfo GetThirdItemSkinIDByIndex(int index) { }

	// RVA: 0x4151914 Offset: 0x4151914 VA: 0x4151914
	public uint GetFirstMultiSelectWeaponSkinID(uint weaponId) { }

	// RVA: 0x4151E10 Offset: 0x4151E10 VA: 0x4151E10
	private void SetDefaultFinalShotState() { }

	// RVA: 0x41522C0 Offset: 0x41522C0 VA: 0x41522C0
	private void RefreshFinalShotState() { }

	// RVA: 0x4151F54 Offset: 0x4151F54 VA: 0x4151F54
	private void RefreshWeaponDetailBtnShow() { }

	// RVA: 0x414B41C Offset: 0x414B41C VA: 0x414B41C
	private void RefreshPreview(uint curWeaponSkinId, WeaponSkinBaseInfo curData, bool forcePlayAnim = false) { }

	// RVA: 0x4155A68 Offset: 0x4155A68 VA: 0x4155A68
	private void RefreshWeaponChangeProperty(uint curWeaponId) { }

	// RVA: 0x414694C Offset: 0x414694C VA: 0x414694C
	private void RrefreshPreviewWeapon(uint curWeaponSkinId, bool needRefreshNotification = true, bool needRefreshWeaponUI = true, bool forcePlayAnim = false) { }

	// RVA: 0x4156618 Offset: 0x4156618 VA: 0x4156618
	private UIMaleAvatar CreateAvatar(List<uint> idlist, Vector3 scale, Vector3 pos, bool playSpecial, bool changanim = true, int doubleAnimid = 0, string resSpecial = "", string resIdle = "", bool uselight = true) { }

	// RVA: 0x4153DC0 Offset: 0x4153DC0 VA: 0x4153DC0
	private void CreatePreviewAvatarOnly(List<uint> idlist) { }

	// RVA: 0x41462C0 Offset: 0x41462C0 VA: 0x41462C0
	private void CreatePreviewAvatarWithWeapon(List<uint> idlist, uint weaponid, bool forcePlayAnim = false) { }

	// RVA: 0x4156F5C Offset: 0x4156F5C VA: 0x4156F5C
	private bool ShouldPlayWeaponAnim(uint weaponSkinId, ResourceID modelId, bool forcePlayAnim) { }

	// RVA: 0x41567C0 Offset: 0x41567C0 VA: 0x41567C0
	private void SetWeaponSkinToAvatar(UIMaleAvatar targetAvatar, uint weaponSkinId, bool forcePlayAnim = false) { }

	// RVA: 0x4157364 Offset: 0x4157364 VA: 0x4157364
	private void FistAnimCallBack(UIMaleAvatar targetavatar, WeaponSkinData lData, LEIDHOPHNBO cData) { }

	// RVA: 0x4157560 Offset: 0x4157560 VA: 0x4157560
	private bool CheckIsDualWield(uint weaponid) { }

	// RVA: 0x41451F4 Offset: 0x41451F4 VA: 0x41451F4
	private void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool useY = false, float scaley = 0.5, bool isAvatar = false) { }

	// RVA: 0x4157C10 Offset: 0x4157C10 VA: 0x4157C10
	private void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY) { }

	// RVA: 0x4157620 Offset: 0x4157620 VA: 0x4157620
	private void AutoGen3DPreviewCollider(GameObject go, bool isAvatar = false) { }

	// RVA: 0x41583EC Offset: 0x41583EC VA: 0x41583EC
	private bool CheckInvaildCollider(Renderer render) { }

	// RVA: 0x414DC3C Offset: 0x414DC3C VA: 0x414DC3C
	private void ClearAllUI() { }

	// RVA: 0x41545A8 Offset: 0x41545A8 VA: 0x41545A8
	private void Refresh3dWeapon(ResourceID model_id, uint previewWeaponSkinId, bool isOriginCustomWeapon = false, bool forcePlayAnim = false) { }

	// RVA: 0x41585E0 Offset: 0x41585E0 VA: 0x41585E0
	private void TryAddClanNameToClanPrivilge(GameObject go, ResourceID model_id) { }

	// RVA: 0x41587C0 Offset: 0x41587C0 VA: 0x41587C0
	private void TryAddPrimeSpriteToPrimePrivilege(GameObject go) { }

	// RVA: 0x4143D1C Offset: 0x4143D1C VA: 0x4143D1C
	private void SavePreviewWeaponTransform() { }

	// RVA: 0x41440B4 Offset: 0x41440B4 VA: 0x41440B4
	private void ResetPreviewWeaponTransform() { }

	// RVA: 0x4143E64 Offset: 0x4143E64 VA: 0x4143E64
	private void SavePreviewAvatarLocalPosition() { }

	// RVA: 0x41441F8 Offset: 0x41441F8 VA: 0x41441F8
	private void ResetPreviewAvatarLocalPosition() { }

	// RVA: 0x4158928 Offset: 0x4158928 VA: 0x4158928
	private void UpdateLevelUpVfx() { }

	// RVA: 0x41542D0 Offset: 0x41542D0 VA: 0x41542D0
	private void refrehItemInfo(uint itemid) { }

	// RVA: 0x4152370 Offset: 0x4152370 VA: 0x4152370
	private void RefreshNewbieRecommendBtnLabel() { }

	// RVA: 0x4159018 Offset: 0x4159018 VA: 0x4159018
	private void RefreshWeaponName() { }

	// RVA: 0x4158D20 Offset: 0x4158D20 VA: 0x4158D20
	private void SetQualityColor(uint quality) { }

	// RVA: 0x4143BC4 Offset: 0x4143BC4 VA: 0x4143BC4
	private Color GetQualityColor(uint quality) { }

	// RVA: 0x415600C Offset: 0x415600C VA: 0x415600C
	private uint RefreshWeaponUI(uint weaponid, ref ResourceID resID, bool needrefresh = true, bool forcePlayAnim = false) { }

	// RVA: 0x41531D4 Offset: 0x41531D4 VA: 0x41531D4
	private void RefreshLevelObj(uint weaponSkinID) { }

	// RVA: 0x4152620 Offset: 0x4152620 VA: 0x4152620
	private void RefreshPrivilegeIconGrid(uint weaponid) { }

	// RVA: 0x415BB04 Offset: 0x415BB04 VA: 0x415BB04
	private bool RefreshWeaponTagInPrivilegeTable() { }

	// RVA: 0x415BE94 Offset: 0x415BE94 VA: 0x415BE94
	private void OnPrivilegeGridClick(int index) { }

	// RVA: 0x4153090 Offset: 0x4153090 VA: 0x4153090
	private void RefreshZoomInBtnSprite() { }

	// RVA: 0x415A5C8 Offset: 0x415A5C8 VA: 0x415A5C8
	private bool SetEvoGunKillCountView(WeaponSkinData lData) { }

	// RVA: 0x4159828 Offset: 0x4159828 VA: 0x4159828
	private void RefreshSwitchSoundBtn(WeaponSkinData lData) { }

	// RVA: 0x4159CAC Offset: 0x4159CAC VA: 0x4159CAC
	private void RefreshSightReskinState(WeaponSkinData lData) { }

	// RVA: 0x41503E0 Offset: 0x41503E0 VA: 0x41503E0
	private void StopGunSound() { }

	// RVA: 0x4147D8C Offset: 0x4147D8C VA: 0x4147D8C
	private void ResetPreviewFireMultiSound() { }

	// RVA: 0x414A754 Offset: 0x414A754 VA: 0x414A754
	private void RefreshSoundAndShowLobbyAndPveLabel(UIWeaponSkinLobbyMainController.LabelType labelType, bool isSpecialSound = false, bool isSightReskinEnabled = false) { }

	// RVA: 0x415C500 Offset: 0x415C500 VA: 0x415C500
	private void OnSwitchSoundBtnClick() { }

	// RVA: 0x415C670 Offset: 0x415C670 VA: 0x415C670
	private void OnSwitchSightBtnClick() { }

	// RVA: 0x415AE88 Offset: 0x415AE88 VA: 0x415AE88
	private void PlaySound(UIWeaponSkinLobbyMainController.SoundType soundType = 0) { }

	// RVA: 0x415D334 Offset: 0x415D334 VA: 0x415D334
	private void OnSwitchSickleZoomBtnClick() { }

	// RVA: 0x4155D4C Offset: 0x4155D4C VA: 0x4155D4C
	private void RefreshSickleZoomBtn(uint weaponTypeId) { }

	// RVA: 0x4146854 Offset: 0x4146854 VA: 0x4146854
	private void RepositionPreviewBtnGroup() { }

	// RVA: 0x415D4BC Offset: 0x415D4BC VA: 0x415D4BC
	private void RepositionChooseBtnGroupAndSyncLabels() { }

	// RVA: 0x415D5C8 Offset: 0x415D5C8 VA: 0x415D5C8
	private void SyncLabelPositionToButton(UILabel label, GameObject button) { }

	// RVA: 0x415C7A4 Offset: 0x415C7A4 VA: 0x415C7A4
	private void PlayPreivewSpecialOrNormalSound(bool force = false) { }

	// RVA: 0x415CD5C Offset: 0x415CD5C VA: 0x415CD5C
	private void PlayPreivewChangeWeaponSound(bool force = false) { }

	// RVA: 0x415CF70 Offset: 0x415CF70 VA: 0x415CF70
	private void PlayPreviewInAndOutClipWeaponSound(bool force = false) { }

	// RVA: 0x4159F90 Offset: 0x4159F90 VA: 0x4159F90
	private bool IsWeaponAnimShowing(uint skinId, ResourceID resID, bool forcePlayAnim) { }

	// RVA: 0x415A460 Offset: 0x415A460 VA: 0x415A460
	private void TryShowKillNotifyAndPlayKillSound(bool needRefresh, uint skinId, ResourceID resID, bool forcePlayAnim) { }

	// RVA: 0x4150BEC Offset: 0x4150BEC VA: 0x4150BEC
	private void ShowKillNotifyAndPlayKillSound(uint skinId) { }

	// RVA: 0x415D7AC Offset: 0x415D7AC VA: 0x415D7AC
	private void OnEquipAsPveSkinBtnClick() { }

	// RVA: 0x415248C Offset: 0x415248C VA: 0x415248C
	private void ShowInAbWeapon(uint weaponid, uint wid) { }

	// RVA: 0x4155EDC Offset: 0x4155EDC VA: 0x4155EDC
	private void ShowPropertyContainer(bool isVisible, UIWeaponSkinLobbyMainController.PropertyType pType) { }

	// RVA: 0x415DBE4 Offset: 0x415DBE4 VA: 0x415DBE4
	public bool SetWeaponPvpPropertyScoreVisble(bool isVisble) { }

	// RVA: 0x415AF7C Offset: 0x415AF7C VA: 0x415AF7C
	public void RefreshWeaponPropertyScore(uint itemid) { }

	// RVA: 0x415B704 Offset: 0x415B704 VA: 0x415B704
	public void RefreshWeaponSkill(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x415BA50 Offset: 0x415BA50 VA: 0x415BA50
	public void SetWeaponSkinUpgradeInfoIconVisble(bool need_show) { }

	[IDTag(1)]
	// RVA: 0x415DB10 Offset: 0x415DB10 VA: 0x415DB10
	public void SetWeaponSkinUpgradeInfoIconVisble(uint weaponskinID) { }

	// RVA: 0x415DC78 Offset: 0x415DC78 VA: 0x415DC78
	private void OnPvpToggleClick() { }

	// RVA: 0x415DCE0 Offset: 0x415DCE0 VA: 0x415DCE0
	private void OnPveToggleClick() { }

	// RVA: 0x415DD48 Offset: 0x415DD48 VA: 0x415DD48 Slot: 119
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x415DF04 Offset: 0x415DF04 VA: 0x415DF04
	private void RefreshEquipBtn(bool isIgoreMultiSelect = false) { }

	// RVA: 0x4149298 Offset: 0x4149298 VA: 0x4149298
	private void RefreshShowBtn() { }

	// RVA: 0x415E198 Offset: 0x415E198 VA: 0x415E198
	private void RefreshFinalShotEquipBtn() { }

	// RVA: 0x4148E24 Offset: 0x4148E24 VA: 0x4148E24
	private uint GetRealProfileShowWeaponSkinId() { }

	// RVA: 0x41460F4 Offset: 0x41460F4 VA: 0x41460F4
	private uint GetCurrentShowingWeaponSkinId() { }

	// RVA: 0x415E244 Offset: 0x415E244 VA: 0x415E244 Slot: 122
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x415E3F4 Offset: 0x415E3F4 VA: 0x415E3F4 Slot: 121
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x415F054 Offset: 0x415F054 VA: 0x415F054
	private List<PopMenuData> PrepareFirstGridData() { }

	// RVA: 0x4151B1C Offset: 0x4151B1C VA: 0x4151B1C
	private List<PopMenuData> PrepareSecondGridListData(List<uint> allWeaponIdOfThisType) { }

	// RVA: 0x41406B4 Offset: 0x41406B4 VA: 0x41406B4
	private List<WeaponSkinBaseInfo> PrepareThirdGridListData(uint curWeaponID) { }

	// RVA: 0x414B2DC Offset: 0x414B2DC VA: 0x414B2DC
	private List<WeaponSkinBaseInfo> ReArrangeList(List<WeaponSkinBaseInfo> list) { }

	// RVA: 0x415F4EC Offset: 0x415F4EC VA: 0x415F4EC
	private int WeaponSkinBaseInfoCompare(WeaponSkinBaseInfo x, WeaponSkinBaseInfo y) { }

	// RVA: 0x4152174 Offset: 0x4152174 VA: 0x4152174
	private List<WeaponSkinBaseInfo> GetWeaponSkinsSortedByRare(uint curWeaponID) { }

	// RVA: 0x415F978 Offset: 0x415F978 VA: 0x415F978
	private int WeaponSkinBaseInfoComparExceptNew(WeaponSkinBaseInfo x, WeaponSkinBaseInfo y) { }

	// RVA: 0x415FD38 Offset: 0x415FD38 VA: 0x415FD38
	private bool CheckWeaponTypeAndWeaponID() { }

	// RVA: 0x4149E3C Offset: 0x4149E3C VA: 0x4149E3C
	private void RefreshMultiSelectBtn(bool isIgoreMultiSelect = false) { }

	// RVA: 0x414A188 Offset: 0x414A188 VA: 0x414A188
	private void RefreshMultiSelectEquipBtn() { }

	// RVA: 0x415FE9C Offset: 0x415FE9C VA: 0x415FE9C
	private void OnClickMultiTipsBtn() { }

	// RVA: 0x4160298 Offset: 0x4160298 VA: 0x4160298
	private void OnClickMultiSelectUnequipBtn() { }

	// RVA: 0x4160464 Offset: 0x4160464 VA: 0x4160464
	private void OnClickMultiSelectEquipBtn() { }

	// RVA: 0x4160630 Offset: 0x4160630 VA: 0x4160630
	private void OnClickRandomCheckBoxBtn() { }

	// RVA: 0x416075C Offset: 0x416075C VA: 0x416075C
	private void OnChangeWeaponStatIconBtnClick() { }

	// RVA: 0x41608EC Offset: 0x41608EC VA: 0x41608EC
	private void OnPveSkinIconBtnClick() { }

	// RVA: 0x4160C04 Offset: 0x4160C04 VA: 0x4160C04
	private void OnButtonPropertyChangeClick() { }

	// RVA: 0x4160E40 Offset: 0x4160E40 VA: 0x4160E40
	private void OnCustomTimeLimitClick() { }

	// RVA: 0x4160F78 Offset: 0x4160F78 VA: 0x4160F78
	private void OnCustomBtnClick() { }

	// RVA: 0x4161208 Offset: 0x4161208 VA: 0x4161208
	private void OnReplayBtnClick() { }

	// RVA: 0x4147ED4 Offset: 0x4147ED4 VA: 0x4147ED4
	private void SkipPreviewWeaponAnimation() { }

	// RVA: 0x4161300 Offset: 0x4161300 VA: 0x4161300
	private void OnSkipAnimMaskBtnClick() { }

	// RVA: 0x41616D8 Offset: 0x41616D8 VA: 0x41616D8
	private void OnIpTagBtnClick() { }

	// RVA: 0x41539E4 Offset: 0x41539E4 VA: 0x41539E4
	private void AutoPopNewbieRecommendWnd() { }

	// RVA: 0x4161AF4 Offset: 0x4161AF4 VA: 0x4161AF4
	private bool IsShowNewbieRecommendWnd() { }

	// RVA: 0x4161DB4 Offset: 0x4161DB4 VA: 0x4161DB4
	private void OnRecommendWeaponTypeClick(uint weaponType) { }

	// RVA: 0x4162170 Offset: 0x4162170 VA: 0x4162170
	private void OnRecommendWeaponClick(uint weaponId) { }

	// RVA: 0x4161EE8 Offset: 0x4161EE8 VA: 0x4161EE8
	private void RefreshToTargetWeaponLabel(uint weaponType) { }

	// RVA: 0x41621E4 Offset: 0x41621E4 VA: 0x41621E4
	private void RefreshToTargetWeapon(uint weaponId) { }

	// RVA: 0x414ED88 Offset: 0x414ED88 VA: 0x414ED88
	private void ChangeWeaponSkinProperty(uint weaponSkinId, WeaponSkinBaseInfo weaponSkinInfo, uint preSkinId = 0) { }

	// RVA: 0x415A83C Offset: 0x415A83C VA: 0x415A83C
	private uint RefreshChangeWeaponSkinAppearanceBtn(uint skinId, ref ResourceID resID, bool forcePlayAnim = false) { }

	// RVA: 0x416289C Offset: 0x416289C VA: 0x416289C
	private void OnChangeWeaponAppearanceFirstBtnClick() { }

	// RVA: 0x4162CE0 Offset: 0x4162CE0 VA: 0x4162CE0
	private void OnChangeWeaponAppearanceSecondBtnClick() { }

	// RVA: 0x4163188 Offset: 0x4163188 VA: 0x4163188
	private void OnChangeWeaponAppearanceThirdBtnClick() { }

	// RVA: 0x41625A4 Offset: 0x41625A4 VA: 0x41625A4
	private void OnWeaponDetailBtnClick() { }

	// RVA: 0x4163630 Offset: 0x4163630 VA: 0x4163630
	private void RefreshBgDuringWeaponAnim(bool show) { }

	// RVA: 0x4152A6C Offset: 0x4152A6C VA: 0x4152A6C
	private void RefreshUIBgByWeaponSkinId(uint skinId, bool forceRefresh = false) { }

	[IDTag(0)]
	// RVA: 0x416378C Offset: 0x416378C VA: 0x416378C Slot: 69
	public override void SetBG(string url, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true, uint endTime = 520093696) { }

	[IDTag(1)]
	// RVA: 0x4163860 Offset: 0x4163860 VA: 0x4163860 Slot: 68
	public override void SetBG(ResourceID bgRes, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true) { }

	// RVA: 0x4153734 Offset: 0x4153734 VA: 0x4153734
	private void CheckWeaponSkinCustomGuide() { }

	// RVA: 0x4163920 Offset: 0x4163920 VA: 0x4163920
	private void ShowCustomSkinGuide() { }

	// RVA: 0x4148764 Offset: 0x4148764 VA: 0x4148764
	private void CheckWeaponSkinAndDetailPopGuide() { }

	// RVA: 0x4153CC0 Offset: 0x4153CC0 VA: 0x4153CC0
	private void CheckWeaponSkinRandomGuide() { }

	// RVA: 0x4163C04 Offset: 0x4163C04 VA: 0x4163C04
	private void TryShowRandomMultiSelectGuide() { }

	// RVA: 0x4163DEC Offset: 0x4163DEC VA: 0x4163DEC
	private void ShowRandomMultiSelectGuide() { }

	// RVA: 0x4164070 Offset: 0x4164070 VA: 0x4164070 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x41640D4 Offset: 0x41640D4 VA: 0x41640D4
	public void .ctor() { }

	// RVA: 0x4164274 Offset: 0x4164274 VA: 0x4164274
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x41646B4 Offset: 0x41646B4 VA: 0x41646B4
	private void <OnShareClick>b__147_0() { }

	[CompilerGenerated]
	// RVA: 0x41649D0 Offset: 0x41649D0 VA: 0x41649D0
	private void <RefreshSoundAndShowLobbyAndPveLabel>b__242_0() { }

	[CompilerGenerated]
	// RVA: 0x4164AB4 Offset: 0x4164AB4 VA: 0x4164AB4
	private void <CheckWeaponSkinCustomGuide>b__316_0() { }

	[CompilerGenerated]
	// RVA: 0x4164AB8 Offset: 0x4164AB8 VA: 0x4164AB8
	private void <CheckWeaponSkinRandomGuide>b__319_0() { }

	// RVA: 0x4164ABC Offset: 0x4164ABC VA: 0x4164ABC
	public bool <>iFixBaseProxy_NeedUseFrontEndPreviewComponent() { }

	// RVA: 0x4164AC4 Offset: 0x4164AC4 VA: 0x4164AC4
	public UIFrontEndPreviewController <>iFixBaseProxy_GetFrontEndPreviewUIController() { }

	// RVA: 0x4164ACC Offset: 0x4164ACC VA: 0x4164ACC
	public bool <>iFixBaseProxy_RecoverPreviewNeedSkipAnim() { }

	// RVA: 0x4164AD4 Offset: 0x4164AD4 VA: 0x4164AD4
	public bool <>iFixBaseProxy_RecoverPreviewNeedSkipKillNotify() { }

	// RVA: 0x4164ADC Offset: 0x4164ADC VA: 0x4164ADC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4164AE4 Offset: 0x4164AE4 VA: 0x4164AE4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4164AEC Offset: 0x4164AEC VA: 0x4164AEC
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x4164AF4 Offset: 0x4164AF4 VA: 0x4164AF4
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x4164AFC Offset: 0x4164AFC VA: 0x4164AFC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4164B04 Offset: 0x4164B04 VA: 0x4164B04
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x4164B0C Offset: 0x4164B0C VA: 0x4164B0C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4164B14 Offset: 0x4164B14 VA: 0x4164B14
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4164B1C Offset: 0x4164B1C VA: 0x4164B1C
	public void <>iFixBaseProxy_SetBG(string P0, int P1, int P2, bool P3, bool P4, uint P5) { }

	// RVA: 0x4164B24 Offset: 0x4164B24 VA: 0x4164B24
	public void <>iFixBaseProxy_SetBG(ResourceID P0, int P1, int P2, bool P3, bool P4) { }

	// RVA: 0x4164B30 Offset: 0x4164B30 VA: 0x4164B30
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PreviewType // TypeDefIndex: 23845
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.PreviewType Weapon = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PropertyType // TypeDefIndex: 23846
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.PropertyType None = 0;
	public const UIWeaponSkinLobbyMainController.PropertyType Pve = 1;
	public const UIWeaponSkinLobbyMainController.PropertyType Pvp = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SwitchType // TypeDefIndex: 23847
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.SwitchType Gun = 0;
	public const UIWeaponSkinLobbyMainController.SwitchType Person = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GridListType // TypeDefIndex: 23848
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.GridListType First = 0;
	public const UIWeaponSkinLobbyMainController.GridListType Second = 1;
	public const UIWeaponSkinLobbyMainController.GridListType Third = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBgType // TypeDefIndex: 23849
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.EBgType ResID = 0;
	public const UIWeaponSkinLobbyMainController.EBgType Url = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LabelType // TypeDefIndex: 23850
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.LabelType Lobby = 0;
	public const UIWeaponSkinLobbyMainController.LabelType SpecialSound = 1;
	public const UIWeaponSkinLobbyMainController.LabelType Pve = 2;
	public const UIWeaponSkinLobbyMainController.LabelType SickleZoom = 3;
	public const UIWeaponSkinLobbyMainController.LabelType SightReskin = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SoundType // TypeDefIndex: 23851
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.SoundType None = 0;
	public const UIWeaponSkinLobbyMainController.SoundType PreviewKillSound = 1;
	public const UIWeaponSkinLobbyMainController.SoundType PreviewSpecialOrNormalSound = 2;
	public const UIWeaponSkinLobbyMainController.SoundType PreviewSwitchGunSound = 3;
	public const UIWeaponSkinLobbyMainController.SoundType PreviewInAndOutClipSound = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECollectionMultiSelectEquipBtnState // TypeDefIndex: 23852
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinLobbyMainController.ECollectionMultiSelectEquipBtnState none = 0;
	public const UIWeaponSkinLobbyMainController.ECollectionMultiSelectEquipBtnState Equip = 1;
	public const UIWeaponSkinLobbyMainController.ECollectionMultiSelectEquipBtnState Unequip = 2;
	public const UIWeaponSkinLobbyMainController.ECollectionMultiSelectEquipBtnState EquipedRemainOne = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23853
{

	// Fields
	public static readonly UIWeaponSkinLobbyMainController.<>c <>9; // 0x0
	public static Action <>9__139_0; // 0x8
	public static Comparison<uint> <>9__173_0; // 0x10
	public static Comparison<uint> <>9__192_0; // 0x18
	public static Comparison<uint> <>9__275_0; // 0x20
	public static Comparison<uint> <>9__304_0; // 0x28
	public static Predicate<PUint32KeyVal> <>9__307_0; // 0x30

	// Methods

	// RVA: 0x4165700 Offset: 0x4165700 VA: 0x4165700
	private static void .cctor() { }

	// RVA: 0x4165764 Offset: 0x4165764 VA: 0x4165764
	public void .ctor() { }

	// RVA: 0x416576C Offset: 0x416576C VA: 0x416576C
	internal void <SetHotFixTextShow>b__139_0() { }

	// RVA: 0x416597C Offset: 0x416597C VA: 0x416597C
	internal int <RefreshToTarget>b__173_0(uint a, uint b) { }

	// RVA: 0x4165A08 Offset: 0x4165A08 VA: 0x4165A08
	internal int <GetFirstTabItemSelectIndex>b__192_0(uint a, uint b) { }

	// RVA: 0x4165A94 Offset: 0x4165A94 VA: 0x4165A94
	internal int <PrepareFirstGridData>b__275_0(uint a, uint b) { }

	// RVA: 0x4165B20 Offset: 0x4165B20 VA: 0x4165B20
	internal int <RefreshToTargetWeaponLabel>b__304_0(uint a, uint b) { }

	// RVA: 0x4165BAC Offset: 0x4165BAC VA: 0x4165BAC
	internal bool <RefreshChangeWeaponSkinAppearanceBtn>b__307_0(PUint32KeyVal x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 23854
{

	// Fields
	public UIWeaponSkinLobbyMainController <>4__this; // 0x10
	public CSSharedItemData item_data; // 0x18
	public List<ResourceID> res_list; // 0x20

	// Methods

	// RVA: 0x4165BCC Offset: 0x4165BCC VA: 0x4165BCC
	public void .ctor() { }

	// RVA: 0x4165BD4 Offset: 0x4165BD4 VA: 0x4165BD4
	internal void <SetHotFixTextShow>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass210_0 // TypeDefIndex: 23855
{

	// Fields
	public UIWeaponSkinLobbyMainController <>4__this; // 0x10
	public UIMaleAvatar targetAvatar; // 0x18
	public WeaponSkinData lData; // 0x20
	public LEIDHOPHNBO cData; // 0x28

	// Methods

	// RVA: 0x4165F80 Offset: 0x4165F80 VA: 0x4165F80
	public void .ctor() { }

	// RVA: 0x4165F88 Offset: 0x4165F88 VA: 0x4165F88
	internal void <SetWeaponSkinToAvatar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass253_0 // TypeDefIndex: 23856
{

	// Fields
	public WeaponSkinData weaponSkinData; // 0x10

	// Methods

	// RVA: 0x4165FB0 Offset: 0x4165FB0 VA: 0x4165FB0
	public void .ctor() { }

	// RVA: 0x4165FB8 Offset: 0x4165FB8 VA: 0x4165FB8
	internal void <PlayPreviewInAndOutClipWeaponSound>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass256_0 // TypeDefIndex: 23857
{

	// Fields
	public UIWeaponSkinLobbyMainController <>4__this; // 0x10
	public WeaponSkinData lData; // 0x18

	// Methods

	// RVA: 0x416607C Offset: 0x416607C VA: 0x416607C
	public void .ctor() { }

	// RVA: 0x4166084 Offset: 0x4166084 VA: 0x4166084
	internal void <ShowKillNotifyAndPlayKillSound>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass257_0 // TypeDefIndex: 23858
{

	// Fields
	public uint newSkinId; // 0x10
	public UIWeaponSkinLobbyMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x4166120 Offset: 0x4166120 VA: 0x4166120
	public void .ctor() { }

	// RVA: 0x4166128 Offset: 0x4166128 VA: 0x4166128
	internal void <OnEquipAsPveSkinBtnClick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelay>d__191 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23859
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponSkinLobbyMainController <>4__this; // 0x20
	private UIWeaponSkinMenuFirstItemController <ctrl>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x416615C Offset: 0x416615C VA: 0x416615C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4166188 Offset: 0x4166188 VA: 0x4166188 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x416618C Offset: 0x416618C VA: 0x416618C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4166704 Offset: 0x4166704 VA: 0x4166704 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x416670C Offset: 0x416670C VA: 0x416670C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x416674C Offset: 0x416674C VA: 0x416674C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetWeapon>d__155 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23860
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponSkinLobbyMainController <>4__this; // 0x20
	private Quaternion <lerproate>5__2; // 0x28
	private float <time>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4166754 Offset: 0x4166754 VA: 0x4166754
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4166780 Offset: 0x4166780 VA: 0x4166780 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4166784 Offset: 0x4166784 VA: 0x4166784 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4166950 Offset: 0x4166950 VA: 0x4166950 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4166958 Offset: 0x4166958 VA: 0x4166958 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4166998 Offset: 0x4166998 VA: 0x4166998 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

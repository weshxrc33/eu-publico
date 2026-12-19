// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIIPCollabController : UIPreviewNavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17215
{

	// Fields
	private UIIPCollabView m_View; // 0x150
	private UIModelIPCollab m_ModelIPCollab; // 0x158
	private UIModelWishList m_ModelWishList; // 0x160
	private UIModelAvatar m_ModelAvatar; // 0x168
	private UIModelInventory m_ModelInventory; // 0x170
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x178
	private UIStanardDrawTabIPCollalbController m_TabCtrl; // 0x180
	private UINewDownloadInfoController m_DownloadController; // 0x188
	private UIIPCollabBottomTabItemController[] m_BottomTabList; // 0x190
	private uint m_CurrentShowIPID; // 0x198
	private uint m_CurrentShowIPDetailedType; // 0x19C
	private uint m_CurrentShowItemID; // 0x1A0
	private EIPCollabItemType m_CurrentShowItemType; // 0x1A4
	private EIPCollabOtherType m_CurrentShowOtherType; // 0x1A8
	private CollabDesc m_CurrentCollabDesc; // 0x1B0
	private IPLikeState m_CurrentLikeState; // 0x1B8
	public UIMaleAvatar m_MaleAvatar; // 0x1C0
	private ItemChannelInfo m_TargetItemChannelInfo; // 0x1C8
	protected SortedDictionary<uint, UIMaleAvatar> m_IPCollabAvatarDict; // 0x1D0
	private static readonly string[] AVATAR_LIGHT_LAYER_NAMES; // 0x0
	private const string AVATAR_LIGHT_SHADOW_LAYER_NAME = "Layer_EntityGround";
	private Dictionary<uint, int> m_AvatarLightLayerIndexDict; // 0x1D8
	private List<GameObject> m_SweepVFXList; // 0x1E0
	private GameObject m_GoMixCamera; // 0x1E8
	private bool m_HasShowPoster; // 0x1F0
	private float m_SweepTime; // 0x1F4
	private bool m_IsSweepTimeInit; // 0x1F8
	private uint m_SweepVFXDelayCallID; // 0x1FC
	private const float AVATAR_REFRESH_TIMEOUT_SECONDS = 2;
	private int m_PendingAvatarCount; // 0x200
	private uint m_AvatarRefreshVersion; // 0x204
	private bool m_IsAvatarSweepFinished; // 0x208
	private Coroutine m_AvatarRefreshTimeoutCoroutine; // 0x210
	private ResourceID m_FresnelMaterialResourceID; // 0x218
	private Material m_FresnelMaterial; // 0x220
	private readonly Dictionary<ResourceID, Material> m_FresnelMaterialCache; // 0x228
	private GameObject m_AllCollectionVFX; // 0x230
	private List<GameObject> m_ClickZoneGameObjectList; // 0x238
	private List<UIButton> m_ClickZoneButtonList; // 0x240
	private List<UIWidget> m_ClickZoneWidgetList; // 0x248
	private Dictionary<int, Nullable<Vector3>> m_RefreshedAvatarSweepPosDict; // 0x250
	private Dictionary<int, float> m_AvatarClickUIPosDict; // 0x258
	private Coroutine m_ClickZoneRefreshCoroutine; // 0x260
	private const float AVATAR_BOUNDS_MAX_OFFSET_SQR = 100;
	private List<ResourceID> m_NeedDownloadResList; // 0x268
	private HashSet<uint> m_HasDownloadIPCollabIDList; // 0x270
	private UIIPCollabDetailTipsController m_DetailTipsCtrl; // 0x278
	private bool m_IsClosePoster; // 0x280
	private uint m_LastShowIPCollabID; // 0x284
	private HashSet<uint> m_HasShowPosterIDList; // 0x288
	private UILobbyProfileController m_LobbyProfileCtrl; // 0x290
	private Vector3 m_LogoDefaultPos; // 0x298
	private Vector3 m_CameraDefaultPos; // 0x2A4
	private Vector3 m_CameraFullScreenPos; // 0x2B0
	private const float NARROW_SCREEN_BASE_ASPECT = 1.7777778;
	private const float NARROW_SCREEN_MIN_CAMERA_SCALE = 1.01;
	private static readonly Vector3 NARROW_SCREEN_CAMERA_ANCHOR; // 0x8
	private Coroutine m_FullScreenMoveCoroutine; // 0x2C0
	private uint m_LastShowIPID; // 0x2C8
	private EIPCollabItemType m_LastShowIPType; // 0x2CC
	private uint m_LastShowItemID; // 0x2D0
	private bool m_IsLogoPostionInit; // 0x2D4
	private bool m_IsFromNavigation; // 0x2D5
	private bool m_IsAvatarRefreshing; // 0x2D6
	private List<UIIPCollabPosterBgChangeItemController> m_PosterChangeItemList; // 0x2D8
	private int m_CurrentPosterIndex; // 0x2E0
	private int m_LastPosterIndex; // 0x2E4
	private UIFFLogoController m_MainLogoController; // 0x2E8
	private UIFFLogoController m_PosterLogoController; // 0x2F0
	private EIPCollabItemType m_NavigationShowItemType; // 0x2F8

	// Methods

	// RVA: 0x2136114 Offset: 0x2136114 VA: 0x2136114
	public static ResourceID GetResourceID() { }

	// RVA: 0x21361C8 Offset: 0x21361C8 VA: 0x21361C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x213833C Offset: 0x213833C VA: 0x213833C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x21368E4 Offset: 0x21368E4 VA: 0x21368E4
	private void InitState() { }

	// RVA: 0x2136990 Offset: 0x2136990 VA: 0x2136990
	private void InitLeftTab() { }

	// RVA: 0x21372D0 Offset: 0x21372D0 VA: 0x21372D0
	private void InitBottomTab() { }

	// RVA: 0x21375B0 Offset: 0x21375B0 VA: 0x21375B0
	private void InitClickZone() { }

	// RVA: 0x2138874 Offset: 0x2138874 VA: 0x2138874
	private void InitMixCamera() { }

	// RVA: 0x2138BE8 Offset: 0x2138BE8 VA: 0x2138BE8
	private float GetNarrowScreenCameraScale() { }

	// RVA: 0x2138A94 Offset: 0x2138A94 VA: 0x2138A94
	private Vector3 AdaptCameraPosForScreen(Vector3 pos) { }

	// RVA: 0x2138CC0 Offset: 0x2138CC0 VA: 0x2138CC0
	private void ApplyAvatarLightLayer(UIMaleAvatar maleAvatar, uint posKey, int showIndex) { }

	// RVA: 0x2138F8C Offset: 0x2138F8C VA: 0x2138F8C
	private void ReapplyAvatarLightLayer(UIMaleAvatar maleAvatar, uint posKey) { }

	// RVA: 0x2138E38 Offset: 0x2138E38 VA: 0x2138E38
	private void SetAvatarLayer(UIMaleAvatar maleAvatar, int layerIndex) { }

	// RVA: 0x21390C8 Offset: 0x21390C8 VA: 0x21390C8
	private void RefreshAvatar(bool isOptionalDownload = false) { }

	// RVA: 0x213C294 Offset: 0x213C294 VA: 0x213C294
	private void RefreshAllCollectVFX() { }

	// RVA: 0x213B6AC Offset: 0x213B6AC VA: 0x213B6AC
	private void OverridePreviewAvatarByGender(List<uint> preview3DList, uint genderShowOn, uint bundleItemId) { }

	// RVA: 0x213B9F4 Offset: 0x213B9F4 VA: 0x213B9F4
	private List<ResourceID> GetNeedDownLoadList(List<uint> itemIds) { }

	// RVA: 0x213C630 Offset: 0x213C630 VA: 0x213C630
	private bool CheckIsNotHaveAnyBundle(List<CollabItemDesc> avatarDescList) { }

	// RVA: 0x213A7A4 Offset: 0x213A7A4 VA: 0x213A7A4
	private void ClearSweepVFX() { }

	// RVA: 0x213B4D8 Offset: 0x213B4D8 VA: 0x213B4D8
	private Object GetAvailableVFXResource(string resourceName) { }

	// RVA: 0x213A9B4 Offset: 0x213A9B4 VA: 0x213A9B4
	private void HideAllAvatar() { }

	// RVA: 0x213C884 Offset: 0x213C884 VA: 0x213C884
	private void CancelAvatarRefresh() { }

	// RVA: 0x213C084 Offset: 0x213C084 VA: 0x213C084
	private void StartAvatarRefreshTimeout(uint IPCollabID, uint avatarRefreshVersion) { }

	// RVA: 0x213A71C Offset: 0x213A71C VA: 0x213A71C
	private void StopAvatarRefreshTimeout() { }

	[IteratorStateMachine]
	// RVA: 0x213C9B8 Offset: 0x213C9B8 VA: 0x213C9B8
	private IEnumerator WaitAvatarRefreshTimeout(uint IPCollabID, uint avatarRefreshVersion) { }

	// RVA: 0x213C1A0 Offset: 0x213C1A0 VA: 0x213C1A0
	private void TryShowAvatarAfterRefresh(uint IPCollabID, uint avatarRefreshVersion) { }

	// RVA: 0x213CA90 Offset: 0x213CA90 VA: 0x213CA90
	private void ShowAvatarAfterSweep(uint IPCollabID) { }

	// RVA: 0x213BBB0 Offset: 0x213BBB0 VA: 0x213BBB0
	private void RegisterAvatarRefreshComplete(UIMaleAvatar maleAvatar, uint IPCollabID, uint avatarRefreshVersion, bool needApplyFresnel) { }

	[IteratorStateMachine]
	// RVA: 0x213CE48 Offset: 0x213CE48 VA: 0x213CE48
	private IEnumerator WaitAvatarRefreshComplete(UMAData umaData, uint IPCollabID, uint avatarRefreshVersion, bool needApplyFresnel) { }

	// RVA: 0x213BEA8 Offset: 0x213BEA8 VA: 0x213BEA8
	private void ApplyAvatarMaterialImmediately(UIMaleAvatar maleAvatar, uint IPCollabID) { }

	// RVA: 0x213D16C Offset: 0x213D16C VA: 0x213D16C
	private void ChangeAvatarMaterial(UIMaleAvatar maleAvatar, uint IPCollabID) { }

	// RVA: 0x213ADFC Offset: 0x213ADFC VA: 0x213ADFC
	private void PrepareFresnelMaterial(uint IPCollabID) { }

	// RVA: 0x213AD30 Offset: 0x213AD30 VA: 0x213AD30
	private void ResetCurrentFresnelMaterial() { }

	// RVA: 0x213D42C Offset: 0x213D42C VA: 0x213D42C
	private void ReleaseFresnelMaterials() { }

	// RVA: 0x213CF50 Offset: 0x213CF50 VA: 0x213CF50
	private void ApplyFresnelMaterial(UMAData umaData, uint IPCollabID) { }

	// RVA: 0x213AC3C Offset: 0x213AC3C VA: 0x213AC3C
	private void ClearClickZone() { }

	// RVA: 0x213D718 Offset: 0x213D718 VA: 0x213D718
	private void HideClickZone() { }

	// RVA: 0x213CD24 Offset: 0x213CD24 VA: 0x213CD24
	private void StartClickZoneRefresh(uint IPCollabID) { }

	// RVA: 0x213D690 Offset: 0x213D690 VA: 0x213D690
	private void StopClickZoneRefresh() { }

	[IteratorStateMachine]
	// RVA: 0x213D8C0 Offset: 0x213D8C0 VA: 0x213D8C0
	private IEnumerator WaitAndRefreshClickZone(uint IPCollabID, uint avatarRefreshVersion) { }

	// RVA: 0x213D994 Offset: 0x213D994 VA: 0x213D994
	private bool TryGetAvatarRendererCenter(UIMaleAvatar maleAvatar, out Vector3 center) { }

	// RVA: 0x213DC7C Offset: 0x213DC7C VA: 0x213DC7C
	private void GetScreenRangeX(Transform relativeTo, out float minX, out float maxX) { }

	// RVA: 0x213DE2C Offset: 0x213DE2C VA: 0x213DE2C
	private void RefreshClickZone() { }

	// RVA: 0x213874C Offset: 0x213874C VA: 0x213874C
	private void GotoTab(int IPCollabID) { }

	// RVA: 0x21357D4 Offset: 0x21357D4 VA: 0x21357D4
	public void OnGotoBottomTab(EIPCollabItemType type, uint itemID = 0) { }

	// RVA: 0x213EC24 Offset: 0x213EC24 VA: 0x213EC24
	public void RefreshCurrentItemPreview(uint itemID) { }

	// RVA: 0x213ED08 Offset: 0x213ED08 VA: 0x213ED08
	private void RefreshCurrentItemState(uint itemID) { }

	// RVA: 0x213EF54 Offset: 0x213EF54 VA: 0x213EF54
	private void OnTabSelected(uint IPCollabID) { }

	// RVA: 0x213F348 Offset: 0x213F348 VA: 0x213F348
	private void CheckShowPoster() { }

	// RVA: 0x213F2DC Offset: 0x213F2DC VA: 0x213F2DC
	private void RefreshNewIPRedPoint() { }

	// RVA: 0x213F158 Offset: 0x213F158 VA: 0x213F158
	private EIPCollabItemType RefreshBottomTabById(uint IPCollabID) { }

	// RVA: 0x213EB50 Offset: 0x213EB50 VA: 0x213EB50
	private void RefreshAll(uint itemID = 0) { }

	// RVA: 0x213F578 Offset: 0x213F578 VA: 0x213F578
	private void RefreshPosterContainer() { }

	// RVA: 0x214085C Offset: 0x214085C VA: 0x214085C
	private void RefreshPosterPhoto() { }

	// RVA: 0x2140354 Offset: 0x2140354 VA: 0x2140354
	private void RefreshPosterChangeItems(int photoCount) { }

	// RVA: 0x21406C8 Offset: 0x21406C8 VA: 0x21406C8
	private void HidePosterChangeItems() { }

	// RVA: 0x2140A6C Offset: 0x2140A6C VA: 0x2140A6C
	public void OnPosterChangeItemClick(int index) { }

	// RVA: 0x21409C0 Offset: 0x21409C0 VA: 0x21409C0
	private bool CheckNeedShowPosterChangeTips() { }

	// RVA: 0x2140CA0 Offset: 0x2140CA0 VA: 0x2140CA0
	private void MarkPosterChangeTipsSeen() { }

	// RVA: 0x2140D0C Offset: 0x2140D0C VA: 0x2140D0C
	public bool CheckNeedShowDetailChangeSetTips() { }

	// RVA: 0x2140D78 Offset: 0x2140D78 VA: 0x2140D78
	public void MarkDetailChangeSetTipsSeen() { }

	// RVA: 0x213FFFC Offset: 0x213FFFC VA: 0x213FFFC
	private void RefreshLogo() { }

	// RVA: 0x2140218 Offset: 0x2140218 VA: 0x2140218
	private void RefreshBottomTabSelect() { }

	// RVA: 0x213F964 Offset: 0x213F964 VA: 0x213F964
	private void RefreshBG() { }

	// RVA: 0x213F794 Offset: 0x213F794 VA: 0x213F794
	private void RefreshRightBtnState() { }

	// RVA: 0x213FCE4 Offset: 0x213FCE4 VA: 0x213FCE4
	private void RefreshShowItem(uint itemID = 0) { }

	// RVA: 0x2141440 Offset: 0x2141440 VA: 0x2141440
	private void RefreshWeaponAndAnimationPreview(uint itemID = 0) { }

	// RVA: 0x214166C Offset: 0x214166C VA: 0x214166C
	private void RefreshOtherItemList() { }

	// RVA: 0x2141164 Offset: 0x2141164 VA: 0x2141164
	private void TempHidePreview() { }

	// RVA: 0x21411D4 Offset: 0x21411D4 VA: 0x21411D4
	private void CloseAvatarPreview() { }

	// RVA: 0x2140DE4 Offset: 0x2140DE4 VA: 0x2140DE4
	private void RefreshLikeBtnState() { }

	// RVA: 0x2141778 Offset: 0x2141778 VA: 0x2141778
	private void OnLikeBtnClick() { }

	// RVA: 0x21419E8 Offset: 0x21419E8 VA: 0x21419E8
	private void OnAvatarZoneClick(int index) { }

	// RVA: 0x2141D90 Offset: 0x2141D90 VA: 0x2141D90
	private void PlaceDetailTips(float avatarUIX) { }

	// RVA: 0x21421E0 Offset: 0x21421E0 VA: 0x21421E0
	private void OnBundleSetChanged(uint id, int avatarIndex) { }

	// RVA: 0x2142284 Offset: 0x2142284 VA: 0x2142284
	private void RefreshSingleAvatarBundle(int avatarIndex) { }

	// RVA: 0x214277C Offset: 0x214277C VA: 0x214277C
	private void PlayBundleSwitchEffect(int avatarIndex, CollabItemDesc defaultDesc) { }

	// RVA: 0x2142C94 Offset: 0x2142C94 VA: 0x2142C94
	private void OnFullScreenBtnClick() { }

	// RVA: 0x2143128 Offset: 0x2143128 VA: 0x2143128
	private void OnRecoverZoneBtnClick() { }

	// RVA: 0x2142FE0 Offset: 0x2142FE0 VA: 0x2142FE0
	private void SetFullScreenState(bool isFullScreen) { }

	[IteratorStateMachine]
	// RVA: 0x214318C Offset: 0x214318C VA: 0x214318C
	private IEnumerator FullScreenMoveCoroutine(bool isFullScreen) { }

	// RVA: 0x2143258 Offset: 0x2143258 VA: 0x2143258
	private void OnPosterBtnClick() { }

	// RVA: 0x21434FC Offset: 0x21434FC VA: 0x21434FC
	private void OnPosterCloseBtnClick() { }

	// RVA: 0x21435A0 Offset: 0x21435A0 VA: 0x21435A0
	private void OnGotoBtnClick() { }

	// RVA: 0x2143DC4 Offset: 0x2143DC4 VA: 0x2143DC4
	private void OnBuyBtnClick() { }

	// RVA: 0x2143E8C Offset: 0x2143E8C VA: 0x2143E8C
	private void OnOtherSwitchBtnClick() { }

	// RVA: 0x2143F2C Offset: 0x2143F2C VA: 0x2143F2C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2144278 Offset: 0x2144278 VA: 0x2144278 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x21442E0 Offset: 0x21442E0 VA: 0x21442E0 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2144340 Offset: 0x2144340 VA: 0x2144340 Slot: 119
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2144478 Offset: 0x2144478 VA: 0x2144478 Slot: 120
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21444E8 Offset: 0x21444E8 VA: 0x21444E8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2144834 Offset: 0x2144834 VA: 0x2144834 Slot: 121
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2144D40 Offset: 0x2144D40 VA: 0x2144D40 Slot: 122
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2144E2C Offset: 0x2144E2C VA: 0x2144E2C Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x2144ED0 Offset: 0x2144ED0 VA: 0x2144ED0
	public void .ctor() { }

	// RVA: 0x214527C Offset: 0x214527C VA: 0x214527C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x21453E4 Offset: 0x21453E4 VA: 0x21453E4
	private int <RefreshClickZone>b__112_0(int a, int b) { }

	[CompilerGenerated]
	// RVA: 0x214547C Offset: 0x214547C VA: 0x214547C
	private void <RefreshPosterPhoto>b__123_0() { }

	[CompilerGenerated]
	// RVA: 0x2145664 Offset: 0x2145664 VA: 0x2145664
	private void <RefreshLogo>b__131_0() { }

	// RVA: 0x214584C Offset: 0x214584C VA: 0x214584C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2145854 Offset: 0x2145854 VA: 0x2145854
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x214585C Offset: 0x214585C VA: 0x214585C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2145864 Offset: 0x2145864 VA: 0x2145864
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x214586C Offset: 0x214586C VA: 0x214586C
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17202
{

	// Fields
	public static readonly UIIPCollabController.<>c <>9; // 0x0
	public static Converter<BundleShowData, uint> <>9__153_0; // 0x8

	// Methods

	// RVA: 0x2145874 Offset: 0x2145874 VA: 0x2145874
	private static void .cctor() { }

	// RVA: 0x21458D8 Offset: 0x21458D8 VA: 0x21458D8
	public void .ctor() { }

	// RVA: 0x21458E0 Offset: 0x21458E0 VA: 0x21458E0
	internal uint <OnGotoBtnClick>b__153_0(BundleShowData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass100_0 // TypeDefIndex: 17203
{

	// Fields
	public UMAData umaData; // 0x10
	public UnityAction<UMAData> characterUpdatedCallback; // 0x18
	public uint IPCollabID; // 0x20
	public UIIPCollabController <>4__this; // 0x28

	// Methods

	// RVA: 0x21458F8 Offset: 0x21458F8 VA: 0x21458F8
	public void .ctor() { }

	// RVA: 0x2145900 Offset: 0x2145900 VA: 0x2145900
	internal void <ChangeAvatarMaterial>b__0(UMAData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 17204
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x21459A0 Offset: 0x21459A0 VA: 0x21459A0
	public void .ctor() { }

	// RVA: 0x21459A8 Offset: 0x21459A8 VA: 0x21459A8
	internal bool <RefreshWeaponAndAnimationPreview>b__0(uint item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 17205
{

	// Fields
	public IPCollabTabData tabData; // 0x10
	public UIIPCollabController <>4__this; // 0x18

	// Methods

	// RVA: 0x21459B8 Offset: 0x21459B8 VA: 0x21459B8
	public void .ctor() { }

	// RVA: 0x21459C0 Offset: 0x21459C0 VA: 0x21459C0
	internal void <InitLeftTab>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_1 // TypeDefIndex: 17206
{

	// Fields
	public CollabDesc subTab; // 0x10
	public UIIPCollabController.<>c__DisplayClass74_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x21459EC Offset: 0x21459EC VA: 0x21459EC
	public void .ctor() { }

	// RVA: 0x21459F4 Offset: 0x21459F4 VA: 0x21459F4
	internal void <InitLeftTab>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 17207
{

	// Fields
	public uint avatarRefreshVersion; // 0x10
	public UIIPCollabController <>4__this; // 0x18

	// Methods

	// RVA: 0x2145A28 Offset: 0x2145A28 VA: 0x2145A28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_1 // TypeDefIndex: 17208
{

	// Fields
	public uint refreshIPCollabID; // 0x10
	public UIIPCollabController.<>c__DisplayClass83_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x2145A30 Offset: 0x2145A30 VA: 0x2145A30
	public void .ctor() { }

	// RVA: 0x2145A38 Offset: 0x2145A38 VA: 0x2145A38
	internal void <RefreshAvatar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_2 // TypeDefIndex: 17209
{

	// Fields
	public List<ResourceID> downloadList; // 0x10
	public string downloadRefName; // 0x18
	public UIIPCollabController.<>c__DisplayClass83_0 CS$<>8__locals2; // 0x20

	// Methods

	// RVA: 0x2145A8C Offset: 0x2145A8C VA: 0x2145A8C
	public void .ctor() { }

	// RVA: 0x2145A94 Offset: 0x2145A94 VA: 0x2145A94
	internal void <RefreshAvatar>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 17210
{

	// Fields
	public UMAData umaData; // 0x10
	public UnityAction<UMAData> characterUpdatedCallback; // 0x18
	public uint avatarRefreshVersion; // 0x20
	public UIIPCollabController <>4__this; // 0x28
	public uint IPCollabID; // 0x30
	public bool needApplyFresnel; // 0x34

	// Methods

	// RVA: 0x2145E08 Offset: 0x2145E08 VA: 0x2145E08
	public void .ctor() { }

	// RVA: 0x2145E10 Offset: 0x2145E10 VA: 0x2145E10
	internal void <RegisterAvatarRefreshComplete>b__0(UMAData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FullScreenMoveCoroutine>d__150 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17211
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIIPCollabController <>4__this; // 0x20
	public bool isFullScreen; // 0x28
	private Vector3 <currentCameraPos>5__2; // 0x2C
	private Vector3 <currentlogoPos>5__3; // 0x38
	private Vector3 <targetCameraPos>5__4; // 0x44
	private Vector3 <targetlogoPos>5__5; // 0x50
	private float <minDeltaCamera>5__6; // 0x5C
	private int <minDeltaLogo>5__7; // 0x60
	private float <cameraMovePerFrame>5__8; // 0x64
	private int <logoMovePerFrame>5__9; // 0x68

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2145ED8 Offset: 0x2145ED8 VA: 0x2145ED8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2145F04 Offset: 0x2145F04 VA: 0x2145F04 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2145F08 Offset: 0x2145F08 VA: 0x2145F08 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2146324 Offset: 0x2146324 VA: 0x2146324 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x214632C Offset: 0x214632C VA: 0x214632C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x214636C Offset: 0x214636C VA: 0x214636C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitAndRefreshClickZone>d__109 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17212
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIIPCollabController <>4__this; // 0x20
	public uint avatarRefreshVersion; // 0x28
	public uint IPCollabID; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2146374 Offset: 0x2146374 VA: 0x2146374
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21463A0 Offset: 0x21463A0 VA: 0x21463A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21463A4 Offset: 0x21463A4 VA: 0x21463A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21464B0 Offset: 0x21464B0 VA: 0x21464B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21464B8 Offset: 0x21464B8 VA: 0x21464B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21464F8 Offset: 0x21464F8 VA: 0x21464F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitAvatarRefreshComplete>d__98 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17213
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint avatarRefreshVersion; // 0x20
	public UIIPCollabController <>4__this; // 0x28
	public uint IPCollabID; // 0x30
	public UMAData umaData; // 0x38
	public bool needApplyFresnel; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2146500 Offset: 0x2146500 VA: 0x2146500
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x214652C Offset: 0x214652C VA: 0x214652C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2146530 Offset: 0x2146530 VA: 0x2146530 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21466DC Offset: 0x21466DC VA: 0x21466DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21466E4 Offset: 0x21466E4 VA: 0x21466E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2146724 Offset: 0x2146724 VA: 0x2146724 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitAvatarRefreshTimeout>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17214
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint avatarRefreshVersion; // 0x20
	public UIIPCollabController <>4__this; // 0x28
	public uint IPCollabID; // 0x30
	private float <timeoutTime>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x214672C Offset: 0x214672C VA: 0x214672C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2146758 Offset: 0x2146758 VA: 0x2146758 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x214675C Offset: 0x214675C VA: 0x214675C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2146A18 Offset: 0x2146A18 VA: 0x2146A18 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2146A20 Offset: 0x2146A20 VA: 0x2146A20 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2146A60 Offset: 0x2146A60 VA: 0x2146A60 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILegendClothVaultController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 22491
{

	// Fields
	private UILegendClothVaultView m_View; // 0x128
	private UIModelInventory m_ModelInventory; // 0x130
	private UIModelAvatar m_ModelAvatar; // 0x138
	private LegendClothVaultPageType m_PageType; // 0x140
	private LegendClothVaultIntroductionSubType m_SubType; // 0x144
	private uint m_LegendId; // 0x148
	private bool m_IsMatchGender; // 0x14C
	private bool m_IsBothGender; // 0x14D
	private LegendClothVaultSexChangeType m_SexChangeType; // 0x150
	private const float MoveLeftPixel = -0.35;
	private const float MiddlePixel = 0.15;
	private const float MoveLeftPixelUI = -200;
	private const float MiddlePixelUI = 94;
	private const float MoveLeftPixelBG = -294;
	private const float MiddlePixelBG = 0;
	private const int DefaultShowLegendType = 1;
	private const uint InvalidClothId = 0;
	private const uint DefaultAvatarIdFemale = 101000018;
	private const uint DefaultAvatarIdMale = 102000007;
	private const string HasSeenEnterVFXKey = "HasSeenEnterVFX_{0}_{1}";
	private uint m_ChoosingColorLevel; // 0x154
	private GameObject m_GoMixCamera; // 0x158
	private UIMaleAvatar m_Avatar; // 0x160
	private Vector2 m_BgCdnSceneSize; // 0x168
	private Vector3 m_AvatarLeftPos; // 0x170
	private Vector3 m_AvatarMidPos; // 0x17C
	private UIModelAvatarBase.EWardrobeType m_ChoosingWardrobeType; // 0x188
	private Dictionary<int, UILegendClothVaultSlotItemController> m_SlotItems; // 0x190
	private HashSet<int> m_LegendSlotTypes; // 0x198
	private List<LegendClothData> m_ColorPanelData; // 0x1A0
	private UIGrid m_ColorPanelComponentGrid; // 0x1A8
	private static readonly UIModelAvatarBase.EWardrobeType[] LegendSlotTypes; // 0x0
	private Dictionary<int, UISprite> m_DictSlotSpriteCurrentColor; // 0x1B0
	private UITexture m_BgCdnTexture; // 0x1B8
	private Coroutine m_MovingAvatarCoroutine; // 0x1C0
	private UILegendClothVaultController.ShowingSubPage m_CurrentSubPage; // 0x1C8
	private static List<string> UI3DOBJECT_NAMES; // 0x8
	private UINewDownloadInfoController m_DownloadCtrl; // 0x1D0
	private HashSet<ResVersionInfo.FileInfo> m_NeedDownloadFileInfoList; // 0x1D8
	private UIStandardItemMiniController m_StandardItemCtrl; // 0x1E0
	private List<LegendClothPrivilege> m_LegendClothPrivilegeList; // 0x1E8
	private uint m_GoPos; // 0x1F0
	private string m_SubGopos; // 0x1F8
	private bool m_NeedLegendClothOptionDownLoad; // 0x200
	private bool m_IsHideAvatar; // 0x201
	private UILoadingCardController m_LoadingCardCtrl; // 0x208
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x210
	private LegendClothVaultFeature m_CurFeatureType; // 0x218
	private LegendClothPrivilege m_CurFeatureData; // 0x220
	private LegendClothData m_BaseClothData; // 0x228
	private bool m_IsUsingGachaCustomizedBackground; // 0x230
	private uint m_CurCustomizedBackgroundType; // 0x234
	private UIGachaContentCustomizedBackgroundBaseController m_GachaCustomizedBackgroundCtrl; // 0x238
	private GameObject m_SwitchVFX; // 0x240
	private uint m_EndPreviewPrivilegeDelayCall; // 0x248
	private GameObject m_SilverbladeEntryVFX; // 0x250
	private uint m_SilverbladeEntryVFXTicket; // 0x258

	// Methods

	// RVA: 0x3B1BBD0 Offset: 0x3B1BBD0 VA: 0x3B1BBD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B1BC7C Offset: 0x3B1BC7C VA: 0x3B1BC7C Slot: 73
	public override List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3B1BD30 Offset: 0x3B1BD30 VA: 0x3B1BD30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B1CED8 Offset: 0x3B1CED8 VA: 0x3B1CED8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B1D4E8 Offset: 0x3B1D4E8 VA: 0x3B1D4E8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3B1D890 Offset: 0x3B1D890 VA: 0x3B1D890 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3B1E834 Offset: 0x3B1E834 VA: 0x3B1E834
	private void SetCdnPosX(float x) { }

	// RVA: 0x3B1E970 Offset: 0x3B1E970 VA: 0x3B1E970 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B1F238 Offset: 0x3B1F238 VA: 0x3B1F238 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B1ED30 Offset: 0x3B1ED30 VA: 0x3B1ED30
	public void SetData(LegendClothVaultPageType pageType, uint legendId = 1, LegendClothVaultIntroductionSubType subType = 0) { }

	// RVA: 0x3B1E258 Offset: 0x3B1E258 VA: 0x3B1E258
	private void RefreshView() { }

	// RVA: 0x3B1CC5C Offset: 0x3B1CC5C VA: 0x3B1CC5C
	private void InitAvatarAndCamera() { }

	// RVA: 0x3B22100 Offset: 0x3B22100 VA: 0x3B22100
	private void InitAvatar() { }

	// RVA: 0x3B2240C Offset: 0x3B2240C VA: 0x3B2240C
	private uint GetPreviewAvatarID() { }

	// RVA: 0x3B1CE38 Offset: 0x3B1CE38 VA: 0x3B1CE38
	private void PrepareSlotItems() { }

	// RVA: 0x3B224D8 Offset: 0x3B224D8 VA: 0x3B224D8
	private void PrepareSlotItem(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x3B1DD20 Offset: 0x3B1DD20 VA: 0x3B1DD20
	private bool IfMatchGender() { }

	// RVA: 0x3B1DEA0 Offset: 0x3B1DEA0 VA: 0x3B1DEA0
	private bool IfBothGender() { }

	// RVA: 0x3B20F0C Offset: 0x3B20F0C VA: 0x3B20F0C
	private void RefreshColorPanelColors(List<LegendClothData> data) { }

	// RVA: 0x3B22790 Offset: 0x3B22790 VA: 0x3B22790
	private void RefreshColorPanelColorsVisible() { }

	// RVA: 0x3B229C8 Offset: 0x3B229C8 VA: 0x3B229C8
	private void RefreshColorPanelUnlockRank(uint level) { }

	// RVA: 0x3B22D78 Offset: 0x3B22D78 VA: 0x3B22D78
	private void OnBtnColorPanelClick() { }

	// RVA: 0x3B23030 Offset: 0x3B23030 VA: 0x3B23030
	private void OnBtnHideColorPanelClick() { }

	// RVA: 0x3B233EC Offset: 0x3B233EC VA: 0x3B233EC
	private void OnBtnPurchaseClick() { }

	// RVA: 0x3B234AC Offset: 0x3B234AC VA: 0x3B234AC
	private void OnBtnObtainClick() { }

	// RVA: 0x3B236D8 Offset: 0x3B236D8 VA: 0x3B236D8
	private void OnBtnConfirmClick() { }

	// RVA: 0x3B23E04 Offset: 0x3B23E04 VA: 0x3B23E04
	private bool CheckHaveHadAllSlotClothes() { }

	// RVA: 0x3B24370 Offset: 0x3B24370 VA: 0x3B24370
	private void OnFeatureShow(UiLegendClothVaultFeatureShowContext data) { }

	// RVA: 0x3B24EB8 Offset: 0x3B24EB8 VA: 0x3B24EB8
	private void SetFeatureDescData(LegendClothVaultFeature featureType, LegendClothPrivilege featureData) { }

	// RVA: 0x3B2519C Offset: 0x3B2519C VA: 0x3B2519C
	private void SetBottomRightState(LegendClothPrivilege featureData) { }

	// RVA: 0x3B22FAC Offset: 0x3B22FAC VA: 0x3B22FAC
	private void MoveAvatarLeft() { }

	// RVA: 0x3B23140 Offset: 0x3B23140 VA: 0x3B23140
	private void MoveAvatarMiddle(bool isShowLoopVFXAfterMove = false) { }

	[IDTag(1)]
	// RVA: 0x3B1DFF0 Offset: 0x3B1DFF0 VA: 0x3B1DFF0
	private void SetAvatarPos(float x, float uix, float bgx, bool instant = false, bool isShowLoopVFXAfterMove = false) { }

	[IteratorStateMachine]
	// RVA: 0x3B25624 Offset: 0x3B25624 VA: 0x3B25624
	private IEnumerator MoveAvatar(float x, float uix, float bgx, bool isShowLoopVFXAfterMove = false) { }

	// RVA: 0x3B215D4 Offset: 0x3B215D4 VA: 0x3B215D4
	private void SwitchPage(UILegendClothVaultController.ShowingSubPage showType) { }

	[IDTag(0)]
	// RVA: 0x3B24B54 Offset: 0x3B24B54 VA: 0x3B24B54
	private void SetAvatarPos(bool inputEnable, bool resetRotation) { }

	// RVA: 0x3B1FDAC Offset: 0x3B1FDAC VA: 0x3B1FDAC
	private void RefreshPropertyContainer() { }

	// RVA: 0x3B25958 Offset: 0x3B25958 VA: 0x3B25958
	private void OnBtnSlotChooseClick(UiLegendClothVaultClickSlotContext ctx) { }

	// RVA: 0x3B1F688 Offset: 0x3B1F688 VA: 0x3B1F688
	private void TakeOnAll(int level = 0) { }

	// RVA: 0x3B26068 Offset: 0x3B26068 VA: 0x3B26068
	private void RefreshColorPanelSlotAllCurrentColor() { }

	// RVA: 0x3B25FA8 Offset: 0x3B25FA8 VA: 0x3B25FA8
	private void CheckWearingAndTakeOnByLevel(UIModelAvatarBase.EWardrobeType slot, int level) { }

	// RVA: 0x3B25EB4 Offset: 0x3B25EB4 VA: 0x3B25EB4
	private void TakeOnByLevel(UIModelAvatarBase.EWardrobeType slot, int level) { }

	// RVA: 0x3B26750 Offset: 0x3B26750 VA: 0x3B26750
	private void ClearSlotForMissingLevel(UIModelAvatarBase.EWardrobeType slot) { }

	// RVA: 0x3B1F364 Offset: 0x3B1F364 VA: 0x3B1F364
	private void RefreshLegendSlotTypes() { }

	// RVA: 0x3B22C9C Offset: 0x3B22C9C VA: 0x3B22C9C
	private bool LevelHasSlot(int level, UIModelAvatarBase.EWardrobeType slot) { }

	// RVA: 0x3B24038 Offset: 0x3B24038 VA: 0x3B24038
	private bool IsLegendCloth(uint clothId) { }

	// RVA: 0x3B25A48 Offset: 0x3B25A48 VA: 0x3B25A48
	private void TakeOnById(UIModelAvatarBase.EWardrobeType slot, uint itemId, int level) { }

	// RVA: 0x3B208C8 Offset: 0x3B208C8 VA: 0x3B208C8
	private void RefreshShowingPreviewAvatarCloth() { }

	// RVA: 0x3B268B0 Offset: 0x3B268B0 VA: 0x3B268B0
	private void RefreshSlotPanel() { }

	// RVA: 0x3B27468 Offset: 0x3B27468 VA: 0x3B27468
	private void OnBtnSlotCancelClick(int wardrobeType, uint clothId) { }

	[IDTag(1)]
	// RVA: 0x3B1D82C Offset: 0x3B1D82C VA: 0x3B1D82C
	private void OnAnimExit() { }

	[IDTag(0)]
	// RVA: 0x3B27790 Offset: 0x3B27790 VA: 0x3B27790
	private void OnAnimExit(UiEmoteAnimEndContext ctx) { }

	// RVA: 0x3B27568 Offset: 0x3B27568 VA: 0x3B27568
	private void TakeOff(UIModelAvatarBase.EWardrobeType slot) { }

	// RVA: 0x3B27110 Offset: 0x3B27110 VA: 0x3B27110
	private bool CheckHaveWearing() { }

	// RVA: 0x3B272E4 Offset: 0x3B272E4 VA: 0x3B272E4
	private void RefreshConfirmBtn() { }

	// RVA: 0x3B27858 Offset: 0x3B27858 VA: 0x3B27858
	private void OnSwitchColor(UiLegendClothVaultColorPickContext ctx) { }

	// RVA: 0x3B27944 Offset: 0x3B27944 VA: 0x3B27944
	private void OnBtnColorPanelComponentHairClick() { }

	// RVA: 0x3B279A8 Offset: 0x3B279A8 VA: 0x3B279A8
	private void OnBtnColorPanelComponentFaceClick() { }

	// RVA: 0x3B27A0C Offset: 0x3B27A0C VA: 0x3B27A0C
	private void OnBtnColorPanelComponentHeadAdditiveClick() { }

	// RVA: 0x3B27A70 Offset: 0x3B27A70 VA: 0x3B27A70
	private void OnBtnColorPanelComponentChestClick() { }

	// RVA: 0x3B27AD4 Offset: 0x3B27AD4 VA: 0x3B27AD4
	private void OnBtnColorPanelComponentLegsClick() { }

	// RVA: 0x3B27B38 Offset: 0x3B27B38 VA: 0x3B27B38
	private void OnBtnColorPanelComponentFeetClick() { }

	// RVA: 0x3B27B9C Offset: 0x3B27B9C VA: 0x3B27B9C
	private void OnBtnColorPanelComponentAllClick() { }

	// RVA: 0x3B27C00 Offset: 0x3B27C00 VA: 0x3B27C00
	public void OnGotoCharaBtnClick() { }

	// RVA: 0x3B27CA8 Offset: 0x3B27CA8 VA: 0x3B27CA8
	private void OnGotoVaultBtnClick() { }

	// RVA: 0x3B27DA0 Offset: 0x3B27DA0 VA: 0x3B27DA0
	private void OnShowMvpAnimBtnClick() { }

	// RVA: 0x3B27FE0 Offset: 0x3B27FE0 VA: 0x3B27FE0
	private void OnSexChangeBtnClick() { }

	// RVA: 0x3B280DC Offset: 0x3B280DC VA: 0x3B280DC
	private void CloseAction() { }

	// RVA: 0x3B25728 Offset: 0x3B25728 VA: 0x3B25728
	private void PickChoosingWardrobeType(UIModelAvatarBase.EWardrobeType choosingType) { }

	// RVA: 0x3B26A38 Offset: 0x3B26A38 VA: 0x3B26A38
	private void RefreshColorPanelComponentStates() { }

	// RVA: 0x3B28178 Offset: 0x3B28178 VA: 0x3B28178
	private void RepositionColorPanelComponentGrid() { }

	// RVA: 0x3B27044 Offset: 0x3B27044 VA: 0x3B27044
	private void RefreshColorPanelColorStates() { }

	// RVA: 0x3B1F7A4 Offset: 0x3B1F7A4 VA: 0x3B1F7A4
	private bool SlotHaveItem(UIModelAvatarBase.EWardrobeType slotType) { }

	// RVA: 0x3B21228 Offset: 0x3B21228 VA: 0x3B21228
	private void RefreshRankDescState() { }

	// RVA: 0x3B264CC Offset: 0x3B264CC VA: 0x3B264CC
	private bool IsWearingWardrobeAtSlot(UIModelAvatarBase.EWardrobeType slotType) { }

	// RVA: 0x3B248E4 Offset: 0x3B248E4 VA: 0x3B248E4
	public void ShowMotionWithAnimAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true, bool playIdleAlternate = true) { }

	// RVA: 0x3B28294 Offset: 0x3B28294 VA: 0x3B28294
	private void OnAvatarInitReady(bool isLocal) { }

	// RVA: 0x3B21EE8 Offset: 0x3B21EE8 VA: 0x3B21EE8
	public void HideAvatar() { }

	// RVA: 0x3B22004 Offset: 0x3B22004 VA: 0x3B22004
	public void RecoverAvatar() { }

	// RVA: 0x3B24CC4 Offset: 0x3B24CC4 VA: 0x3B24CC4
	public void ShowLoadingCardAndHideAvatar(uint cardId) { }

	// RVA: 0x3B1D770 Offset: 0x3B1D770 VA: 0x3B1D770
	public void ReCoverAvatarAndHideLoadingCard() { }

	// RVA: 0x3B212B8 Offset: 0x3B212B8 VA: 0x3B212B8
	public void RefreshlaunchTag(uint legendId) { }

	// RVA: 0x3B1E694 Offset: 0x3B1E694 VA: 0x3B1E694
	private void RefreshBgVFX() { }

	// RVA: 0x3B1FA78 Offset: 0x3B1FA78 VA: 0x3B1FA78
	private void RefreshTitle() { }

	// RVA: 0x3B201C8 Offset: 0x3B201C8 VA: 0x3B201C8
	private void RefreshDownloadState(string title) { }

	// RVA: 0x3B1F8E0 Offset: 0x3B1F8E0 VA: 0x3B1F8E0
	private void RefreshGachaCustomizedBackground(uint type) { }

	// RVA: 0x3B2834C Offset: 0x3B2834C VA: 0x3B2834C
	private UIGachaContentCustomizedBackgroundBaseController SetEclipseCustomizedBackground() { }

	// RVA: 0x3B28730 Offset: 0x3B28730 VA: 0x3B28730
	private UIGachaContentCustomizedBackgroundBaseController SetSilverbladeCustomizedBackground() { }

	// RVA: 0x3B28B54 Offset: 0x3B28B54 VA: 0x3B28B54
	private void HideUIContent() { }

	// RVA: 0x3B1F150 Offset: 0x3B1F150 VA: 0x3B1F150
	private void ShowUIContent() { }

	// RVA: 0x3B28BF8 Offset: 0x3B28BF8 VA: 0x3B28BF8
	private void TryShowSkipPanel() { }

	// RVA: 0x3B25520 Offset: 0x3B25520 VA: 0x3B25520
	private void ShowLoopVFX() { }

	// RVA: 0x3B231C8 Offset: 0x3B231C8 VA: 0x3B231C8
	private void ShowSwitchVFX() { }

	// RVA: 0x3B28E68 Offset: 0x3B28E68 VA: 0x3B28E68
	private void ShowSilverbladeEntryVFX() { }

	// RVA: 0x3B290F0 Offset: 0x3B290F0 VA: 0x3B290F0
	private void OnSilverbladeEntryVFXLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x3B1D3DC Offset: 0x3B1D3DC VA: 0x3B1D3DC
	private void HideSilverbladeEntryVFX() { }

	// RVA: 0x3B25390 Offset: 0x3B25390 VA: 0x3B25390
	private void EndPreviewPrivilege(bool isDelay = false) { }

	// RVA: 0x3B29290 Offset: 0x3B29290 VA: 0x3B29290
	private void OnGachaCustomizedBackgroundMaskBtnClick() { }

	// RVA: 0x3B29348 Offset: 0x3B29348 VA: 0x3B29348 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3B294B0 Offset: 0x3B294B0 VA: 0x3B294B0 Slot: 61
	public override void OnCloseAllPopupWindows() { }

	// RVA: 0x3B29624 Offset: 0x3B29624 VA: 0x3B29624
	public void .ctor() { }

	// RVA: 0x3B29778 Offset: 0x3B29778 VA: 0x3B29778
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3B2990C Offset: 0x3B2990C VA: 0x3B2990C
	private bool <OnNavigationShowed>b__62_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x3B29930 Offset: 0x3B29930 VA: 0x3B29930
	private bool <SetData>b__66_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x3B29954 Offset: 0x3B29954 VA: 0x3B29954
	private void <RefreshTitle>b__141_0() { }

	[CompilerGenerated]
	// RVA: 0x3B299E4 Offset: 0x3B299E4 VA: 0x3B299E4
	private void <EndPreviewPrivilege>b__154_0() { }

	// RVA: 0x3B299EC Offset: 0x3B299EC VA: 0x3B299EC
	public List<string> <>iFixBaseProxy_GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3B299F4 Offset: 0x3B299F4 VA: 0x3B299F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B299FC Offset: 0x3B299FC VA: 0x3B299FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3B29A04 Offset: 0x3B29A04 VA: 0x3B29A04
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3B29A0C Offset: 0x3B29A0C VA: 0x3B29A0C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3B29A14 Offset: 0x3B29A14 VA: 0x3B29A14
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3B29A1C Offset: 0x3B29A1C VA: 0x3B29A1C
	public void <>iFixBaseProxy_OnCloseAllPopupWindows() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShowingSubPage // TypeDefIndex: 22487
{

	// Fields
	public int value__; // 0x0
	public const UILegendClothVaultController.ShowingSubPage Main = 0;
	public const UILegendClothVaultController.ShowingSubPage ColorPanelPage = 1;
	public const UILegendClothVaultController.ShowingSubPage Feature = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22488
{

	// Fields
	public static readonly UILegendClothVaultController.<>c <>9; // 0x0
	public static Action <>9__82_0; // 0x8

	// Methods

	// RVA: 0x3B29C7C Offset: 0x3B29C7C VA: 0x3B29C7C
	private static void .cctor() { }

	// RVA: 0x3B29CE0 Offset: 0x3B29CE0 VA: 0x3B29CE0
	public void .ctor() { }

	// RVA: 0x3B29CE8 Offset: 0x3B29CE8 VA: 0x3B29CE8
	internal void <OnBtnConfirmClick>b__82_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 22489
{

	// Fields
	public List<ResourceID> listResNeedDownload; // 0x10
	public UILegendClothVaultController <>4__this; // 0x18
	public string title; // 0x20

	// Methods

	// RVA: 0x3B29D80 Offset: 0x3B29D80 VA: 0x3B29D80
	public void .ctor() { }

	// RVA: 0x3B29D88 Offset: 0x3B29D88 VA: 0x3B29D88
	internal void <RefreshDownloadState>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveAvatar>d__90 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22490
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILegendClothVaultController <>4__this; // 0x20
	public float x; // 0x28
	public float uix; // 0x2C
	public float bgx; // 0x30
	public bool isShowLoopVFXAfterMove; // 0x34
	private Vector3 <pos>5__2; // 0x38
	private Vector3 <panelPos>5__3; // 0x44
	private float <cdnPosX>5__4; // 0x50
	private float <minDeltaX>5__5; // 0x54
	private int <minDeltaUIX>5__6; // 0x58
	private float <movePerFrame>5__7; // 0x5C
	private int <panelMovePerFrame>5__8; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B2A1A8 Offset: 0x3B2A1A8 VA: 0x3B2A1A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B2A1D4 Offset: 0x3B2A1D4 VA: 0x3B2A1D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B2A1D8 Offset: 0x3B2A1D8 VA: 0x3B2A1D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B2A634 Offset: 0x3B2A634 VA: 0x3B2A634 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B2A63C Offset: 0x3B2A63C VA: 0x3B2A63C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B2A67C Offset: 0x3B2A67C VA: 0x3B2A67C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITailorMainPageController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 19272
{

	// Fields
	private uint m_TailorID; // 0x14C
	private TailorSettingDesc m_TailorSettingDesc; // 0x150
	private List<TailorUnlockDesc> m_TailorUnlockDesc; // 0x158
	private ETailorState m_TailorState; // 0x160
	private ETailorClothUnlockType m_TailorClothUnlockType; // 0x164
	private List<TailorItemInfo> m_TailorBundleList; // 0x168
	private List<TailorItemInfo> m_TailorCollectionItems; // 0x170
	private List<TailorItemInfo> m_TailorSpecialEffectsItems; // 0x178
	private Dictionary<byte, TailorClothInfo> m_TailorClothDict; // 0x180
	private Dictionary<byte, UIGrid> m_TailorSingleClothGridDict; // 0x188
	private Dictionary<byte, UIGrid> m_TailorBundleClothGridDict; // 0x190
	private UIModelTailor m_ModelTailor; // 0x198
	private UITailorMainPageView m_View; // 0x1A0
	private TailorLockBar m_CollectionLockBar; // 0x1A8
	private TailorLockBar m_SpecialEffectLockBar; // 0x1B0
	private TailorLockBar m_ClothLockBarOutScrollView; // 0x1B8
	private TailorLockBar m_CollectionBarOutScollView; // 0x1C0
	private TailorLockBar m_SpecialEffectBarOutScorllView; // 0x1C8
	private float m_PanelBottomPoint; // 0x1D0
	private bool m_DisplayAll; // 0x1D4
	private TailorItemInfo m_SelectItemInfo; // 0x1D8
	private TailorUnlockDesc m_BaseSetUnlockDesc; // 0x1E0
	private UIModelInventory m_ModelInventory; // 0x1E8
	private List<UITailorItemController> m_TailorBundleItemList; // 0x1F0
	private Dictionary<byte, List<UITailorItemController>> m_TailorSingleClothItemDict; // 0x1F8
	private List<UITailorItemController> m_TailorCollectionItemList; // 0x200
	private List<UITailorItemController> m_TailorSpecialEffectItemList; // 0x208
	private UIModelMall m_ModelMall; // 0x210
	private UINavigationData m_LastNavigationData; // 0x218
	private Dictionary<byte, TailorSlot> m_TailorSlotObjDict; // 0x220
	private UIEvoGunTokenChangeSecondConfirm m_TokenChangeSecondConfirmCtrl; // 0x228
	private bool m_GenderMatch; // 0x230
	private uint m_PreviewAvatarID; // 0x234
	private Dictionary<byte, List<UITailorClothItemController>> m_TailorBundleClothItemList; // 0x238
	private const string TOKENFORMAT = "{0}/{1}";
	private const string TOKENNOTENOUGHFORMAT = "[FF0000]{0}[-]/{1}";
	private bool m_UnlockPopupWindowFinish; // 0x240
	private RewardWndCfg m_RewardWndCfg; // 0x248
	private bool m_UnlockTcpNotify; // 0x250
	private ETailorUnlockTokenType m_UnlockTokenState; // 0x254
	private UICountDownController m_TailorCountCtrl; // 0x258
	private UICountDownController m_NormalTailorCountCtrl; // 0x260

	// Methods

	// RVA: 0x2B16924 Offset: 0x2B16924 VA: 0x2B16924 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B17738 Offset: 0x2B17738 VA: 0x2B17738
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B177E4 Offset: 0x2B177E4 VA: 0x2B177E4 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2B17844 Offset: 0x2B17844 VA: 0x2B17844 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2B178AC Offset: 0x2B178AC VA: 0x2B178AC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2B1A92C Offset: 0x2B1A92C VA: 0x2B1A92C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2B1A9AC Offset: 0x2B1A9AC VA: 0x2B1A9AC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B17FB4 Offset: 0x2B17FB4 VA: 0x2B17FB4
	private void InitDict() { }

	// RVA: 0x2B17E88 Offset: 0x2B17E88 VA: 0x2B17E88
	private void ClearData() { }

	// RVA: 0x2B181A0 Offset: 0x2B181A0 VA: 0x2B181A0
	private void ProcessData() { }

	// RVA: 0x2B1AA2C Offset: 0x2B1AA2C VA: 0x2B1AA2C
	private void ProcessSingleClothesData(TailorUnlockDesc desc) { }

	// RVA: 0x2B1AB4C Offset: 0x2B1AB4C VA: 0x2B1AB4C
	private void ProcessSetClothesData(TailorUnlockDesc desc) { }

	// RVA: 0x2B1B0B8 Offset: 0x2B1B0B8 VA: 0x2B1B0B8
	private void AddTailorClothItemInfoToList(uint ID, TailorUnlockDesc desc, bool isPlaceHolder, List<TailorItemInfo> list, TailorItemInfo.ETailorItemType itemType) { }

	// RVA: 0x2B185D8 Offset: 0x2B185D8 VA: 0x2B185D8
	private void RefreshView(bool refreshAvatar = true, bool refreshSlot = false, bool hideItemHighLightState = false, bool refreshStateUI = true) { }

	// RVA: 0x2B1B824 Offset: 0x2B1B824 VA: 0x2B1B824
	private void RefreshViewByNotify(bool refreshAvatar = false, bool refreshSlot = true) { }

	// RVA: 0x2B1B27C Offset: 0x2B1B27C VA: 0x2B1B27C
	private void RefreshStateUI() { }

	// RVA: 0x2B19708 Offset: 0x2B19708 VA: 0x2B19708
	private void RefreshItemList(bool hideItemHighLightState = false) { }

	// RVA: 0x2B1DAD0 Offset: 0x2B1DAD0 VA: 0x2B1DAD0
	private void RefreshTailorItemByCache(List<TailorItemInfo> dataList, List<UITailorItemController> itemList, UIGrid grid, bool hideItemHighLightState = false) { }

	// RVA: 0x2B1D778 Offset: 0x2B1D778 VA: 0x2B1D778
	private void RefreshClothesContainerActive(bool isBundle) { }

	// RVA: 0x2B1DE34 Offset: 0x2B1DE34 VA: 0x2B1DE34
	private bool ClothObjCanShow(byte wardrobeType, bool isBundle) { }

	// RVA: 0x2B18AE8 Offset: 0x2B18AE8 VA: 0x2B18AE8
	private void RefreshAvatar() { }

	// RVA: 0x2B1E33C Offset: 0x2B1E33C VA: 0x2B1E33C
	private void CopyBundleClothToPreviewDict(Dictionary<byte, TailorItemInfo> bundleClothDict) { }

	// RVA: 0x2B1E544 Offset: 0x2B1E544 VA: 0x2B1E544
	private void AddPreviewClothesInfo(byte type, TailorItemInfo info) { }

	// RVA: 0x2B1B330 Offset: 0x2B1B330 VA: 0x2B1B330
	private void RefreshSlot(List<byte> refreshSlotList) { }

	// RVA: 0x2B1DF48 Offset: 0x2B1DF48 VA: 0x2B1DF48
	private bool LobbyAvatarGenderMatch(CSSharedAvatarData avatarData, TailorPreviewData previewData) { }

	// RVA: 0x2B186D0 Offset: 0x2B186D0 VA: 0x2B186D0
	private void RefreshTopToken() { }

	// RVA: 0x2B1B758 Offset: 0x2B1B758 VA: 0x2B1B758
	private void RefreshTokenBoxEntrance() { }

	// RVA: 0x2B1E9E4 Offset: 0x2B1E9E4 VA: 0x2B1E9E4
	private void OnBtnExchangeRemainToken() { }

	// RVA: 0x2B1ECE0 Offset: 0x2B1ECE0 VA: 0x2B1ECE0 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2B1EF2C Offset: 0x2B1EF2C VA: 0x2B1EF2C
	private void OnLockBarClick(int value) { }

	// RVA: 0x2B1F140 Offset: 0x2B1F140 VA: 0x2B1F140
	private void DisplayBundleClothList(bool disPlayAll) { }

	// RVA: 0x2B1BB34 Offset: 0x2B1BB34 VA: 0x2B1BB34
	private void RefreshBundleClothItem() { }

	// RVA: 0x2B1F338 Offset: 0x2B1F338 VA: 0x2B1F338
	private void OnTailorItemClick(TailorItemInfo ctx) { }

	// RVA: 0x2B1E6C8 Offset: 0x2B1E6C8 VA: 0x2B1E6C8
	private void RefreshSlotsState() { }

	// RVA: 0x2B1FDC0 Offset: 0x2B1FDC0 VA: 0x2B1FDC0
	private void OnDisplayAllClick(UiTailorDisplayallClickContext ctx) { }

	// RVA: 0x2B1FE30 Offset: 0x2B1FE30 VA: 0x2B1FE30
	private void OnExchangeCurrencyBtnClick(UiTopBarToken1ClickContext data) { }

	// RVA: 0x2B20010 Offset: 0x2B20010 VA: 0x2B20010
	private void OnTailorLockClothSelect(TailorItemInfo ctx) { }

	// RVA: 0x2B20720 Offset: 0x2B20720 VA: 0x2B20720
	private void OnCommonRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x2B20910 Offset: 0x2B20910 VA: 0x2B20910
	private void OnTailorTokenBoxOpen(RewardWndCfg ctx) { }

	// RVA: 0x2B1D5CC Offset: 0x2B1D5CC VA: 0x2B1D5CC
	private void RefreshObtainInfo() { }

	// RVA: 0x2B1C4E0 Offset: 0x2B1C4E0 VA: 0x2B1C4E0
	private void RefreshUnlockInfo(bool needRefreshActive = true) { }

	// RVA: 0x2B1C184 Offset: 0x2B1C184 VA: 0x2B1C184
	private void RefreshConditionUnlockInfo() { }

	// RVA: 0x2B1CD20 Offset: 0x2B1CD20 VA: 0x2B1CD20
	private void RefreshGemUnlockInfo(bool needRefreshActive = true) { }

	// RVA: 0x2B1D17C Offset: 0x2B1D17C VA: 0x2B1D17C
	private void RefreshEquipBtn() { }

	// RVA: 0x2B1D460 Offset: 0x2B1D460 VA: 0x2B1D460
	private void HideAllStateUI() { }

	// RVA: 0x2B207C0 Offset: 0x2B207C0 VA: 0x2B207C0
	private void TryShowUnlockEffect() { }

	// RVA: 0x2B20980 Offset: 0x2B20980 VA: 0x2B20980
	private void OnObtainBtnClick() { }

	// RVA: 0x2B20ACC Offset: 0x2B20ACC VA: 0x2B20ACC
	private void OnToEquipBtnClick() { }

	// RVA: 0x2B20C00 Offset: 0x2B20C00 VA: 0x2B20C00
	private void OnUnlockBtnClick() { }

	// RVA: 0x2B20C68 Offset: 0x2B20C68 VA: 0x2B20C68
	private void OnGemUnlockBtnClick() { }

	// RVA: 0x2B200CC Offset: 0x2B200CC VA: 0x2B200CC
	private void ShowBundleUnlockWndWitchGems(TailorItemInfo tailorItemInfo, bool isBundleCloth = false) { }

	// RVA: 0x2B20CD0 Offset: 0x2B20CD0 VA: 0x2B20CD0
	private void OnTokenBoxBtnClick() { }

	// RVA: 0x2B2032C Offset: 0x2B2032C VA: 0x2B2032C
	private void ShowBundleUnlockWnd(TailorItemInfo tailorItemInfo, bool isBundleCloth = false) { }

	// RVA: 0x2B20EF8 Offset: 0x2B20EF8 VA: 0x2B20EF8
	private void OnConditionUnlockBtnClick() { }

	// RVA: 0x2B213F0 Offset: 0x2B213F0 VA: 0x2B213F0
	private void OnEquipBtnClick() { }

	// RVA: 0x2B21E38 Offset: 0x2B21E38 VA: 0x2B21E38
	private void OnCantEquipClick() { }

	// RVA: 0x2B21928 Offset: 0x2B21928 VA: 0x2B21928
	private void RequestEquipPreviewCloth() { }

	// RVA: 0x2B21FA4 Offset: 0x2B21FA4 VA: 0x2B21FA4 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2B22AD4 Offset: 0x2B22AD4 VA: 0x2B22AD4 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2B22BF0 Offset: 0x2B22BF0 VA: 0x2B22BF0
	private void Update() { }

	// RVA: 0x2B1E1D8 Offset: 0x2B1E1D8 VA: 0x2B1E1D8
	private TailorItemInfo FindTailorItemInfoInTailorClothDict(byte type, uint itemID) { }

	// RVA: 0x2B22EF0 Offset: 0x2B22EF0 VA: 0x2B22EF0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B23108 Offset: 0x2B23108 VA: 0x2B23108
	private void <RefreshUnlockInfo>b__82_0() { }

	[CompilerGenerated]
	// RVA: 0x2B23114 Offset: 0x2B23114 VA: 0x2B23114
	private void <RefreshGemUnlockInfo>b__84_0() { }

	[CompilerGenerated]
	// RVA: 0x2B23120 Offset: 0x2B23120 VA: 0x2B23120
	private void <RequestEquipPreviewCloth>b__98_0() { }

	// RVA: 0x2B2332C Offset: 0x2B2332C VA: 0x2B2332C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B23334 Offset: 0x2B23334 VA: 0x2B23334
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2B2333C Offset: 0x2B2333C VA: 0x2B2333C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2B23344 Offset: 0x2B23344 VA: 0x2B23344
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2B2334C Offset: 0x2B2334C VA: 0x2B2334C
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19269
{

	// Fields
	public static readonly UITailorMainPageController.<>c <>9; // 0x0
	public static Comparison<TailorUnlockDesc> <>9__46_0; // 0x8
	public static Predicate<TailorItemInfo> <>9__62_0; // 0x10

	// Methods

	// RVA: 0x2B23354 Offset: 0x2B23354 VA: 0x2B23354
	private static void .cctor() { }

	// RVA: 0x2B233B8 Offset: 0x2B233B8 VA: 0x2B233B8
	public void .ctor() { }

	// RVA: 0x2B233C0 Offset: 0x2B233C0 VA: 0x2B233C0
	internal int <OnNavigationShowed>b__46_0(TailorUnlockDesc x, TailorUnlockDesc y) { }

	// RVA: 0x2B2348C Offset: 0x2B2348C VA: 0x2B2348C
	internal bool <RefreshAvatar>b__62_0(TailorItemInfo c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass102_0 // TypeDefIndex: 19270
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x2B23628 Offset: 0x2B23628 VA: 0x2B23628
	public void .ctor() { }

	// RVA: 0x2B23630 Offset: 0x2B23630 VA: 0x2B23630
	internal bool <FindTailorItemInfoInTailorClothDict>b__0(TailorItemInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 19271
{

	// Fields
	public uint tokenItemID; // 0x10
	public uint generalTokenId; // 0x14

	// Methods

	// RVA: 0x2B23714 Offset: 0x2B23714 VA: 0x2B23714
	public void .ctor() { }

	// RVA: 0x2B2371C Offset: 0x2B2371C VA: 0x2B2371C
	internal void <RefreshTopToken>b__0() { }

	// RVA: 0x2B23810 Offset: 0x2B23810 VA: 0x2B23810
	internal void <RefreshTopToken>b__1() { }

	// RVA: 0x2B23904 Offset: 0x2B23904 VA: 0x2B23904
	internal void <RefreshTopToken>b__2() { }
}

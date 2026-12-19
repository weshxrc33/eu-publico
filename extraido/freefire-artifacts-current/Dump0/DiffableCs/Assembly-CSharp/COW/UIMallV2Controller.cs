// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2Controller : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 17677
{

	// Fields
	private UIMallV2View m_View; // 0x150
	private UIModelMall m_ModelMall; // 0x158
	private UIModelGift m_ModelGift; // 0x160
	private UIModelAvatar m_ModelAvatar; // 0x168
	private UIModelTailor m_ModelTailor; // 0x170
	private UIModelVeteran m_ModelVeteran; // 0x178
	private UIModelEvoPass m_ModelEvoPass; // 0x180
	private UIModelShoppingMall m_ModelShoppingMall; // 0x188
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0x190
	private UIModelHyperBook m_ModelHyperBook; // 0x198
	private UIModelWishList m_ModelWishList; // 0x1A0
	private UIModelMysteryShop m_ModelMysteryShop; // 0x1A8
	private bool m_DataInitialized; // 0x1B0
	private bool m_GiftDataInitialized; // 0x1B1
	private bool m_ExchangeDataInitialized; // 0x1B2
	private bool m_DiscountDataInitialized; // 0x1B3
	private bool m_StoreMultipleStuffReady; // 0x1B4
	private bool m_ShoppingMallDataInitialized; // 0x1B5
	private bool m_PrimeMallDetailInitialized; // 0x1B6
	private bool m_InitMall; // 0x1B7
	private bool m_InitDelayFinished; // 0x1B8
	private UINavigationData m_PendingNavigationData; // 0x1C0
	private bool m_IsInMall; // 0x1C8
	private bool m_NeedReturnToNewBieStore; // 0x1C9
	private UINavigationData m_LastNavigationData; // 0x1D0
	private uint navMallType; // 0x1D8
	private uint navFirstTabID; // 0x1DC
	private uint navSecondTabID; // 0x1E0
	private uint navMallItemId; // 0x1E4
	private List<uint> navMallItemIdList; // 0x1E8
	private uint navWeaponPageFilterType; // 0x1F0
	private uint navWeaponFilterId; // 0x1F4
	private uint m_CurrentMallType; // 0x1F8
	private uint m_CurFirstTabID; // 0x1FC
	private int m_CurFirstIndex; // 0x200
	private uint m_CurSecondTabID; // 0x204
	private int m_CurSecondTabIndex; // 0x208
	private uint m_CurSelectStoreID; // 0x20C
	private uint m_CurSelectItemID; // 0x210
	private uint m_SelectedPageID; // 0x214
	private EMallV2ItemSelectType m_CurrentPrimeSelectType; // 0x218
	private uint m_CurSelectPrimeCommdityId; // 0x21C
	private bool m_IsHyperBookAndNotBookItem; // 0x220
	private EGiftStore_BuddyType m_FriendType; // 0x224
	private EGiftSendSource m_GiftSource; // 0x228
	private UINavigationUtil.UINavigationFrom m_From; // 0x22C
	protected const string BUYBTNICON = "UI_Store_Btn_Buy";
	protected const string EXCHANGEBTNICON = "UI_Store_Btn_Exchange";
	protected const string GIFTBTNICON = "Icon_Chat_SendGift";
	private const string CLOSE_BTN_NAME = "UI_Common_Window_Close_Icon";
	private const string RETURN_BTN_NME = "UI_Icon_Return";
	private const uint MALLCDNBGNEARSUBTYPE = 4;
	private const uint MALLCDNBGMIDDLESUBTYPE = 5;
	private const uint MALLCDNBGFARSUBTYPE = 6;
	protected const uint CURRENCY_GREY = 285179775;
	protected const uint CLOTHPREVIEW_ICON_GREY = 285172322;
	protected Dictionary<int, BuyBtnInfo> m_BuyBtnInfoDict; // 0x230
	private UIMallV2PopMenuSmallControler m_LeftFilterPopMenu; // 0x238
	private UIMallV2PopMenuSmallControler m_RightFilterPopMenu; // 0x240
	private UIMallV2PopMenuSmallControler m_FullFilterPopMenu; // 0x248
	private List<StandardTabItemViewData> m_storeFirstTabViewData; // 0x250
	private List<StandardTabItemViewData> m_giftFirstTabViewData; // 0x258
	private Dictionary<uint, List<UIMallV2SecondTabItemViewData>> m_dicSecondTabViewData; // 0x260
	private UIMallV2DetailController m_CurrentDetailCtrl; // 0x268
	private UIMallV2ViewType m_LastViewType; // 0x270
	private Dictionary<int, UIMallV2DetailController> m_DetailCtrlDict; // 0x278
	private Dictionary<Type, Queue<UIEasyListItemController>> m_CachedUIMallItems; // 0x280
	private UIStandardTabController m_FirstTabCtrl; // 0x288
	private UIMallV2SecondTabController m_secondTabCtrl; // 0x290
	private List<uint> m_SortedFirstTabIds; // 0x298
	private List<uint> m_SortedSecondTabIds; // 0x2A0
	private bool m_PurchaseSuccess; // 0x2A8
	private bool m_RefreshListOnVisible; // 0x2A9
	private Dictionary<string, EventLogger.EventTypeItemExposed> m_ItemExposedCache; // 0x2B0
	private List<string> m_URLList; // 0x2B8
	private Dictionary<uint, KeyValuePair<string, uint>> m_MallCdnDic; // 0x2C0
	private uint m_LastAvatarId; // 0x2C8
	private bool m_ChangeAvatar; // 0x2CC
	private BuyBtnInfo m_BuyBtnInfo; // 0x2D0
	private float m_EnterTime; // 0x2D8
	private bool m_LoggedWaitNetTime; // 0x2DC
	public bool m_IsBgChange; // 0x2DD
	private bool m_IsPreviewClose; // 0x2DE
	private bool m_IsSubBGOpen; // 0x2DF
	private uint m_NewBieOfferRemindDelayCall; // 0x2E0
	private string m_SubBgCdnCache; // 0x2E8
	private bool m_IsPrimeShopOpen; // 0x2F0
	private bool m_IsShowGiftWishListTab; // 0x2F1
	private UIMallV2IntimacyProfileInfoController m_IntimacyProfileController; // 0x2F8
	private FriendInfo m_SelectFriendInfo; // 0x300
	private bool m_IsWishListDataReady; // 0x308
	private bool m_IsOwnedDataReady; // 0x309
	private bool m_IsPrimeOwnedDataReady; // 0x30A
	private bool m_IsShowMysteryMallDiscountLink; // 0x30B
	private bool m_IsShowLuckyWheelDiscountLink; // 0x30C
	private UIMallV2NormalContainerController m_NormalContainer; // 0x310
	private UIMallV2BoxCDNContainerController m_BoxCDNContainer; // 0x318
	private UIMallV2WeaponCDNContainerController m_WeaponCDNContainer; // 0x320
	private UIMallV2DiscountContainerController m_DiscountContainer; // 0x328
	private UIMallV2PrimeContainerController m_PrimeContainer; // 0x330
	private UIMallV2PrimeGiftContainerController m_PrimeGiftContainer; // 0x338
	private UIMallV2NewBieOfferContainerController m_NewBieOfferContainer; // 0x340
	private UIMallV2VeteranDiscountStoreContainerController m_VeteranDiscountContainer; // 0x348
	private UIMallV2ShoppingMallContainerController m_ShoppingMallContianer; // 0x350
	private UIMallV2GiftWishListContainerController m_GiftWishListContainer; // 0x358
	public static List<Type> InterestedModels; // 0x0
	private Dictionary<int, List<PopMenuData>> m_FilterPopMenuDict; // 0x360
	private Dictionary<uint, string> m_DictWeaponType2Text; // 0x368
	private Dictionary<uint, string> UIMallV2SortType2Text; // 0x370
	private Dictionary<uint, string> UIMallV2GenderType2Text; // 0x378
	private Dictionary<uint, string> UIMallV2AvatarType2Text; // 0x380
	private Dictionary<uint, string> UIMallV2WeaponTokenType2Text; // 0x388
	private bool m_IsDescendOrder; // 0x390
	protected Dictionary<int, PreviewTabInfo> m_ClothPreviewToggleDict; // 0x398
	protected Dictionary<int, uint> m_ClothToTabIdDict; // 0x3A0
	protected Dictionary<int, SlotClothInfo> m_SelectedClothDict; // 0x3A8
	protected Dictionary<int, SlotClothInfo> m_ViceSelectedClothDict; // 0x3B0
	private MallV2ClothPreviewData m_MaleClothPreviewData; // 0x3B8
	private MallV2ClothPreviewData m_FemaleClothPreviewData; // 0x3C0
	private bool m_IsFamel; // 0x3C8
	protected UIGrid m_PreviewIconGrid; // 0x3D0

	// Properties
	public UIMallV2PopMenuSmallControler LeftFilterPopMenu { get; }
	public UIMallV2PopMenuSmallControler RightFilterPopMenu { get; }
	public UIMallV2PopMenuSmallControler FullFilterPopMenu { get; }
	public UIMallV2IntimacyProfileInfoController IntimacyProfileController { get; }
	public FriendInfo SelectFriendInfo { get; }
	public UIMallV2NormalContainerController NormalContainer { get; }
	public UIMallV2BoxCDNContainerController BoxCDNContainer { get; }
	public UIMallV2WeaponCDNContainerController WeaponCDNContainer { get; }
	public UIMallV2DiscountContainerController DiscountContainer { get; }
	public UIMallV2PrimeContainerController PrimeContainer { get; }
	public UIMallV2PrimeGiftContainerController PrimeGiftContainer { get; }
	public UIMallV2NewBieOfferContainerController NewBieOfferContainer { get; }
	public UIMallV2VeteranDiscountStoreContainerController VeteranDiscountContainer { get; }
	public UIMallV2ShoppingMallContainerController ShoppingMallContianer { get; }
	public UIMallV2GiftWishListContainerController GiftWishListContainer { get; }
	public Dictionary<int, uint> ClothToTabIdDict { get; }
	private MallV2ClothPreviewData CurrentPreviewData { get; }
	public bool IsLobbyAvatar { get; }

	// Methods

	// RVA: 0x23A8DE4 Offset: 0x23A8DE4 VA: 0x23A8DE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x23A8E90 Offset: 0x23A8E90 VA: 0x23A8E90
	public UIMallV2PopMenuSmallControler get_LeftFilterPopMenu() { }

	// RVA: 0x23A8EF0 Offset: 0x23A8EF0 VA: 0x23A8EF0
	public UIMallV2PopMenuSmallControler get_RightFilterPopMenu() { }

	// RVA: 0x23A8F50 Offset: 0x23A8F50 VA: 0x23A8F50
	public UIMallV2PopMenuSmallControler get_FullFilterPopMenu() { }

	// RVA: 0x23A8FB0 Offset: 0x23A8FB0 VA: 0x23A8FB0
	public UIMallV2IntimacyProfileInfoController get_IntimacyProfileController() { }

	// RVA: 0x23A9174 Offset: 0x23A9174 VA: 0x23A9174
	public FriendInfo get_SelectFriendInfo() { }

	// RVA: 0x23A91D4 Offset: 0x23A91D4 VA: 0x23A91D4
	public UIMallV2NormalContainerController get_NormalContainer() { }

	// RVA: 0x23A9400 Offset: 0x23A9400 VA: 0x23A9400
	public UIMallV2BoxCDNContainerController get_BoxCDNContainer() { }

	// RVA: 0x23A962C Offset: 0x23A962C VA: 0x23A962C
	public UIMallV2WeaponCDNContainerController get_WeaponCDNContainer() { }

	// RVA: 0x23A9858 Offset: 0x23A9858 VA: 0x23A9858
	public UIMallV2DiscountContainerController get_DiscountContainer() { }

	// RVA: 0x23A99D0 Offset: 0x23A99D0 VA: 0x23A99D0
	public UIMallV2PrimeContainerController get_PrimeContainer() { }

	// RVA: 0x23A9B48 Offset: 0x23A9B48 VA: 0x23A9B48
	public UIMallV2PrimeGiftContainerController get_PrimeGiftContainer() { }

	// RVA: 0x23A9CC0 Offset: 0x23A9CC0 VA: 0x23A9CC0
	public UIMallV2NewBieOfferContainerController get_NewBieOfferContainer() { }

	// RVA: 0x23A9E38 Offset: 0x23A9E38 VA: 0x23A9E38
	public UIMallV2VeteranDiscountStoreContainerController get_VeteranDiscountContainer() { }

	// RVA: 0x23A9FB0 Offset: 0x23A9FB0 VA: 0x23A9FB0
	public UIMallV2ShoppingMallContainerController get_ShoppingMallContianer() { }

	// RVA: 0x23AA128 Offset: 0x23AA128 VA: 0x23AA128
	public UIMallV2GiftWishListContainerController get_GiftWishListContainer() { }

	// RVA: 0x23AA2A0 Offset: 0x23AA2A0 VA: 0x23AA2A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23AC60C Offset: 0x23AC60C VA: 0x23AC60C
	public static void BeforeInit() { }

	// RVA: 0x23AC754 Offset: 0x23AC754 VA: 0x23AC754
	private void InitFilterMenu() { }

	// RVA: 0x23ACD44 Offset: 0x23ACD44 VA: 0x23ACD44
	public void HideAllContainer() { }

	// RVA: 0x23AD1D4 Offset: 0x23AD1D4 VA: 0x23AD1D4
	public string GetPopMenuNameByType(UIMallV2FilterMenuType type, uint filterType) { }

	// RVA: 0x23AD324 Offset: 0x23AD324 VA: 0x23AD324
	public List<PopMenuData> GetPopMenuDatasByType(UIMallV2FilterMenuType type) { }

	// RVA: 0x23B0410 Offset: 0x23B0410 VA: 0x23B0410
	private void OnSortFilterBtnClick() { }

	// RVA: 0x23B04C8 Offset: 0x23B04C8 VA: 0x23B04C8
	private void SwitchSortOrde(bool isDescendOrder) { }

	// RVA: 0x23B053C Offset: 0x23B053C VA: 0x23B053C
	public void SetDescendBtnState(bool isDescendOrder) { }

	// RVA: 0x23AD89C Offset: 0x23AD89C VA: 0x23AD89C
	private List<PopMenuData> GenerateWeaponFilterData() { }

	// RVA: 0x23AE2C8 Offset: 0x23AE2C8 VA: 0x23AE2C8
	private List<PopMenuData> GenerateMeleeWeaponFilterData() { }

	// RVA: 0x23AE7F0 Offset: 0x23AE7F0 VA: 0x23AE7F0
	private List<PopMenuData> GenerateGrenadeeWeaponFilterData() { }

	// RVA: 0x23AD554 Offset: 0x23AD554 VA: 0x23AD554
	private List<PopMenuData> GenerateGnederFilterData() { }

	// RVA: 0x23AEC94 Offset: 0x23AEC94 VA: 0x23AEC94
	private List<PopMenuData> GenerateWeaponTokenFilterData() { }

	// RVA: 0x23AEFDC Offset: 0x23AEFDC VA: 0x23AEFDC
	private List<PopMenuData> GenerateAvatarFilterData() { }

	// RVA: 0x23AF4F0 Offset: 0x23AF4F0 VA: 0x23AF4F0
	private List<PopMenuData> GenerateNormalSortFilterData() { }

	// RVA: 0x23AF8A0 Offset: 0x23AF8A0 VA: 0x23AF8A0
	private List<PopMenuData> GenerateNoneQualitySortFilterData() { }

	// RVA: 0x23AFE1C Offset: 0x23AFE1C VA: 0x23AFE1C
	private List<PopMenuData> GenerateWeaponSortFilterData() { }

	// RVA: 0x23B06D4 Offset: 0x23B06D4 VA: 0x23B06D4
	private int SortPopMenuSort(PopMenuData x, PopMenuData y) { }

	// RVA: 0x23B08A0 Offset: 0x23B08A0 VA: 0x23B08A0
	private uint GetPopMenuSortPriority(uint sortType) { }

	// RVA: 0x23B0920 Offset: 0x23B0920 VA: 0x23B0920
	private void RefreshLeftFilterPopMenu() { }

	// RVA: 0x23B09C8 Offset: 0x23B09C8 VA: 0x23B09C8
	private void RefreshRightFilterPopMenu() { }

	// RVA: 0x23B0A70 Offset: 0x23B0A70 VA: 0x23B0A70
	private void RefreshFullFilterPopMenu() { }

	// RVA: 0x23B05D0 Offset: 0x23B05D0 VA: 0x23B05D0
	private void ConductFilterByIsDescend() { }

	// RVA: 0x23B0B18 Offset: 0x23B0B18 VA: 0x23B0B18
	private void ConductFilterByFilterType(object data) { }

	// RVA: 0x23B0C74 Offset: 0x23B0C74 VA: 0x23B0C74
	private void ConductFilterByWeaponId(object data) { }

	// RVA: 0x23B0DD0 Offset: 0x23B0DD0 VA: 0x23B0DD0
	private void ConductFilterBySortId(object data) { }

	// RVA: 0x23B0F2C Offset: 0x23B0F2C VA: 0x23B0F2C
	public Dictionary<int, uint> get_ClothToTabIdDict() { }

	// RVA: 0x23ABB34 Offset: 0x23ABB34 VA: 0x23ABB34
	protected void InitClothPreviewToggles() { }

	// RVA: 0x23B0FCC Offset: 0x23B0FCC VA: 0x23B0FCC
	protected void OnClothPreviewToggleClick() { }

	// RVA: 0x23B1B50 Offset: 0x23B1B50 VA: 0x23B1B50
	private void OnUnDressBtnClick() { }

	// RVA: 0x23B2B44 Offset: 0x23B2B44 VA: 0x23B2B44
	private uint GetCurrentTabClotId() { }

	// RVA: 0x23B2D50 Offset: 0x23B2D50 VA: 0x23B2D50
	public MallV2ClothPreviewData GetClothPreviewData(bool isFemale) { }

	// RVA: 0x23B14DC Offset: 0x23B14DC VA: 0x23B14DC
	private MallV2ClothPreviewData get_CurrentPreviewData() { }

	// RVA: 0x23B24B0 Offset: 0x23B24B0 VA: 0x23B24B0
	public bool get_IsLobbyAvatar() { }

	// RVA: 0x23B2DCC Offset: 0x23B2DCC VA: 0x23B2DCC
	private void RefreshClothPreviewTab(uint storeID, uint itemID) { }

	// RVA: 0x23B3354 Offset: 0x23B3354 VA: 0x23B3354
	private void RefreshClothPreview(uint storeID, uint itemID, MallV2ClothPreviewData previewData) { }

	// RVA: 0x23B3B1C Offset: 0x23B3B1C VA: 0x23B3B1C
	private PreviewTabInfo GetPreviewTab(string slotName) { }

	// RVA: 0x23B3D5C Offset: 0x23B3D5C VA: 0x23B3D5C
	public void OnHideClothesSlot(string slotName, bool hide) { }

	// RVA: 0x23B398C Offset: 0x23B398C VA: 0x23B398C
	protected void ReSetClothPreviewTabSprite(PreviewTabInfo tabInfo) { }

	// RVA: 0x23B3EB0 Offset: 0x23B3EB0 VA: 0x23B3EB0
	protected void SetMallController() { }

	// RVA: 0x23B4150 Offset: 0x23B4150 VA: 0x23B4150
	protected void SetSwitchClothPreviewBtnGroupVisible(bool visible) { }

	// RVA: 0x23B3074 Offset: 0x23B3074 VA: 0x23B3074
	private void RefreshClothPreviewTabOnSwith() { }

	// RVA: 0x23B430C Offset: 0x23B430C VA: 0x23B430C
	protected void SetClothPreviewTogglesInfo(Dictionary<int, SlotClothInfo> selectedClothDict, bool isSelectedSet) { }

	// RVA: 0x23B478C Offset: 0x23B478C VA: 0x23B478C Slot: 121
	protected virtual void SetClothPreviewTabInfo(PreviewTabInfo tabInfo, CSSharedItemData itemData) { }

	// RVA: 0x23B48C4 Offset: 0x23B48C4 VA: 0x23B48C4
	protected void OnSwitchClothPreviewBtnClick() { }

	// RVA: 0x23B427C Offset: 0x23B427C VA: 0x23B427C
	protected void SetSwithClothGenderBtnState(bool isSelfFemale) { }

	// RVA: 0x23B1560 Offset: 0x23B1560 VA: 0x23B1560
	protected void RefreshClothPreviewToggleState(Dictionary<int, SlotClothInfo> selectedClothDict, bool isSelectedSet = false, UIToggleButton tb) { }

	// RVA: 0x23B3A30 Offset: 0x23B3A30 VA: 0x23B3A30
	protected void FadeClothPreviewTabSprite(PreviewTabInfo tabInfo) { }

	// RVA: 0x23B2538 Offset: 0x23B2538 VA: 0x23B2538
	public void UpdateCloth(uint avatarId, uint selectClothes, uint[] clothes, bool addLobbyClothes, bool playClothesAnim, bool keepHairWhenSameAvatarId) { }

	// RVA: 0x23B2130 Offset: 0x23B2130 VA: 0x23B2130
	public List<uint> GetCurrentSelectedClothList(bool ingoreSet = false) { }

	// RVA: 0x23B1FF4 Offset: 0x23B1FF4 VA: 0x23B1FF4
	private void ResetPreviewTabInfo(PreviewTabInfo tabInfo) { }

	// RVA: 0x23B1F80 Offset: 0x23B1F80 VA: 0x23B1F80
	protected void UnSelectItem(uint itemID) { }

	// RVA: 0x23B49D0 Offset: 0x23B49D0 VA: 0x23B49D0
	protected void OnCommonWndFinish(RewardWndCfg cfg) { }

	// RVA: 0x23B4AA4 Offset: 0x23B4AA4 VA: 0x23B4AA4
	public void RefreshListOnStateChange() { }

	// RVA: 0x23B4B54 Offset: 0x23B4B54 VA: 0x23B4B54
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23B4BDC Offset: 0x23B4BDC VA: 0x23B4BDC
	public UIEasyListItemController GetMallItemController(Type itemType, Transform parent) { }

	// RVA: 0x23B4DD4 Offset: 0x23B4DD4 VA: 0x23B4DD4
	public void RecycleItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23AC1DC Offset: 0x23AC1DC VA: 0x23AC1DC
	private void InitProcessCdnBg() { }

	// RVA: 0x23B4FAC Offset: 0x23B4FAC VA: 0x23B4FAC
	private void DownLoadCDNTexture() { }

	// RVA: 0x23B5378 Offset: 0x23B5378 VA: 0x23B5378 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	[IteratorStateMachine]
	// RVA: 0x23B6908 Offset: 0x23B6908 VA: 0x23B6908
	private IEnumerator InitDelay() { }

	// RVA: 0x23B69BC Offset: 0x23B69BC VA: 0x23B69BC
	private void InitFirstTabData() { }

	// RVA: 0x23B700C Offset: 0x23B700C VA: 0x23B700C
	private void OnClickFirstTab(int index) { }

	// RVA: 0x23B738C Offset: 0x23B738C VA: 0x23B738C
	private UIMallV2DetailController GetCurrentDetailController(UIMallV2ViewType type) { }

	// RVA: 0x23B776C Offset: 0x23B776C VA: 0x23B776C
	private void SwitchMallType(uint mallType, bool autoSelect = true, bool isForce = false) { }

	// RVA: 0x23B7C98 Offset: 0x23B7C98 VA: 0x23B7C98
	private void LogLobbyPerformanceWaitNetTime() { }

	// RVA: 0x23B7D68 Offset: 0x23B7D68 VA: 0x23B7D68
	public void ReloadAndRefreshFirstTab() { }

	// RVA: 0x23B78BC Offset: 0x23B78BC VA: 0x23B78BC
	private void OnlyRefreshFirstTab() { }

	// RVA: 0x23B7E44 Offset: 0x23B7E44 VA: 0x23B7E44
	private void SwitchFirstTabId(uint firstTabId, bool autoSelect = true, bool isForce = false) { }

	// RVA: 0x23B7080 Offset: 0x23B7080 VA: 0x23B7080
	private void SwitchFirstTabIndex(int index, bool autoSelect = true, bool isForce = false) { }

	// RVA: 0x23B82B0 Offset: 0x23B82B0 VA: 0x23B82B0
	private void SwitchTopBarData(UIMallV2ViewType Type) { }

	// RVA: 0x23B843C Offset: 0x23B843C VA: 0x23B843C
	private static void GotoVeteranPage() { }

	// RVA: 0x23B85C4 Offset: 0x23B85C4 VA: 0x23B85C4
	public void SetBtnGroupContainerState(bool state) { }

	// RVA: 0x23B809C Offset: 0x23B809C VA: 0x23B809C
	private void OnlyRefreshSecondTab() { }

	// RVA: 0x23B8640 Offset: 0x23B8640 VA: 0x23B8640
	public void SwitchSecondTabId(uint secondTabId, bool autoSelect = true, bool isForce = false) { }

	// RVA: 0x23B87C0 Offset: 0x23B87C0 VA: 0x23B87C0
	public void SwitchSecondTabIndex(int index, bool autoSelect = true, bool isForce = false) { }

	// RVA: 0x23B86DC Offset: 0x23B86DC VA: 0x23B86DC
	private int SecondTabId2Index(uint secondTabId) { }

	// RVA: 0x23B7EE0 Offset: 0x23B7EE0 VA: 0x23B7EE0
	private int FirstTabId2Index(uint tabId) { }

	// RVA: 0x23B7FC4 Offset: 0x23B7FC4 VA: 0x23B7FC4
	private uint FirstTabIndex2ID(int index) { }

	// RVA: 0x23B8980 Offset: 0x23B8980 VA: 0x23B8980
	private uint SecondIndex2Id(int secondIndex) { }

	// RVA: 0x23B8A58 Offset: 0x23B8A58 VA: 0x23B8A58
	public void CheckIsEmptyView(bool isEmpty) { }

	// RVA: 0x23B5798 Offset: 0x23B5798 VA: 0x23B5798
	private bool SetNavigationData(UINavigationData navigationData, bool force = false) { }

	// RVA: 0x23B8BD4 Offset: 0x23B8BD4 VA: 0x23B8BD4
	private void ResetNavogation() { }

	// RVA: 0x23B8C50 Offset: 0x23B8C50 VA: 0x23B8C50
	private void GenerateNavigation() { }

	// RVA: 0x23B1AA8 Offset: 0x23B1AA8 VA: 0x23B1AA8
	public void NavigationToItem(uint mallType = 0, uint firstTabID = 0, uint secondTabID = 0, uint storeID = 0) { }

	// RVA: 0x23B5FF4 Offset: 0x23B5FF4 VA: 0x23B5FF4
	private void ApplyNavigationDataToCurrentMall() { }

	// RVA: 0x23B8F6C Offset: 0x23B8F6C VA: 0x23B8F6C
	private void SyncMallTypeToggle(uint mallType) { }

	// RVA: 0x23B900C Offset: 0x23B900C VA: 0x23B900C
	public void NavigationToSecondTab(UiMallv2NavigationToSecondTabContext ctx) { }

	// RVA: 0x23B9140 Offset: 0x23B9140 VA: 0x23B9140 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x23B9258 Offset: 0x23B9258 VA: 0x23B9258 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x23B935C Offset: 0x23B935C VA: 0x23B935C
	private void SendMallEventLog() { }

	// RVA: 0x23B9584 Offset: 0x23B9584 VA: 0x23B9584
	private void OnItemExposed(uint itemID) { }

	// RVA: 0x23B965C Offset: 0x23B965C VA: 0x23B965C
	public void AddExposedItemLog(string firstTab, uint item_id) { }

	// RVA: 0x23B9A44 Offset: 0x23B9A44 VA: 0x23B9A44
	public void AddExposedItemClickLog(uint item_id) { }

	// RVA: 0x23B9C54 Offset: 0x23B9C54 VA: 0x23B9C54 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23BA3CC Offset: 0x23BA3CC VA: 0x23BA3CC
	private void OnExchangeCurrencyBtnClick(UiTopBarToken1ClickContext data) { }

	// RVA: 0x23BA4B4 Offset: 0x23BA4B4 VA: 0x23BA4B4
	private void OnItemSelected(UiMallgoodsselectedContext ctx) { }

	// RVA: 0x23BB3E8 Offset: 0x23BB3E8 VA: 0x23BB3E8
	private void RefreshPreview() { }

	// RVA: 0x23AB474 Offset: 0x23AB474 VA: 0x23AB474
	protected void InitBuyBtnStyle() { }

	// RVA: 0x23BBAB8 Offset: 0x23BBAB8 VA: 0x23BBAB8
	public void SetBuyBtnStyle(BuyBtnStyle buyBtnStyle, bool enable, bool reachLimit = false) { }

	// RVA: 0x23BC0E8 Offset: 0x23BC0E8 VA: 0x23BC0E8
	private void SetVoucherVisual() { }

	// RVA: 0x23BCA28 Offset: 0x23BCA28 VA: 0x23BCA28
	private void OnBuyClick() { }

	// RVA: 0x23BCAAC Offset: 0x23BCAAC VA: 0x23BCAAC
	private void OnGoToDiscountBtnClick() { }

	// RVA: 0x23BCB7C Offset: 0x23BCB7C VA: 0x23BCB7C
	private void OnBuyDiscountBtnClick() { }

	// RVA: 0x23BCE94 Offset: 0x23BCE94 VA: 0x23BCE94
	private void OnPrimeBuyClick() { }

	// RVA: 0x23BD064 Offset: 0x23BD064 VA: 0x23BD064
	private void OnPrimeGiftSend() { }

	// RVA: 0x23BD60C Offset: 0x23BD60C VA: 0x23BD60C
	private void OnVeteranBuyClick() { }

	// RVA: 0x23BD980 Offset: 0x23BD980 VA: 0x23BD980
	private void OnBuyBtnClick() { }

	// RVA: 0x23BE080 Offset: 0x23BE080 VA: 0x23BE080
	private void OnSendGiftBtnClick() { }

	// RVA: 0x23BD0C8 Offset: 0x23BD0C8 VA: 0x23BD0C8
	private void SendGift(bool isPrime = false) { }

	// RVA: 0x23BE0E4 Offset: 0x23BE0E4 VA: 0x23BE0E4
	private void OnExchangeBuyBtnClick() { }

	// RVA: 0x23BE144 Offset: 0x23BE144 VA: 0x23BE144
	private void ExchangeItem() { }

	// RVA: 0x23BE444 Offset: 0x23BE444 VA: 0x23BE444
	private void ShowExchangePurchasePopupWnd(ExchangeStoreItemDesc itemDesc) { }

	// RVA: 0x23BE6CC Offset: 0x23BE6CC VA: 0x23BE6CC
	private void OnFreeBtnClick() { }

	// RVA: 0x23BDB28 Offset: 0x23BDB28 VA: 0x23BDB28
	public void BuyStoreItem(uint storeID) { }

	// RVA: 0x23BE748 Offset: 0x23BE748 VA: 0x23BE748
	private void OnAvatarUpdate(UiAvatarUpdateContext ctx) { }

	// RVA: 0x23BE978 Offset: 0x23BE978 VA: 0x23BE978
	private void ShowMallItemTypeError(string errorItemIDs) { }

	// RVA: 0x23BEB88 Offset: 0x23BEB88 VA: 0x23BEB88 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23BED08 Offset: 0x23BED08 VA: 0x23BED08 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23B5EA0 Offset: 0x23B5EA0 VA: 0x23B5EA0
	private void InitMallView() { }

	// RVA: 0x23BF8C4 Offset: 0x23BF8C4 VA: 0x23BF8C4
	private bool IsDataReady() { }

	// RVA: 0x23BF994 Offset: 0x23BF994 VA: 0x23BF994 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x23B5614 Offset: 0x23B5614 VA: 0x23B5614
	private void SetCloseButtonSprite(string spriteName) { }

	// RVA: 0x23BFB0C Offset: 0x23BFB0C VA: 0x23BFB0C
	private void OnNormalMallToggleClick() { }

	// RVA: 0x23BFB78 Offset: 0x23BFB78 VA: 0x23BFB78
	private void OnGiftMallToggleClick() { }

	// RVA: 0x23BFBE4 Offset: 0x23BFBE4 VA: 0x23BFBE4
	public void SetTopBarActive(bool show) { }

	// RVA: 0x23BFC58 Offset: 0x23BFC58 VA: 0x23BFC58
	public void TopbarUpdateTokenByIndex(int index, ResourceID id, int num, bool timeLimit = false, uint itemID = 0) { }

	// RVA: 0x23BFD24 Offset: 0x23BFD24 VA: 0x23BFD24 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x23BFEB8 Offset: 0x23BFEB8 VA: 0x23BFEB8
	private void OnHairUpdate(uint hairID) { }

	// RVA: 0x23C0268 Offset: 0x23C0268 VA: 0x23C0268 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x23C02D0 Offset: 0x23C02D0 VA: 0x23C02D0 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x23C0330 Offset: 0x23C0330 VA: 0x23C0330 Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x23B4930 Offset: 0x23B4930 VA: 0x23B4930
	public FrontEndPreviewComponent GetFrontEndPreviewComponentInternal() { }

	// RVA: 0x23C03CC Offset: 0x23C03CC VA: 0x23C03CC Slot: 94
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x23C042C Offset: 0x23C042C VA: 0x23C042C Slot: 115
	protected override void SetBgByCameraType(int value, int value1) { }

	// RVA: 0x23C05B0 Offset: 0x23C05B0 VA: 0x23C05B0
	private void ClickHyperBookItem(uint id) { }

	// RVA: 0x23C0624 Offset: 0x23C0624 VA: 0x23C0624
	private void OnHyperBookGoBtnClick() { }

	// RVA: 0x23BF80C Offset: 0x23BF80C VA: 0x23BF80C
	public void RefreshBtnBookState() { }

	// RVA: 0x23BA9A4 Offset: 0x23BA9A4 VA: 0x23BA9A4
	public void InitBtnBookState() { }

	// RVA: 0x23BAA10 Offset: 0x23BAA10 VA: 0x23BAA10
	public void RefreshBtnGoExchangeState() { }

	// RVA: 0x23BAC1C Offset: 0x23BAC1C VA: 0x23BAC1C
	public void RefreshEvopassBtn() { }

	// RVA: 0x23C0800 Offset: 0x23C0800 VA: 0x23C0800
	private void OnBtnGotoEvopassClick() { }

	// RVA: 0x23C08C0 Offset: 0x23C08C0 VA: 0x23C08C0 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x23C0A1C Offset: 0x23C0A1C VA: 0x23C0A1C Slot: 70
	protected override bool NeedRecoverSubBgActivOnNavigationShowed() { }

	// RVA: 0x23C0A7C Offset: 0x23C0A7C VA: 0x23C0A7C
	public void OnBtnGoExchangeClick() { }

	// RVA: 0x23B7AC0 Offset: 0x23B7AC0 VA: 0x23B7AC0
	public void RefreshBtnSendGift() { }

	// RVA: 0x23C1238 Offset: 0x23C1238 VA: 0x23C1238
	public void OnBtnSelectPlayerClick() { }

	// RVA: 0x23BADB0 Offset: 0x23BADB0 VA: 0x23BADB0
	private void RefreshBtnDiscountLink() { }

	// RVA: 0x23C13AC Offset: 0x23C13AC VA: 0x23C13AC
	public void HideDiscountLink() { }

	// RVA: 0x23C142C Offset: 0x23C142C VA: 0x23C142C
	public void OnDiscountLinkBtnClick() { }

	// RVA: 0x23B7B70 Offset: 0x23B7B70 VA: 0x23B7B70
	private void TryLogBtnNewBieOfferPageClick() { }

	// RVA: 0x23C1554 Offset: 0x23C1554 VA: 0x23C1554
	private void CheckIsNewbieOfferStoreOpen() { }

	// RVA: 0x23BF48C Offset: 0x23BF48C VA: 0x23BF48C
	private void CheckPrimeShowState() { }

	// RVA: 0x23BF6CC Offset: 0x23BF6CC VA: 0x23BF6CC
	private void OnWishListReady(ulong accountID) { }

	// RVA: 0x23BF57C Offset: 0x23BF57C VA: 0x23BF57C
	private void OnOwnedGiftListReady(bool isPrime, ulong accountID) { }

	// RVA: 0x23C1618 Offset: 0x23C1618 VA: 0x23C1618
	private void CheckIsWishListDataAndOwnedDataReady() { }

	// RVA: 0x23C16D4 Offset: 0x23C16D4 VA: 0x23C16D4
	private void OnWishListDataAndOwnedDataReady() { }

	// RVA: 0x23C189C Offset: 0x23C189C VA: 0x23C189C
	public void RefreshGiftWishListTab(bool isShow) { }

	// RVA: 0x23C0D14 Offset: 0x23C0D14 VA: 0x23C0D14
	private void InitPlayerInfoView() { }

	// RVA: 0x23C1CE0 Offset: 0x23C1CE0 VA: 0x23C1CE0
	public void OnSelectPlayerChange(FriendInfo ctx) { }

	// RVA: 0x23C1AB0 Offset: 0x23C1AB0 VA: 0x23C1AB0
	public void SetSelectedPlayerInfo(FriendInfo friendInfo, bool force = false) { }

	// RVA: 0x23C1E14 Offset: 0x23C1E14 VA: 0x23C1E14
	public void RefreshPlayerInfoView() { }

	// RVA: 0x23C1D50 Offset: 0x23C1D50 VA: 0x23C1D50
	public void RefreshPlayerIntimacyValue() { }

	// RVA: 0x23B679C Offset: 0x23B679C VA: 0x23B679C
	private void RefreshHelpButtonView() { }

	// RVA: 0x23C1F68 Offset: 0x23C1F68 VA: 0x23C1F68 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x23C1FEC Offset: 0x23C1FEC VA: 0x23C1FEC
	private void OnGiftRuleBtnClick() { }

	// RVA: 0x23C2B00 Offset: 0x23C2B00 VA: 0x23C2B00
	public void .ctor() { }

	// RVA: 0x23C3940 Offset: 0x23C3940 VA: 0x23C3940
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x23C3D80 Offset: 0x23C3D80 VA: 0x23C3D80
	private void <OnUIInit>b__136_0() { }

	// RVA: 0x23C3D9C Offset: 0x23C3D9C VA: 0x23C3D9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23C3DA4 Offset: 0x23C3DA4 VA: 0x23C3DA4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x23C3DAC Offset: 0x23C3DAC VA: 0x23C3DAC
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x23C3DB4 Offset: 0x23C3DB4 VA: 0x23C3DB4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x23C3DBC Offset: 0x23C3DBC VA: 0x23C3DBC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x23C3DC4 Offset: 0x23C3DC4 VA: 0x23C3DC4
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x23C3DCC Offset: 0x23C3DCC VA: 0x23C3DCC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x23C3DD4 Offset: 0x23C3DD4 VA: 0x23C3DD4
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }

	// RVA: 0x23C3DDC Offset: 0x23C3DDC VA: 0x23C3DDC
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x23C3DE4 Offset: 0x23C3DE4 VA: 0x23C3DE4
	public void <>iFixBaseProxy_SetBgByCameraType(int P0, int P1) { }

	// RVA: 0x23C3DEC Offset: 0x23C3DEC VA: 0x23C3DEC
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x23C3DF4 Offset: 0x23C3DF4 VA: 0x23C3DF4
	public bool <>iFixBaseProxy_NeedRecoverSubBgActivOnNavigationShowed() { }

	// RVA: 0x23C3DFC Offset: 0x23C3DFC VA: 0x23C3DFC
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17673
{

	// Fields
	public static readonly UIMallV2Controller.<>c <>9; // 0x0
	public static Comparison<uint> <>9__153_0; // 0x8
	public static Predicate<AdvertDesc> <>9__213_0; // 0x10
	public static Predicate<AdvertDesc> <>9__213_1; // 0x18
	public static Predicate<AdvertDesc> <>9__213_2; // 0x20

	// Methods

	// RVA: 0x23D22EC Offset: 0x23D22EC VA: 0x23D22EC
	private static void .cctor() { }

	// RVA: 0x23D2350 Offset: 0x23D2350 VA: 0x23D2350
	public void .ctor() { }

	// RVA: 0x23D2358 Offset: 0x23D2358 VA: 0x23D2358
	internal int <GenerateWeaponFilterData>b__153_0(uint a, uint b) { }

	// RVA: 0x23D23E4 Offset: 0x23D23E4 VA: 0x23D23E4
	internal bool <InitProcessCdnBg>b__213_0(AdvertDesc x) { }

	// RVA: 0x23D2404 Offset: 0x23D2404 VA: 0x23D2404
	internal bool <InitProcessCdnBg>b__213_1(AdvertDesc x) { }

	// RVA: 0x23D2424 Offset: 0x23D2424 VA: 0x23D2424
	internal bool <InitProcessCdnBg>b__213_2(AdvertDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_0 // TypeDefIndex: 17674
{

	// Fields
	public int index; // 0x10
	public UIMallV2Controller <>4__this; // 0x18

	// Methods

	// RVA: 0x23D2444 Offset: 0x23D2444 VA: 0x23D2444
	public void .ctor() { }

	// RVA: 0x23D244C Offset: 0x23D244C VA: 0x23D244C
	internal void <InitFirstTabData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_1 // TypeDefIndex: 17675
{

	// Fields
	public int index; // 0x10
	public UIMallV2Controller <>4__this; // 0x18

	// Methods

	// RVA: 0x23D2470 Offset: 0x23D2470 VA: 0x23D2470
	public void .ctor() { }

	// RVA: 0x23D2478 Offset: 0x23D2478 VA: 0x23D2478
	internal void <InitFirstTabData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelay>d__216 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17676
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMallV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x23D249C Offset: 0x23D249C VA: 0x23D249C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x23D24C8 Offset: 0x23D24C8 VA: 0x23D24C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x23D24CC Offset: 0x23D24CC VA: 0x23D24CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x23D2BDC Offset: 0x23D2BDC VA: 0x23D2BDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x23D2BE4 Offset: 0x23D2BE4 VA: 0x23D2BE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x23D2C24 Offset: 0x23D2C24 VA: 0x23D2C24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

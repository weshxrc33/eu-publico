// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFlashStoreNavigation : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16707
{

	// Fields
	public const string FLASH_STORE_FREE_ACCESS_GUIDE = "FLASH_STORE_FREE_ACCESS_GUIDE_{0}";
	public const string FLASH_STORE_FLASH_GEMS_ITEM_LIST_GUIDE = "FLASH_STORE_FLASH_GEMS_ITEM_LIST_GUIDE_{0}";
	private const string FLASH_GEM_SPRITE_NAME = "FF_UI_FlashStore_PurpleDiamond";
	private const string NORMAL_GEM_SPRITE_NAME = "FF_UI_FlashStore_Diamond";
	private const string RULE_POPUP_TITLE_KEY = "TXT_CLAN_GENERAL";
	private const float GET_STORE_RES_COOLDOWN = 3600;
	private UIModelFlashStore m_ModelFlashStore; // 0x150
	private UIFlashStoreNavigationView m_View; // 0x158
	private UICountDownController m_CountDownCtrl; // 0x160
	private UICountDownController m_CountDownCtrlTitle; // 0x168
	private EventLogger.EventNaviTabViewTime m_EventTypeFlashStoreTabInfo; // 0x170
	private uint m_FlashStoreActivityID; // 0x178
	private uint m_GuideDelayCallTid; // 0x17C
	private UIWidget m_FlashGemsOnlyItemWidget; // 0x180
	private UIWidget m_FlashGemsAndGemsItemWidget; // 0x188
	private int m_FlashGemsOnlyItemIndex; // 0x190
	private int m_FlashGemsAndGemsItemIndex; // 0x194
	private bool m_CanGuideShow; // 0x198
	private Dictionary<uint, UIToggleButton> m_ToggleButtonDict; // 0x1A0
	private Dictionary<uint, EventDelegate.Callback> m_MallTabClickDelegateDict; // 0x1A8
	private List<UIToggleButton> m_TabToggleList; // 0x1B0
	private UIToggleButtonGroup m_UIToggleButtonGroup; // 0x1B8
	private UIModelFlashStore.UILimitedStoreTabType m_CurrentSelectedTab; // 0x1C0
	private UIModelFlashStore.UILimitedStoreTabType m_PreviousSelectedTab; // 0x1C4
	private readonly ulong[] m_TabViewTimeArr; // 0x1C8
	private ulong m_TabStartShowTime; // 0x1D0
	private ulong m_TabEndShowTime; // 0x1D8
	private Dictionary<uint, int> m_TabOrderDict; // 0x1E0
	private Dictionary<uint, string> m_MallTabNameDict; // 0x1E8
	private UIModelInventory m_ModelInventory; // 0x1F0
	private List<FlashStoreGoodsDesc> m_CurrentTabItemList; // 0x1F8
	private FlashStoreGoodsDesc m_CurrentSelectItem; // 0x200
	private readonly Queue<UIFlashStoreNavigation.UICommonGuideData> m_GuideDataQueue; // 0x208
	private UIModelFlashStore.ECurrentSelectItemAvailableState m_CurrentSelectItemAvailableState; // 0x210
	private UIModelFlashStore.EFlashStoreItemPriceState m_CurrentSelectItemGemsPriceState; // 0x214

	// Properties
	public UIModelFlashStore.UILimitedStoreTabType CurrentSelectedTab { get; set; }

	// Methods

	// RVA: 0x1EF66BC Offset: 0x1EF66BC VA: 0x1EF66BC
	public UIModelFlashStore.UILimitedStoreTabType get_CurrentSelectedTab() { }

	// RVA: 0x1EF671C Offset: 0x1EF671C VA: 0x1EF671C
	public void set_CurrentSelectedTab(UIModelFlashStore.UILimitedStoreTabType value) { }

	// RVA: 0x1EF68AC Offset: 0x1EF68AC VA: 0x1EF68AC
	private void InitMallTabClickDelegateDict() { }

	// RVA: 0x1EF6B84 Offset: 0x1EF6B84 VA: 0x1EF6B84
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EF6C30 Offset: 0x1EF6C30 VA: 0x1EF6C30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EF74A0 Offset: 0x1EF74A0 VA: 0x1EF74A0
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x1EF7BD4 Offset: 0x1EF7BD4 VA: 0x1EF7BD4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1EF88DC Offset: 0x1EF88DC VA: 0x1EF88DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EF89CC Offset: 0x1EF89CC VA: 0x1EF89CC Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1EF8A30 Offset: 0x1EF8A30 VA: 0x1EF8A30 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1EF8E2C Offset: 0x1EF8E2C VA: 0x1EF8E2C Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1EF8E94 Offset: 0x1EF8E94 VA: 0x1EF8E94 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1EF8EF4 Offset: 0x1EF8EF4 VA: 0x1EF8EF4
	private void OnFlashStoreItemClickEventReceive(UiFlashStoreItemClickContext ctx) { }

	// RVA: 0x1EF9224 Offset: 0x1EF9224 VA: 0x1EF9224
	private void BindTabTogglesDelegate() { }

	// RVA: 0x1EF94DC Offset: 0x1EF94DC VA: 0x1EF94DC
	private void OnTopBarFlashGemsTokenClick() { }

	// RVA: 0x1EF9674 Offset: 0x1EF9674 VA: 0x1EF9674
	private void OnTopBarGemsTokenClick() { }

	// RVA: 0x1EF97DC Offset: 0x1EF97DC VA: 0x1EF97DC
	private void OnBuyBtnClick() { }

	// RVA: 0x1EFA174 Offset: 0x1EFA174 VA: 0x1EFA174
	private void OnFreeAccessBtnClick() { }

	// RVA: 0x1EFA358 Offset: 0x1EFA358 VA: 0x1EFA358
	private void OnRuleBtnClick() { }

	// RVA: 0x1EFA530 Offset: 0x1EFA530 VA: 0x1EFA530
	private void OnRecommendToggleSelected() { }

	// RVA: 0x1EFA818 Offset: 0x1EFA818 VA: 0x1EFA818
	private void OnOtherToggleSelected() { }

	// RVA: 0x1EFA884 Offset: 0x1EFA884 VA: 0x1EFA884
	private void OnWeaponToggleSelected() { }

	// RVA: 0x1EFA8F0 Offset: 0x1EFA8F0 VA: 0x1EFA8F0
	private void OnPetToggleSelected() { }

	// RVA: 0x1EFA95C Offset: 0x1EFA95C VA: 0x1EFA95C
	private void OnCollectionToggleSelected() { }

	// RVA: 0x1EFA9C8 Offset: 0x1EFA9C8 VA: 0x1EFA9C8
	private void OnCharacterToggleSelected() { }

	// RVA: 0x1EFAA34 Offset: 0x1EFAA34 VA: 0x1EFAA34
	private void OnFashionToggleSelected() { }

	// RVA: 0x1EF8F90 Offset: 0x1EF8F90 VA: 0x1EF8F90
	private int GetCurrentSelectItemIndex(FlashStoreGoodsDesc item) { }

	// RVA: 0x1EF8128 Offset: 0x1EF8128 VA: 0x1EF8128
	private bool IsNavigateToActivityNecessary() { }

	// RVA: 0x1EF8BCC Offset: 0x1EF8BCC VA: 0x1EF8BCC
	private void AddFlashStoreTabInfoToList(string tabName, ulong viewTime) { }

	// RVA: 0x1EF679C Offset: 0x1EF679C VA: 0x1EF679C
	private void UpdateLastSelectTabViewTime(UIModelFlashStore.UILimitedStoreTabType lastSelectTab) { }

	// RVA: 0x1EF7DCC Offset: 0x1EF7DCC VA: 0x1EF7DCC
	private static UIFlashStoreNavigation.FlashStoreNavigationData GetNavigationData(List<object> rawData) { }

	// RVA: 0x1EFAACC Offset: 0x1EFAACC VA: 0x1EFAACC
	private string GetMallTabName(uint type) { }

	// RVA: 0x1EFABA8 Offset: 0x1EFABA8 VA: 0x1EFABA8
	private void UpdateMallTab() { }

	// RVA: 0x1EFA59C Offset: 0x1EFA59C VA: 0x1EFA59C
	private void RefreshCurrentTabView(UIModelFlashStore.UILimitedStoreTabType mallTabType, bool isFromClick = true, int defaultSelectItemIndex = 0) { }

	// RVA: 0x1EF7EF0 Offset: 0x1EF7EF0 VA: 0x1EF7EF0
	private void PrepareTopBarTokens() { }

	// RVA: 0x1EF826C Offset: 0x1EF826C VA: 0x1EF826C
	private void InitDataAndUI() { }

	// RVA: 0x1EFB914 Offset: 0x1EFB914 VA: 0x1EFB914
	private void InitPeriodAndTitleViewData() { }

	// RVA: 0x1EF90B8 Offset: 0x1EF90B8 VA: 0x1EF90B8
	private void RefreshCurrentViewData(FlashStoreGoodsDesc desc) { }

	// RVA: 0x1EFB4E8 Offset: 0x1EFB4E8 VA: 0x1EFB4E8
	private void UpdateActivityEntranceCountdown() { }

	// RVA: 0x1EFB808 Offset: 0x1EFB808 VA: 0x1EFB808
	private void UpdateActivityTips() { }

	// RVA: 0x1EFBEA0 Offset: 0x1EFBEA0 VA: 0x1EFBEA0
	private void UpdateLimitedCountLabel(FlashStoreGoodsDesc exchangeItemDesc) { }

	// RVA: 0x1EFBE18 Offset: 0x1EFBE18 VA: 0x1EFBE18
	private void UpdateItemAvailableState(FlashStoreGoodsDesc desc) { }

	// RVA: 0x1EFC164 Offset: 0x1EFC164 VA: 0x1EFC164
	private void UpdatePurchaseBtnView(FlashStoreGoodsDesc desc) { }

	[IteratorStateMachine]
	// RVA: 0x1EF81A8 Offset: 0x1EF81A8 VA: 0x1EF81A8
	private IEnumerator GotoFlashStoreActivity(UIFlashStoreNavigation.FlashStoreNavigationData navData) { }

	// RVA: 0x1EF7234 Offset: 0x1EF7234 VA: 0x1EF7234
	private void LoadFlashStoreTabData() { }

	// RVA: 0x1EF770C Offset: 0x1EF770C VA: 0x1EF770C
	private bool IsShowFlashStoreGuide() { }

	// RVA: 0x1EFC3E8 Offset: 0x1EFC3E8 VA: 0x1EFC3E8
	private void PopGuideDataFromQueueAndExecute() { }

	// RVA: 0x1EF78F8 Offset: 0x1EF78F8 VA: 0x1EF78F8
	private void UpdateGuideDataAndEnqueue() { }

	// RVA: 0x1EFCB54 Offset: 0x1EFCB54 VA: 0x1EFCB54
	private void UpdateGuideItemIndex(List<FlashStoreGoodsDesc> itemShowList) { }

	// RVA: 0x1EFC8F4 Offset: 0x1EFC8F4 VA: 0x1EFC8F4
	private UIFlashStoreNavigation.UICommonGuideData CreateFreeAccessGuideData() { }

	// RVA: 0x1EFC698 Offset: 0x1EFC698 VA: 0x1EFC698
	private UIFlashStoreNavigation.UICommonGuideData CreateItemListGuideData(UIWidget itemListWidget) { }

	// RVA: 0x1EFCD84 Offset: 0x1EFCD84 VA: 0x1EFCD84
	public static UIFlashStoreNavigation.FlashStoreNavigationData GetNavigationDataExposed(List<object> rawData) { }

	// RVA: 0x1EF855C Offset: 0x1EF855C VA: 0x1EF855C
	public void NavigationToItem(uint itemID) { }

	// RVA: 0x1EFCDE4 Offset: 0x1EFCDE4 VA: 0x1EFCDE4 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1EFCE6C Offset: 0x1EFCE6C VA: 0x1EFCE6C Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1EFCFEC Offset: 0x1EFCFEC VA: 0x1EFCFEC Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1EFB388 Offset: 0x1EFB388 VA: 0x1EFB388
	private void RefreshStoreItemEasyList(List<FlashStoreGoodsDesc> dataList, int defaultSelectItemIndex = 0) { }

	// RVA: 0x1EFD05C Offset: 0x1EFD05C VA: 0x1EFD05C Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1EFD158 Offset: 0x1EFD158 VA: 0x1EFD158
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1EFD434 Offset: 0x1EFD434 VA: 0x1EFD434
	private bool <GetCurrentSelectItemIndex>b__65_0(FlashStoreGoodsDesc t) { }

	[CompilerGenerated]
	// RVA: 0x1EFD464 Offset: 0x1EFD464 VA: 0x1EFD464
	private bool <UpdateMallTab>b__71_0(uint t) { }

	[CompilerGenerated]
	// RVA: 0x1EFD480 Offset: 0x1EFD480 VA: 0x1EFD480
	private int <UpdateMallTab>b__71_1(uint x, uint y) { }

	[CompilerGenerated]
	// RVA: 0x1EFD524 Offset: 0x1EFD524 VA: 0x1EFD524
	private void <InitPeriodAndTitleViewData>b__75_0() { }

	[CompilerGenerated]
	// RVA: 0x1EFD598 Offset: 0x1EFD598 VA: 0x1EFD598
	private void <UpdateActivityEntranceCountdown>b__77_0() { }

	[CompilerGenerated]
	// RVA: 0x1EFD60C Offset: 0x1EFD60C VA: 0x1EFD60C
	private void <CreateFreeAccessGuideData>b__88_0() { }

	[CompilerGenerated]
	// RVA: 0x1EFD6AC Offset: 0x1EFD6AC VA: 0x1EFD6AC
	private void <CreateFreeAccessGuideData>b__88_1() { }

	[CompilerGenerated]
	// RVA: 0x1EFD8EC Offset: 0x1EFD8EC VA: 0x1EFD8EC
	private void <CreateItemListGuideData>b__89_0() { }

	[CompilerGenerated]
	// RVA: 0x1EFD98C Offset: 0x1EFD98C VA: 0x1EFD98C
	private void <CreateItemListGuideData>b__89_1() { }

	// RVA: 0x1EFDBCC Offset: 0x1EFDBCC VA: 0x1EFDBCC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EFDBD4 Offset: 0x1EFDBD4 VA: 0x1EFDBD4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1EFDBDC Offset: 0x1EFDBDC VA: 0x1EFDBDC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1EFDBE4 Offset: 0x1EFDBE4 VA: 0x1EFDBE4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1EFDBEC Offset: 0x1EFDBEC VA: 0x1EFDBEC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NavigationType // TypeDefIndex: 16701
{

	// Fields
	public int value__; // 0x0
	public const UIFlashStoreNavigation.NavigationType NotSpecific = 0;
	public const UIFlashStoreNavigation.NavigationType ToStore = 1;
	public const UIFlashStoreNavigation.NavigationType ToActivity = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FlashStoreNavigationData // TypeDefIndex: 16702
{

	// Fields
	public uint FlashStoreActivityID; // 0x10
	public UIFlashStoreNavigation.NavigationType NavType; // 0x14
	public uint SelectIemID; // 0x18
	public uint SelectGroupID; // 0x1C
	public uint SelectActivityID; // 0x20

	// Methods

	// RVA: 0x1EFAAA0 Offset: 0x1EFAAA0 VA: 0x1EFAAA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct UICommonGuideData // TypeDefIndex: 16703
{

	// Fields
	public string PlayerPrefKey; // 0x0
	public CommonGuideSetting Setting; // 0x8
	public UIButton FinishGuideBtn; // 0x10
	public UIWidget GuideWidget; // 0x18
	public UIAnchor.Side Side; // 0x20
	public Action OnInitAction; // 0x28
	public Action OnCloseAction; // 0x30
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16704
{

	// Fields
	public static readonly UIFlashStoreNavigation.<>c <>9; // 0x0
	public static Predicate<FlashStoreGoodsDesc> <>9__87_0; // 0x8
	public static Predicate<FlashStoreGoodsDesc> <>9__87_1; // 0x10

	// Methods

	// RVA: 0x1EFDC30 Offset: 0x1EFDC30 VA: 0x1EFDC30
	private static void .cctor() { }

	// RVA: 0x1EFDC94 Offset: 0x1EFDC94 VA: 0x1EFDC94
	public void .ctor() { }

	// RVA: 0x1EFDC9C Offset: 0x1EFDC9C VA: 0x1EFDC9C
	internal bool <UpdateGuideItemIndex>b__87_0(FlashStoreGoodsDesc t) { }

	// RVA: 0x1EFDCCC Offset: 0x1EFDCCC VA: 0x1EFDCCC
	internal bool <UpdateGuideItemIndex>b__87_1(FlashStoreGoodsDesc t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 16705
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x1EFCDDC Offset: 0x1EFCDDC VA: 0x1EFCDDC
	public void .ctor() { }

	// RVA: 0x1EFDCFC Offset: 0x1EFDCFC VA: 0x1EFDCFC
	internal bool <NavigationToItem>b__0(FlashStoreGoodsDesc t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GotoFlashStoreActivity>d__82 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16706
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFlashStoreNavigation.FlashStoreNavigationData navData; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1EFC37C Offset: 0x1EFC37C VA: 0x1EFC37C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1EFDD20 Offset: 0x1EFDD20 VA: 0x1EFDD20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1EFDD24 Offset: 0x1EFDD24 VA: 0x1EFDD24 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1EFDE1C Offset: 0x1EFDE1C VA: 0x1EFDE1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1EFDE24 Offset: 0x1EFDE24 VA: 0x1EFDE24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1EFDE64 Offset: 0x1EFDE64 VA: 0x1EFDE64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

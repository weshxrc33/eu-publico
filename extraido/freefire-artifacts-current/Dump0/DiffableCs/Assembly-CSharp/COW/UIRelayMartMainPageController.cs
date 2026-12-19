// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartMainPageController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18424
{

	// Fields
	private UIRelayMartMainPageView m_View; // 0x150
	private UIModelRelayMart m_ModelRelayMart; // 0x158
	private UIModelInventory m_ModelInventory; // 0x160
	private UIModelMall m_ModelMall; // 0x168
	private UICountDownController m_CountDownCtrl; // 0x170
	private string m_CurrentShareDiscountCode; // 0x178
	private UIRelayMartDiscountCodeShareController m_DiscountCodeShareCtrl; // 0x180
	private UIRelayMartDiscountCodeGetController m_DiscountCodeGetCtrl; // 0x188
	private UIRelayMartPurchaseController m_PurchaseCtrl; // 0x190
	private UITipsNormalController m_TipsCtrl; // 0x198
	private List<GameObject> m_DiscountProgressBarItemList; // 0x1A0
	private List<UIRelayMartDiscountProgressBarItemController> m_DiscountProgressBarItemControllerList; // 0x1A8
	private List<UIRelayMartShoppingCartBoxItemController> m_ShoppingCartBoxItemControllerList; // 0x1B0
	private string m_CurInputDiscountCode; // 0x1B8
	private bool m_IsDiscountCodeChecking; // 0x1C0
	private ulong m_DiscountCodeCheckStartTime; // 0x1C8
	private bool m_DiscountCodeCheckResponseReceived; // 0x1D0
	private uint m_DiscountCodeCheckDelayCallID; // 0x1D4
	private Coroutine m_DiscountValueRollCoroutine; // 0x1D8
	private uint m_CurrentDisplayedDiscount; // 0x1E0
	private uint m_ShowBubbleDelayCallID; // 0x1E4
	private int m_LastShoppingCartCount; // 0x1E8
	private Coroutine m_ProgressBarAnimCoroutine; // 0x1F0
	private bool m_FirstAddItemToShoppingCart; // 0x1F8
	private const float FINAL_LERP_TIME = 0.3;
	private const float SHOW_BUBBLE_DELAY_TIME = 5;
	private Vector2 REWARD_POOL_BIG_AWARD_ITEM_SIZE; // 0x1FC
	private Vector2 REWARD_POOL_ITEM_SIZE; // 0x204
	private Vector2 SPECAIL_BG_SIZE; // 0x20C
	private Vector2 COMMON_BG_SIZE; // 0x214
	private float m_FlyTime; // 0x21C
	private uint m_AnimDelayCall; // 0x220
	private Vector3 m_CenterWorldPos; // 0x224

	// Properties
	public bool IsDiscountCodeChecking { get; }

	// Methods

	// RVA: 0x2762F8C Offset: 0x2762F8C VA: 0x2762F8C
	public bool get_IsDiscountCodeChecking() { }

	// RVA: 0x2762FEC Offset: 0x2762FEC VA: 0x2762FEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x276419C Offset: 0x276419C VA: 0x276419C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2764B24 Offset: 0x2764B24 VA: 0x2764B24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2764BD8 Offset: 0x2764BD8 VA: 0x2764BD8 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2765BE8 Offset: 0x2765BE8 VA: 0x2765BE8 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2765C74 Offset: 0x2765C74 VA: 0x2765C74 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x27667A0 Offset: 0x27667A0 VA: 0x27667A0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x276625C Offset: 0x276625C VA: 0x276625C
	private void HandleDiscountCodeParams(UINavigationData navigationData) { }

	// RVA: 0x276685C Offset: 0x276685C VA: 0x276685C
	private void ProcessDiscountCodeInfo(string discountCode, ulong sharerAccountID, bool hasLocked) { }

	// RVA: 0x2766F90 Offset: 0x2766F90 VA: 0x2766F90 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x27670C8 Offset: 0x27670C8 VA: 0x27670C8
	private void ProcessDeepLinkDiscountCode() { }

	[IteratorStateMachine]
	// RVA: 0x2767014 Offset: 0x2767014 VA: 0x2767014
	private IEnumerator DelayRefreshPreviewBorder() { }

	// RVA: 0x27671EC Offset: 0x27671EC VA: 0x27671EC Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x276724C Offset: 0x276724C VA: 0x276724C Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x27672B4 Offset: 0x27672B4 VA: 0x27672B4
	public void OnScrollToItemByMartGoodsId(uint martGoodsId) { }

	// RVA: 0x2767648 Offset: 0x2767648 VA: 0x2767648
	public void ClearDiscountCodeInput() { }

	// RVA: 0x2763AD8 Offset: 0x2763AD8 VA: 0x2763AD8
	private void InitView() { }

	// RVA: 0x27635DC Offset: 0x27635DC VA: 0x27635DC
	private void InitEvent() { }

	// RVA: 0x2765F14 Offset: 0x2765F14 VA: 0x2765F14
	private void SetBG() { }

	// RVA: 0x2765988 Offset: 0x2765988 VA: 0x2765988
	private void CheckAndPlayClaimRebateAnim() { }

	// RVA: 0x2763C48 Offset: 0x2763C48 VA: 0x2763C48
	private void RefreshTime() { }

	// RVA: 0x27688E4 Offset: 0x27688E4 VA: 0x27688E4
	private void OnCountDownFinished() { }

	// RVA: 0x2765D44 Offset: 0x2765D44 VA: 0x2765D44
	private void RefreshTopBar() { }

	// RVA: 0x2767704 Offset: 0x2767704 VA: 0x2767704
	private void InitDiscountProgressBar() { }

	// RVA: 0x2768A04 Offset: 0x2768A04 VA: 0x2768A04
	private void RefreshDiscountProgressBar(int level, bool isAdd = false) { }

	[IteratorStateMachine]
	// RVA: 0x2768BA0 Offset: 0x2768BA0 VA: 0x2768BA0
	private IEnumerator RefreshDiscountProgressBarCoroutine(float targetFillAmount, int level, bool isAdd = false) { }

	// RVA: 0x2768C90 Offset: 0x2768C90 VA: 0x2768C90
	private void RefreshDiscountProgressBarItemState(int level, bool isAdd = false) { }

	// RVA: 0x2769080 Offset: 0x2769080 VA: 0x2769080
	private void RefreshRewardPool() { }

	// RVA: 0x27694D0 Offset: 0x27694D0 VA: 0x27694D0
	private int SortRewardPoolItem(RelayMartShopDesc x, RelayMartShopDesc y) { }

	// RVA: 0x27697E4 Offset: 0x27697E4 VA: 0x27697E4
	private int GetSinkPriority(bool isSoldOut, bool isOwned, bool isBigReward) { }

	// RVA: 0x276604C Offset: 0x276604C VA: 0x276604C
	private void SelectFirstItem() { }

	// RVA: 0x27679DC Offset: 0x27679DC VA: 0x27679DC
	private void InitDiscountCodeContainer() { }

	// RVA: 0x2769880 Offset: 0x2769880 VA: 0x2769880
	private void OnDiscountCodeChecked(bool isSuccess, bool isTimeout, string errorMsg) { }

	// RVA: 0x2769F78 Offset: 0x2769F78 VA: 0x2769F78
	private void OnDiscountCodeCheckedFailed(string errorKey) { }

	// RVA: 0x2769AEC Offset: 0x2769AEC VA: 0x2769AEC
	private void RefreshDiscountCodeCheckingView(bool isChecking) { }

	// RVA: 0x2768ED4 Offset: 0x2768ED4 VA: 0x2768ED4
	private void RefreshDiscountCodeActiveView(bool isActive, int currentShoppingCartCount = 0) { }

	// RVA: 0x2765658 Offset: 0x2765658 VA: 0x2765658
	private void OnDiscountCodeLockResponseReceived(bool isSuccess, bool isTimeout, string errorMsg) { }

	// RVA: 0x27658B8 Offset: 0x27658B8 VA: 0x27658B8
	private void OnDiscountCodeUnlockResponseReceived(bool isSuccess) { }

	// RVA: 0x276471C Offset: 0x276471C VA: 0x276471C
	private void CancelDiscountCodeCheckDelayCall() { }

	// RVA: 0x27647D8 Offset: 0x27647D8 VA: 0x27647D8
	private void CheckUnLockDiscountCode() { }

	// RVA: 0x276A088 Offset: 0x276A088 VA: 0x276A088
	private int GetDisplayOriginalPrice() { }

	// RVA: 0x27634A8 Offset: 0x27634A8 VA: 0x27634A8
	private void InitRewardPoolItemTemplate() { }

	// RVA: 0x276A1F8 Offset: 0x276A1F8 VA: 0x276A1F8
	private void OnHelpBtnClick() { }

	// RVA: 0x2769C20 Offset: 0x2769C20 VA: 0x2769C20
	private void OnDiamondPurchaseBtnClick() { }

	// RVA: 0x2766A10 Offset: 0x2766A10 VA: 0x2766A10
	private void OnDiamondRebateBtnClick() { }

	// RVA: 0x276A3A0 Offset: 0x276A3A0 VA: 0x276A3A0
	private void OnPasteDiscountCodeBtnClick() { }

	// RVA: 0x2766BE0 Offset: 0x2766BE0 VA: 0x2766BE0
	private void OnDiscountCodeInputLostFocus() { }

	// RVA: 0x2765534 Offset: 0x2765534 VA: 0x2765534
	private void RefreshDiscountCodeBeginCheckingView() { }

	// RVA: 0x276A5B4 Offset: 0x276A5B4 VA: 0x276A5B4
	private void OnDiscountCodeInputChange() { }

	// RVA: 0x276A6B8 Offset: 0x276A6B8 VA: 0x276A6B8
	private void OnMoreCouponsBtnClick() { }

	// RVA: 0x276A9A8 Offset: 0x276A9A8 VA: 0x276A9A8
	private void OnRelayMartRewardPoolItemClick(UiRelaymartRewardpoolitemClickContext ctx) { }

	// RVA: 0x276AB4C Offset: 0x276AB4C VA: 0x276AB4C
	private void OnClearDiscountCodeBtnClick() { }

	// RVA: 0x276AC20 Offset: 0x276AC20 VA: 0x276AC20
	public void OnShowShareList(string text) { }

	// RVA: 0x276AED0 Offset: 0x276AED0 VA: 0x276AED0
	private void OnClearDiscountCodeInputEvent() { }

	// RVA: 0x276AF30 Offset: 0x276AF30 VA: 0x276AF30
	private void OnShowGenerateDiscountCodePopup() { }

	// RVA: 0x276B114 Offset: 0x276B114 VA: 0x276B114
	private void OnGenerateDiscountCodePopupClosed() { }

	// RVA: 0x2765A54 Offset: 0x2765A54 VA: 0x2765A54
	private void RefreshMainPageView() { }

	// RVA: 0x276809C Offset: 0x276809C VA: 0x276809C
	private void RefreshTitle() { }

	// RVA: 0x276B810 Offset: 0x276B810 VA: 0x276B810
	private void OnTitleCDNDownloadSuccess() { }

	// RVA: 0x2766D6C Offset: 0x2766D6C VA: 0x2766D6C
	private void RefreshDiamondPrice() { }

	// RVA: 0x276B8DC Offset: 0x276B8DC VA: 0x276B8DC
	private void RefreshDiamondPriceWithCount(int count) { }

	// RVA: 0x27648A8 Offset: 0x27648A8 VA: 0x27648A8
	private void ClearShowBubbleDelayCall() { }

	// RVA: 0x27682CC Offset: 0x27682CC VA: 0x27682CC
	private void CheckShowRebateWnd() { }

	// RVA: 0x27686B8 Offset: 0x27686B8 VA: 0x27686B8
	private void PreloadCDN() { }

	// RVA: 0x2764020 Offset: 0x2764020 VA: 0x2764020
	private void InitTipsView() { }

	// RVA: 0x2766498 Offset: 0x2766498 VA: 0x2766498
	private void SetNumberText(uint value) { }

	// RVA: 0x2766DE0 Offset: 0x2766DE0 VA: 0x2766DE0
	private void RollToTargetDiscount(bool needPlayVFX) { }

	[IteratorStateMachine]
	// RVA: 0x276BA48 Offset: 0x276BA48 VA: 0x276BA48
	private IEnumerator RollToTargetCoroutine(uint targetDiscount, bool needPlayVFX) { }

	// RVA: 0x2766EA4 Offset: 0x2766EA4 VA: 0x2766EA4
	private void RefreshCodeCheckSuccessVFX() { }

	// RVA: 0x276BB20 Offset: 0x276BB20 VA: 0x276BB20
	private void RefreshDiamondPurchaseVFX() { }

	// RVA: 0x2767CC0 Offset: 0x2767CC0 VA: 0x2767CC0
	private void InitShoppingCartContainer() { }

	// RVA: 0x276B338 Offset: 0x276B338 VA: 0x276B338
	private void RefreshShoppingCartContainer() { }

	// RVA: 0x276BBEC Offset: 0x276BBEC VA: 0x276BBEC
	private void RefreshShoppingCartContainerWithCount(int displayCount) { }

	// RVA: 0x2764FD8 Offset: 0x2764FD8 VA: 0x2764FD8
	private void OnShoppingCartItemChanged(int currentCount, bool isImmediate = false, bool isAdd = false) { }

	// RVA: 0x276B3AC Offset: 0x276B3AC VA: 0x276B3AC
	private void RefreshCartTipLabel(int currentCount, bool isAdd = false) { }

	// RVA: 0x276BEA4 Offset: 0x276BEA4 VA: 0x276BEA4
	private void ExecuteFlyEffect(Vector3 startPointWorld, Vector3 endPointWorld, string vfxResIDStr, Action callback) { }

	// RVA: 0x2764968 Offset: 0x2764968 VA: 0x2764968
	private void ClearAnimDelayCall() { }

	// RVA: 0x27650DC Offset: 0x27650DC VA: 0x27650DC
	private void PlayAddToCartVFX() { }

	// RVA: 0x276B19C Offset: 0x276B19C VA: 0x276B19C
	private void PlayRebateFlyingVFX() { }

	// RVA: 0x276C4A4 Offset: 0x276C4A4 VA: 0x276C4A4
	private void PlayDiscountCodeBrustVFX(Vector3 endPointWorld) { }

	// RVA: 0x276BDB0 Offset: 0x276BDB0 VA: 0x276BDB0
	private void RefreshFirstAddItemToShoppingCartVFX(bool isAdd) { }

	// RVA: 0x27642D0 Offset: 0x27642D0 VA: 0x27642D0
	private void LogRelayMartAddCart() { }

	// RVA: 0x2763B68 Offset: 0x2763B68 VA: 0x2763B68
	private void CheckAndShowFreeDiamondPopup() { }

	// RVA: 0x276C5A4 Offset: 0x276C5A4 VA: 0x276C5A4
	private void ShowFreeDiamondPopup() { }

	// RVA: 0x276C7E0 Offset: 0x276C7E0 VA: 0x276C7E0
	private void ShowAddItemGuide() { }

	// RVA: 0x276C9B4 Offset: 0x276C9B4 VA: 0x276C9B4
	private void ShowUseDiscountCodeGuide() { }

	// RVA: 0x276CB88 Offset: 0x276CB88 VA: 0x276CB88
	private void ShowRebateEntranceGuide() { }

	// RVA: 0x276CDDC Offset: 0x276CDDC VA: 0x276CDDC
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x276CF4C Offset: 0x276CF4C VA: 0x276CF4C
	private void <>n__0(UIWidget previewBorder) { }

	[CompilerGenerated]
	// RVA: 0x276CF54 Offset: 0x276CF54 VA: 0x276CF54
	private UITable2.IUITable2Item <InitRewardPoolItemTemplate>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x276D008 Offset: 0x276D008 VA: 0x276D008
	private UITable2.IUITable2Item <InitRewardPoolItemTemplate>b__74_1() { }

	[CompilerGenerated]
	// RVA: 0x276D0BC Offset: 0x276D0BC VA: 0x276D0BC
	private void <CheckShowRebateWnd>b__95_0() { }

	[CompilerGenerated]
	// RVA: 0x276D130 Offset: 0x276D130 VA: 0x276D130
	private void <CheckShowRebateWnd>b__95_1() { }

	[CompilerGenerated]
	// RVA: 0x276D1A4 Offset: 0x276D1A4 VA: 0x276D1A4
	private void <ShowFreeDiamondPopup>b__119_0() { }

	[CompilerGenerated]
	// RVA: 0x276D1A8 Offset: 0x276D1A8 VA: 0x276D1A8
	private void <ShowAddItemGuide>b__120_0() { }

	[CompilerGenerated]
	// RVA: 0x276D218 Offset: 0x276D218 VA: 0x276D218
	private void <ShowUseDiscountCodeGuide>b__121_0() { }

	// RVA: 0x276D288 Offset: 0x276D288 VA: 0x276D288
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x276D290 Offset: 0x276D290 VA: 0x276D290
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x276D298 Offset: 0x276D298 VA: 0x276D298
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x276D2A0 Offset: 0x276D2A0 VA: 0x276D2A0
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x276D2A8 Offset: 0x276D2A8 VA: 0x276D2A8
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERewardPoolItemType // TypeDefIndex: 18415
{

	// Fields
	public int value__; // 0x0
	public const UIRelayMartMainPageController.ERewardPoolItemType BigAward = 1;
	public const UIRelayMartMainPageController.ERewardPoolItemType Normal = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18416
{

	// Fields
	public static readonly UIRelayMartMainPageController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__55_0; // 0x8
	public static Action <>9__122_0; // 0x10

	// Methods

	// RVA: 0x276D2B0 Offset: 0x276D2B0 VA: 0x276D2B0
	private static void .cctor() { }

	// RVA: 0x276D314 Offset: 0x276D314 VA: 0x276D314
	public void .ctor() { }

	// RVA: 0x276D31C Offset: 0x276D31C VA: 0x276D31C
	internal void <RefreshTopBar>b__55_0() { }

	// RVA: 0x276D380 Offset: 0x276D380 VA: 0x276D380
	internal void <ShowRebateEntranceGuide>b__122_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 18417
{

	// Fields
	public UIRelayMartMainPageController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x276D3DC Offset: 0x276D3DC VA: 0x276D3DC
	public void .ctor() { }

	// RVA: 0x276D3E4 Offset: 0x276D3E4 VA: 0x276D3E4
	internal void <ExecuteFlyEffect>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 18418
{

	// Fields
	public UIRelayMartMainPageController <>4__this; // 0x10
	public Vector3 endPointWorld; // 0x18
	public int shoppingCartCnt; // 0x24

	// Methods

	// RVA: 0x276D454 Offset: 0x276D454 VA: 0x276D454
	public void .ctor() { }

	// RVA: 0x276D45C Offset: 0x276D45C VA: 0x276D45C
	internal void <PlayAddToCartVFX>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 18419
{

	// Fields
	public UIRelayMartMainPageController <>4__this; // 0x10
	public Vector3 endPointWorld; // 0x18

	// Methods

	// RVA: 0x276D4AC Offset: 0x276D4AC VA: 0x276D4AC
	public void .ctor() { }

	// RVA: 0x276D4B4 Offset: 0x276D4B4 VA: 0x276D4B4
	internal void <PlayRebateFlyingVFX>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 18420
{

	// Fields
	public UIRelayMartMainPageController <>4__this; // 0x10
	public bool isSuccess; // 0x18
	public bool isTimeout; // 0x19
	public string errorMsg; // 0x20

	// Methods

	// RVA: 0x276D4DC Offset: 0x276D4DC VA: 0x276D4DC
	public void .ctor() { }

	// RVA: 0x276D4E4 Offset: 0x276D4E4 VA: 0x276D4E4
	internal void <OnDiscountCodeLockResponseReceived>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshPreviewBorder>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18421
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRelayMartMainPageController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x276D514 Offset: 0x276D514 VA: 0x276D514
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x276D540 Offset: 0x276D540 VA: 0x276D540 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x276D544 Offset: 0x276D544 VA: 0x276D544 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x276D5DC Offset: 0x276D5DC VA: 0x276D5DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x276D5E4 Offset: 0x276D5E4 VA: 0x276D5E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x276D624 Offset: 0x276D624 VA: 0x276D624 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshDiscountProgressBarCoroutine>d__58 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18422
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRelayMartMainPageController <>4__this; // 0x20
	public float targetFillAmount; // 0x28
	public int level; // 0x2C
	public bool isAdd; // 0x30
	private float <startFillAmount>5__2; // 0x34
	private float <elapsedTime>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x276D62C Offset: 0x276D62C VA: 0x276D62C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x276D658 Offset: 0x276D658 VA: 0x276D658 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x276D65C Offset: 0x276D65C VA: 0x276D65C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x276D7DC Offset: 0x276D7DC VA: 0x276D7DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x276D7E4 Offset: 0x276D7E4 VA: 0x276D7E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x276D824 Offset: 0x276D824 VA: 0x276D824 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RollToTargetCoroutine>d__100 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18423
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRelayMartMainPageController <>4__this; // 0x20
	public bool needPlayVFX; // 0x28
	public uint targetDiscount; // 0x2C
	private uint <startValue>5__2; // 0x30
	private float <elapsedTime>5__3; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x276D82C Offset: 0x276D82C VA: 0x276D82C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x276D858 Offset: 0x276D858 VA: 0x276D858 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x276D85C Offset: 0x276D85C VA: 0x276D85C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x276DA10 Offset: 0x276DA10 VA: 0x276DA10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x276DA18 Offset: 0x276DA18 VA: 0x276DA18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x276DA58 Offset: 0x276DA58 VA: 0x276DA58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

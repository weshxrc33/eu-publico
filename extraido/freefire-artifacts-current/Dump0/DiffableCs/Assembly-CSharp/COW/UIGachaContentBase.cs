// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIGachaContentBase : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20572
{

	// Fields
	protected UIModelGacha m_ModelGacha; // 0xB0
	protected UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	protected UIGachaContentViewSetting m_ContentViewSetting; // 0xC0
	protected UINavigationTopbarViewData m_TopbarViewData; // 0xC8
	protected UIGachaBuyBtnController m_GachaBuyBtnCtrl; // 0xD0
	protected FrontEndPreviewComponent_Gacha m_FrontEndPreviewComponent; // 0xD8
	protected UINewDownloadInfoController m_AnimDownloadCtrl; // 0xE0
	protected Dictionary<uint, uint> GachaLuckyNeedSpinCountDic; // 0xE8
	protected uint m_GachaID; // 0xF0
	protected UIGachaSceneShowType m_CurrentShowType; // 0xF4
	private GameObject m_TitleVFX; // 0xF8
	protected bool m_SkipBundleOpenVFX; // 0x100
	[CompilerGenerated]
	private bool <IsShowingGuide>k__BackingField; // 0x101
	private UIGachaTokenTowerCompletionRewardWndController m_CompletionRewardWndCtrl; // 0x108
	private bool m_WaitCompletionExtraRewardClaim; // 0x110
	private Action m_CompletionRewardWndCloseAction; // 0x118
	protected UIPrimeGachaPrimeTipsController m_PrimeTipsController; // 0x120
	protected UIPrimeGachaCountDownController m_GachaCountDownController; // 0x128
	private const string Gacha_PRIME_TIPS_DAILY_SHOW_KEY = "GachaPrimeTipsDailyShowStamp";
	protected UIPrimeGachaNoPrimeTipsController m_GachaNoPrimeController; // 0x130

	// Properties
	private bool IsShowingGuide { get; set; }
	protected virtual bool HideContentWhileRewardWndOpen { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x312BB5C Offset: 0x312BB5C VA: 0x312BB5C
	private bool get_IsShowingGuide() { }

	[CompilerGenerated]
	// RVA: 0x312BB64 Offset: 0x312BB64 VA: 0x312BB64
	protected void set_IsShowingGuide(bool value) { }

	// RVA: 0x312BB6C Offset: 0x312BB6C VA: 0x312BB6C Slot: 58
	protected virtual bool get_HideContentWhileRewardWndOpen() { }

	//  Slot: 59
	protected abstract void InitGachaContentBuyBtn();

	//  Slot: 60
	protected abstract void OnRefreshUIView();

	// RVA: 0x312BBC0 Offset: 0x312BBC0 VA: 0x312BBC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x312BE58 Offset: 0x312BE58 VA: 0x312BE58
	public void SetTopbarViewData(UINavigationTopbarViewData topbarViewData) { }

	// RVA: 0x312BEC8 Offset: 0x312BEC8 VA: 0x312BEC8
	public void RefreshUIView(uint chestID) { }

	// RVA: 0x312C190 Offset: 0x312C190 VA: 0x312C190
	public void NavigationToGachaReward(uint itemId) { }

	// RVA: 0x312C240 Offset: 0x312C240 VA: 0x312C240 Slot: 61
	protected virtual void BeforeNavigationToGachaReward() { }

	// RVA: 0x312C29C Offset: 0x312C29C VA: 0x312C29C Slot: 62
	protected virtual void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x312C2F8 Offset: 0x312C2F8 VA: 0x312C2F8 Slot: 63
	public virtual void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x312C5A0 Offset: 0x312C5A0 VA: 0x312C5A0
	public void HideAnimDownloadCtrl() { }

	// RVA: 0x312C740 Offset: 0x312C740 VA: 0x312C740
	public void HideAnimPlayBtn() { }

	// RVA: 0x312C81C Offset: 0x312C81C VA: 0x312C81C
	public void ShowAnimDownloadCtrl() { }

	// RVA: 0x312C9BC Offset: 0x312C9BC VA: 0x312C9BC
	public UIGachaContentViewSetting GetGameViewSettig() { }

	// RVA: 0x312CA1C Offset: 0x312CA1C VA: 0x312CA1C Slot: 64
	public virtual void OnAnimAssetIsNotReady() { }

	// RVA: 0x312CA78 Offset: 0x312CA78 VA: 0x312CA78 Slot: 65
	public virtual void OnTempHidePreview() { }

	// RVA: 0x312CACC Offset: 0x312CACC VA: 0x312CACC Slot: 66
	public virtual void OnRecoverPreview() { }

	// RVA: 0x312CB28 Offset: 0x312CB28 VA: 0x312CB28 Slot: 67
	public virtual void OnHideContent() { }

	[IDTag(0)]
	// RVA: 0x312CB84 Offset: 0x312CB84 VA: 0x312CB84 Slot: 68
	public virtual void OnShowContent() { }

	[IDTag(1)]
	// RVA: 0x312CBE0 Offset: 0x312CBE0 VA: 0x312CBE0 Slot: 69
	public virtual void OnShowContent(bool needSkipAnim) { }

	// RVA: 0x312CC44 Offset: 0x312CC44 VA: 0x312CC44 Slot: 70
	public virtual void RefreshBuyBtnState() { }

	// RVA: 0x312BF8C Offset: 0x312BF8C VA: 0x312BF8C
	private void RefreshTitleVFX() { }

	[IDTag(0)]
	// RVA: 0x312CD18 Offset: 0x312CD18 VA: 0x312CD18 Slot: 71
	public virtual void OnPurchaseResult(bool isSuccess) { }

	[IDTag(1)]
	// RVA: 0x312CD7C Offset: 0x312CD7C VA: 0x312CD7C Slot: 72
	public virtual void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x312CE10 Offset: 0x312CE10 VA: 0x312CE10 Slot: 73
	public virtual void OnSkipAnim() { }

	// RVA: 0x312CE6C Offset: 0x312CE6C VA: 0x312CE6C Slot: 74
	public virtual void OnSkipFullScreenAnim() { }

	// RVA: 0x312CEC8 Offset: 0x312CEC8 VA: 0x312CEC8 Slot: 75
	public virtual void OnFullScreenAnimOver() { }

	// RVA: 0x312CF24 Offset: 0x312CF24 VA: 0x312CF24 Slot: 76
	public virtual void OnSplashCDNOpen() { }

	// RVA: 0x312CF80 Offset: 0x312CF80 VA: 0x312CF80 Slot: 77
	public virtual void OnSplashCDNClose() { }

	// RVA: 0x312CFDC Offset: 0x312CFDC VA: 0x312CFDC Slot: 78
	public virtual UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x312D044 Offset: 0x312D044 VA: 0x312D044 Slot: 79
	public virtual FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x312D0AC Offset: 0x312D0AC VA: 0x312D0AC
	protected void AdjustWidgtDimFullScreen(UIWidget widget) { }

	// RVA: 0x312D1AC Offset: 0x312D1AC VA: 0x312D1AC
	protected RewardWndCfg CreateGachaExtraRewardCfg(List<ExchangedAward> rewardsAfterOpen, uint conditionNum, List<ItemTagInfo> launchTagItems, Action closeAction, UICommonRewardWndController.WndStyleEnum defaultStyle, ERewardFeatureType featureType, bool includeLuckyType1) { }

	// RVA: 0x312D6D0 Offset: 0x312D6D0 VA: 0x312D6D0
	private void SetGachaExchangeRewardContext(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x312D858 Offset: 0x312D858 VA: 0x312D858
	protected void ShowExchangeResultWnd(UiGachaExchangeSucessContext ctx) { }

	// RVA: 0x312DA7C Offset: 0x312DA7C VA: 0x312DA7C
	protected void ShowRewardWndWithContentVisibility(Action showView, ref Action closeAction) { }

	// RVA: 0x312DD00 Offset: 0x312DD00 VA: 0x312DD00
	protected void OpenCommonRewardWnd(UICommonRewardWndController.WndStyleEnum style, UIModelGacha.GachaDrawType dType, UIGachaBuyBtnController.BuyBtnState state, bool enableAnim, bool useNewItem = false) { }

	// RVA: 0x31395C4 Offset: 0x31395C4 VA: 0x31395C4
	private int CompareRewardList(CommonRewardItemInfo a, CommonRewardItemInfo b) { }

	// RVA: 0x3139018 Offset: 0x3139018 VA: 0x3139018
	private uint GetTotalSpinCount(GachaDesc desc, GachaInfo info) { }

	// RVA: 0x3139234 Offset: 0x3139234 VA: 0x3139234
	private uint GetSecondGooldAwardID(List<CommonRewardItemInfo> rewardInfoList) { }

	[IDTag(1)]
	// RVA: 0x3139950 Offset: 0x3139950 VA: 0x3139950
	private void OnPreviewSceneShowTypeChange(int value) { }

	[IDTag(0)]
	// RVA: 0x31399C8 Offset: 0x31399C8 VA: 0x31399C8 Slot: 80
	protected virtual void OnPreviewSceneShowTypeChange() { }

	// RVA: 0x3139A1C Offset: 0x3139A1C VA: 0x3139A1C Slot: 81
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3139C0C Offset: 0x3139C0C VA: 0x3139C0C Slot: 82
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3139CF8 Offset: 0x3139CF8 VA: 0x3139CF8 Slot: 83
	protected virtual void OnCloseRewardPanel() { }

	// RVA: 0x3139D4C Offset: 0x3139D4C VA: 0x3139D4C
	protected void TryShowCompletionExtraRewardWnd(Action onClose) { }

	// RVA: 0x313A0B0 Offset: 0x313A0B0 VA: 0x313A0B0
	private void OnCompletionExtraRewardClaimed(uint chestID) { }

	// RVA: 0x313A170 Offset: 0x313A170 VA: 0x313A170 Slot: 84
	public virtual void CloseRewardPool() { }

	// RVA: 0x313A1CC Offset: 0x313A1CC VA: 0x313A1CC Slot: 85
	public virtual void OnGachaSceneShowTypeChange(UIGachaSceneShowType type) { }

	// RVA: 0x313A228 Offset: 0x313A228 VA: 0x313A228 Slot: 86
	public virtual void OnGachaCouponInsufficientBuyClick(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x313A374 Offset: 0x313A374 VA: 0x313A374 Slot: 87
	public virtual void SetFrontendPreviewComponent(FrontEndPreviewComponent_Gacha frontEndPreviewComponent) { }

	// RVA: 0x313A3E4 Offset: 0x313A3E4 VA: 0x313A3E4
	public bool IsFrontendPreviewComponentNull() { }

	// RVA: 0x313A44C Offset: 0x313A44C VA: 0x313A44C
	public void ShowPrimeAccess() { }

	// RVA: 0x313A844 Offset: 0x313A844 VA: 0x313A844
	public void HidePrimeAccess() { }

	// RVA: 0x313A930 Offset: 0x313A930 VA: 0x313A930
	public void ShowGachaCountDownController(EGachaPrimeCountDownStyle style, ClientChestType chestInfo, Action onCountDownFinished) { }

	// RVA: 0x313ABAC Offset: 0x313ABAC VA: 0x313ABAC Slot: 88
	public virtual Transform GetPrimeCountDownPos() { }

	// RVA: 0x313AC0C Offset: 0x313AC0C VA: 0x313AC0C Slot: 89
	public virtual Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x313AC6C Offset: 0x313AC6C VA: 0x313AC6C
	public void ShowPrimeGachaLimitedTips(EGachaPrimeLimitedTipsStyle style, ClientChestType chestInfo, Action onCountDownFinished) { }

	// RVA: 0x313AEE8 Offset: 0x313AEE8 VA: 0x313AEE8
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x313B008 Offset: 0x313B008 VA: 0x313B008
	private void <OpenCommonRewardWnd>b__53_1() { }

	[CompilerGenerated]
	// RVA: 0x313B128 Offset: 0x313B128 VA: 0x313B128
	private void <OpenCommonRewardWnd>b__53_10() { }

	[CompilerGenerated]
	// RVA: 0x313B2FC Offset: 0x313B2FC VA: 0x313B2FC
	private void <OpenCommonRewardWnd>b__53_19() { }

	[CompilerGenerated]
	// RVA: 0x313B4D4 Offset: 0x313B4D4 VA: 0x313B4D4
	private void <OpenCommonRewardWnd>b__53_26() { }

	[CompilerGenerated]
	// RVA: 0x313B6AC Offset: 0x313B6AC VA: 0x313B6AC
	private void <OpenCommonRewardWnd>b__53_33() { }

	// RVA: 0x313B884 Offset: 0x313B884 VA: 0x313B884
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20550
{

	// Fields
	public static readonly UIGachaContentBase.<>c <>9; // 0x0
	public static Action <>9__51_0; // 0x8
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__53_0; // 0x10
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__53_9; // 0x18
	public static Predicate<CommonRewardItemInfo> <>9__53_14; // 0x20
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__53_18; // 0x28
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__53_25; // 0x30
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__53_32; // 0x38

	// Methods

	// RVA: 0x313FBB0 Offset: 0x313FBB0 VA: 0x313FBB0
	private static void .cctor() { }

	// RVA: 0x313FC14 Offset: 0x313FC14 VA: 0x313FC14
	public void .ctor() { }

	// RVA: 0x313FC1C Offset: 0x313FC1C VA: 0x313FC1C
	internal void <ShowExchangeResultWnd>b__51_0() { }

	// RVA: 0x313FD00 Offset: 0x313FD00 VA: 0x313FD00
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__53_0(ExchangedAward item) { }

	// RVA: 0x313FD0C Offset: 0x313FD0C VA: 0x313FD0C
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__53_9(ExchangedAward item) { }

	// RVA: 0x313FD18 Offset: 0x313FD18 VA: 0x313FD18
	internal bool <OpenCommonRewardWnd>b__53_14(CommonRewardItemInfo item) { }

	// RVA: 0x313FD30 Offset: 0x313FD30 VA: 0x313FD30
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__53_18(ExchangedAward item) { }

	// RVA: 0x313FD3C Offset: 0x313FD3C VA: 0x313FD3C
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__53_25(ExchangedAward item) { }

	// RVA: 0x313FD48 Offset: 0x313FD48 VA: 0x313FD48
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__53_32(ExchangedAward item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 20551
{

	// Fields
	public UIGachaContentBase <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x313FD54 Offset: 0x313FD54 VA: 0x313FD54
	public void .ctor() { }

	// RVA: 0x313FD5C Offset: 0x313FD5C VA: 0x313FD5C
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 20552
{

	// Fields
	public List<ItemTagInfo> launchTagItems; // 0x10

	// Methods

	// RVA: 0x313FF48 Offset: 0x313FF48 VA: 0x313FF48
	public void .ctor() { }

	// RVA: 0x313FF50 Offset: 0x313FF50 VA: 0x313FF50
	internal CommonRewardItemInfo <CreateGachaExtraRewardCfg>b__0(ExchangedAward item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 20553
{

	// Fields
	public bool rewardWndClosed; // 0x10
	public UIGachaContentBase <>4__this; // 0x18
	public uint gachaID; // 0x20
	public bool wasContentShown; // 0x24
	public Action originalCloseAction; // 0x28

	// Methods

	// RVA: 0x313FF64 Offset: 0x313FF64 VA: 0x313FF64
	public void .ctor() { }

	// RVA: 0x313FF6C Offset: 0x313FF6C VA: 0x313FF6C
	internal void <ShowRewardWndWithContentVisibility>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 20554
{

	// Fields
	public UIGachaIIVTWRewardWndController ctrl; // 0x10
	public bool isLuckySpin; // 0x18

	// Methods

	// RVA: 0x31401F4 Offset: 0x31401F4 VA: 0x31401F4
	public void .ctor() { }

	// RVA: 0x31401FC Offset: 0x31401FC VA: 0x31401FC
	internal void <OpenCommonRewardWnd>b__7() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_1 // TypeDefIndex: 20555
{

	// Fields
	public CommonRewardItemInfo reward; // 0x10

	// Methods

	// RVA: 0x31402A0 Offset: 0x31402A0 VA: 0x31402A0
	public void .ctor() { }

	// RVA: 0x31402A8 Offset: 0x31402A8 VA: 0x31402A8
	internal bool <OpenCommonRewardWnd>b__2(ItemTagInfo x) { }

	// RVA: 0x31402E0 Offset: 0x31402E0 VA: 0x31402E0
	internal bool <OpenCommonRewardWnd>b__3(ExchangedAward x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_10 // TypeDefIndex: 20556
{

	// Fields
	public CommonRewardItemInfo reward; // 0x10

	// Methods

	// RVA: 0x3140318 Offset: 0x3140318 VA: 0x3140318
	public void .ctor() { }

	// RVA: 0x3140320 Offset: 0x3140320 VA: 0x3140320
	internal bool <OpenCommonRewardWnd>b__20(ItemTagInfo x) { }

	// RVA: 0x3140358 Offset: 0x3140358 VA: 0x3140358
	internal bool <OpenCommonRewardWnd>b__21(ExchangedAward x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_11 // TypeDefIndex: 20557
{

	// Fields
	public ExchangedAward item; // 0x10

	// Methods

	// RVA: 0x3140390 Offset: 0x3140390 VA: 0x3140390
	public void .ctor() { }

	// RVA: 0x3140398 Offset: 0x3140398 VA: 0x3140398
	internal bool <OpenCommonRewardWnd>b__22(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_12 // TypeDefIndex: 20558
{

	// Fields
	public GachaResultInfo info; // 0x10
	public UIGachaSilverbladeRewardWndController ctrl; // 0x18
	public bool isLuckySpin; // 0x20

	// Methods

	// RVA: 0x31403C8 Offset: 0x31403C8 VA: 0x31403C8
	public void .ctor() { }

	// RVA: 0x31403D0 Offset: 0x31403D0 VA: 0x31403D0
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__24(ExchangedAward item) { }

	// RVA: 0x31403F8 Offset: 0x31403F8 VA: 0x31403F8
	internal void <OpenCommonRewardWnd>b__30() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_13 // TypeDefIndex: 20559
{

	// Fields
	public CommonRewardItemInfo reward; // 0x10

	// Methods

	// RVA: 0x314049C Offset: 0x314049C VA: 0x314049C
	public void .ctor() { }

	// RVA: 0x31404A4 Offset: 0x31404A4 VA: 0x31404A4
	internal bool <OpenCommonRewardWnd>b__27(ItemTagInfo x) { }

	// RVA: 0x31404DC Offset: 0x31404DC VA: 0x31404DC
	internal bool <OpenCommonRewardWnd>b__28(ExchangedAward x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_14 // TypeDefIndex: 20560
{

	// Fields
	public ExchangedAward item; // 0x10

	// Methods

	// RVA: 0x3140514 Offset: 0x3140514 VA: 0x3140514
	public void .ctor() { }

	// RVA: 0x314051C Offset: 0x314051C VA: 0x314051C
	internal bool <OpenCommonRewardWnd>b__29(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_15 // TypeDefIndex: 20561
{

	// Fields
	public GachaResultInfo info; // 0x10
	public UICommonRewardWndController ctrl; // 0x18
	public bool isLuckySpin; // 0x20

	// Methods

	// RVA: 0x314054C Offset: 0x314054C VA: 0x314054C
	public void .ctor() { }

	// RVA: 0x3140554 Offset: 0x3140554 VA: 0x3140554
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__31(ExchangedAward item) { }

	// RVA: 0x314057C Offset: 0x314057C VA: 0x314057C
	internal void <OpenCommonRewardWnd>b__37() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_16 // TypeDefIndex: 20562
{

	// Fields
	public CommonRewardItemInfo reward; // 0x10

	// Methods

	// RVA: 0x3140620 Offset: 0x3140620 VA: 0x3140620
	public void .ctor() { }

	// RVA: 0x3140628 Offset: 0x3140628 VA: 0x3140628
	internal bool <OpenCommonRewardWnd>b__34(ItemTagInfo x) { }

	// RVA: 0x3140660 Offset: 0x3140660 VA: 0x3140660
	internal bool <OpenCommonRewardWnd>b__35(ExchangedAward x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_17 // TypeDefIndex: 20563
{

	// Fields
	public ExchangedAward item; // 0x10

	// Methods

	// RVA: 0x3140698 Offset: 0x3140698 VA: 0x3140698
	public void .ctor() { }

	// RVA: 0x31406A0 Offset: 0x31406A0 VA: 0x31406A0
	internal bool <OpenCommonRewardWnd>b__36(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_2 // TypeDefIndex: 20564
{

	// Fields
	public ExchangedAward item; // 0x10

	// Methods

	// RVA: 0x31406D0 Offset: 0x31406D0 VA: 0x31406D0
	public void .ctor() { }

	// RVA: 0x31406D8 Offset: 0x31406D8 VA: 0x31406D8
	internal bool <OpenCommonRewardWnd>b__4(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_3 // TypeDefIndex: 20565
{

	// Fields
	public GachaDoubleWheelInfo dwInfo; // 0x10

	// Methods

	// RVA: 0x3140708 Offset: 0x3140708 VA: 0x3140708
	public void .ctor() { }

	// RVA: 0x3140710 Offset: 0x3140710 VA: 0x3140710
	internal bool <OpenCommonRewardWnd>b__5(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_4 // TypeDefIndex: 20566
{

	// Fields
	public GachaShowItem item; // 0x10

	// Methods

	// RVA: 0x3140740 Offset: 0x3140740 VA: 0x3140740
	public void .ctor() { }

	// RVA: 0x3140748 Offset: 0x3140748 VA: 0x3140748
	internal bool <OpenCommonRewardWnd>b__6(CommonRewardItemInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_5 // TypeDefIndex: 20567
{

	// Fields
	public GachaResultInfo info; // 0x10
	public UIGachaNB2RewardWndController ctrl; // 0x18
	public bool isLuckySpin; // 0x20

	// Methods

	// RVA: 0x3140778 Offset: 0x3140778 VA: 0x3140778
	public void .ctor() { }

	// RVA: 0x3140780 Offset: 0x3140780 VA: 0x3140780
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__8(ExchangedAward item) { }

	// RVA: 0x31407A8 Offset: 0x31407A8 VA: 0x31407A8
	internal void <OpenCommonRewardWnd>b__16() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_6 // TypeDefIndex: 20568
{

	// Fields
	public CommonRewardItemInfo reward; // 0x10

	// Methods

	// RVA: 0x314084C Offset: 0x314084C VA: 0x314084C
	public void .ctor() { }

	// RVA: 0x3140854 Offset: 0x3140854 VA: 0x3140854
	internal bool <OpenCommonRewardWnd>b__11(ItemTagInfo x) { }

	// RVA: 0x314088C Offset: 0x314088C VA: 0x314088C
	internal bool <OpenCommonRewardWnd>b__12(ExchangedAward x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_7 // TypeDefIndex: 20569
{

	// Fields
	public ExchangedAward item; // 0x10

	// Methods

	// RVA: 0x31408C4 Offset: 0x31408C4 VA: 0x31408C4
	public void .ctor() { }

	// RVA: 0x31408CC Offset: 0x31408CC VA: 0x31408CC
	internal bool <OpenCommonRewardWnd>b__13(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_8 // TypeDefIndex: 20570
{

	// Fields
	public uint secondGoodId; // 0x10

	// Methods

	// RVA: 0x31408FC Offset: 0x31408FC VA: 0x31408FC
	public void .ctor() { }

	// RVA: 0x3140904 Offset: 0x3140904 VA: 0x3140904
	internal bool <OpenCommonRewardWnd>b__15(CommonRewardItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_9 // TypeDefIndex: 20571
{

	// Fields
	public GachaResultInfo info; // 0x10
	public UIGachaELS_TT53RewardWndController ctrl; // 0x18
	public bool isLuckySpin; // 0x20

	// Methods

	// RVA: 0x3140928 Offset: 0x3140928 VA: 0x3140928
	public void .ctor() { }

	// RVA: 0x3140930 Offset: 0x3140930 VA: 0x3140930
	internal CommonRewardItemInfo <OpenCommonRewardWnd>b__17(ExchangedAward item) { }

	// RVA: 0x3140958 Offset: 0x3140958 VA: 0x3140958
	internal void <OpenCommonRewardWnd>b__23() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaUnlimitedChestContentController : UIGachaContentBase, ILuckySpinContent // TypeDefIndex: 20831
{

	// Fields
	private const float IDLE_REWARD_DISPLAY_TIME = 15;
	private const float CIRCLE_REWARD_DISPLAY_TIME_Quick = 0.00325;
	private const float CIRCLE_REWARD_DISPLAY_TIME_MIN = 0.05;
	private const float SELECT_REWARD_DISPLAY_TIME_MAX = 0.4;
	private const float SELECT_REWARD_DISPLAY_TIME = 0.4;
	private const float SHOW_REWORD_DELAY = 1.35;
	private const int FAKE_CIRCLE_CNT = 15;
	private const int QUICK_CIRCLE_CNT_MIN = 2;
	private const int QUICK_CIRCLE_CNT_MAX = 6;
	private GachaInfo m_GachaInfo; // 0x138
	private ClientChestType m_ClientChestType; // 0x140
	private UIGachaUnlimitedChestContentView m_View; // 0x148
	private int m_MaxItemCount; // 0x150
	private List<GachaShowItem> m_ItemList; // 0x158
	private List<UIGachaUnlimitedChestItemController> m_RewardItemList; // 0x160
	private int m_ExchangeItemCount; // 0x168
	private List<UIGachaUnlimitedExchangeItemController> m_ExchangeItemList; // 0x170
	private HashSet<uint> m_PreviewItemIdSet; // 0x178
	private List<uint> mExchangeToken; // 0x180
	private List<int> mRareIndexs; // 0x188
	private List<int> mRewardIndexs; // 0x190
	private GameObject m_DrawAnimation; // 0x198
	private GameObject m_CDNBgVFX; // 0x1A0
	private ResourceID m_CDNBgVFXResID; // 0x1A8
	private UIFrontEndScene m_FrontEndScene; // 0x1B0
	private bool m_IsShowingInfoCDN; // 0x1B8
	private uint m_CircleDC; // 0x1BC
	private int m_MaxRewardCount; // 0x1C0
	private int m_SelectedIndex; // 0x1C4
	private int m_HighlightIndex; // 0x1C8
	private int m_IterationCounter; // 0x1CC
	private int m_NextRewardCount; // 0x1D0
	private uint m_TempGachaId; // 0x1D4
	private bool m_ChestInit; // 0x1D8
	private bool m_PauseCircle; // 0x1D9
	private uint m_CurrentGachaId; // 0x1DC
	private bool m_NoShowConfirmWnd; // 0x1E0
	private bool m_DontClearPreviewItemIdSet; // 0x1E1
	private bool m_PauseUpdateDoCircle; // 0x1E2
	private bool m_PlayedClothChangeAnim; // 0x1E3
	private bool m_PreviewUIHide; // 0x1E4
	private UIGachaUnlimitedChestContentController.UnlimitedChestViewState m_CurrentState; // 0x1E8

	// Properties
	private bool IsNewBieGacha { get; }

	// Methods

	// RVA: 0x32912A4 Offset: 0x32912A4 VA: 0x32912A4
	private bool get_IsNewBieGacha() { }

	// RVA: 0x3291310 Offset: 0x3291310 VA: 0x3291310
	public static ResourceID GetResourceID() { }

	// RVA: 0x32913BC Offset: 0x32913BC VA: 0x32913BC Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x329142C Offset: 0x329142C VA: 0x329142C Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x3291494 Offset: 0x3291494 VA: 0x3291494 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3291B98 Offset: 0x3291B98 VA: 0x3291B98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3291C60 Offset: 0x3291C60 VA: 0x3291C60 Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x3291DF0 Offset: 0x3291DF0 VA: 0x3291DF0 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x32922B0 Offset: 0x32922B0 VA: 0x32922B0 Slot: 67
	public override void OnHideContent() { }

	[IDTag(0)]
	// RVA: 0x32923A4 Offset: 0x32923A4 VA: 0x32923A4 Slot: 68
	public override void OnShowContent() { }

	[IDTag(1)]
	// RVA: 0x3292D70 Offset: 0x3292D70 VA: 0x3292D70 Slot: 69
	public override void OnShowContent(bool needSkipAnim) { }

	// RVA: 0x3292EA8 Offset: 0x3292EA8 VA: 0x3292EA8
	private void ChangeForbidEscState(bool isForbid) { }

	[IteratorStateMachine]
	// RVA: 0x32926E4 Offset: 0x32926E4 VA: 0x32926E4
	private IEnumerator CoShowCouponGuide() { }

	// RVA: 0x329305C Offset: 0x329305C VA: 0x329305C
	private void ShowCouponGuide() { }

	// RVA: 0x3293470 Offset: 0x3293470 VA: 0x3293470
	private void ShowTenBuyBtnGuide() { }

	// RVA: 0x3293A3C Offset: 0x3293A3C VA: 0x3293A3C
	private void OnTenBuyGuideFinish() { }

	// RVA: 0x3292794 Offset: 0x3292794 VA: 0x3292794
	private void ShowExchangeGuide() { }

	// RVA: 0x3293AB4 Offset: 0x3293AB4 VA: 0x3293AB4
	private void ShowGuaranteedDropGuide() { }

	// RVA: 0x3293B18 Offset: 0x3293B18 VA: 0x3293B18 Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x3293B7C Offset: 0x3293B7C VA: 0x3293B7C Slot: 66
	public override void OnRecoverPreview() { }

	// RVA: 0x3293BDC Offset: 0x3293BDC VA: 0x3293BDC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3293CEC Offset: 0x3293CEC VA: 0x3293CEC
	private void Update() { }

	// RVA: 0x3293EC8 Offset: 0x3293EC8 VA: 0x3293EC8
	public void PreparePuchase() { }

	// RVA: 0x3292344 Offset: 0x3292344 VA: 0x3292344
	public void ClearCache() { }

	// RVA: 0x3294524 Offset: 0x3294524 VA: 0x3294524
	private void ClearAmimation() { }

	// RVA: 0x329462C Offset: 0x329462C VA: 0x329462C Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x32946CC Offset: 0x32946CC VA: 0x32946CC Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x3292C78 Offset: 0x3292C78 VA: 0x3292C78
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x3297864 Offset: 0x3297864 VA: 0x3297864 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x32978CC Offset: 0x32978CC VA: 0x32978CC Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x32974FC Offset: 0x32974FC VA: 0x32974FC
	private void RefreshPrimeShowState() { }

	// RVA: 0x3297934 Offset: 0x3297934 VA: 0x3297934 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3297A20 Offset: 0x3297A20 VA: 0x3297A20 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x329484C Offset: 0x329484C VA: 0x329484C
	private void RefreshCDN() { }

	// RVA: 0x3297C8C Offset: 0x3297C8C VA: 0x3297C8C
	private void SetCDNTexture(UINetworkTexture netTexture, string url, uint endTime) { }

	// RVA: 0x3294DA4 Offset: 0x3294DA4 VA: 0x3294DA4
	private void RefreshCDNBgVFX() { }

	[IteratorStateMachine]
	// RVA: 0x3291AE8 Offset: 0x3291AE8 VA: 0x3291AE8
	private IEnumerator InitInfoCDN() { }

	// RVA: 0x3297B10 Offset: 0x3297B10 VA: 0x3297B10
	private void RefreshInfoCDN() { }

	// RVA: 0x32950C8 Offset: 0x32950C8 VA: 0x32950C8
	private void SetExchangeBtnText() { }

	// RVA: 0x3295258 Offset: 0x3295258 VA: 0x3295258
	private void RefreshProbabilityTipsLabel() { }

	// RVA: 0x3295318 Offset: 0x3295318 VA: 0x3295318
	private void RefreshNewBieTipsLabel() { }

	// RVA: 0x3296600 Offset: 0x3296600 VA: 0x3296600
	private void RefreshCountDownLabel() { }

	// RVA: 0x3297E48 Offset: 0x3297E48 VA: 0x3297E48
	private void OnRareProbabilityClick() { }

	// RVA: 0x3297EA4 Offset: 0x3297EA4 VA: 0x3297EA4
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x3294304 Offset: 0x3294304 VA: 0x3294304
	private void ShowHidePreviewUI(bool show) { }

	// RVA: 0x3297F28 Offset: 0x3297F28 VA: 0x3297F28
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x3298004 Offset: 0x3298004 VA: 0x3298004
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x3298178 Offset: 0x3298178 VA: 0x3298178
	private void OnWeaponSkinPlayAnim() { }

	// RVA: 0x3298254 Offset: 0x3298254 VA: 0x3298254
	private void OnWeaponSkinFinishAnim(bool flag, bool flag1) { }

	// RVA: 0x32983D0 Offset: 0x32983D0 VA: 0x32983D0
	private void OnBooyahPassPreviewSmallItemClick(int value) { }

	// RVA: 0x3298444 Offset: 0x3298444 VA: 0x3298444
	private void OnExchangeBtnClick() { }

	// RVA: 0x329866C Offset: 0x329866C VA: 0x329866C
	private void OnShowPreviewUIBtnClick() { }

	// RVA: 0x32986D0 Offset: 0x32986D0 VA: 0x32986D0
	private void OnGuaranteedDropBtnClick() { }

	// RVA: 0x3291EFC Offset: 0x3291EFC VA: 0x3291EFC
	private void OnClickSelectChestItem(int index) { }

	// RVA: 0x32957D4 Offset: 0x32957D4 VA: 0x32957D4
	private void InitRewardPool() { }

	// RVA: 0x3298A68 Offset: 0x3298A68 VA: 0x3298A68
	private UIGachaUnlimitedChestItemController GetChestItemController(uint type, Transform parent) { }

	// RVA: 0x329687C Offset: 0x329687C VA: 0x329687C
	private void RefreshRewardPool() { }

	// RVA: 0x3297294 Offset: 0x3297294 VA: 0x3297294
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x3298928 Offset: 0x3298928 VA: 0x3298928
	private void SetOutstand(int idx, UIGachaUnlimitedChestItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32941E8 Offset: 0x32941E8 VA: 0x32941E8
	private void SetSingleOutstand(int idx, UIGachaUnlimitedChestItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32953FC Offset: 0x32953FC VA: 0x32953FC
	private void InitExchangeList() { }

	// RVA: 0x3296D74 Offset: 0x3296D74 VA: 0x3296D74
	private void RefreshExtraRewardList(bool needAnim = false) { }

	// RVA: 0x3299468 Offset: 0x3299468 VA: 0x3299468
	public void SetExchangeInfo(bool needAnim) { }

	// RVA: 0x3299648 Offset: 0x3299648 VA: 0x3299648
	private void SetExchangeTokenInfo(bool needAnim, UISprite tokenIcon, UILabel tokenLabel, int tokenIndex) { }

	// RVA: 0x32993C0 Offset: 0x32993C0 VA: 0x32993C0
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x3299844 Offset: 0x3299844 VA: 0x3299844
	private int SpecialExchangeSort(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x32924C8 Offset: 0x32924C8 VA: 0x32924C8
	private void SwitchState(UIGachaUnlimitedChestContentController.UnlimitedChestViewState state, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x329A190 Offset: 0x329A190 VA: 0x329A190 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x329A2AC Offset: 0x329A2AC VA: 0x329A2AC Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x329AC58 Offset: 0x329AC58 VA: 0x329AC58
	private void ShowResult(bool showAnime) { }

	// RVA: 0x329ACF4 Offset: 0x329ACF4 VA: 0x329ACF4
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x329B25C Offset: 0x329B25C VA: 0x329B25C
	private UICommonRewardWndController.WndStyleEnum GetRewardStyle(GachaResultInfo resultInfo, UIModelGacha.GachaDrawType darwType) { }

	// RVA: 0x329885C Offset: 0x329885C VA: 0x329885C
	private bool OnLoopAnimation() { }

	// RVA: 0x32998F8 Offset: 0x32998F8 VA: 0x32998F8
	private void DoCircle(bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	[IteratorStateMachine]
	// RVA: 0x329B368 Offset: 0x329B368 VA: 0x329B368
	private IEnumerator IEShowItemPreview(BaseItemInfo item, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x329B48C Offset: 0x329B48C VA: 0x329B48C
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x329AA48 Offset: 0x329AA48 VA: 0x329AA48
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x329A570 Offset: 0x329A570 VA: 0x329A570
	private void PlayDropBoxAnim(GachaResultInfo info) { }

	// RVA: 0x329B7A4 Offset: 0x329B7A4 VA: 0x329B7A4 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x329B83C Offset: 0x329B83C VA: 0x329B83C
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x329B8D0 Offset: 0x329B8D0 VA: 0x329B8D0
	private void TryStopAnimation(string evt) { }

	// RVA: 0x329AF60 Offset: 0x329AF60 VA: 0x329AF60
	private void EndPlayDrawAnim() { }

	[IteratorStateMachine]
	// RVA: 0x329BA04 Offset: 0x329BA04 VA: 0x329BA04
	private IEnumerator IEDestroyAnimation() { }

	// RVA: 0x329BAE0 Offset: 0x329BAE0 VA: 0x329BAE0 Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x329BC14 Offset: 0x329BC14 VA: 0x329BC14 Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x329BCFC Offset: 0x329BCFC VA: 0x329BCFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x329BF7C Offset: 0x329BF7C VA: 0x329BF7C
	private void <ShowExchangeGuide>b__60_1() { }

	[CompilerGenerated]
	// RVA: 0x329BFE0 Offset: 0x329BFE0 VA: 0x329BFE0
	private void <Update>b__65_0() { }

	[CompilerGenerated]
	// RVA: 0x329BFEC Offset: 0x329BFEC VA: 0x329BFEC
	private void <RefreshCDN>b__77_0() { }

	[CompilerGenerated]
	// RVA: 0x329C094 Offset: 0x329C094 VA: 0x329C094
	private void <RefreshCDN>b__77_1() { }

	[CompilerGenerated]
	// RVA: 0x329C13C Offset: 0x329C13C VA: 0x329C13C
	private void <RefreshCountDownLabel>b__85_0() { }

	[CompilerGenerated]
	// RVA: 0x329C1FC Offset: 0x329C1FC VA: 0x329C1FC
	private void <OnAvatarFinishChangeClothAnim>b__90_0() { }

	[CompilerGenerated]
	// RVA: 0x329C208 Offset: 0x329C208 VA: 0x329C208
	private void <OnWeaponSkinFinishAnim>b__92_0() { }

	// RVA: 0x329C214 Offset: 0x329C214 VA: 0x329C214
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x329C21C Offset: 0x329C21C VA: 0x329C21C
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x329C224 Offset: 0x329C224 VA: 0x329C224
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x329C22C Offset: 0x329C22C VA: 0x329C22C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x329C234 Offset: 0x329C234 VA: 0x329C234
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x329C23C Offset: 0x329C23C VA: 0x329C23C
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x329C244 Offset: 0x329C244 VA: 0x329C244
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x329C24C Offset: 0x329C24C VA: 0x329C24C
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x329C254 Offset: 0x329C254 VA: 0x329C254
	public void <>iFixBaseProxy_OnShowContent(bool P0) { }

	// RVA: 0x329C25C Offset: 0x329C25C VA: 0x329C25C
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x329C264 Offset: 0x329C264 VA: 0x329C264
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x329C26C Offset: 0x329C26C VA: 0x329C26C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x329C274 Offset: 0x329C274 VA: 0x329C274
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x329C27C Offset: 0x329C27C VA: 0x329C27C
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x329C284 Offset: 0x329C284 VA: 0x329C284
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x329C28C Offset: 0x329C28C VA: 0x329C28C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x329C294 Offset: 0x329C294 VA: 0x329C294
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x329C29C Offset: 0x329C29C VA: 0x329C29C
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x329C2A4 Offset: 0x329C2A4 VA: 0x329C2A4
	public void <>iFixBaseProxy_OnSkipAnim() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UnlimitedChestViewState // TypeDefIndex: 20822
{

	// Fields
	public int value__; // 0x0
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState None = 0;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState IdleLoop = 1;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState Selected = 2;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState SingleLoop = 3;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState MultiLoop = 4;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState LotteryAnimation = 5;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState LotteryAnimationV2 = 6;
	public const UIGachaUnlimitedChestContentController.UnlimitedChestViewState OnShowRwardWnd = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20823
{

	// Fields
	public static readonly UIGachaUnlimitedChestContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__57_0; // 0x8
	public static EventDelegate.Callback <>9__60_0; // 0x10

	// Methods

	// RVA: 0x329C2AC Offset: 0x329C2AC VA: 0x329C2AC
	private static void .cctor() { }

	// RVA: 0x329C310 Offset: 0x329C310 VA: 0x329C310
	public void .ctor() { }

	// RVA: 0x329C318 Offset: 0x329C318 VA: 0x329C318
	internal void <ShowCouponGuide>b__57_0() { }

	// RVA: 0x329C374 Offset: 0x329C374 VA: 0x329C374
	internal void <ShowExchangeGuide>b__60_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 20824
{

	// Fields
	public UIGachaUnlimitedChestContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18
	public bool needSkipKillNotify; // 0x19

	// Methods

	// RVA: 0x329B360 Offset: 0x329B360 VA: 0x329B360
	public void .ctor() { }

	// RVA: 0x329C3D0 Offset: 0x329C3D0 VA: 0x329C3D0
	internal void <DoCircle>b__0() { }

	// RVA: 0x329C3F4 Offset: 0x329C3F4 VA: 0x329C3F4
	internal void <DoCircle>b__1() { }

	// RVA: 0x329C418 Offset: 0x329C418 VA: 0x329C418
	internal void <DoCircle>b__3() { }

	// RVA: 0x329C43C Offset: 0x329C43C VA: 0x329C43C
	internal void <DoCircle>b__2() { }

	// RVA: 0x329C460 Offset: 0x329C460 VA: 0x329C460
	internal void <DoCircle>b__4() { }

	// RVA: 0x329C484 Offset: 0x329C484 VA: 0x329C484
	internal void <DoCircle>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 20825
{

	// Fields
	public UIGachaUnlimitedChestContentController <>4__this; // 0x10
	public UINetworkTexture netTexture; // 0x18

	// Methods

	// RVA: 0x3297E0C Offset: 0x3297E0C VA: 0x3297E0C
	public void .ctor() { }

	// RVA: 0x329C4A8 Offset: 0x329C4A8 VA: 0x329C4A8
	internal void <SetCDNTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 20826
{

	// Fields
	public ulong curTimeStamp; // 0x10

	// Methods

	// RVA: 0x3297E40 Offset: 0x3297E40 VA: 0x3297E40
	public void .ctor() { }

	// RVA: 0x329C55C Offset: 0x329C55C VA: 0x329C55C
	internal bool <RefreshInfoCDN>b__0(AdvertDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowCouponGuide>d__56 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20827
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaUnlimitedChestContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3293030 Offset: 0x3293030 VA: 0x3293030
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x329C608 Offset: 0x329C608 VA: 0x329C608 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x329C60C Offset: 0x329C60C VA: 0x329C60C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x329C68C Offset: 0x329C68C VA: 0x329C68C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x329C694 Offset: 0x329C694 VA: 0x329C694 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x329C6D4 Offset: 0x329C6D4 VA: 0x329C6D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEDestroyAnimation>d__126 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20828
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaUnlimitedChestContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x329BAB4 Offset: 0x329BAB4 VA: 0x329BAB4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x329C6DC Offset: 0x329C6DC VA: 0x329C6DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x329C6E0 Offset: 0x329C6E0 VA: 0x329C6E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x329C760 Offset: 0x329C760 VA: 0x329C760 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x329C768 Offset: 0x329C768 VA: 0x329C768 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x329C7A8 Offset: 0x329C7A8 VA: 0x329C7A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEShowItemPreview>d__118 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20829
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseItemInfo item; // 0x20
	public UIGachaUnlimitedChestContentController <>4__this; // 0x28
	public bool needSkipAnim; // 0x30
	public bool needSkipKillNotify; // 0x31

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x329B460 Offset: 0x329B460 VA: 0x329B460
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x329C7B0 Offset: 0x329C7B0 VA: 0x329C7B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x329C7B4 Offset: 0x329C7B4 VA: 0x329C7B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x329C988 Offset: 0x329C988 VA: 0x329C988 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x329C990 Offset: 0x329C990 VA: 0x329C990 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x329C9D0 Offset: 0x329C9D0 VA: 0x329C9D0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitInfoCDN>d__80 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20830
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaUnlimitedChestContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3297E14 Offset: 0x3297E14 VA: 0x3297E14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x329C9D8 Offset: 0x329C9D8 VA: 0x329C9D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x329C9DC Offset: 0x329C9DC VA: 0x329C9DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x329CBA0 Offset: 0x329CBA0 VA: 0x329CBA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x329CBA8 Offset: 0x329CBA8 VA: 0x329CBA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x329CBE8 Offset: 0x329CBE8 VA: 0x329CBE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

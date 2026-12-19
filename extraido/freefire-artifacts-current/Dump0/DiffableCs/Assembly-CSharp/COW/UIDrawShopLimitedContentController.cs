// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopLimitedContentController : UIDrawShopContentBaseController // TypeDefIndex: 16524
{

	// Fields
	private const float CIRCLE_REWARD_DISPLAY_TIME_QUICK = 0.01;
	private const float CIRCLE_REWARD_DISPLAY_TIME_MIN = 0.2;
	private const float SELECT_REWARD_DISPLAY_TIME = 0.4;
	private const float SHOW_REWARD_DELAY = 1.35;
	private const int FAKE_CIRCLE_CNT = 15;
	private const int QUICK_CIRCLE_CNT_MIN = 2;
	private const int QUICK_CIRCLE_CNT_MAX = 6;
	private const float DIRECT_DROP_DELAY = 0.3;
	private const float DROP_NEXT_REWARD_DELAY = 0.5;
	private UIDrawShopLimitedContentView m_View; // 0x170
	private UIDrawShopLimitedBuyBtnController m_DrawShopBuyBtnCtrl; // 0x178
	private DrawShopLimitedPoolSettingDesc m_SettingDesc; // 0x180
	private DrawShopLimitedPoolChangeSkinDesc m_SkinDesc; // 0x188
	private UIDrawShopLimitedLayoutRewardController m_LayoutController; // 0x190
	private Dictionary<int, UIDrawShopLimitedLayoutRewardController> m_LayoutControllerDict; // 0x198
	private List<UIDrawShopLimitedRewardItemController> m_CachedRewardItems; // 0x1A0
	private int m_SelectedItemIndex; // 0x1A8
	private List<UIDrawShopLimitedRewardItemController> m_DrawResultItems; // 0x1B0
	private List<ExchangedAward> m_CachedExchangedAwards; // 0x1B8
	private List<ItemTagInfo> m_CachedTagItems; // 0x1C0
	private uint m_CachedSelectedPoolItemId; // 0x1C8
	private UIDrawShopLimitedContentController.DrawShopLimitedState m_CurrentState; // 0x1CC
	private bool m_IsInitialized; // 0x1D0
	private uint m_LoopDelayCall; // 0x1D4
	private uint m_PoolItemSetDropStateDelayCall; // 0x1D8
	private const float POOL_ITEM_SET_DROP_STATE_DELAY = 0.15;
	private uint m_ShowDefaultDisplayModelDelayCall; // 0x1DC
	private bool m_NeedShowInitialContent; // 0x1E0
	private uint m_PrimeLimitedTipsDelayCall; // 0x1E4
	private DelayCallSequencer m_RebackAnimSequencer; // 0x1E8
	private Queue<int> m_DrawResultIndexes; // 0x1F0
	private int m_SelectedDrawResultIndex; // 0x1F8
	private int m_HighlightIndex; // 0x1FC
	private int m_IterationCounter; // 0x200
	private int m_NextRewardCount; // 0x204
	private int m_MaxRewardCount; // 0x208
	private int m_MaxItemCount; // 0x20C
	private const int TOTAL_TURN = 8;
	private int m_NextTurn; // 0x210
	private bool m_HasPendingPurchase; // 0x214
	private bool m_IsShowingGuide; // 0x215
	private bool m_HasPendingDrawAnimation; // 0x216
	private bool m_PreviewUIHide; // 0x217
	private bool m_PlayedPreviewAnim; // 0x218
	private HashSet<uint> m_PreviewItemIdSet; // 0x220

	// Methods

	// RVA: 0x1DF9CB4 Offset: 0x1DF9CB4 VA: 0x1DF9CB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DF9D60 Offset: 0x1DF9D60 VA: 0x1DF9D60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DFA1B8 Offset: 0x1DFA1B8 VA: 0x1DFA1B8
	private void InitCGReplayNodes() { }

	// RVA: 0x1DFA3EC Offset: 0x1DFA3EC VA: 0x1DFA3EC Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(0)]
	// RVA: 0x1DFA598 Offset: 0x1DFA598 VA: 0x1DFA598
	public void ShowPreview(BaseItemInfo itemInfo, bool skipAnim = false, bool needSkipKillNotify = false) { }

	[IDTag(1)]
	// RVA: 0x1DFA6B8 Offset: 0x1DFA6B8 VA: 0x1DFA6B8
	public void ShowPreview(DrawShopPoolItemData itemData, bool skipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x1DFA7A8 Offset: 0x1DFA7A8 VA: 0x1DFA7A8
	private bool IsPreviewItemShown(uint itemId) { }

	// RVA: 0x1DFA860 Offset: 0x1DFA860 VA: 0x1DFA860
	private void MarkPreviewItemShown(uint itemId) { }

	// RVA: 0x1DFA914 Offset: 0x1DFA914 VA: 0x1DFA914
	private void ShowHidePreviewUI(bool show) { }

	// RVA: 0x1DFAAB4 Offset: 0x1DFAAB4 VA: 0x1DFAAB4 Slot: 58
	protected override void InitBuyButtons() { }

	// RVA: 0x1DFABC4 Offset: 0x1DFABC4 VA: 0x1DFABC4 Slot: 59
	protected override void OnRefreshContentUI() { }

	// RVA: 0x1DFD570 Offset: 0x1DFD570 VA: 0x1DFD570
	private void ScheduleInitialContent() { }

	// RVA: 0x1DFD764 Offset: 0x1DFD764 VA: 0x1DFD764 Slot: 60
	protected override UIWidget GetContentPreviewBorder() { }

	// RVA: 0x1DFD838 Offset: 0x1DFD838 VA: 0x1DFD838 Slot: 61
	protected override FrontendPreviewType GetContentPreviewType() { }

	// RVA: 0x1DFD890 Offset: 0x1DFD890 VA: 0x1DFD890 Slot: 110
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x1DFD8F0 Offset: 0x1DFD8F0 VA: 0x1DFD8F0 Slot: 111
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x1DFD950 Offset: 0x1DFD950 VA: 0x1DFD950 Slot: 112
	public override GameObject GetTimeContainsObject() { }

	// RVA: 0x1DFD9B8 Offset: 0x1DFD9B8 VA: 0x1DFD9B8 Slot: 114
	public override GameObject GetBuyButtonObject() { }

	// RVA: 0x1DFDA80 Offset: 0x1DFDA80 VA: 0x1DFDA80 Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x1DFDAF0 Offset: 0x1DFDAF0 VA: 0x1DFDAF0 Slot: 115
	protected override void ApplyNonPrimeState() { }

	// RVA: 0x1DFDB64 Offset: 0x1DFDB64 VA: 0x1DFDB64 Slot: 109
	protected override void ShowPrimeLimitedTips(EGachaPrimeLimitedTipsStyle style, long primeStartTime, long startTimeStamp, Action onCountDownFinished) { }

	// RVA: 0x1DFDD80 Offset: 0x1DFDD80 VA: 0x1DFDD80 Slot: 106
	protected override void ShowPrimeAccess() { }

	// RVA: 0x1DFB140 Offset: 0x1DFB140 VA: 0x1DFB140
	private void RefreshTitle() { }

	// RVA: 0x1DFB210 Offset: 0x1DFB210 VA: 0x1DFB210
	private void RefreshCountdown() { }

	// RVA: 0x1DFE19C Offset: 0x1DFE19C VA: 0x1DFE19C
	private void OnCountdownEnd() { }

	// RVA: 0x1DFB3E0 Offset: 0x1DFB3E0 VA: 0x1DFB3E0
	private void RefreshRewardPool() { }

	// RVA: 0x1DFEC28 Offset: 0x1DFEC28 VA: 0x1DFEC28
	private void RefreshCachedRewardItems() { }

	// RVA: 0x1DFE790 Offset: 0x1DFE790 VA: 0x1DFE790
	private void CreateOrSwitchLayoutController(EDrawShopLayoutType layoutType, List<DrawShopPoolItemData> poolData) { }

	// RVA: 0x1DFE2A8 Offset: 0x1DFE2A8 VA: 0x1DFE2A8
	private List<DrawShopPoolItemData> GetPoolRewardData() { }

	// RVA: 0x1DFF5B8 Offset: 0x1DFF5B8 VA: 0x1DFF5B8
	private Transform GetDropItemTransform(int index) { }

	// RVA: 0x1DFF658 Offset: 0x1DFF658 VA: 0x1DFF658
	private UIDrawShopLimitedRewardItemController CreateRewardItemByRarity(DrawShopPoolItemData itemData, Transform parentTransform) { }

	// RVA: 0x1DFF7E0 Offset: 0x1DFF7E0 VA: 0x1DFF7E0
	private void ClearDrawResultItems(bool clearModelSelection = true) { }

	// RVA: 0x1DFBD38 Offset: 0x1DFBD38 VA: 0x1DFBD38
	private void SetCDN() { }

	// RVA: 0x1DFFAB4 Offset: 0x1DFFAB4 VA: 0x1DFFAB4
	private void StopAllCDNDownloads() { }

	// RVA: 0x1DFC6C8 Offset: 0x1DFC6C8 VA: 0x1DFC6C8
	private void RefreshGoodsBgColor(bool isInit = true) { }

	// RVA: 0x1DF8920 Offset: 0x1DF8920 VA: 0x1DF8920
	public void OnBuy() { }

	// RVA: 0x1DFFC54 Offset: 0x1DFFC54 VA: 0x1DFFC54 Slot: 92
	public override void OnDiscountUpdated() { }

	// RVA: 0x1DFFCB8 Offset: 0x1DFFCB8 VA: 0x1DFFCB8 Slot: 94
	public override void RefreshBuyButtonState() { }

	// RVA: 0x1DFFF68 Offset: 0x1DFFF68 VA: 0x1DFFF68
	private void UpdateBuyButtonEnabled() { }

	// RVA: 0x1DFFBAC Offset: 0x1DFFBAC VA: 0x1DFFBAC
	private bool HasSelectedDrawResultItem() { }

	// RVA: 0x1E00108 Offset: 0x1E00108 VA: 0x1E00108 Slot: 87
	public override void OnDrawSuccess(object[] param) { }

	// RVA: 0x1E00A58 Offset: 0x1E00A58 VA: 0x1E00A58
	public void PlayPendingDrawAnimation() { }

	// RVA: 0x1E005B0 Offset: 0x1E005B0 VA: 0x1E005B0
	private int FindRewardItemIndexByPoolItemId(uint poolItemId) { }

	// RVA: 0x1E00AD8 Offset: 0x1E00AD8 VA: 0x1E00AD8
	private int GetRandomAvailableItemIndex() { }

	// RVA: 0x1E00DC8 Offset: 0x1E00DC8 VA: 0x1E00DC8
	private bool IsItemAlreadyDropped(uint poolItemId) { }

	// RVA: 0x1E009C0 Offset: 0x1E009C0 VA: 0x1E009C0
	private void PlayDrawAnimation() { }

	// RVA: 0x1E00FFC Offset: 0x1E00FFC VA: 0x1E00FFC
	private void PlayDirectDropAnimationForFinalRound() { }

	// RVA: 0x1E01298 Offset: 0x1E01298 VA: 0x1E01298
	private void PlayDirectDropForReward() { }

	// RVA: 0x1E01094 Offset: 0x1E01094 VA: 0x1E01094
	private void PlayWheelSpinAnimation() { }

	// RVA: 0x1E01148 Offset: 0x1E01148 VA: 0x1E01148
	private void OnDrawAnimationComplete() { }

	// RVA: 0x1E01A2C Offset: 0x1E01A2C VA: 0x1E01A2C
	private void ApplyLimitedPoolRewardDropUpBuff(CommonRewardItemInfo rewardInfo) { }

	// RVA: 0x1E00754 Offset: 0x1E00754 VA: 0x1E00754
	public void ShowPurchaseSuccessReward() { }

	// RVA: 0x1E02F90 Offset: 0x1E02F90 VA: 0x1E02F90
	private void ShowPurchaseSuccessRewardSimple() { }

	// RVA: 0x1E01AB8 Offset: 0x1E01AB8 VA: 0x1E01AB8
	private void ShowPurchaseSuccessRewardWithBundleOpen() { }

	// RVA: 0x1E039AC Offset: 0x1E039AC VA: 0x1E039AC
	private void OnPurchaseRewardWindowClosed() { }

	// RVA: 0x1E03D8C Offset: 0x1E03D8C VA: 0x1E03D8C
	private void PlayUnselectedItemsRebackAnimation() { }

	// RVA: 0x1E03E20 Offset: 0x1E03E20 VA: 0x1E03E20
	private void InitRebackAnimSequencer() { }

	// RVA: 0x1E03F7C Offset: 0x1E03F7C VA: 0x1E03F7C
	private float GetRebackAnimStepDuration(int step) { }

	// RVA: 0x1E03FF0 Offset: 0x1E03FF0 VA: 0x1E03FF0
	private void ExecuteRebackAnimStep(int step) { }

	// RVA: 0x1E042AC Offset: 0x1E042AC VA: 0x1E042AC
	private void OnRebackAnimationComplete() { }

	// RVA: 0x1E01718 Offset: 0x1E01718 VA: 0x1E01718
	private void DoDrawCircle() { }

	// RVA: 0x1E0449C Offset: 0x1E0449C VA: 0x1E0449C
	private void OnRewardDrop() { }

	// RVA: 0x1E04600 Offset: 0x1E04600 VA: 0x1E04600
	private void PlayDropAnimationForReward(int poolIndex) { }

	// RVA: 0x1E04668 Offset: 0x1E04668 VA: 0x1E04668
	private void CreateDropItemForReward(int poolIndex, bool reposition) { }

	// RVA: 0x1E04A7C Offset: 0x1E04A7C VA: 0x1E04A7C
	private void SkipAndGenerateAllRewards() { }

	// RVA: 0x1DFCBC4 Offset: 0x1DFCBC4 VA: 0x1DFCBC4
	private void CreatePendingDropItemsOnInit(List<uint> pendingPoolItemIds) { }

	// RVA: 0x1DFB498 Offset: 0x1DFB498 VA: 0x1DFB498
	private void RefreshPoolChooseTipsLabel(bool isInit = false) { }

	// RVA: 0x1DFB7F8 Offset: 0x1DFB7F8 VA: 0x1DFB7F8
	private void RefreshTopTipsLabel() { }

	// RVA: 0x1E04E48 Offset: 0x1E04E48 VA: 0x1E04E48
	private void ApplyTopPriceTipsLabel(DrawShopLimitedPoolPrice price, string locKey) { }

	// RVA: 0x1DFBAA8 Offset: 0x1DFBAA8 VA: 0x1DFBAA8
	private void RefreshStartAndEndLabel(bool isInit = false) { }

	// RVA: 0x1E01460 Offset: 0x1E01460 VA: 0x1E01460
	private void SetAllRewardItemsViewStage(EDrawShopItemViewStage stage) { }

	// RVA: 0x1E015BC Offset: 0x1E015BC VA: 0x1E015BC
	private void SetRewardItemViewStage(int index, EDrawShopItemViewStage stage) { }

	// RVA: 0x1E051B4 Offset: 0x1E051B4 VA: 0x1E051B4
	private void ShowDrawResultDirectly() { }

	// RVA: 0x1E055A8 Offset: 0x1E055A8 VA: 0x1E055A8
	private void UpdatePoolItemsStateForDroppedRewards() { }

	// RVA: 0x1E0587C Offset: 0x1E0587C VA: 0x1E0587C Slot: 88
	public override void OnDrawFailed(object[] param) { }

	// RVA: 0x1E059A8 Offset: 0x1E059A8 VA: 0x1E059A8
	private void OnStartBtnClick() { }

	// RVA: 0x1E05B04 Offset: 0x1E05B04 VA: 0x1E05B04
	private void OnTitleBtnClick() { }

	// RVA: 0x1E05CE8 Offset: 0x1E05CE8 VA: 0x1E05CE8 Slot: 63
	public override void ShowViewOnOverAnimation() { }

	// RVA: 0x1E05D40 Offset: 0x1E05D40 VA: 0x1E05D40
	private void ShowDefaultDisplayModel() { }

	// RVA: 0x1E05EE4 Offset: 0x1E05EE4 VA: 0x1E05EE4
	private void OnClickSelectRewardItem(int index) { }

	// RVA: 0x1E06240 Offset: 0x1E06240 VA: 0x1E06240
	private void DetectAndSelectDrawResultItemByClickPos() { }

	// RVA: 0x1E0654C Offset: 0x1E0654C VA: 0x1E0654C
	private void OnClickDrawResultDropItem(int index) { }

	// RVA: 0x1E068E0 Offset: 0x1E068E0 VA: 0x1E068E0
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x1E06958 Offset: 0x1E06958 VA: 0x1E06958
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x1E069DC Offset: 0x1E069DC VA: 0x1E069DC
	private void OnWeaponSkinPlayAnim() { }

	// RVA: 0x1E06A54 Offset: 0x1E06A54 VA: 0x1E06A54
	private void OnWeaponSkinFinishAnim(bool flag, bool flag1) { }

	// RVA: 0x1E06AF0 Offset: 0x1E06AF0 VA: 0x1E06AF0
	private void OnShowPreviewUIBtnClick() { }

	// RVA: 0x1E06860 Offset: 0x1E06860 VA: 0x1E06860
	private void SaveSelectedDropItemIndexToModel(int index) { }

	// RVA: 0x1DFFA40 Offset: 0x1DFFA40 VA: 0x1DFFA40
	private void ClearSelectedDropItemIndexInModel() { }

	// RVA: 0x1E04C74 Offset: 0x1E04C74 VA: 0x1E04C74
	private void RestoreSelectedDropItem() { }

	// RVA: 0x1DFC93C Offset: 0x1DFC93C VA: 0x1DFC93C
	private void UpdateCachedRewardItemsRemoveState() { }

	// RVA: 0x1E06B4C Offset: 0x1E06B4C VA: 0x1E06B4C Slot: 89
	public override void OnTokenUpdated() { }

	// RVA: 0x1DFAF88 Offset: 0x1DFAF88 VA: 0x1DFAF88
	private void SwitchState(UIDrawShopLimitedContentController.DrawShopLimitedState newState) { }

	// RVA: 0x1DFFF08 Offset: 0x1DFFF08 VA: 0x1DFFF08
	private bool IsInAnimationState() { }

	// RVA: 0x1E06BA8 Offset: 0x1E06BA8 VA: 0x1E06BA8 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x1E06E94 Offset: 0x1E06E94 VA: 0x1E06E94 Slot: 73
	public override void OnSkipDrawAnimation() { }

	// RVA: 0x1E0707C Offset: 0x1E0707C VA: 0x1E0707C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E07210 Offset: 0x1E07210 VA: 0x1E07210
	private void <ScheduleInitialContent>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x1E0770C Offset: 0x1E0770C VA: 0x1E0770C
	private void <ScheduleInitialContent>b__58_1() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x1E07710 Offset: 0x1E07710 VA: 0x1E07710
	private void <>n__0(EGachaPrimeLimitedTipsStyle style, long primeStartTime, long startTimeStamp, Action onCountDownFinished) { }

	[CompilerGenerated]
	// RVA: 0x1E07718 Offset: 0x1E07718 VA: 0x1E07718
	private void <SetCDN>b__79_0() { }

	[CompilerGenerated]
	// RVA: 0x1E07778 Offset: 0x1E07778 VA: 0x1E07778
	private void <SetCDN>b__79_1() { }

	[CompilerGenerated]
	// RVA: 0x1E077F0 Offset: 0x1E077F0 VA: 0x1E077F0
	private void <SetCDN>b__79_2() { }

	[CompilerGenerated]
	// RVA: 0x1E07850 Offset: 0x1E07850 VA: 0x1E07850
	private void <SetCDN>b__79_3() { }

	[CompilerGenerated]
	// RVA: 0x1E07888 Offset: 0x1E07888 VA: 0x1E07888
	private void <SetCDN>b__79_4() { }

	[CompilerGenerated]
	// RVA: 0x1E078F4 Offset: 0x1E078F4 VA: 0x1E078F4
	private void <OnDrawAnimationComplete>b__96_0() { }

	[CompilerGenerated]
	// RVA: 0x1E078FC Offset: 0x1E078FC VA: 0x1E078FC
	private void <ShowDrawResultDirectly>b__119_0() { }

	// RVA: 0x1E07900 Offset: 0x1E07900 VA: 0x1E07900
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E07908 Offset: 0x1E07908 VA: 0x1E07908
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1E07910 Offset: 0x1E07910 VA: 0x1E07910
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x1E07918 Offset: 0x1E07918 VA: 0x1E07918
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x1E07920 Offset: 0x1E07920 VA: 0x1E07920
	public GameObject <>iFixBaseProxy_GetTimeContainsObject() { }

	// RVA: 0x1E07928 Offset: 0x1E07928 VA: 0x1E07928
	public GameObject <>iFixBaseProxy_GetBuyButtonObject() { }

	// RVA: 0x1E07930 Offset: 0x1E07930 VA: 0x1E07930
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x1E07938 Offset: 0x1E07938 VA: 0x1E07938
	public void <>iFixBaseProxy_ApplyNonPrimeState() { }

	// RVA: 0x1E07940 Offset: 0x1E07940 VA: 0x1E07940
	public void <>iFixBaseProxy_ShowPrimeLimitedTips(EGachaPrimeLimitedTipsStyle P0, long P1, long P2, Action P3) { }

	// RVA: 0x1E07948 Offset: 0x1E07948 VA: 0x1E07948
	public void <>iFixBaseProxy_ShowPrimeAccess() { }

	// RVA: 0x1E07950 Offset: 0x1E07950 VA: 0x1E07950
	public void <>iFixBaseProxy_OnDiscountUpdated() { }

	// RVA: 0x1E07958 Offset: 0x1E07958 VA: 0x1E07958
	public void <>iFixBaseProxy_RefreshBuyButtonState() { }

	// RVA: 0x1E07960 Offset: 0x1E07960 VA: 0x1E07960
	public void <>iFixBaseProxy_OnDrawSuccess(object[] P0) { }

	// RVA: 0x1E07968 Offset: 0x1E07968 VA: 0x1E07968
	public void <>iFixBaseProxy_OnDrawFailed(object[] P0) { }

	// RVA: 0x1E07970 Offset: 0x1E07970 VA: 0x1E07970
	public void <>iFixBaseProxy_ShowViewOnOverAnimation() { }

	// RVA: 0x1E07978 Offset: 0x1E07978 VA: 0x1E07978
	public void <>iFixBaseProxy_OnTokenUpdated() { }

	// RVA: 0x1E07980 Offset: 0x1E07980 VA: 0x1E07980
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x1E07988 Offset: 0x1E07988 VA: 0x1E07988
	public void <>iFixBaseProxy_OnSkipDrawAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DrawShopLimitedState // TypeDefIndex: 16516
{

	// Fields
	public int value__; // 0x0
	public const UIDrawShopLimitedContentController.DrawShopLimitedState None = 0;
	public const UIDrawShopLimitedContentController.DrawShopLimitedState Selected = 1;
	public const UIDrawShopLimitedContentController.DrawShopLimitedState MultiDrawAnimation = 2;
	public const UIDrawShopLimitedContentController.DrawShopLimitedState ShowDropReward = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERebackAnimStep // TypeDefIndex: 16517
{

	// Fields
	public int value__; // 0x0
	public const UIDrawShopLimitedContentController.ERebackAnimStep WaitBeforeReback = 0;
	public const UIDrawShopLimitedContentController.ERebackAnimStep PlayDropItemReback = 1;
	public const UIDrawShopLimitedContentController.ERebackAnimStep PlayPoolItemReback = 2;
	public const UIDrawShopLimitedContentController.ERebackAnimStep Complete = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16518
{

	// Fields
	public static readonly UIDrawShopLimitedContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__49_0; // 0x8

	// Methods

	// RVA: 0x1E07990 Offset: 0x1E07990 VA: 0x1E07990
	private static void .cctor() { }

	// RVA: 0x1E079F4 Offset: 0x1E079F4 VA: 0x1E079F4
	public void .ctor() { }

	// RVA: 0x1E079FC Offset: 0x1E079FC VA: 0x1E079FC
	internal void <InitCGReplayNodes>b__49_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 16519
{

	// Fields
	public UIDrawShopLimitedContentController <>4__this; // 0x10
	public int capturedIndex; // 0x18

	// Methods

	// RVA: 0x1E04A74 Offset: 0x1E04A74 VA: 0x1E04A74
	public void .ctor() { }

	// RVA: 0x1E07A94 Offset: 0x1E07A94 VA: 0x1E07A94
	internal void <CreateDropItemForReward>b__0(int index) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass112_0 // TypeDefIndex: 16520
{

	// Fields
	public int capturedIndex; // 0x10
	public UIDrawShopLimitedContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x1E04C64 Offset: 0x1E04C64 VA: 0x1E04C64
	public void .ctor() { }

	// RVA: 0x1E07AB4 Offset: 0x1E07AB4 VA: 0x1E07AB4
	internal void <CreatePendingDropItemsOnInit>b__0(int clickIndex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass112_1 // TypeDefIndex: 16521
{

	// Fields
	public int capturedIndex; // 0x10
	public UIDrawShopLimitedContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x1E04C6C Offset: 0x1E04C6C VA: 0x1E04C6C
	public void .ctor() { }

	// RVA: 0x1E07AD4 Offset: 0x1E07AD4 VA: 0x1E07AD4
	internal void <CreatePendingDropItemsOnInit>b__1(int clickIndex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 16522
{

	// Fields
	public UIDrawShopLimitedContentController <>4__this; // 0x10
	public long primeStartTime; // 0x18
	public long startTimeStamp; // 0x20
	public Action onCountDownFinished; // 0x28

	// Methods

	// RVA: 0x1DFDD78 Offset: 0x1DFDD78 VA: 0x1DFDD78
	public void .ctor() { }

	// RVA: 0x1E07AF4 Offset: 0x1E07AF4 VA: 0x1E07AF4
	internal void <ShowPrimeLimitedTips>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 16523
{

	// Fields
	public UIDrawShopLimitedContentController <>4__this; // 0x10
	public int poolIndex; // 0x18

	// Methods

	// RVA: 0x1E01458 Offset: 0x1E01458 VA: 0x1E01458
	public void .ctor() { }

	// RVA: 0x1E07B24 Offset: 0x1E07B24 VA: 0x1E07B24
	internal void <PlayDirectDropForReward>b__0() { }
}

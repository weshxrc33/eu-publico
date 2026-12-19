// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWB_Gacha_TW_ContentController : UIGachaContentBase, ILuckySpinContent // TypeDefIndex: 20851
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
	private static readonly int[] RewardContainerIndices; // 0x0
	private static readonly Vector2[] QuantityLabelLocalPositions; // 0x8
	private GachaInfo m_GachaInfo; // 0x138
	private ClientChestType m_ClientChestType; // 0x140
	private UIWB_Gacha_TW_ContentView m_View; // 0x148
	private int m_MaxItemCount; // 0x150
	private List<GachaShowItem> m_ItemList; // 0x158
	private List<UIWB_Gacha_TW_ItemController> m_RewardItemList; // 0x160
	private int m_ExchangeItemCount; // 0x168
	private List<UIWB_Gacha_TW_ExchangeItemController> m_ExchangeItemList; // 0x170
	private HashSet<uint> m_PreviewItemIdSet; // 0x178
	private List<uint> mExchangeToken; // 0x180
	private List<int> mRareIndexs; // 0x188
	private List<int> mRewardIndexs; // 0x190
	private GameObject m_DrawAnimation; // 0x198
	private GameObject m_CDNBgVFX; // 0x1A0
	private ResourceID m_CDNBgVFXResID; // 0x1A8
	private const string WBEnterAnimDailyKey = "WBEnterAnimDaily_{0}_{1}";
	private uint m_WBEnterAnimDelayCall; // 0x1AC
	private GameObject m_WBEnterTML; // 0x1B0
	private PlayableDirector m_WBEnterTMLPD; // 0x1B8
	private GameObject m_WBIdleTML; // 0x1C0
	private PlayableDirector m_WBIdleTMLPD; // 0x1C8
	private bool m_IsPreviewHiddenByWBIdle; // 0x1D0
	private bool m_IsIdleHiddenByPreviewPopWindow; // 0x1D1
	private bool m_SuppressWBIdleExitForPreviewReset; // 0x1D2
	private bool m_NeedIdleDefaultPreview; // 0x1D3
	private bool m_IsPlayingEnterAnim; // 0x1D4
	private bool m_WaitingWBEnterAnimDownload; // 0x1D5
	private bool m_WaitingWBIdleDownload; // 0x1D6
	private bool m_WaitingWBEnterAnimNeedSkipAnim; // 0x1D7
	private UIFrontEndScene m_FrontEndScene; // 0x1D8
	private bool m_IsShowingInfoCDN; // 0x1E0
	private uint m_CircleDC; // 0x1E4
	private int m_MaxRewardCount; // 0x1E8
	private int m_SelectedIndex; // 0x1EC
	private int m_HighlightIndex; // 0x1F0
	private int m_CurrentPreviewRewardIndex; // 0x1F4
	private int m_IterationCounter; // 0x1F8
	private int m_NextRewardCount; // 0x1FC
	private uint m_TempGachaId; // 0x200
	private bool m_ChestInit; // 0x204
	private bool m_PauseCircle; // 0x205
	private uint m_CurrentGachaId; // 0x208
	private bool m_NoShowConfirmWnd; // 0x20C
	private bool m_DontClearPreviewItemIdSet; // 0x20D
	private bool m_PauseUpdateDoCircle; // 0x20E
	private bool m_PlayedClothChangeAnim; // 0x20F
	private bool m_PreviewUIHide; // 0x210
	private UIWB_Gacha_TW_ContentController.UnlimitedChestViewState m_CurrentState; // 0x214
	private int superBigAwardIndex; // 0x218

	// Properties
	private bool IsNewBieGacha { get; }

	// Methods

	// RVA: 0x32A1DC0 Offset: 0x32A1DC0 VA: 0x32A1DC0
	private bool get_IsNewBieGacha() { }

	// RVA: 0x32A1E2C Offset: 0x32A1E2C VA: 0x32A1E2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x32A1EE0 Offset: 0x32A1EE0 VA: 0x32A1EE0 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x32A1F50 Offset: 0x32A1F50 VA: 0x32A1F50 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x32A1FB8 Offset: 0x32A1FB8 VA: 0x32A1FB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32A2704 Offset: 0x32A2704 VA: 0x32A2704 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32A2A90 Offset: 0x32A2A90 VA: 0x32A2A90 Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x32A2C20 Offset: 0x32A2C20 VA: 0x32A2C20 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x32A3000 Offset: 0x32A3000 VA: 0x32A3000 Slot: 67
	public override void OnHideContent() { }

	[IDTag(0)]
	// RVA: 0x32A3110 Offset: 0x32A3110 VA: 0x32A3110 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x32A3354 Offset: 0x32A3354 VA: 0x32A3354
	private void ShowContentAfterWBEnterAnim(bool needSkipAnim) { }

	[IDTag(1)]
	// RVA: 0x32A40C0 Offset: 0x32A40C0 VA: 0x32A40C0 Slot: 69
	public override void OnShowContent(bool needSkipAnim) { }

	// RVA: 0x32A31C8 Offset: 0x32A31C8 VA: 0x32A31C8
	private bool ShouldPlayDailyEnterAnim() { }

	// RVA: 0x32A4194 Offset: 0x32A4194 VA: 0x32A4194
	private string GetWBEnterAnimDailyKey() { }

	// RVA: 0x32A42C0 Offset: 0x32A42C0 VA: 0x32A42C0
	private void SetWBEnterAnimDailyWatched() { }

	// RVA: 0x32A3228 Offset: 0x32A3228 VA: 0x32A3228
	private bool TryPlayWBEnterAnim(bool needSkipAnim) { }

	// RVA: 0x32A4B30 Offset: 0x32A4B30 VA: 0x32A4B30
	private ResourceID GetEnterAnimResID() { }

	// RVA: 0x32A4BEC Offset: 0x32A4BEC VA: 0x32A4BEC
	private ResourceID GetIdleResID() { }

	// RVA: 0x32A43C8 Offset: 0x32A43C8 VA: 0x32A43C8
	private bool IsWBEnterAnimAssetReady() { }

	// RVA: 0x32A44C4 Offset: 0x32A44C4 VA: 0x32A44C4
	private List<ResourceID> GetWBEnterAnimResList() { }

	// RVA: 0x32A4688 Offset: 0x32A4688 VA: 0x32A4688
	private void PlayWBEnterAnim(bool needSkipAnim) { }

	// RVA: 0x32A5364 Offset: 0x32A5364 VA: 0x32A5364
	public void TryFinishWBEnterAnim() { }

	// RVA: 0x32A518C Offset: 0x32A518C VA: 0x32A518C
	private void FinishWBEnterAnim(bool skipped, bool needSkipAnim) { }

	// RVA: 0x32A4F5C Offset: 0x32A4F5C VA: 0x32A4F5C
	private void TempHidePreviewForWBEnterAnim() { }

	// RVA: 0x32A4DC0 Offset: 0x32A4DC0 VA: 0x32A4DC0
	private void RecoverPreviewAfterWBEnterAnim() { }

	// RVA: 0x32A27DC Offset: 0x32A27DC VA: 0x32A27DC
	private void ClearWBEnterAnim() { }

	// RVA: 0x32A4E58 Offset: 0x32A4E58 VA: 0x32A4E58
	private void SetLightingVFXVisible(bool visible) { }

	// RVA: 0x32A4CA8 Offset: 0x32A4CA8 VA: 0x32A4CA8
	private void DestroyWBEnterTML() { }

	// RVA: 0x32A348C Offset: 0x32A348C VA: 0x32A348C
	private void PlayWBSpecialIdle() { }

	// RVA: 0x32A54C8 Offset: 0x32A54C8 VA: 0x32A54C8
	private bool ExitWBIdleForPreview() { }

	// RVA: 0x32A5578 Offset: 0x32A5578 VA: 0x32A5578
	private bool IsCoveredByPreviewPopup() { }

	// RVA: 0x32A580C Offset: 0x32A580C VA: 0x32A580C
	public void HideWBSpecialIdleForPreviewPopWindow() { }

	// RVA: 0x32A5A00 Offset: 0x32A5A00 VA: 0x32A5A00
	public void RecoverWBSpecialIdleAfterPreviewPopWindow() { }

	// RVA: 0x32A296C Offset: 0x32A296C VA: 0x32A296C
	private void DestroyWBSpecialIdle() { }

	// RVA: 0x32A5444 Offset: 0x32A5444 VA: 0x32A5444
	private void TempHidePreviewForWBIdle() { }

	// RVA: 0x32A5CDC Offset: 0x32A5CDC VA: 0x32A5CDC
	private void ChangeForbidEscState(bool isForbid) { }

	[IteratorStateMachine]
	// RVA: 0x32A3A30 Offset: 0x32A3A30 VA: 0x32A3A30
	private IEnumerator CoShowCouponGuide() { }

	// RVA: 0x32A5E64 Offset: 0x32A5E64 VA: 0x32A5E64
	private void ShowCouponGuide() { }

	// RVA: 0x32A6278 Offset: 0x32A6278 VA: 0x32A6278
	private void ShowTenBuyBtnGuide() { }

	// RVA: 0x32A6844 Offset: 0x32A6844 VA: 0x32A6844
	private void OnTenBuyGuideFinish() { }

	// RVA: 0x32A3AE4 Offset: 0x32A3AE4 VA: 0x32A3AE4
	private void ShowExchangeGuide() { }

	// RVA: 0x32A68BC Offset: 0x32A68BC VA: 0x32A68BC
	private void ShowGuaranteedDropGuide() { }

	// RVA: 0x32A6920 Offset: 0x32A6920 VA: 0x32A6920 Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x32A69A0 Offset: 0x32A69A0 VA: 0x32A69A0 Slot: 66
	public override void OnRecoverPreview() { }

	// RVA: 0x32A6A38 Offset: 0x32A6A38 VA: 0x32A6A38
	private void OnAvatarTransformLevelChange() { }

	// RVA: 0x32A6AE0 Offset: 0x32A6AE0 VA: 0x32A6AE0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x32A6C20 Offset: 0x32A6C20 VA: 0x32A6C20
	private void Update() { }

	// RVA: 0x32A6DFC Offset: 0x32A6DFC VA: 0x32A6DFC
	public void PreparePuchase() { }

	// RVA: 0x32A30B0 Offset: 0x32A30B0 VA: 0x32A30B0
	public void ClearCache() { }

	// RVA: 0x32A73D0 Offset: 0x32A73D0 VA: 0x32A73D0
	private void ClearAmimation() { }

	// RVA: 0x32A74D8 Offset: 0x32A74D8 VA: 0x32A74D8 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x32A7580 Offset: 0x32A7580 VA: 0x32A7580 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x32A3FC8 Offset: 0x32A3FC8 VA: 0x32A3FC8
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x32AA668 Offset: 0x32AA668 VA: 0x32AA668 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x32AA6D0 Offset: 0x32AA6D0 VA: 0x32AA6D0 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x32AA300 Offset: 0x32AA300 VA: 0x32AA300
	private void RefreshPrimeShowState() { }

	// RVA: 0x32AA738 Offset: 0x32AA738 VA: 0x32AA738 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32AA824 Offset: 0x32AA824 VA: 0x32AA824 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32A7700 Offset: 0x32A7700 VA: 0x32A7700
	private void RefreshCDN() { }

	// RVA: 0x32AAB90 Offset: 0x32AAB90 VA: 0x32AAB90
	private void SetCDNTexture(UINetworkTexture netTexture, string url, uint endTime) { }

	// RVA: 0x32A7C58 Offset: 0x32A7C58 VA: 0x32A7C58
	private void RefreshCDNBgVFX() { }

	[IteratorStateMachine]
	// RVA: 0x32A2650 Offset: 0x32A2650 VA: 0x32A2650
	private IEnumerator InitInfoCDN() { }

	// RVA: 0x32AAA14 Offset: 0x32AAA14 VA: 0x32AAA14
	private void RefreshInfoCDN() { }

	// RVA: 0x32A7F7C Offset: 0x32A7F7C VA: 0x32A7F7C
	private void SetExchangeBtnText() { }

	// RVA: 0x32A810C Offset: 0x32A810C VA: 0x32A810C
	private void RefreshProbabilityTipsLabel() { }

	// RVA: 0x32A81CC Offset: 0x32A81CC VA: 0x32A81CC
	private void RefreshNewBieTipsLabel() { }

	// RVA: 0x32A94F0 Offset: 0x32A94F0 VA: 0x32A94F0
	private void RefreshCountDownLabel() { }

	// RVA: 0x32AAD10 Offset: 0x32AAD10 VA: 0x32AAD10
	private void OnRareProbabilityClick() { }

	// RVA: 0x32AAD6C Offset: 0x32AAD6C VA: 0x32AAD6C
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x32A4FD8 Offset: 0x32A4FD8 VA: 0x32A4FD8
	private void ShowHidePreviewUI(bool show) { }

	// RVA: 0x32AADF8 Offset: 0x32AADF8 VA: 0x32AADF8
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x32AAED4 Offset: 0x32AAED4 VA: 0x32AAED4
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x32AB048 Offset: 0x32AB048 VA: 0x32AB048
	private void OnWeaponSkinPlayAnim() { }

	// RVA: 0x32AB124 Offset: 0x32AB124 VA: 0x32AB124
	private void OnWeaponSkinFinishAnim(bool flag, bool flag1) { }

	// RVA: 0x32AB2A0 Offset: 0x32AB2A0 VA: 0x32AB2A0
	private void OnBooyahPassPreviewSmallItemClick(int value) { }

	// RVA: 0x32AB314 Offset: 0x32AB314 VA: 0x32AB314
	private void OnExchangeBtnClick() { }

	// RVA: 0x32AB53C Offset: 0x32AB53C VA: 0x32AB53C
	private void OnShowPreviewUIBtnClick() { }

	// RVA: 0x32AB5A0 Offset: 0x32AB5A0 VA: 0x32AB5A0
	private void OnGuaranteedDropBtnClick() { }

	// RVA: 0x32A2D2C Offset: 0x32A2D2C VA: 0x32A2D2C
	private void OnClickSelectChestItem(int index) { }

	// RVA: 0x32A5C64 Offset: 0x32A5C64 VA: 0x32A5C64
	private bool ShouldPlayWBIdleForRewardItem(BaseItemInfo itemInfo) { }

	// RVA: 0x32A5B04 Offset: 0x32A5B04 VA: 0x32A5B04
	private BaseItemInfo GetCurrentPreviewRewardItem() { }

	// RVA: 0x32A7220 Offset: 0x32A7220 VA: 0x32A7220
	private BaseItemInfo GetBundleTransformerPreviewItemInfo(BaseItemInfo itemInfo) { }

	// RVA: 0x32AB940 Offset: 0x32AB940 VA: 0x32AB940
	private bool IsBundleRewardItem(BaseItemInfo itemInfo) { }

	// RVA: 0x32ABA18 Offset: 0x32ABA18 VA: 0x32ABA18
	private static int GetRewardContainerIndex(int listIndex) { }

	// RVA: 0x32A8688 Offset: 0x32A8688 VA: 0x32A8688
	private void InitRewardPool() { }

	// RVA: 0x32ABB10 Offset: 0x32ABB10 VA: 0x32ABB10
	private UIWB_Gacha_TW_ItemController GetChestItemController(uint type, Transform parent) { }

	// RVA: 0x32A976C Offset: 0x32A976C VA: 0x32A976C
	private void RefreshRewardPool() { }

	// RVA: 0x32AA098 Offset: 0x32AA098 VA: 0x32AA098
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x32AB7F8 Offset: 0x32AB7F8 VA: 0x32AB7F8
	private void SetOutstand(int idx, UIWB_Gacha_TW_ItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32A7100 Offset: 0x32A7100 VA: 0x32A7100
	private void SetSingleOutstand(int idx, UIWB_Gacha_TW_ItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32A82B0 Offset: 0x32A82B0 VA: 0x32A82B0
	private void InitExchangeList() { }

	// RVA: 0x32A9B7C Offset: 0x32A9B7C VA: 0x32A9B7C
	private void RefreshExtraRewardList(bool needAnim = false) { }

	// RVA: 0x32ABCF4 Offset: 0x32ABCF4 VA: 0x32ABCF4
	public void SetExchangeInfo(bool needAnim) { }

	// RVA: 0x32ABED4 Offset: 0x32ABED4 VA: 0x32ABED4
	private void SetExchangeTokenInfo(bool needAnim, UISprite tokenIcon, UILabel tokenLabel, int tokenIndex) { }

	// RVA: 0x32ABC4C Offset: 0x32ABC4C VA: 0x32ABC4C
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x32AC0D0 Offset: 0x32AC0D0 VA: 0x32AC0D0
	private int SpecialExchangeSort(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x32A3800 Offset: 0x32A3800 VA: 0x32A3800
	private void SwitchState(UIWB_Gacha_TW_ContentController.UnlimitedChestViewState state, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x32ACA18 Offset: 0x32ACA18 VA: 0x32ACA18 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x32ACB34 Offset: 0x32ACB34 VA: 0x32ACB34 Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x32AD4E0 Offset: 0x32AD4E0 VA: 0x32AD4E0
	private void ShowResult(bool showAnime) { }

	// RVA: 0x32AD57C Offset: 0x32AD57C VA: 0x32AD57C
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x32ADAE4 Offset: 0x32ADAE4 VA: 0x32ADAE4
	private UICommonRewardWndController.WndStyleEnum GetRewardStyle(GachaResultInfo resultInfo, UIModelGacha.GachaDrawType darwType) { }

	// RVA: 0x32AB72C Offset: 0x32AB72C VA: 0x32AB72C
	private bool OnLoopAnimation() { }

	// RVA: 0x32AC184 Offset: 0x32AC184 VA: 0x32AC184
	private void DoCircle(bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	[IteratorStateMachine]
	// RVA: 0x32ADBE8 Offset: 0x32ADBE8 VA: 0x32ADBE8
	private IEnumerator IEShowItemPreview(BaseItemInfo item, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x32ADCE4 Offset: 0x32ADCE4 VA: 0x32ADCE4
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x32AD2D0 Offset: 0x32AD2D0 VA: 0x32AD2D0
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x32ACDF8 Offset: 0x32ACDF8 VA: 0x32ACDF8
	private void PlayDropBoxAnim(GachaResultInfo info) { }

	// RVA: 0x32ADFD4 Offset: 0x32ADFD4 VA: 0x32ADFD4 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x32AE090 Offset: 0x32AE090 VA: 0x32AE090
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x32AE124 Offset: 0x32AE124 VA: 0x32AE124
	private void TryStopAnimation(string evt) { }

	// RVA: 0x32AD7E8 Offset: 0x32AD7E8 VA: 0x32AD7E8
	private void EndPlayDrawAnim() { }

	[IteratorStateMachine]
	// RVA: 0x32AE258 Offset: 0x32AE258 VA: 0x32AE258
	private IEnumerator IEDestroyAnimation() { }

	// RVA: 0x32AE30C Offset: 0x32AE30C VA: 0x32AE30C Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x32AE440 Offset: 0x32AE440 VA: 0x32AE440 Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x32AE528 Offset: 0x32AE528 VA: 0x32AE528 Slot: 64
	public override void OnAnimAssetIsNotReady() { }

	// RVA: 0x32AE608 Offset: 0x32AE608 VA: 0x32AE608 Slot: 75
	public override void OnFullScreenAnimOver() { }

	// RVA: 0x32AE5AC Offset: 0x32AE5AC VA: 0x32AE5AC
	public void CreateSpecialAvatarModels() { }

	// RVA: 0x32AE68C Offset: 0x32AE68C VA: 0x32AE68C
	public void .ctor() { }

	// RVA: 0x32AE914 Offset: 0x32AE914 VA: 0x32AE914
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x32AEAFC Offset: 0x32AEAFC VA: 0x32AEAFC
	private void <ShowExchangeGuide>b__101_1() { }

	[CompilerGenerated]
	// RVA: 0x32AEB60 Offset: 0x32AEB60 VA: 0x32AEB60
	private void <Update>b__107_0() { }

	[CompilerGenerated]
	// RVA: 0x32AEB6C Offset: 0x32AEB6C VA: 0x32AEB6C
	private void <RefreshCDN>b__119_0() { }

	[CompilerGenerated]
	// RVA: 0x32AEC14 Offset: 0x32AEC14 VA: 0x32AEC14
	private void <RefreshCDN>b__119_1() { }

	[CompilerGenerated]
	// RVA: 0x32AECBC Offset: 0x32AECBC VA: 0x32AECBC
	private void <RefreshCountDownLabel>b__127_0() { }

	[CompilerGenerated]
	// RVA: 0x32AED7C Offset: 0x32AED7C VA: 0x32AED7C
	private void <OnAvatarFinishChangeClothAnim>b__132_0() { }

	[CompilerGenerated]
	// RVA: 0x32AED88 Offset: 0x32AED88 VA: 0x32AED88
	private void <OnWeaponSkinFinishAnim>b__134_0() { }

	// RVA: 0x32AED94 Offset: 0x32AED94 VA: 0x32AED94
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x32AED9C Offset: 0x32AED9C VA: 0x32AED9C
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x32AEDA4 Offset: 0x32AEDA4 VA: 0x32AEDA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32AEDAC Offset: 0x32AEDAC VA: 0x32AEDAC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32AEDB4 Offset: 0x32AEDB4 VA: 0x32AEDB4
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x32AEDBC Offset: 0x32AEDBC VA: 0x32AEDBC
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x32AEDC4 Offset: 0x32AEDC4 VA: 0x32AEDC4
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x32AEDCC Offset: 0x32AEDCC VA: 0x32AEDCC
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x32AEDD4 Offset: 0x32AEDD4 VA: 0x32AEDD4
	public void <>iFixBaseProxy_OnShowContent(bool P0) { }

	// RVA: 0x32AEDDC Offset: 0x32AEDDC VA: 0x32AEDDC
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x32AEDE4 Offset: 0x32AEDE4 VA: 0x32AEDE4
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x32AEDEC Offset: 0x32AEDEC VA: 0x32AEDEC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x32AEDF4 Offset: 0x32AEDF4 VA: 0x32AEDF4
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x32AEDFC Offset: 0x32AEDFC VA: 0x32AEDFC
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x32AEE04 Offset: 0x32AEE04 VA: 0x32AEE04
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x32AEE0C Offset: 0x32AEE0C VA: 0x32AEE0C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x32AEE14 Offset: 0x32AEE14 VA: 0x32AEE14
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x32AEE1C Offset: 0x32AEE1C VA: 0x32AEE1C
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x32AEE24 Offset: 0x32AEE24 VA: 0x32AEE24
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x32AEE2C Offset: 0x32AEE2C VA: 0x32AEE2C
	public void <>iFixBaseProxy_OnAnimAssetIsNotReady() { }

	// RVA: 0x32AEE34 Offset: 0x32AEE34 VA: 0x32AEE34
	public void <>iFixBaseProxy_OnFullScreenAnimOver() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UnlimitedChestViewState // TypeDefIndex: 20841
{

	// Fields
	public int value__; // 0x0
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState None = 0;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState IdleLoop = 1;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState Selected = 2;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState SingleLoop = 3;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState MultiLoop = 4;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState LotteryAnimation = 5;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState LotteryAnimationV2 = 6;
	public const UIWB_Gacha_TW_ContentController.UnlimitedChestViewState OnShowRwardWnd = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20842
{

	// Fields
	public static readonly UIWB_Gacha_TW_ContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__98_0; // 0x8
	public static EventDelegate.Callback <>9__101_0; // 0x10

	// Methods

	// RVA: 0x32AEE3C Offset: 0x32AEE3C VA: 0x32AEE3C
	private static void .cctor() { }

	// RVA: 0x32AEEA0 Offset: 0x32AEEA0 VA: 0x32AEEA0
	public void .ctor() { }

	// RVA: 0x32AEEA8 Offset: 0x32AEEA8 VA: 0x32AEEA8
	internal void <ShowCouponGuide>b__98_0() { }

	// RVA: 0x32AEF04 Offset: 0x32AEF04 VA: 0x32AEF04
	internal void <ShowExchangeGuide>b__101_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 20843
{

	// Fields
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x10
	public UINetworkTexture netTexture; // 0x18

	// Methods

	// RVA: 0x32AEF60 Offset: 0x32AEF60 VA: 0x32AEF60
	public void .ctor() { }

	// RVA: 0x32AEF68 Offset: 0x32AEF68 VA: 0x32AEF68
	internal void <SetCDNTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 20844
{

	// Fields
	public ulong curTimeStamp; // 0x10

	// Methods

	// RVA: 0x32AF01C Offset: 0x32AF01C VA: 0x32AF01C
	public void .ctor() { }

	// RVA: 0x32AF024 Offset: 0x32AF024 VA: 0x32AF024
	internal bool <RefreshInfoCDN>b__0(AdvertDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass165_0 // TypeDefIndex: 20845
{

	// Fields
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18
	public bool needSkipKillNotify; // 0x19

	// Methods

	// RVA: 0x32AF0D0 Offset: 0x32AF0D0 VA: 0x32AF0D0
	public void .ctor() { }

	// RVA: 0x32AF0D8 Offset: 0x32AF0D8 VA: 0x32AF0D8
	internal void <DoCircle>b__0() { }

	// RVA: 0x32AF100 Offset: 0x32AF100 VA: 0x32AF100
	internal void <DoCircle>b__1() { }

	// RVA: 0x32AF128 Offset: 0x32AF128 VA: 0x32AF128
	internal void <DoCircle>b__3() { }

	// RVA: 0x32AF150 Offset: 0x32AF150 VA: 0x32AF150
	internal void <DoCircle>b__2() { }

	// RVA: 0x32AF178 Offset: 0x32AF178 VA: 0x32AF178
	internal void <DoCircle>b__4() { }

	// RVA: 0x32AF1A0 Offset: 0x32AF1A0 VA: 0x32AF1A0
	internal void <DoCircle>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 20846
{

	// Fields
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18

	// Methods

	// RVA: 0x32AF1C8 Offset: 0x32AF1C8 VA: 0x32AF1C8
	public void .ctor() { }

	// RVA: 0x32AF1D0 Offset: 0x32AF1D0 VA: 0x32AF1D0
	internal void <PlayWBEnterAnim>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowCouponGuide>d__97 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20847
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32AF1F8 Offset: 0x32AF1F8 VA: 0x32AF1F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32AF224 Offset: 0x32AF224 VA: 0x32AF224 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32AF228 Offset: 0x32AF228 VA: 0x32AF228 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32AF2AC Offset: 0x32AF2AC VA: 0x32AF2AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32AF2B4 Offset: 0x32AF2B4 VA: 0x32AF2B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32AF2F4 Offset: 0x32AF2F4 VA: 0x32AF2F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEDestroyAnimation>d__174 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20848
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32AF2FC Offset: 0x32AF2FC VA: 0x32AF2FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32AF328 Offset: 0x32AF328 VA: 0x32AF328 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32AF32C Offset: 0x32AF32C VA: 0x32AF32C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32AF3B0 Offset: 0x32AF3B0 VA: 0x32AF3B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32AF3B8 Offset: 0x32AF3B8 VA: 0x32AF3B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32AF3F8 Offset: 0x32AF3F8 VA: 0x32AF3F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEShowItemPreview>d__166 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20849
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseItemInfo item; // 0x20
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x28
	public bool needSkipAnim; // 0x30
	public bool needSkipKillNotify; // 0x31

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32AF400 Offset: 0x32AF400 VA: 0x32AF400
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32AF42C Offset: 0x32AF42C VA: 0x32AF42C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32AF430 Offset: 0x32AF430 VA: 0x32AF430 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32AF790 Offset: 0x32AF790 VA: 0x32AF790 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32AF798 Offset: 0x32AF798 VA: 0x32AF798 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32AF7D8 Offset: 0x32AF7D8 VA: 0x32AF7D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitInfoCDN>d__122 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20850
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWB_Gacha_TW_ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32AF7E0 Offset: 0x32AF7E0 VA: 0x32AF7E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32AF80C Offset: 0x32AF80C VA: 0x32AF80C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32AF810 Offset: 0x32AF810 VA: 0x32AF810 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32AF9D4 Offset: 0x32AF9D4 VA: 0x32AF9D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32AF9DC Offset: 0x32AF9DC VA: 0x32AF9DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32AFA1C Offset: 0x32AFA1C VA: 0x32AFA1C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

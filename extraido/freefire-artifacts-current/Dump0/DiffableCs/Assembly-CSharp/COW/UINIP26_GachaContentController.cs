// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINIP26_GachaContentController : UIGachaContentBase, ILuckySpinContent // TypeDefIndex: 22883
{

	// Fields
	private const float IDLE_REWARD_DISPLAY_TIME = 15;
	private const float CIRCLE_REWARD_DISPLAY_TIME_Quick = 0.00325;
	private const float CIRCLE_REWARD_DISPLAY_TIME_MIN = 0.05;
	private const float SELECT_REWARD_DISPLAY_TIME_MAX = 0.4;
	private const float SELECT_REWARD_DISPLAY_TIME = 0.3;
	private const float SELECT_REWARD_DISPLAY_TIME_MULTI = 0.5;
	private const float SHOW_REWORD_DELAY = 0.5;
	private const int FAKE_CIRCLE_CNT = 8;
	private const int QUICK_CIRCLE_CNT_MIN = 2;
	private const int QUICK_CIRCLE_CNT_MAX = 6;
	private const int BIG_REWARD_MALE_INDEX = 0;
	private const int BIG_REWARD_FEMALE_INDEX = 1;
	private const int REWARD_SLOT_COUNT = 14;
	private GachaInfo m_GachaInfo; // 0x138
	private ClientChestType m_ClientChestType; // 0x140
	private UINIP26_GachaContentView m_View; // 0x148
	private int m_MaxItemCount; // 0x150
	private List<GachaShowItem> m_ItemList; // 0x158
	private List<IUINIP26_GachaItemController> m_RewardItemList; // 0x160
	private int m_ExchangeItemCount; // 0x168
	private List<UINIP26_GachaExchangeItemController> m_ExchangeItemList; // 0x170
	private CenterFocusCarouselHelper m_ExchangeCarouselHelper; // 0x178
	private HashSet<uint> m_PreviewItemIdSet; // 0x180
	private List<uint> mExchangeToken; // 0x188
	private List<int> mRareIndexs; // 0x190
	private List<int> mRewardIndexs; // 0x198
	private GameObject m_DrawAnimation; // 0x1A0
	private GameObject m_CDNBgVFX; // 0x1A8
	private ResourceID m_CDNBgVFXResID; // 0x1B0
	private UIFrontEndScene m_FrontEndScene; // 0x1B8
	private bool m_IsShowingInfoCDN; // 0x1C0
	private uint m_CircleDC; // 0x1C4
	private int m_MaxRewardCount; // 0x1C8
	private int m_SelectedIndex; // 0x1CC
	private int m_HighlightIndex; // 0x1D0
	private int m_IterationCounter; // 0x1D4
	private int m_NextRewardCount; // 0x1D8
	private uint m_TempGachaId; // 0x1DC
	private bool m_ChestInit; // 0x1E0
	private bool m_PauseCircle; // 0x1E1
	private uint m_CurrentGachaId; // 0x1E4
	private bool m_NoShowConfirmWnd; // 0x1E8
	private bool m_DontClearPreviewItemIdSet; // 0x1E9
	private bool m_PauseUpdateDoCircle; // 0x1EA
	private bool m_PlayedClothChangeAnim; // 0x1EB
	private bool m_PreviewUIHide; // 0x1EC
	private Animation m_UIInAnim; // 0x1F0
	private uint m_UIEnterAnimDelayCall; // 0x1F8
	private bool m_IsPlayingUIEnterAnim; // 0x1FC
	private UINIP26_GachaContentController.NIP26GachaViewState m_CurrentState; // 0x200

	// Properties
	protected override bool HideContentWhileRewardWndOpen { get; }
	private bool IsNewBieGacha { get; }

	// Methods

	// RVA: 0x3D011C4 Offset: 0x3D011C4 VA: 0x3D011C4 Slot: 58
	protected override bool get_HideContentWhileRewardWndOpen() { }

	// RVA: 0x3D01224 Offset: 0x3D01224 VA: 0x3D01224
	private bool get_IsNewBieGacha() { }

	// RVA: 0x3D01290 Offset: 0x3D01290 VA: 0x3D01290
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D01344 Offset: 0x3D01344 VA: 0x3D01344 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x3D013B4 Offset: 0x3D013B4 VA: 0x3D013B4 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x3D0141C Offset: 0x3D0141C VA: 0x3D0141C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D01C70 Offset: 0x3D01C70 VA: 0x3D01C70 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D01E00 Offset: 0x3D01E00 VA: 0x3D01E00 Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x3D01F90 Offset: 0x3D01F90 VA: 0x3D01F90 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x3D02528 Offset: 0x3D02528 VA: 0x3D02528 Slot: 67
	public override void OnHideContent() { }

	[IDTag(0)]
	// RVA: 0x3D02624 Offset: 0x3D02624 VA: 0x3D02624 Slot: 68
	public override void OnShowContent() { }

	[IDTag(1)]
	// RVA: 0x3D0330C Offset: 0x3D0330C VA: 0x3D0330C Slot: 69
	public override void OnShowContent(bool needSkipAnim) { }

	// RVA: 0x3D02754 Offset: 0x3D02754 VA: 0x3D02754
	private void PlayUIEnterAnim(bool needSkipAnim) { }

	// RVA: 0x3D03450 Offset: 0x3D03450 VA: 0x3D03450
	private void OnUIEnterAnimComplete() { }

	// RVA: 0x3D01D40 Offset: 0x3D01D40 VA: 0x3D01D40
	private void ClearUIEnterAnimDelayCall() { }

	// RVA: 0x3D03C4C Offset: 0x3D03C4C VA: 0x3D03C4C
	private void ChangeForbidEscState(bool isForbid) { }

	[IteratorStateMachine]
	// RVA: 0x3D02C7C Offset: 0x3D02C7C VA: 0x3D02C7C
	private IEnumerator CoShowCouponGuide() { }

	// RVA: 0x3D03DD4 Offset: 0x3D03DD4 VA: 0x3D03DD4
	private void ShowCouponGuide() { }

	// RVA: 0x3D041E8 Offset: 0x3D041E8 VA: 0x3D041E8
	private void ShowTenBuyBtnGuide() { }

	// RVA: 0x3D04810 Offset: 0x3D04810 VA: 0x3D04810
	private void OnTenBuyGuideFinish() { }

	// RVA: 0x3D02D30 Offset: 0x3D02D30 VA: 0x3D02D30
	private void ShowExchangeGuide() { }

	// RVA: 0x3D04888 Offset: 0x3D04888 VA: 0x3D04888
	private void ShowGuaranteedDropGuide() { }

	// RVA: 0x3D048EC Offset: 0x3D048EC VA: 0x3D048EC Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x3D04950 Offset: 0x3D04950 VA: 0x3D04950 Slot: 66
	public override void OnRecoverPreview() { }

	// RVA: 0x3D049B0 Offset: 0x3D049B0 VA: 0x3D049B0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D04A98 Offset: 0x3D04A98 VA: 0x3D04A98
	private void Update() { }

	// RVA: 0x3D04C74 Offset: 0x3D04C74 VA: 0x3D04C74
	public void PreparePuchase() { }

	// RVA: 0x3D025C4 Offset: 0x3D025C4 VA: 0x3D025C4
	public void ClearCache() { }

	// RVA: 0x3D05300 Offset: 0x3D05300 VA: 0x3D05300
	private void ClearAmimation() { }

	// RVA: 0x3D05408 Offset: 0x3D05408 VA: 0x3D05408 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x3D054A8 Offset: 0x3D054A8 VA: 0x3D054A8 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x3D03214 Offset: 0x3D03214 VA: 0x3D03214
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x3D08048 Offset: 0x3D08048 VA: 0x3D08048 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x3D080B0 Offset: 0x3D080B0 VA: 0x3D080B0 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x3D07CE0 Offset: 0x3D07CE0 VA: 0x3D07CE0
	private void RefreshPrimeShowState() { }

	// RVA: 0x3D08118 Offset: 0x3D08118 VA: 0x3D08118 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D08204 Offset: 0x3D08204 VA: 0x3D08204 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D05628 Offset: 0x3D05628 VA: 0x3D05628
	private void RefreshCDN() { }

	// RVA: 0x3D08470 Offset: 0x3D08470 VA: 0x3D08470
	private void SetCDNTexture(UINetworkTexture netTexture, string url, uint endTime) { }

	// RVA: 0x3D05B80 Offset: 0x3D05B80 VA: 0x3D05B80
	private void RefreshCDNBgVFX() { }

	[IteratorStateMachine]
	// RVA: 0x3D01BBC Offset: 0x3D01BBC VA: 0x3D01BBC
	private IEnumerator InitInfoCDN() { }

	// RVA: 0x3D082F4 Offset: 0x3D082F4 VA: 0x3D082F4
	private void RefreshInfoCDN() { }

	// RVA: 0x3D05EA4 Offset: 0x3D05EA4 VA: 0x3D05EA4
	private void SetExchangeBtnText() { }

	// RVA: 0x3D06034 Offset: 0x3D06034 VA: 0x3D06034
	private void RefreshProbabilityTipsLabel() { }

	// RVA: 0x3D060F4 Offset: 0x3D060F4 VA: 0x3D060F4
	private void RefreshNewBieTipsLabel() { }

	// RVA: 0x3D07260 Offset: 0x3D07260 VA: 0x3D07260
	private void RefreshCountDownLabel() { }

	// RVA: 0x3D085F0 Offset: 0x3D085F0 VA: 0x3D085F0
	private void OnRareProbabilityClick() { }

	// RVA: 0x3D0864C Offset: 0x3D0864C VA: 0x3D0864C
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x3D051D0 Offset: 0x3D051D0 VA: 0x3D051D0
	private void ShowHidePreviewUI(bool show) { }

	// RVA: 0x3D086D0 Offset: 0x3D086D0 VA: 0x3D086D0
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x3D087AC Offset: 0x3D087AC VA: 0x3D087AC
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x3D08920 Offset: 0x3D08920 VA: 0x3D08920
	private void OnWeaponSkinPlayAnim() { }

	// RVA: 0x3D089FC Offset: 0x3D089FC VA: 0x3D089FC
	private void OnWeaponSkinFinishAnim(bool flag, bool isGachaFeature) { }

	// RVA: 0x3D08B78 Offset: 0x3D08B78 VA: 0x3D08B78
	private void OnBooyahPassPreviewSmallItemClick(int index) { }

	// RVA: 0x3D08BEC Offset: 0x3D08BEC VA: 0x3D08BEC
	private void OnExchangeBtnClick() { }

	// RVA: 0x3D08E14 Offset: 0x3D08E14 VA: 0x3D08E14
	private void OnShowPreviewUIBtnClick() { }

	// RVA: 0x3D08E78 Offset: 0x3D08E78 VA: 0x3D08E78
	private void OnGuaranteedDropBtnClick() { }

	// RVA: 0x3D0209C Offset: 0x3D0209C VA: 0x3D0209C
	private void OnClickSelectChestItem(int index) { }

	// RVA: 0x3D09370 Offset: 0x3D09370 VA: 0x3D09370
	private void OnCenterExchangeItemClick() { }

	// RVA: 0x3D0950C Offset: 0x3D0950C VA: 0x3D0950C
	private void ShowHideExchangeContainer() { }

	// RVA: 0x3D0961C Offset: 0x3D0961C VA: 0x3D0961C
	private void SetExchangeContainerState(Transform item, bool active) { }

	// RVA: 0x3D065B0 Offset: 0x3D065B0 VA: 0x3D065B0
	private void InitRewardPool() { }

	// RVA: 0x3D074DC Offset: 0x3D074DC VA: 0x3D074DC
	private void RefreshRewardPool() { }

	// RVA: 0x3D07A78 Offset: 0x3D07A78 VA: 0x3D07A78
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x3D09778 Offset: 0x3D09778 VA: 0x3D09778
	private bool IsBigRewardIndex(int idx) { }

	// RVA: 0x3D097E4 Offset: 0x3D097E4 VA: 0x3D097E4
	private void PlayBigRewardSwitchAnimations(int selectedIndex) { }

	// RVA: 0x3D090D0 Offset: 0x3D090D0 VA: 0x3D090D0
	private void SetOutstand(int idx, UINIP26_GachaItemController.ViewStage stage, float alpha = 1, bool silent = false, bool suppressSelectVfx = false) { }

	// RVA: 0x3D05018 Offset: 0x3D05018 VA: 0x3D05018
	private void SetSingleOutstand(int idx, UINIP26_GachaItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x3D061D8 Offset: 0x3D061D8 VA: 0x3D061D8
	private void InitExchangeList() { }

	// RVA: 0x3D034EC Offset: 0x3D034EC VA: 0x3D034EC
	private void RefreshExtraRewardList(bool needAnim = false) { }

	// RVA: 0x3D09ADC Offset: 0x3D09ADC VA: 0x3D09ADC
	public void SetExchangeInfo(bool needAnim) { }

	// RVA: 0x3D09C18 Offset: 0x3D09C18 VA: 0x3D09C18
	private void SetExchangeTokenInfo(bool needAnim, UISprite tokenIcon, UILabel tokenLabel, int tokenIndex) { }

	// RVA: 0x3D09A34 Offset: 0x3D09A34 VA: 0x3D09A34
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x3D09E14 Offset: 0x3D09E14 VA: 0x3D09E14
	private int SpecialExchangeSort(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x3D02A60 Offset: 0x3D02A60 VA: 0x3D02A60
	private void SwitchState(UINIP26_GachaContentController.NIP26GachaViewState state, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x3D0A7F0 Offset: 0x3D0A7F0 VA: 0x3D0A7F0
	private bool ShouldUseCommonBuyBtn() { }

	// RVA: 0x3D0A85C Offset: 0x3D0A85C VA: 0x3D0A85C Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x3D0AB20 Offset: 0x3D0AB20 VA: 0x3D0AB20 Slot: 70
	public override void RefreshBuyBtnState() { }

	// RVA: 0x3D0AB94 Offset: 0x3D0AB94 VA: 0x3D0AB94 Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x3D0B540 Offset: 0x3D0B540 VA: 0x3D0B540
	private void ShowResult(bool showAnime) { }

	// RVA: 0x3D0B5DC Offset: 0x3D0B5DC VA: 0x3D0B5DC
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x3D0BB08 Offset: 0x3D0BB08 VA: 0x3D0BB08
	private UICommonRewardWndController.WndStyleEnum GetRewardStyle(GachaResultInfo resultInfo, UIModelGacha.GachaDrawType darwType) { }

	// RVA: 0x3D09004 Offset: 0x3D09004 VA: 0x3D09004
	private bool OnLoopAnimation() { }

	// RVA: 0x3D09EC8 Offset: 0x3D09EC8 VA: 0x3D09EC8
	private void DoCircle(bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	[IteratorStateMachine]
	// RVA: 0x3D0BC0C Offset: 0x3D0BC0C VA: 0x3D0BC0C
	private IEnumerator IEShowItemPreview(BaseItemInfo item, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x3D0BD08 Offset: 0x3D0BD08 VA: 0x3D0BD08
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x3D0B330 Offset: 0x3D0B330 VA: 0x3D0B330
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x3D0AE58 Offset: 0x3D0AE58 VA: 0x3D0AE58
	private void PlayDropBoxAnim(GachaResultInfo info) { }

	// RVA: 0x3D0C0E4 Offset: 0x3D0C0E4 VA: 0x3D0C0E4 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x3D0C17C Offset: 0x3D0C17C VA: 0x3D0C17C
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3D0C210 Offset: 0x3D0C210 VA: 0x3D0C210
	private void TryStopAnimation(string evt) { }

	// RVA: 0x3D0B848 Offset: 0x3D0B848 VA: 0x3D0B848
	private void EndPlayDrawAnim() { }

	// RVA: 0x3D0C344 Offset: 0x3D0C344 VA: 0x3D0C344 Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x3D0C478 Offset: 0x3D0C478 VA: 0x3D0C478 Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x3D0C560 Offset: 0x3D0C560 VA: 0x3D0C560
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D0C7E0 Offset: 0x3D0C7E0 VA: 0x3D0C7E0
	private void <ShowExchangeGuide>b__73_1() { }

	[CompilerGenerated]
	// RVA: 0x3D0C844 Offset: 0x3D0C844 VA: 0x3D0C844
	private void <Update>b__78_0() { }

	[CompilerGenerated]
	// RVA: 0x3D0C850 Offset: 0x3D0C850 VA: 0x3D0C850
	private void <RefreshCDN>b__90_0() { }

	[CompilerGenerated]
	// RVA: 0x3D0C8F8 Offset: 0x3D0C8F8 VA: 0x3D0C8F8
	private void <RefreshCDN>b__90_1() { }

	[CompilerGenerated]
	// RVA: 0x3D0C9A0 Offset: 0x3D0C9A0 VA: 0x3D0C9A0
	private void <RefreshCountDownLabel>b__98_0() { }

	[CompilerGenerated]
	// RVA: 0x3D0CA60 Offset: 0x3D0CA60 VA: 0x3D0CA60
	private void <OnAvatarFinishChangeClothAnim>b__103_0() { }

	[CompilerGenerated]
	// RVA: 0x3D0CA6C Offset: 0x3D0CA6C VA: 0x3D0CA6C
	private void <OnWeaponSkinFinishAnim>b__105_0() { }

	// RVA: 0x3D0CA78 Offset: 0x3D0CA78 VA: 0x3D0CA78
	public bool <>iFixBaseProxy_get_HideContentWhileRewardWndOpen() { }

	// RVA: 0x3D0CA80 Offset: 0x3D0CA80 VA: 0x3D0CA80
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x3D0CA88 Offset: 0x3D0CA88 VA: 0x3D0CA88
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x3D0CA90 Offset: 0x3D0CA90 VA: 0x3D0CA90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D0CA98 Offset: 0x3D0CA98 VA: 0x3D0CA98
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D0CAA0 Offset: 0x3D0CAA0 VA: 0x3D0CAA0
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x3D0CAA8 Offset: 0x3D0CAA8 VA: 0x3D0CAA8
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x3D0CAB0 Offset: 0x3D0CAB0 VA: 0x3D0CAB0
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x3D0CAB8 Offset: 0x3D0CAB8 VA: 0x3D0CAB8
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x3D0CAC0 Offset: 0x3D0CAC0 VA: 0x3D0CAC0
	public void <>iFixBaseProxy_OnShowContent(bool P0) { }

	// RVA: 0x3D0CAC8 Offset: 0x3D0CAC8 VA: 0x3D0CAC8
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x3D0CAD0 Offset: 0x3D0CAD0 VA: 0x3D0CAD0
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x3D0CAD8 Offset: 0x3D0CAD8 VA: 0x3D0CAD8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D0CAE0 Offset: 0x3D0CAE0 VA: 0x3D0CAE0
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x3D0CAE8 Offset: 0x3D0CAE8 VA: 0x3D0CAE8
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x3D0CAF0 Offset: 0x3D0CAF0 VA: 0x3D0CAF0
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x3D0CAF8 Offset: 0x3D0CAF8 VA: 0x3D0CAF8
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x3D0CB00 Offset: 0x3D0CB00 VA: 0x3D0CB00
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x3D0CB08 Offset: 0x3D0CB08 VA: 0x3D0CB08
	public void <>iFixBaseProxy_RefreshBuyBtnState() { }

	// RVA: 0x3D0CB10 Offset: 0x3D0CB10 VA: 0x3D0CB10
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x3D0CB18 Offset: 0x3D0CB18 VA: 0x3D0CB18
	public void <>iFixBaseProxy_OnSkipAnim() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum NIP26GachaViewState // TypeDefIndex: 22874
{

	// Fields
	public int value__; // 0x0
	public const UINIP26_GachaContentController.NIP26GachaViewState None = 0;
	public const UINIP26_GachaContentController.NIP26GachaViewState IdleLoop = 1;
	public const UINIP26_GachaContentController.NIP26GachaViewState Selected = 2;
	public const UINIP26_GachaContentController.NIP26GachaViewState SingleLoop = 3;
	public const UINIP26_GachaContentController.NIP26GachaViewState MultiLoop = 4;
	public const UINIP26_GachaContentController.NIP26GachaViewState LotteryAnimation = 5;
	public const UINIP26_GachaContentController.NIP26GachaViewState LotteryAnimationV2 = 6;
	public const UINIP26_GachaContentController.NIP26GachaViewState OnShowRwardWnd = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22875
{

	// Fields
	public static readonly UINIP26_GachaContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__70_0; // 0x8
	public static EventDelegate.Callback <>9__73_0; // 0x10

	// Methods

	// RVA: 0x3D0CB20 Offset: 0x3D0CB20 VA: 0x3D0CB20
	private static void .cctor() { }

	// RVA: 0x3D0CB84 Offset: 0x3D0CB84 VA: 0x3D0CB84
	public void .ctor() { }

	// RVA: 0x3D0CB8C Offset: 0x3D0CB8C VA: 0x3D0CB8C
	internal void <ShowCouponGuide>b__70_0() { }

	// RVA: 0x3D0CBE8 Offset: 0x3D0CBE8 VA: 0x3D0CBE8
	internal void <ShowExchangeGuide>b__73_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 22876
{

	// Fields
	public List<ChestSpecialExchangeDesc> exchangeList; // 0x10
	public int i; // 0x18
	public Predicate<ChestSpecialExchangeDesc> <>9__0; // 0x20

	// Methods

	// RVA: 0x3D0CC44 Offset: 0x3D0CC44 VA: 0x3D0CC44
	public void .ctor() { }

	// RVA: 0x3D0CC4C Offset: 0x3D0CC4C VA: 0x3D0CC4C
	internal bool <RefreshExtraRewardList>b__0(ChestSpecialExchangeDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 22877
{

	// Fields
	public UINIP26_GachaContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18
	public bool needSkipKillNotify; // 0x19

	// Methods

	// RVA: 0x3D0CCCC Offset: 0x3D0CCCC VA: 0x3D0CCCC
	public void .ctor() { }

	// RVA: 0x3D0CCD4 Offset: 0x3D0CCD4 VA: 0x3D0CCD4
	internal void <DoCircle>b__0() { }

	// RVA: 0x3D0CCFC Offset: 0x3D0CCFC VA: 0x3D0CCFC
	internal void <DoCircle>b__1() { }

	// RVA: 0x3D0CD24 Offset: 0x3D0CD24 VA: 0x3D0CD24
	internal void <DoCircle>b__3() { }

	// RVA: 0x3D0CD4C Offset: 0x3D0CD4C VA: 0x3D0CD4C
	internal void <DoCircle>b__2() { }

	// RVA: 0x3D0CD74 Offset: 0x3D0CD74 VA: 0x3D0CD74
	internal void <DoCircle>b__4() { }

	// RVA: 0x3D0CD9C Offset: 0x3D0CD9C VA: 0x3D0CD9C
	internal void <DoCircle>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 22878
{

	// Fields
	public UINIP26_GachaContentController <>4__this; // 0x10
	public UINetworkTexture netTexture; // 0x18

	// Methods

	// RVA: 0x3D0CDC4 Offset: 0x3D0CDC4 VA: 0x3D0CDC4
	public void .ctor() { }

	// RVA: 0x3D0CDCC Offset: 0x3D0CDCC VA: 0x3D0CDCC
	internal void <SetCDNTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 22879
{

	// Fields
	public ulong curTimeStamp; // 0x10

	// Methods

	// RVA: 0x3D0CE80 Offset: 0x3D0CE80 VA: 0x3D0CE80
	public void .ctor() { }

	// RVA: 0x3D0CE88 Offset: 0x3D0CE88 VA: 0x3D0CE88
	internal bool <RefreshInfoCDN>b__0(AdvertDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowCouponGuide>d__69 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22880
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINIP26_GachaContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D0CF34 Offset: 0x3D0CF34 VA: 0x3D0CF34
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D0CF60 Offset: 0x3D0CF60 VA: 0x3D0CF60 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D0CF64 Offset: 0x3D0CF64 VA: 0x3D0CF64 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D0CFE8 Offset: 0x3D0CFE8 VA: 0x3D0CFE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D0CFF0 Offset: 0x3D0CFF0 VA: 0x3D0CFF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D0D030 Offset: 0x3D0D030 VA: 0x3D0D030 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEShowItemPreview>d__137 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22881
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseItemInfo item; // 0x20
	public UINIP26_GachaContentController <>4__this; // 0x28
	public bool needSkipAnim; // 0x30
	public bool needSkipKillNotify; // 0x31

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D0D038 Offset: 0x3D0D038 VA: 0x3D0D038
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D0D064 Offset: 0x3D0D064 VA: 0x3D0D064 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D0D068 Offset: 0x3D0D068 VA: 0x3D0D068 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D0D240 Offset: 0x3D0D240 VA: 0x3D0D240 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D0D248 Offset: 0x3D0D248 VA: 0x3D0D248 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D0D288 Offset: 0x3D0D288 VA: 0x3D0D288 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitInfoCDN>d__93 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22882
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINIP26_GachaContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D0D290 Offset: 0x3D0D290 VA: 0x3D0D290
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D0D2BC Offset: 0x3D0D2BC VA: 0x3D0D2BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D0D2C0 Offset: 0x3D0D2C0 VA: 0x3D0D2C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D0D484 Offset: 0x3D0D484 VA: 0x3D0D484 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D0D48C Offset: 0x3D0D48C VA: 0x3D0D48C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D0D4CC Offset: 0x3D0D4CC VA: 0x3D0D4CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaIIVTWContentController : UIGachaContentBase, ILuckySpinContent // TypeDefIndex: 20664
{

	// Fields
	private const float CIRCLE_REWARD_DISPLAY_TIME_Quick = 0.00325;
	private const float CIRCLE_REWARD_DISPLAY_TIME_MIN = 0.05;
	private const float SELECT_REWARD_DISPLAY_TIME_MAX = 0.4;
	private const float SELECT_REWARD_DISPLAY_TIME = 0.3;
	private const float SHOW_REWORD_DELAY = 0.5;
	private const int FAKE_CIRCLE_CNT = 8;
	private const int QUICK_CIRCLE_CNT_MIN = 2;
	private const int QUICK_CIRCLE_CNT_MAX = 6;
	private const string ForcePlayerWatchAnim = "ForcePlayerWatchRyomenSukunaAnim";
	private const string PlayerWatchAnimDaily = "PlayerWatchRyomenSukunaAnimDaily";
	private int m_ItemCount; // 0x138
	private GachaInfo m_GachaInfo; // 0x140
	private ClientChestType m_ClientChestType; // 0x148
	private UIGachaIIV1_TWIIVContentView m_View; // 0x150
	private List<GachaShowItem> m_ItemList; // 0x158
	private List<UIGachaIIVTWItemController> m_RewardItemList; // 0x160
	private List<UIGachaIIVTWExchangeItemController> m_ExchangeItemList; // 0x168
	private UIWishListBtnController m_WishListBtnCtrl; // 0x170
	private HashSet<uint> m_PreviewItemIdSet; // 0x178
	private uint m_ExchangeToken; // 0x180
	private List<int> mRareIndexs; // 0x188
	private List<int> mRewardIndexs; // 0x190
	private GameObject m_CDNBgVFX; // 0x198
	private ResourceID m_CDNBgVFXResID; // 0x1A0
	private bool m_FirstEnter; // 0x1A4
	private uint m_LastGuaranteedDrop; // 0x1A8
	private uint m_CircleDC; // 0x1AC
	private int m_MaxRewardCount; // 0x1B0
	private int m_SelectedIndex; // 0x1B4
	private int m_HighlightIndex; // 0x1B8
	private int m_IterationCounter; // 0x1BC
	private int m_NextRewardCount; // 0x1C0
	private bool m_ChestInit; // 0x1C4
	private bool m_PauseCircle; // 0x1C5
	private uint m_CurrentGachaId; // 0x1C8
	private bool m_NoShowConfirmWnd; // 0x1CC
	private bool m_DontClearPreviewItemIdSet; // 0x1CD
	private bool m_PauseUpdateDoCircle; // 0x1CE
	private bool m_PlayedClothChangeAnim; // 0x1CF
	private bool m_MagnifierDefault; // 0x1D0
	private UIGachaIIVTWContentController.UnlimitedChestViewState m_CurrentState; // 0x1D4
	private bool m_IsBare; // 0x1D8
	private bool m_IsTMLSkipped; // 0x1D9
	private bool m_SoundPlayed; // 0x1DA
	public const uint OutputBundleId = 279087186;
	public const string OutputBundleShareCDN = "OB52/CSH/IIVTW/SharePage_1.jpg";
	private const uint RobeFormSetId = 1680;
	private const uint BareFormSetId = 1714;
	private const float SkipAnimTime = 4.9;
	private GameObject m_RyomenSukunaTML; // 0x1E0
	private PlayableDirector m_RyomenSukunaTMLPD; // 0x1E8
	private GameObject m_FormChangeSound; // 0x1F0
	private GameObject m_RyomenSukunaSound; // 0x1F8
	private GameObject m_TMLBGEndSound; // 0x200
	private int m_TMLHalfBGSoundTicket; // 0x208

	// Methods

	// RVA: 0x31A262C Offset: 0x31A262C VA: 0x31A262C
	public static ResourceID GetResourceID() { }

	// RVA: 0x31A26E0 Offset: 0x31A26E0 VA: 0x31A26E0 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x31A2750 Offset: 0x31A2750 VA: 0x31A2750 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x31A27B8 Offset: 0x31A27B8 VA: 0x31A27B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31A30B8 Offset: 0x31A30B8 VA: 0x31A30B8
	private void OnDisable() { }

	// RVA: 0x31A35F4 Offset: 0x31A35F4 VA: 0x31A35F4
	private void DestroyRyomenSukunaTMLBGHalfSound() { }

	// RVA: 0x31A3714 Offset: 0x31A3714 VA: 0x31A3714 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x31A3C9C Offset: 0x31A3C9C VA: 0x31A3C9C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31A3D5C Offset: 0x31A3D5C VA: 0x31A3D5C Slot: 66
	public override void OnRecoverPreview() { }

	// RVA: 0x31A4808 Offset: 0x31A4808 VA: 0x31A4808 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x31A4918 Offset: 0x31A4918 VA: 0x31A4918 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x31A49D0 Offset: 0x31A49D0 VA: 0x31A49D0
	private void ResetUI() { }

	// RVA: 0x31A4BF0 Offset: 0x31A4BF0 VA: 0x31A4BF0
	private void PlayRyomenSukunaInAnim() { }

	// RVA: 0x31A4EE4 Offset: 0x31A4EE4 VA: 0x31A4EE4
	private void TryForcePlayerWatchAnim() { }

	// RVA: 0x31A31BC Offset: 0x31A31BC VA: 0x31A31BC
	private void DestroyRyomenSukunaTML() { }

	// RVA: 0x31A4D48 Offset: 0x31A4D48 VA: 0x31A4D48
	private void PlayRyomenSukunaTML() { }

	// RVA: 0x31A5078 Offset: 0x31A5078 VA: 0x31A5078 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x31A5104 Offset: 0x31A5104 VA: 0x31A5104
	public void PreparePuchase() { }

	// RVA: 0x31A57D0 Offset: 0x31A57D0 VA: 0x31A57D0 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x31A599C Offset: 0x31A599C VA: 0x31A599C Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x31A4AF8 Offset: 0x31A4AF8 VA: 0x31A4AF8
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x31A808C Offset: 0x31A808C VA: 0x31A808C Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x31A80F4 Offset: 0x31A80F4 VA: 0x31A80F4 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x31A7D40 Offset: 0x31A7D40 VA: 0x31A7D40
	private void RefreshPrimeShowState() { }

	// RVA: 0x31A815C Offset: 0x31A815C VA: 0x31A815C Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x31A8248 Offset: 0x31A8248 VA: 0x31A8248 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x31A5B34 Offset: 0x31A5B34 VA: 0x31A5B34
	private void RefreshCDN() { }

	// RVA: 0x31A8338 Offset: 0x31A8338 VA: 0x31A8338
	private void SetCDNTexture(UINetworkTexture netTexture, string url, uint endTime) { }

	// RVA: 0x31A5F18 Offset: 0x31A5F18 VA: 0x31A5F18
	private void RefreshCDNBgVFX() { }

	// RVA: 0x31A623C Offset: 0x31A623C VA: 0x31A623C
	private void RefreshProbabilityTipsLabel() { }

	// RVA: 0x31A6E74 Offset: 0x31A6E74 VA: 0x31A6E74
	private void RefreshCountDownLabel() { }

	// RVA: 0x31A84C0 Offset: 0x31A84C0 VA: 0x31A84C0
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x31A8544 Offset: 0x31A8544 VA: 0x31A8544
	private void OnBooyahPassPreviewSmallItemClick(int value) { }

	// RVA: 0x31A85C0 Offset: 0x31A85C0 VA: 0x31A85C0
	private void OnExchangeBtnClick() { }

	// RVA: 0x31A33E0 Offset: 0x31A33E0 VA: 0x31A33E0
	private void DestroyRyomenSukunaSound() { }

	// RVA: 0x31A34E8 Offset: 0x31A34E8 VA: 0x31A34E8
	private void DestroyRyomenSukunaTMLEndSound() { }

	// RVA: 0x31A32D8 Offset: 0x31A32D8 VA: 0x31A32D8
	private void DestroyFormChangeSound() { }

	// RVA: 0x31A87E8 Offset: 0x31A87E8 VA: 0x31A87E8
	private void OnRobeFormBtnClick() { }

	// RVA: 0x31A8B20 Offset: 0x31A8B20 VA: 0x31A8B20
	private void OnBareFormBtnClick() { }

	// RVA: 0x31A8D7C Offset: 0x31A8D7C VA: 0x31A8D7C
	private void OnSukunaFormsGoPosBtnClick() { }

	// RVA: 0x31A8FDC Offset: 0x31A8FDC VA: 0x31A8FDC
	private void OnIPTagGoposBtnClick() { }

	// RVA: 0x31A9164 Offset: 0x31A9164 VA: 0x31A9164
	private void OnReplayBtnClick() { }

	// RVA: 0x31A91F4 Offset: 0x31A91F4 VA: 0x31A91F4
	private void OnMaginifierBtnClick() { }

	// RVA: 0x31A92B0 Offset: 0x31A92B0 VA: 0x31A92B0
	private void OnSkipAnimBtnClick() { }

	// RVA: 0x31A9318 Offset: 0x31A9318 VA: 0x31A9318
	private void SkipRyomenSukunaTML() { }

	// RVA: 0x31A944C Offset: 0x31A944C VA: 0x31A944C
	private void OnCenterItemClick() { }

	// RVA: 0x31A9558 Offset: 0x31A9558 VA: 0x31A9558
	private void OnCarouselComplete() { }

	// RVA: 0x31A95B8 Offset: 0x31A95B8 VA: 0x31A95B8
	private void ShowHideExchangeContainer() { }

	// RVA: 0x31A98C4 Offset: 0x31A98C4 VA: 0x31A98C4
	private void OnGuaranteedDropBtnClick() { }

	// RVA: 0x31A4090 Offset: 0x31A4090 VA: 0x31A4090
	private void OnClickSelectChestItem(int index, bool force = false) { }

	// RVA: 0x31A5420 Offset: 0x31A5420 VA: 0x31A5420
	private void CheckPreviewGrandPrize(bool grandPrize, bool showIPTag = false) { }

	// RVA: 0x31A8A48 Offset: 0x31A8A48 VA: 0x31A8A48
	private void SelectRoymenSukunaForm() { }

	// RVA: 0x31A6694 Offset: 0x31A6694 VA: 0x31A6694
	private void InitRewardPool() { }

	// RVA: 0x31A9C5C Offset: 0x31A9C5C VA: 0x31A9C5C
	private UIGachaIIVTWItemController GetChestItemController(bool grandPrize, Transform parent) { }

	// RVA: 0x31A70F0 Offset: 0x31A70F0 VA: 0x31A70F0
	private void RefreshRewardPool() { }

	// RVA: 0x31A7A70 Offset: 0x31A7A70 VA: 0x31A7A70
	private void RefreshGuaranteedDrop() { }

	[IteratorStateMachine]
	// RVA: 0x31AA4DC Offset: 0x31AA4DC VA: 0x31AA4DC
	private IEnumerator PlayLuckyVFX(uint currentPoint, uint totalPoint) { }

	// RVA: 0x31A9B1C Offset: 0x31A9B1C VA: 0x31A9B1C
	private void SetOutstand(int idx, UIGachaIIVTWItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x31A5304 Offset: 0x31A5304 VA: 0x31A5304
	private void SetSingleOutstand(int idx, UIGachaIIVTWItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x31A62BC Offset: 0x31A62BC VA: 0x31A62BC
	private void InitExchangeList() { }

	// RVA: 0x31A7430 Offset: 0x31A7430 VA: 0x31A7430
	private void RefreshExtraRewardList(bool needAnim = false) { }

	// RVA: 0x31AA684 Offset: 0x31AA684 VA: 0x31AA684
	public void SetExchangeInfo() { }

	// RVA: 0x31AA74C Offset: 0x31AA74C VA: 0x31AA74C
	private void SetExchangeTokenInfo(UISprite tokenIcon, UILabel tokenLabel) { }

	// RVA: 0x31AA5DC Offset: 0x31AA5DC VA: 0x31AA5DC
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x31AA904 Offset: 0x31AA904 VA: 0x31AA904
	private int SpecialExchangeSort(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x31A3E3C Offset: 0x31A3E3C VA: 0x31A3E3C
	private void SwitchState(UIGachaIIVTWContentController.UnlimitedChestViewState state, bool needSkipAnim = false, bool needSkipKillNotify = false, bool skipAnim = false, bool forcePlay = false) { }

	// RVA: 0x31AB11C Offset: 0x31AB11C VA: 0x31AB11C Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x31AB238 Offset: 0x31AB238 VA: 0x31AB238 Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x31AB564 Offset: 0x31AB564 VA: 0x31AB564
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x31A9A50 Offset: 0x31A9A50 VA: 0x31A9A50
	private bool OnLoopAnimation() { }

	// RVA: 0x31AA9B8 Offset: 0x31AA9B8 VA: 0x31AA9B8
	private void DoCircle(bool needSkipAnim = false, bool needSkipKillNotify = false, bool skipAnim = false, bool forcePlay = false) { }

	// RVA: 0x31ABA84 Offset: 0x31ABA84 VA: 0x31ABA84
	private void ShowItemPreview(BaseItemInfo item, bool needSkipAnim = false, bool needSkipKillNotify = false, bool SkipAnim = false, bool forcePlay = false) { }

	// RVA: 0x31A369C Offset: 0x31A369C VA: 0x31A369C
	private void UpdateIdle(bool grandPrize) { }

	// RVA: 0x31A55E4 Offset: 0x31A55E4 VA: 0x31A55E4
	private void PlaySpecialIdle() { }

	// RVA: 0x31ABFB4 Offset: 0x31ABFB4 VA: 0x31ABFB4
	private void PlayNormalIdle() { }

	// RVA: 0x31AC0CC Offset: 0x31AC0CC VA: 0x31AC0CC
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x31AB34C Offset: 0x31AB34C VA: 0x31AB34C
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x31AC3E8 Offset: 0x31AC3E8 VA: 0x31AC3E8 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x31AC480 Offset: 0x31AC480 VA: 0x31AC480
	private void PlayRyomenSukunaSound() { }

	// RVA: 0x31AC5B4 Offset: 0x31AC5B4 VA: 0x31AC5B4
	private void OnRyomenSukunaInStart() { }

	// RVA: 0x31A5700 Offset: 0x31A5700 VA: 0x31A5700
	public void TryRyomenSukunaInFinish() { }

	// RVA: 0x31AC79C Offset: 0x31AC79C VA: 0x31AC79C
	private void OnRyomenSukunaInFinish() { }

	// RVA: 0x31AC8A4 Offset: 0x31AC8A4 VA: 0x31AC8A4
	private void OnRyomenSukunaUIIn() { }

	// RVA: 0x31AC968 Offset: 0x31AC968 VA: 0x31AC968
	private void PlayTMLFullBGSound() { }

	// RVA: 0x31ACB04 Offset: 0x31ACB04 VA: 0x31ACB04
	private void PlayTMLHalfBGSound() { }

	// RVA: 0x31ACCBC Offset: 0x31ACCBC VA: 0x31ACCBC
	private void PlayTMLBGSoundEnd() { }

	// RVA: 0x31ACE88 Offset: 0x31ACE88 VA: 0x31ACE88
	private void OnRyomenSukunaPlayIdle() { }

	// RVA: 0x31ACEE4 Offset: 0x31ACEE4 VA: 0x31ACEE4
	private void HideContent() { }

	// RVA: 0x31AD024 Offset: 0x31AD024 VA: 0x31AD024
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x31AD0B8 Offset: 0x31AD0B8 VA: 0x31AD0B8
	private void TryStopAnimation(string evt) { }

	// RVA: 0x31AB7C4 Offset: 0x31AB7C4 VA: 0x31AB7C4
	private void EndPlayDrawAnim() { }

	// RVA: 0x31AD1EC Offset: 0x31AD1EC VA: 0x31AD1EC Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x31AD320 Offset: 0x31AD320 VA: 0x31AD320 Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x31AD408 Offset: 0x31AD408 VA: 0x31AD408
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31AD644 Offset: 0x31AD644 VA: 0x31AD644
	private void <RefreshCDN>b__82_0() { }

	[CompilerGenerated]
	// RVA: 0x31AD6EC Offset: 0x31AD6EC VA: 0x31AD6EC
	private void <RefreshCountDownLabel>b__86_0() { }

	// RVA: 0x31AD7AC Offset: 0x31AD7AC VA: 0x31AD7AC
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x31AD7B4 Offset: 0x31AD7B4 VA: 0x31AD7B4
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x31AD7BC Offset: 0x31AD7BC VA: 0x31AD7BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31AD7C4 Offset: 0x31AD7C4 VA: 0x31AD7C4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x31AD7CC Offset: 0x31AD7CC VA: 0x31AD7CC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x31AD7D4 Offset: 0x31AD7D4 VA: 0x31AD7D4
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x31AD7DC Offset: 0x31AD7DC VA: 0x31AD7DC
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x31AD7E4 Offset: 0x31AD7E4 VA: 0x31AD7E4
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x31AD7EC Offset: 0x31AD7EC VA: 0x31AD7EC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x31AD7F4 Offset: 0x31AD7F4 VA: 0x31AD7F4
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x31AD7FC Offset: 0x31AD7FC VA: 0x31AD7FC
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x31AD804 Offset: 0x31AD804 VA: 0x31AD804
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x31AD80C Offset: 0x31AD80C VA: 0x31AD80C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x31AD814 Offset: 0x31AD814 VA: 0x31AD814
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x31AD81C Offset: 0x31AD81C VA: 0x31AD81C
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x31AD824 Offset: 0x31AD824 VA: 0x31AD824
	public void <>iFixBaseProxy_OnSkipAnim() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UnlimitedChestViewState // TypeDefIndex: 20659
{

	// Fields
	public int value__; // 0x0
	public const UIGachaIIVTWContentController.UnlimitedChestViewState None = 0;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState IdleLoop = 1;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState Selected = 2;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState SingleLoop = 3;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState MultiLoop = 4;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState LotteryAnimation = 5;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState LotteryAnimationV2 = 6;
	public const UIGachaIIVTWContentController.UnlimitedChestViewState OnShowRwardWnd = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 20660
{

	// Fields
	public List<ChestSpecialExchangeDesc> exchangeList; // 0x10
	public int i; // 0x18
	public Predicate<ChestSpecialExchangeDesc> <>9__0; // 0x20

	// Methods

	// RVA: 0x31AA5D4 Offset: 0x31AA5D4 VA: 0x31AA5D4
	public void .ctor() { }

	// RVA: 0x31AD82C Offset: 0x31AD82C VA: 0x31AD82C
	internal bool <RefreshExtraRewardList>b__0(ChestSpecialExchangeDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 20661
{

	// Fields
	public UIGachaIIVTWContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18
	public bool needSkipKillNotify; // 0x19

	// Methods

	// RVA: 0x31ABA7C Offset: 0x31ABA7C VA: 0x31ABA7C
	public void .ctor() { }

	// RVA: 0x31AD8AC Offset: 0x31AD8AC VA: 0x31AD8AC
	internal void <DoCircle>b__0() { }

	// RVA: 0x31AD8D8 Offset: 0x31AD8D8 VA: 0x31AD8D8
	internal void <DoCircle>b__2() { }

	// RVA: 0x31AD904 Offset: 0x31AD904 VA: 0x31AD904
	internal void <DoCircle>b__1() { }

	// RVA: 0x31AD930 Offset: 0x31AD930 VA: 0x31AD930
	internal void <DoCircle>b__3() { }

	// RVA: 0x31AD95C Offset: 0x31AD95C VA: 0x31AD95C
	internal void <DoCircle>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 20662
{

	// Fields
	public UIGachaIIVTWContentController <>4__this; // 0x10
	public UINetworkTexture netTexture; // 0x18

	// Methods

	// RVA: 0x31A84B8 Offset: 0x31A84B8 VA: 0x31A84B8
	public void .ctor() { }

	// RVA: 0x31AD988 Offset: 0x31AD988 VA: 0x31AD988
	internal void <SetCDNTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayLuckyVFX>d__112 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20663
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaIIVTWContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31AA5A8 Offset: 0x31AA5A8 VA: 0x31AA5A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31ADA3C Offset: 0x31ADA3C VA: 0x31ADA3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31ADA40 Offset: 0x31ADA40 VA: 0x31ADA40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31ADB44 Offset: 0x31ADB44 VA: 0x31ADB44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31ADB4C Offset: 0x31ADB4C VA: 0x31ADB4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31ADB8C Offset: 0x31ADB8C VA: 0x31ADB8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

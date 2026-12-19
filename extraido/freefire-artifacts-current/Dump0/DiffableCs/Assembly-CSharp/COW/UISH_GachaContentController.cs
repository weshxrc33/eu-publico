// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISH_GachaContentController : UIGachaContentBase, ILuckySpinContent // TypeDefIndex: 20869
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
	private int m_ItemCount; // 0x138
	private GachaInfo m_GachaInfo; // 0x140
	private ClientChestType m_ClientChestType; // 0x148
	private UISH_GachaContentView m_View; // 0x150
	private List<GachaShowItem> m_ItemList; // 0x158
	private List<UISH_GachaItemController> m_RewardItemList; // 0x160
	private List<UISH_GachaExchangeItemController> m_ExchangeItemList; // 0x168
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
	private bool m_PlayedClothChangeAnim; // 0x1CE
	private bool m_PreviewUIHide; // 0x1CF
	private bool m_MagnifierDefault; // 0x1D0
	private UISH_GachaContentController.UnlimitedChestViewState m_CurrentState; // 0x1D4
	private bool m_IsThreeZ; // 0x1D8
	public const string OutputBundleShareCDN = "OB53/CSH/SH_TW_jkslfhoisafhaos/UI_GachaUnlimit_Share.jpg";
	public const uint OutputBundleId = 277449810;
	public const uint OutputBundleSetId = 1719;
	public const uint OutputThreeZBundleId = 277580882;
	public const uint OutputThreeZBundleSetId = 1720;
	private const float SkipAnimTime = 4.9;

	// Methods

	// RVA: 0x32B7C88 Offset: 0x32B7C88 VA: 0x32B7C88
	public static ResourceID GetResourceID() { }

	// RVA: 0x32B7D3C Offset: 0x32B7D3C VA: 0x32B7D3C Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x32B7DAC Offset: 0x32B7DAC VA: 0x32B7DAC Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x32B7E14 Offset: 0x32B7E14 VA: 0x32B7E14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32B8560 Offset: 0x32B8560 VA: 0x32B8560 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x32B87B4 Offset: 0x32B87B4 VA: 0x32B87B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32B886C Offset: 0x32B886C VA: 0x32B886C Slot: 66
	public override void OnRecoverPreview() { }

	// RVA: 0x32B9278 Offset: 0x32B9278 VA: 0x32B9278 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x32B9388 Offset: 0x32B9388 VA: 0x32B9388 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x32B9430 Offset: 0x32B9430 VA: 0x32B9430
	private void ResetUI() { }

	// RVA: 0x32B9650 Offset: 0x32B9650 VA: 0x32B9650 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x32B96DC Offset: 0x32B96DC VA: 0x32B96DC
	public void PreparePuchase() { }

	// RVA: 0x32B9C98 Offset: 0x32B9C98 VA: 0x32B9C98 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x32B9DFC Offset: 0x32B9DFC VA: 0x32B9DFC Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x32B9558 Offset: 0x32B9558 VA: 0x32B9558
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x32BC4E4 Offset: 0x32BC4E4 VA: 0x32BC4E4 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x32BC54C Offset: 0x32BC54C VA: 0x32BC54C Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x32BC198 Offset: 0x32BC198 VA: 0x32BC198
	private void RefreshPrimeShowState() { }

	// RVA: 0x32BC5B4 Offset: 0x32BC5B4 VA: 0x32BC5B4 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x32BC6A0 Offset: 0x32BC6A0 VA: 0x32BC6A0 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x32B9F94 Offset: 0x32B9F94 VA: 0x32B9F94
	private void RefreshCDN() { }

	// RVA: 0x32BC790 Offset: 0x32BC790 VA: 0x32BC790
	private void SetCDNTexture(UINetworkTexture netTexture, string url, uint endTime) { }

	// RVA: 0x32BA378 Offset: 0x32BA378 VA: 0x32BA378
	private void RefreshCDNBgVFX() { }

	// RVA: 0x32BA69C Offset: 0x32BA69C VA: 0x32BA69C
	private void RefreshProbabilityTipsLabel() { }

	// RVA: 0x32BB2CC Offset: 0x32BB2CC VA: 0x32BB2CC
	private void RefreshCountDownLabel() { }

	// RVA: 0x32BC918 Offset: 0x32BC918 VA: 0x32BC918
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x32BC99C Offset: 0x32BC99C VA: 0x32BC99C
	private void OnBooyahPassPreviewSmallItemClick(int value) { }

	// RVA: 0x32BCA10 Offset: 0x32BCA10 VA: 0x32BCA10
	private void OnExchangeBtnClick() { }

	// RVA: 0x32BCC38 Offset: 0x32BCC38 VA: 0x32BCC38
	private void OnAFormBtnClick() { }

	// RVA: 0x32BCE70 Offset: 0x32BCE70 VA: 0x32BCE70
	private void OnBFormBtnClick() { }

	// RVA: 0x32BCFE0 Offset: 0x32BCFE0 VA: 0x32BCFE0
	private void OnGotoTailorBtnClick() { }

	// RVA: 0x32BD124 Offset: 0x32BD124 VA: 0x32BD124
	private void OnSHFormsGoPosBtnClick() { }

	// RVA: 0x32BD384 Offset: 0x32BD384 VA: 0x32BD384
	private void OnIPTagGoposBtnClick() { }

	// RVA: 0x32BD50C Offset: 0x32BD50C VA: 0x32BD50C
	private void OnMaginifierBtnClick() { }

	// RVA: 0x32BD5C0 Offset: 0x32BD5C0 VA: 0x32BD5C0
	private void OnShowPreviewUIBtnClick() { }

	// RVA: 0x32BD624 Offset: 0x32BD624 VA: 0x32BD624
	private void OnCenterItemClick() { }

	// RVA: 0x32BD730 Offset: 0x32BD730 VA: 0x32BD730
	private void OnCarouselComplete() { }

	// RVA: 0x32BD790 Offset: 0x32BD790 VA: 0x32BD790
	private void ShowHideExchangeContainer() { }

	// RVA: 0x32BDA9C Offset: 0x32BDA9C VA: 0x32BDA9C
	private void OnGuaranteedDropBtnClick() { }

	// RVA: 0x32B8B58 Offset: 0x32B8B58 VA: 0x32B8B58
	private void OnClickSelectChestItem(int index, bool force = false) { }

	// RVA: 0x32B99EC Offset: 0x32B99EC VA: 0x32B99EC
	private void CheckPreviewGrandPrize(bool grandPrize, bool showIPTag = false) { }

	// RVA: 0x32BCD98 Offset: 0x32BCD98 VA: 0x32BCD98
	private void SelectSHForm() { }

	// RVA: 0x32BAAF4 Offset: 0x32BAAF4 VA: 0x32BAAF4
	private void InitRewardPool() { }

	// RVA: 0x32BDE34 Offset: 0x32BDE34 VA: 0x32BDE34
	private UISH_GachaItemController GetChestItemController(bool grandPrize, Transform parent) { }

	// RVA: 0x32BB548 Offset: 0x32BB548 VA: 0x32BB548
	private void RefreshRewardPool() { }

	// RVA: 0x32BBEC8 Offset: 0x32BBEC8 VA: 0x32BBEC8
	private void RefreshGuaranteedDrop() { }

	[IteratorStateMachine]
	// RVA: 0x32BE6B4 Offset: 0x32BE6B4 VA: 0x32BE6B4
	private IEnumerator PlayLuckyVFX(uint currentPoint, uint totalPoint) { }

	// RVA: 0x32BDCF4 Offset: 0x32BDCF4 VA: 0x32BDCF4
	private void SetOutstand(int idx, UISH_GachaItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32B98D0 Offset: 0x32B98D0 VA: 0x32B98D0
	private void SetSingleOutstand(int idx, UISH_GachaItemController.ViewStage stage, float alpha = 1) { }

	// RVA: 0x32BA71C Offset: 0x32BA71C VA: 0x32BA71C
	private void InitExchangeList() { }

	// RVA: 0x32BB888 Offset: 0x32BB888 VA: 0x32BB888
	private void RefreshExtraRewardList(bool needAnim = false) { }

	// RVA: 0x32BE85C Offset: 0x32BE85C VA: 0x32BE85C
	public void SetExchangeInfo() { }

	// RVA: 0x32BE924 Offset: 0x32BE924 VA: 0x32BE924
	private void SetExchangeTokenInfo(UISprite tokenIcon, UILabel tokenLabel) { }

	// RVA: 0x32BE7B4 Offset: 0x32BE7B4 VA: 0x32BE7B4
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x32BEADC Offset: 0x32BEADC VA: 0x32BEADC
	private int SpecialExchangeSort(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x32B893C Offset: 0x32B893C VA: 0x32B893C
	private void SwitchState(UISH_GachaContentController.UnlimitedChestViewState state, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x32BF2CC Offset: 0x32BF2CC VA: 0x32BF2CC Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x32BF3E8 Offset: 0x32BF3E8 VA: 0x32BF3E8 Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x32BF70C Offset: 0x32BF70C VA: 0x32BF70C
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x32BFC30 Offset: 0x32BFC30 VA: 0x32BFC30
	private UICommonRewardWndController.WndStyleEnum GetRewardStyle(GachaResultInfo resultInfo, UIModelGacha.GachaDrawType darwType) { }

	// RVA: 0x32BDC28 Offset: 0x32BDC28 VA: 0x32BDC28
	private bool OnLoopAnimation() { }

	// RVA: 0x32BEB90 Offset: 0x32BEB90 VA: 0x32BEB90
	private void DoCircle(bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x32BFD3C Offset: 0x32BFD3C VA: 0x32BFD3C
	private void ShowItemPreview(BaseItemInfo item, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x32BFF3C Offset: 0x32BFF3C VA: 0x32BFF3C
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x32BF4FC Offset: 0x32BF4FC VA: 0x32BF4FC
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x32C0254 Offset: 0x32C0254 VA: 0x32C0254
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x32C0328 Offset: 0x32C0328 VA: 0x32C0328
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x32B9B94 Offset: 0x32B9B94 VA: 0x32B9B94
	private void ShowHidePreviewUI(bool show) { }

	// RVA: 0x32C03B4 Offset: 0x32C03B4 VA: 0x32C03B4 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x32C044C Offset: 0x32C044C VA: 0x32C044C
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x32C04E0 Offset: 0x32C04E0 VA: 0x32C04E0
	private void TryStopAnimation(string evt) { }

	// RVA: 0x32BF978 Offset: 0x32BF978 VA: 0x32BF978
	private void EndPlayDrawAnim() { }

	// RVA: 0x32C0614 Offset: 0x32C0614 VA: 0x32C0614 Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x32C0748 Offset: 0x32C0748 VA: 0x32C0748 Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x32C0830 Offset: 0x32C0830 VA: 0x32C0830
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x32C0A6C Offset: 0x32C0A6C VA: 0x32C0A6C
	private void <RefreshCDN>b__67_0() { }

	[CompilerGenerated]
	// RVA: 0x32C0B14 Offset: 0x32C0B14 VA: 0x32C0B14
	private void <RefreshCountDownLabel>b__71_0() { }

	// RVA: 0x32C0BD4 Offset: 0x32C0BD4 VA: 0x32C0BD4
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x32C0BDC Offset: 0x32C0BDC VA: 0x32C0BDC
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x32C0BE4 Offset: 0x32C0BE4 VA: 0x32C0BE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32C0BEC Offset: 0x32C0BEC VA: 0x32C0BEC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x32C0BF4 Offset: 0x32C0BF4 VA: 0x32C0BF4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32C0BFC Offset: 0x32C0BFC VA: 0x32C0BFC
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x32C0C04 Offset: 0x32C0C04 VA: 0x32C0C04
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x32C0C0C Offset: 0x32C0C0C VA: 0x32C0C0C
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x32C0C14 Offset: 0x32C0C14 VA: 0x32C0C14
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x32C0C1C Offset: 0x32C0C1C VA: 0x32C0C1C
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x32C0C24 Offset: 0x32C0C24 VA: 0x32C0C24
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x32C0C2C Offset: 0x32C0C2C VA: 0x32C0C2C
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x32C0C34 Offset: 0x32C0C34 VA: 0x32C0C34
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x32C0C3C Offset: 0x32C0C3C VA: 0x32C0C3C
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x32C0C44 Offset: 0x32C0C44 VA: 0x32C0C44
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x32C0C4C Offset: 0x32C0C4C VA: 0x32C0C4C
	public void <>iFixBaseProxy_OnSkipAnim() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UnlimitedChestViewState // TypeDefIndex: 20864
{

	// Fields
	public int value__; // 0x0
	public const UISH_GachaContentController.UnlimitedChestViewState None = 0;
	public const UISH_GachaContentController.UnlimitedChestViewState IdleLoop = 1;
	public const UISH_GachaContentController.UnlimitedChestViewState Selected = 2;
	public const UISH_GachaContentController.UnlimitedChestViewState SingleLoop = 3;
	public const UISH_GachaContentController.UnlimitedChestViewState MultiLoop = 4;
	public const UISH_GachaContentController.UnlimitedChestViewState LotteryAnimation = 5;
	public const UISH_GachaContentController.UnlimitedChestViewState LotteryAnimationV2 = 6;
	public const UISH_GachaContentController.UnlimitedChestViewState OnShowRwardWnd = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 20865
{

	// Fields
	public UISH_GachaContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18
	public bool needSkipKillNotify; // 0x19

	// Methods

	// RVA: 0x32BFD34 Offset: 0x32BFD34 VA: 0x32BFD34
	public void .ctor() { }

	// RVA: 0x32C0C54 Offset: 0x32C0C54 VA: 0x32C0C54
	internal void <DoCircle>b__0() { }

	// RVA: 0x32C0C78 Offset: 0x32C0C78 VA: 0x32C0C78
	internal void <DoCircle>b__2() { }

	// RVA: 0x32C0C9C Offset: 0x32C0C9C VA: 0x32C0C9C
	internal void <DoCircle>b__1() { }

	// RVA: 0x32C0CC0 Offset: 0x32C0CC0 VA: 0x32C0CC0
	internal void <DoCircle>b__3() { }

	// RVA: 0x32C0CE4 Offset: 0x32C0CE4 VA: 0x32C0CE4
	internal void <DoCircle>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 20866
{

	// Fields
	public UISH_GachaContentController <>4__this; // 0x10
	public UINetworkTexture netTexture; // 0x18

	// Methods

	// RVA: 0x32BC910 Offset: 0x32BC910 VA: 0x32BC910
	public void .ctor() { }

	// RVA: 0x32C0D08 Offset: 0x32C0D08 VA: 0x32C0D08
	internal void <SetCDNTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 20867
{

	// Fields
	public List<ChestSpecialExchangeDesc> exchangeList; // 0x10
	public int i; // 0x18
	public Predicate<ChestSpecialExchangeDesc> <>9__0; // 0x20

	// Methods

	// RVA: 0x32BE7AC Offset: 0x32BE7AC VA: 0x32BE7AC
	public void .ctor() { }

	// RVA: 0x32C0DBC Offset: 0x32C0DBC VA: 0x32C0DBC
	internal bool <RefreshExtraRewardList>b__0(ChestSpecialExchangeDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayLuckyVFX>d__93 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20868
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISH_GachaContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32BE780 Offset: 0x32BE780 VA: 0x32BE780
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32C0E3C Offset: 0x32C0E3C VA: 0x32C0E3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32C0E40 Offset: 0x32C0E40 VA: 0x32C0E40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32C0F44 Offset: 0x32C0F44 VA: 0x32C0F44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32C0F4C Offset: 0x32C0F4C VA: 0x32C0F4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32C0F8C Offset: 0x32C0F8C VA: 0x32C0F8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

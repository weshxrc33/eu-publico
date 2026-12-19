// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaTokenContent : UIGachaContentBase // TypeDefIndex: 20801
{

	// Fields
	private UIGachaTokenContentView m_View; // 0x138
	private Vector3 m_ExtraAwardTitleInitialPosition; // 0x140
	private List<UIGachaExtraListItemController> m_ExtraList; // 0x150
	private List<UIGachaADItemController> m_AdList; // 0x158
	private UIGachaPreviewController m_RewardPoolCtrl; // 0x160
	private HashSet<uint> m_PreviewItemIdSet; // 0x168
	private bool m_IsOpenRewardPool; // 0x170
	private GameObject m_DrawAnimation; // 0x178
	private ClientChestType m_ClientChestType; // 0x180
	private GachaInfo m_GachaInfo; // 0x188
	private uint m_TokenId; // 0x190
	private int m_LastTokenCnt; // 0x194
	private int m_LastRefreshTokenFrame; // 0x198
	private List<UIGachaUnlimitedExchangeItemController> m_ExchangeItemList; // 0x1A0
	private readonly List<uint> m_ExchangeToken; // 0x1A8
	private int m_ExchangeItemCount; // 0x1B0
	private GameObject m_TokenUpVFX; // 0x1B8

	// Properties
	private GameObject TokenUpVFX { get; }

	// Methods

	// RVA: 0x3277830 Offset: 0x3277830 VA: 0x3277830
	private GameObject get_TokenUpVFX() { }

	// RVA: 0x32779BC Offset: 0x32779BC VA: 0x32779BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3277A68 Offset: 0x3277A68 VA: 0x3277A68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3278540 Offset: 0x3278540 VA: 0x3278540 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32786F0 Offset: 0x32786F0 VA: 0x32786F0 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x3278760 Offset: 0x3278760 VA: 0x3278760 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x3278864 Offset: 0x3278864 VA: 0x3278864 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x32790DC Offset: 0x32790DC VA: 0x32790DC
	private void OnClickLotteryMachineEvt() { }

	// RVA: 0x3279168 Offset: 0x3279168 VA: 0x3279168
	private void OnClickLotteryMachine() { }

	// RVA: 0x3279558 Offset: 0x3279558 VA: 0x3279558 Slot: 84
	public override void CloseRewardPool() { }

	// RVA: 0x32793F8 Offset: 0x32793F8 VA: 0x32793F8
	private void OnRewardPoolOpen() { }

	// RVA: 0x327965C Offset: 0x327965C VA: 0x327965C
	private void OnRewardPoolClose(uint gachaId) { }

	// RVA: 0x3279700 Offset: 0x3279700 VA: 0x3279700 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x32797D0 Offset: 0x32797D0 VA: 0x32797D0
	public bool ShouldSkipRewardPoolItemAnim(uint itemId) { }

	// RVA: 0x32798A0 Offset: 0x32798A0 VA: 0x32798A0 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x327A458 Offset: 0x327A458 VA: 0x327A458
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x327A550 Offset: 0x327A550 VA: 0x327A550 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x327A5B8 Offset: 0x327A5B8 VA: 0x327A5B8 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x327A0C8 Offset: 0x327A0C8 VA: 0x327A0C8
	private void RefreshPrimeShowState() { }

	// RVA: 0x327A620 Offset: 0x327A620 VA: 0x327A620 Slot: 67
	public override void OnHideContent() { }

	[IDTag(0)]
	// RVA: 0x327A69C Offset: 0x327A69C VA: 0x327A69C Slot: 68
	public override void OnShowContent() { }

	[IDTag(1)]
	// RVA: 0x327A708 Offset: 0x327A708 VA: 0x327A708 Slot: 69
	public override void OnShowContent(bool needSkipAnim) { }

	// RVA: 0x327A780 Offset: 0x327A780 VA: 0x327A780 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x327AA5C Offset: 0x327AA5C VA: 0x327AA5C Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x327845C Offset: 0x327845C VA: 0x327845C
	private void SetextraAwardActive(bool enable) { }

	// RVA: 0x327B26C Offset: 0x327B26C VA: 0x327B26C
	private void CheckLuckyPointReset(bool showResetTips) { }

	// RVA: 0x327B3C8 Offset: 0x327B3C8 VA: 0x327B3C8
	private void OnWeaponCgUIShow(UiWeaponcgShowContext ctx) { }

	// RVA: 0x327B448 Offset: 0x327B448 VA: 0x327B448
	private void OnWeaponCgUIHide(UiWeaponcgHideContext ctx) { }

	// RVA: 0x327B4B4 Offset: 0x327B4B4 VA: 0x327B4B4
	private void OnLuckyPointClick() { }

	// RVA: 0x327AF74 Offset: 0x327AF74 VA: 0x327AF74
	private void InitExtraAwardList() { }

	// RVA: 0x327B680 Offset: 0x327B680 VA: 0x327B680
	public void RefreshExtraRewardList(uint chestID) { }

	// RVA: 0x32788E0 Offset: 0x32788E0 VA: 0x32788E0
	private void RefreshEnergyPoint(bool needAnim = false) { }

	// RVA: 0x327BBDC Offset: 0x327BBDC VA: 0x327BBDC
	private void ShowExtraPreviewWnd(UiGachaOpenextrapreviewwndContext ctx) { }

	// RVA: 0x32799B4 Offset: 0x32799B4 VA: 0x32799B4
	private void RefreshCountDownLabel() { }

	// RVA: 0x3278BF8 Offset: 0x3278BF8 VA: 0x3278BF8
	public void RefreshTokenView(bool needAnim) { }

	[IteratorStateMachine]
	// RVA: 0x327BDD0 Offset: 0x327BDD0 VA: 0x327BDD0
	private IEnumerator PlayTokenUpVFX(Vector3 vfxPos) { }

	// RVA: 0x327BEE4 Offset: 0x327BEE4 VA: 0x327BEE4
	private void OnTokenClick() { }

	// RVA: 0x3279C18 Offset: 0x3279C18 VA: 0x3279C18
	public void RefreshCDNView() { }

	// RVA: 0x327C024 Offset: 0x327C024 VA: 0x327C024
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x327A8A8 Offset: 0x327A8A8 VA: 0x327A8A8
	public void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x327C510 Offset: 0x327C510 VA: 0x327C510
	private UICommonRewardWndController.WndStyleEnum GetRewardStyle(GachaResultInfo resultInfo, UIModelGacha.GachaDrawType darwType) { }

	// RVA: 0x327ABA8 Offset: 0x327ABA8 VA: 0x327ABA8
	private void BeginPlayDrawAnim(bool isRepurchase) { }

	// RVA: 0x327CB24 Offset: 0x327CB24 VA: 0x327CB24
	private void ShowResult(bool showAnime) { }

	// RVA: 0x327C614 Offset: 0x327C614 VA: 0x327C614
	private void PlayDropBoxAnim() { }

	// RVA: 0x327C224 Offset: 0x327C224 VA: 0x327C224
	private void EndPlayDrawAnim() { }

	// RVA: 0x327C0B8 Offset: 0x327C0B8 VA: 0x327C0B8
	private void TryStopAnimation(string evt) { }

	// RVA: 0x32785E8 Offset: 0x32785E8 VA: 0x32785E8
	public void ClearCache() { }

	[IteratorStateMachine]
	// RVA: 0x327D61C Offset: 0x327D61C VA: 0x327D61C
	private IEnumerator IEDestroyAnimation() { }

	// RVA: 0x3278FBC Offset: 0x3278FBC VA: 0x3278FBC
	private void RefreshRightSide(bool refreshData = true) { }

	// RVA: 0x327DC0C Offset: 0x327DC0C VA: 0x327DC0C
	private void OnExchangeBtnClick() { }

	// RVA: 0x3278084 Offset: 0x3278084 VA: 0x3278084
	private void InitExchangeList() { }

	// RVA: 0x327D6F8 Offset: 0x327D6F8 VA: 0x327D6F8
	private void RefreshQuickExchangedList() { }

	// RVA: 0x327DEDC Offset: 0x327DEDC VA: 0x327DEDC
	public void SetExchangeInfo() { }

	// RVA: 0x327E0A8 Offset: 0x327E0A8 VA: 0x327E0A8
	private void SetExchangeTokenInfo(UISprite tokenIcon, UILabel tokenLabel, int tokenIndex) { }

	// RVA: 0x327DE34 Offset: 0x327DE34 VA: 0x327DE34
	private bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x327E2CC Offset: 0x327E2CC VA: 0x327E2CC
	private int SpecialExchangeSort(ChestSpecialExchangeDesc x, ChestSpecialExchangeDesc y) { }

	// RVA: 0x327E380 Offset: 0x327E380 VA: 0x327E380 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x327E420 Offset: 0x327E420 VA: 0x327E420 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x327E538 Offset: 0x327E538 VA: 0x327E538
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x327E710 Offset: 0x327E710 VA: 0x327E710
	private void <RefreshCountDownLabel>b__51_0() { }

	// RVA: 0x327E7D0 Offset: 0x327E7D0 VA: 0x327E7D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x327E7D8 Offset: 0x327E7D8 VA: 0x327E7D8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x327E7E0 Offset: 0x327E7E0 VA: 0x327E7E0
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x327E7E8 Offset: 0x327E7E8 VA: 0x327E7E8
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x327E7F0 Offset: 0x327E7F0 VA: 0x327E7F0
	public void <>iFixBaseProxy_CloseRewardPool() { }

	// RVA: 0x327E7F8 Offset: 0x327E7F8 VA: 0x327E7F8
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x327E800 Offset: 0x327E800 VA: 0x327E800
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x327E808 Offset: 0x327E808 VA: 0x327E808
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x327E810 Offset: 0x327E810 VA: 0x327E810
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x327E818 Offset: 0x327E818 VA: 0x327E818
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x327E820 Offset: 0x327E820 VA: 0x327E820
	public void <>iFixBaseProxy_OnShowContent(bool P0) { }

	// RVA: 0x327E828 Offset: 0x327E828 VA: 0x327E828
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x327E830 Offset: 0x327E830 VA: 0x327E830
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x327E838 Offset: 0x327E838 VA: 0x327E838
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x327E840 Offset: 0x327E840 VA: 0x327E840
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20798
{

	// Fields
	public static readonly UIGachaTokenContent.<>c <>9; // 0x0
	public static Predicate<uint> <>9__48_0; // 0x8

	// Methods

	// RVA: 0x327E848 Offset: 0x327E848 VA: 0x327E848
	private static void .cctor() { }

	// RVA: 0x327E8AC Offset: 0x327E8AC VA: 0x327E8AC
	public void .ctor() { }

	// RVA: 0x327E8B4 Offset: 0x327E8B4 VA: 0x327E8B4
	internal bool <RefreshExtraRewardList>b__48_0(uint day) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEDestroyAnimation>d__65 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20799
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaTokenContent <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x327D6CC Offset: 0x327D6CC VA: 0x327D6CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x327E8C0 Offset: 0x327E8C0 VA: 0x327E8C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x327E8C4 Offset: 0x327E8C4 VA: 0x327E8C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x327E944 Offset: 0x327E944 VA: 0x327E944 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x327E94C Offset: 0x327E94C VA: 0x327E94C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x327E98C Offset: 0x327E98C VA: 0x327E98C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayTokenUpVFX>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20800
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaTokenContent <>4__this; // 0x20
	public Vector3 vfxPos; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x327BEB8 Offset: 0x327BEB8 VA: 0x327BEB8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x327E994 Offset: 0x327E994 VA: 0x327E994 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x327E998 Offset: 0x327E998 VA: 0x327E998 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x327EAFC Offset: 0x327EAFC VA: 0x327EAFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x327EB04 Offset: 0x327EB04 VA: 0x327EB04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x327EB44 Offset: 0x327EB44 VA: 0x327EB44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

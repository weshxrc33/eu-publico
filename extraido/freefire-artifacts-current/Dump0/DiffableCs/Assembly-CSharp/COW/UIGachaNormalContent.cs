// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNormalContent : UIGachaContentBase // TypeDefIndex: 20734
{

	// Fields
	private UIGachaNormalContentView m_View; // 0x138
	private Vector3 m_ExtraAwardTitleInitialPosition; // 0x140
	private List<UIGachaExtraListItemController> m_ExtraList; // 0x150
	private List<UIGachaADItemController> m_AdList; // 0x158
	private UIGachaPreviewController m_RewardPoolCtrl; // 0x160
	private bool m_IsOpenRewardPool; // 0x168
	private GameObject m_DrawAnimation; // 0x170
	private ClientChestType m_ClientChestType; // 0x178
	private GachaInfo m_GachaInfo; // 0x180

	// Methods

	// RVA: 0x32027AC Offset: 0x32027AC VA: 0x32027AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3202858 Offset: 0x3202858 VA: 0x3202858 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3202E84 Offset: 0x3202E84 VA: 0x3202E84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3203034 Offset: 0x3203034 VA: 0x3203034 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x32030A4 Offset: 0x32030A4 VA: 0x32030A4 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x32031A8 Offset: 0x32031A8 VA: 0x32031A8 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x3203524 Offset: 0x3203524 VA: 0x3203524
	private void OnClickLotteryMachineEvt() { }

	// RVA: 0x32035B0 Offset: 0x32035B0 VA: 0x32035B0
	private void OnClickLotteryMachine() { }

	// RVA: 0x32039A0 Offset: 0x32039A0 VA: 0x32039A0 Slot: 84
	public override void CloseRewardPool() { }

	// RVA: 0x3203838 Offset: 0x3203838 VA: 0x3203838
	private void OnRewardPoolOpen() { }

	// RVA: 0x3203AA4 Offset: 0x3203AA4 VA: 0x3203AA4
	private void OnRewardPoolClose(uint gachaId) { }

	// RVA: 0x3203B60 Offset: 0x3203B60 VA: 0x3203B60 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x3203C30 Offset: 0x3203C30 VA: 0x3203C30 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x3204D30 Offset: 0x3204D30 VA: 0x3204D30
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x3204E28 Offset: 0x3204E28 VA: 0x3204E28 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x3204E90 Offset: 0x3204E90 VA: 0x3204E90 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x32049C8 Offset: 0x32049C8 VA: 0x32049C8
	private void RefreshPrimeShowState() { }

	// RVA: 0x3204EF8 Offset: 0x3204EF8 VA: 0x3204EF8 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x3205160 Offset: 0x3205160 VA: 0x3205160 Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x3202E08 Offset: 0x3202E08 VA: 0x3202E08
	private void SetextraAwardActive(bool enable) { }

	// RVA: 0x320560C Offset: 0x320560C VA: 0x320560C
	private void CheckLuckyPointReset(bool showResetTips) { }

	// RVA: 0x3205768 Offset: 0x3205768 VA: 0x3205768
	private void OnWeaponCgUIShow(UiWeaponcgShowContext ctx) { }

	// RVA: 0x32057E8 Offset: 0x32057E8 VA: 0x32057E8
	private void OnWeaponCgUIHide(UiWeaponcgHideContext ctx) { }

	// RVA: 0x3205854 Offset: 0x3205854 VA: 0x3205854
	private void OnLuckyPointClick() { }

	// RVA: 0x320441C Offset: 0x320441C VA: 0x320441C
	public void RefreshExtraRewardList(uint chestID) { }

	// RVA: 0x320320C Offset: 0x320320C VA: 0x320320C
	private void RefreshEnergyPoint(bool needAnim = false) { }

	// RVA: 0x32059E0 Offset: 0x32059E0 VA: 0x32059E0
	private void ShowExtraPreviewWnd(UiGachaOpenextrapreviewwndContext ctx) { }

	[IDTag(0)]
	// RVA: 0x3205B9C Offset: 0x3205B9C VA: 0x3205B9C Slot: 68
	public override void OnShowContent() { }

	[IDTag(1)]
	// RVA: 0x3205C00 Offset: 0x3205C00 VA: 0x3205C00 Slot: 69
	public override void OnShowContent(bool needSkipAnim) { }

	// RVA: 0x3203D08 Offset: 0x3203D08 VA: 0x3203D08
	private void RefreshCountDownLabel() { }

	// RVA: 0x3203F6C Offset: 0x3203F6C VA: 0x3203F6C
	public void RefreshCDNView() { }

	// RVA: 0x3205C70 Offset: 0x3205C70 VA: 0x3205C70
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3204FE8 Offset: 0x3204FE8 VA: 0x3204FE8
	public void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x3206124 Offset: 0x3206124 VA: 0x3206124
	private UICommonRewardWndController.WndStyleEnum GetRewardStyle(GachaResultInfo resultInfo, UIModelGacha.GachaDrawType darwType) { }

	// RVA: 0x3205280 Offset: 0x3205280 VA: 0x3205280
	private void BeginPlayDrawAnim(bool isRepurchase) { }

	// RVA: 0x3206704 Offset: 0x3206704 VA: 0x3206704
	private void ShowResult(bool showAnime) { }

	// RVA: 0x3206228 Offset: 0x3206228 VA: 0x3206228
	private void PlayDropBoxAnim() { }

	// RVA: 0x3205E38 Offset: 0x3205E38 VA: 0x3205E38
	private void EndPlayDrawAnim() { }

	// RVA: 0x3205D04 Offset: 0x3205D04 VA: 0x3205D04
	private void TryStopAnimation(string evt) { }

	// RVA: 0x3202F2C Offset: 0x3202F2C VA: 0x3202F2C
	public void ClearCache() { }

	[IteratorStateMachine]
	// RVA: 0x32067A0 Offset: 0x32067A0 VA: 0x32067A0
	private IEnumerator IEDestroyAnimation() { }

	// RVA: 0x320687C Offset: 0x320687C VA: 0x320687C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3206908 Offset: 0x3206908 VA: 0x3206908
	private void <RefreshCountDownLabel>b__38_0() { }

	// RVA: 0x32069C8 Offset: 0x32069C8 VA: 0x32069C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32069D0 Offset: 0x32069D0 VA: 0x32069D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32069D8 Offset: 0x32069D8 VA: 0x32069D8
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x32069E0 Offset: 0x32069E0 VA: 0x32069E0
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x32069E8 Offset: 0x32069E8 VA: 0x32069E8
	public void <>iFixBaseProxy_CloseRewardPool() { }

	// RVA: 0x32069F0 Offset: 0x32069F0 VA: 0x32069F0
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x32069F8 Offset: 0x32069F8 VA: 0x32069F8
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x3206A00 Offset: 0x3206A00 VA: 0x3206A00
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x3206A08 Offset: 0x3206A08 VA: 0x3206A08
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x3206A10 Offset: 0x3206A10 VA: 0x3206A10
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x3206A18 Offset: 0x3206A18 VA: 0x3206A18
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x3206A20 Offset: 0x3206A20 VA: 0x3206A20
	public void <>iFixBaseProxy_OnShowContent(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20732
{

	// Fields
	public static readonly UIGachaNormalContent.<>c <>9; // 0x0
	public static Predicate<uint> <>9__33_0; // 0x8

	// Methods

	// RVA: 0x3206A28 Offset: 0x3206A28 VA: 0x3206A28
	private static void .cctor() { }

	// RVA: 0x3206A8C Offset: 0x3206A8C VA: 0x3206A8C
	public void .ctor() { }

	// RVA: 0x3206A94 Offset: 0x3206A94 VA: 0x3206A94
	internal bool <RefreshExtraRewardList>b__33_0(uint day) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEDestroyAnimation>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20733
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNormalContent <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3206850 Offset: 0x3206850 VA: 0x3206850
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3206AA0 Offset: 0x3206AA0 VA: 0x3206AA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3206AA4 Offset: 0x3206AA4 VA: 0x3206AA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3206B24 Offset: 0x3206B24 VA: 0x3206B24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3206B2C Offset: 0x3206B2C VA: 0x3206B2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3206B6C Offset: 0x3206B6C VA: 0x3206B6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

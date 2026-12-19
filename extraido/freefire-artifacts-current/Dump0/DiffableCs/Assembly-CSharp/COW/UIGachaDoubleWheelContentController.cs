// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaDoubleWheelContentController : UIGachaContentBase // TypeDefIndex: 20600
{

	// Fields
	private UIGachaDoubleWheelContentView m_View; // 0x138
	private GachaInfo m_GachaInfo; // 0x140
	private ClientChestType m_ClientChestType; // 0x148
	private List<UICollectionVehicleSkinScoreItemController> m_VeicleSkinScoreList; // 0x150
	private UIFrontEndPreviewWeaponPropertyPanelBaseController m_weaponPropertyCtrl; // 0x158
	private List<GachaShowItem> m_GrandPrizeList; // 0x160
	private List<GachaShowItem> m_CommonRewardList; // 0x168
	private List<Transform> m_SingularGrandPrizeTransList; // 0x170
	private List<Transform> m_PluralGrandPrizeTransList; // 0x178
	private List<Transform> m_CommonRewardTransList; // 0x180
	private List<UIGachaDoubleWheelGrandPrizeItemController> m_GrandPrizeItemList; // 0x188
	private List<UIGachaDoubleWheelCommonRewardItemController> m_CommonRewardItemList; // 0x190
	private float m_InitialInterval; // 0x198
	private float m_InitialInterval2; // 0x19C
	private float m_FinalInterval; // 0x1A0
	private float m_FinalInterval2; // 0x1A4
	private float m_Duration; // 0x1A8
	private float m_Duration2; // 0x1AC
	private bool m_IsFlashing; // 0x1B0
	private bool m_IsFlashing3; // 0x1B1
	private bool m_IsFlashing4; // 0x1B2
	private float m_CurrentInterval; // 0x1B4
	private float m_ElapsedTime; // 0x1B8
	private uint m_CarouselDelayCall; // 0x1BC
	private uint m_CurrentShowModel; // 0x1C0
	private int m_CarouselIndex; // 0x1C4
	private Coroutine m_FlashingCoroutine; // 0x1C8
	private UIFrontEndPreviewCollectionOnTrialController m_TrialBtnCtrl; // 0x1D0

	// Methods

	// RVA: 0x31533FC Offset: 0x31533FC VA: 0x31533FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x31534A8 Offset: 0x31534A8 VA: 0x31534A8 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x3153518 Offset: 0x3153518 VA: 0x3153518 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x3153580 Offset: 0x3153580 VA: 0x3153580 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3153878 Offset: 0x3153878 VA: 0x3153878
	private void InitGrandPrizeTransList() { }

	// RVA: 0x315408C Offset: 0x315408C VA: 0x315408C
	private void InitCommonRewardTransList() { }

	// RVA: 0x3154720 Offset: 0x3154720 VA: 0x3154720 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x3154840 Offset: 0x3154840 VA: 0x3154840
	private void ShowRefundRuleTips() { }

	[IteratorStateMachine]
	// RVA: 0x3154B44 Offset: 0x3154B44 VA: 0x3154B44
	private IEnumerator CoShowRefundRuleTips() { }

	// RVA: 0x31547E0 Offset: 0x31547E0 VA: 0x31547E0
	private void TryShowNewBieGuide() { }

	// RVA: 0x3154C20 Offset: 0x3154C20 VA: 0x3154C20
	private void ShowNewBieGuideFirstStep() { }

	// RVA: 0x3154F58 Offset: 0x3154F58 VA: 0x3154F58
	private void ShowNewBieGuideSecondStep() { }

	// RVA: 0x3155290 Offset: 0x3155290 VA: 0x3155290
	private void ShowNewBieGuideThirdStep() { }

	// RVA: 0x31554F0 Offset: 0x31554F0 VA: 0x31554F0
	private void ShowCollectionTrailGuide() { }

	// RVA: 0x3155608 Offset: 0x3155608 VA: 0x3155608 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3155694 Offset: 0x3155694 VA: 0x3155694 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x3155798 Offset: 0x3155798 VA: 0x3155798 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x315737C Offset: 0x315737C VA: 0x315737C
	private void CheckShowPrimeAccess() { }

	// RVA: 0x3157474 Offset: 0x3157474 VA: 0x3157474 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x31574DC Offset: 0x31574DC VA: 0x31574DC Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x3156F34 Offset: 0x3156F34 VA: 0x3156F34
	private void RefreshPrimeShowState() { }

	// RVA: 0x31572D0 Offset: 0x31572D0 VA: 0x31572D0
	private void ClearCache() { }

	// RVA: 0x3157544 Offset: 0x3157544 VA: 0x3157544 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31575B0 Offset: 0x31575B0 VA: 0x31575B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31548EC Offset: 0x31548EC VA: 0x31548EC
	private void CarouselShowPreview() { }

	// RVA: 0x31583B0 Offset: 0x31583B0 VA: 0x31583B0
	private void ContinueShowPreview() { }

	// RVA: 0x3158104 Offset: 0x3158104 VA: 0x3158104
	private void ShowPreview(bool needSkipAnim = false) { }

	// RVA: 0x3158524 Offset: 0x3158524 VA: 0x3158524
	private void RefreshTrialBtn(uint itemId = 0) { }

	// RVA: 0x31558CC Offset: 0x31558CC VA: 0x31558CC
	private void CancelCarousel() { }

	// RVA: 0x315761C Offset: 0x315761C VA: 0x315761C
	private void RefreshShowWeaponOrVehicle(uint modelID) { }

	// RVA: 0x31588BC Offset: 0x31588BC VA: 0x31588BC
	private void InitWeaponScoreItem() { }

	// RVA: 0x315598C Offset: 0x315598C VA: 0x315598C
	private void ResetAnim() { }

	// RVA: 0x3155AEC Offset: 0x3155AEC VA: 0x3155AEC
	private void RefreshBG() { }

	// RVA: 0x3155CB8 Offset: 0x3155CB8 VA: 0x3155CB8
	private void SetKeyCDN() { }

	// RVA: 0x3155E6C Offset: 0x3155E6C VA: 0x3155E6C
	private void RefreshKey() { }

	// RVA: 0x315608C Offset: 0x315608C VA: 0x315608C
	private void RefreshLoopVFX() { }

	// RVA: 0x31561A0 Offset: 0x31561A0 VA: 0x31561A0
	private void RefreshRuleTips() { }

	// RVA: 0x3156398 Offset: 0x3156398 VA: 0x3156398
	private void RefreshGuaranteedTips(bool needAnim = false) { }

	// RVA: 0x3156490 Offset: 0x3156490 VA: 0x3156490
	private void RefreshFinishedTips() { }

	// RVA: 0x3156538 Offset: 0x3156538 VA: 0x3156538
	private void RefreshRewardPool() { }

	// RVA: 0x3158A20 Offset: 0x3158A20 VA: 0x3158A20
	private void RefreshGrandPrizes(List<GachaShowItem> dataList, List<UIGachaDoubleWheelGrandPrizeItemController> ctrlList, List<Transform> transList) { }

	// RVA: 0x3158ECC Offset: 0x3158ECC VA: 0x3158ECC
	private void RefreshCommonRewards(List<GachaShowItem> dataList, List<UIGachaDoubleWheelCommonRewardItemController> ctrlList, List<Transform> transList) { }

	// RVA: 0x3159658 Offset: 0x3159658 VA: 0x3159658 Slot: 72
	public override void OnPurchaseResult(bool isSuccess, bool isRepurchase) { }

	// RVA: 0x3159DA4 Offset: 0x3159DA4 VA: 0x3159DA4
	private void ShowBuyBtn() { }

	// RVA: 0x3159E18 Offset: 0x3159E18 VA: 0x3159E18
	private void HideBuyBtn() { }

	// RVA: 0x3159C40 Offset: 0x3159C40 VA: 0x3159C40
	private void ShowDrawResult() { }

	// RVA: 0x3159E8C Offset: 0x3159E8C VA: 0x3159E8C Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x31597A4 Offset: 0x31597A4 VA: 0x31597A4
	private void StartFlashing() { }

	[IteratorStateMachine]
	// RVA: 0x315A260 Offset: 0x315A260 VA: 0x315A260
	private IEnumerator FlashingRoutine() { }

	// RVA: 0x315A080 Offset: 0x315A080 VA: 0x315A080
	private void UnHighlightAll() { }

	// RVA: 0x3155A6C Offset: 0x3155A6C VA: 0x3155A6C
	private void ResetKeyHighlight() { }

	// RVA: 0x315A33C Offset: 0x315A33C VA: 0x315A33C
	private void HighlightKey1(bool keep = false) { }

	// RVA: 0x315A54C Offset: 0x315A54C VA: 0x315A54C
	private void HighlightKey2(bool keep = false) { }

	// RVA: 0x315A790 Offset: 0x315A790 VA: 0x315A790
	private void SetFinished(int index) { }

	// RVA: 0x315A888 Offset: 0x315A888 VA: 0x315A888
	private bool IsAllCommonRewardFinished() { }

	// RVA: 0x315A96C Offset: 0x315A96C VA: 0x315A96C
	private void HighlightRemainRewards() { }

	// RVA: 0x315ACE4 Offset: 0x315ACE4 VA: 0x315ACE4
	private void HighlightItem(int index, bool final = false, bool keep = false) { }

	// RVA: 0x315AF48 Offset: 0x315AF48 VA: 0x315AF48
	private void StartFlashing2() { }

	[IteratorStateMachine]
	// RVA: 0x315AFE0 Offset: 0x315AFE0 VA: 0x315AFE0
	private IEnumerator FlashingRoutine2() { }

	// RVA: 0x315B0BC Offset: 0x315B0BC VA: 0x315B0BC
	private void UnHighlightAll2() { }

	// RVA: 0x315B328 Offset: 0x315B328 VA: 0x315B328
	private void HighlightItem2(int index, bool final = false) { }

	[IteratorStateMachine]
	// RVA: 0x315B59C Offset: 0x315B59C VA: 0x315B59C
	private IEnumerator PlayPrizeSelectedSound() { }

	// RVA: 0x315992C Offset: 0x315992C VA: 0x315992C
	private void StartFlashing4() { }

	[IteratorStateMachine]
	// RVA: 0x315B668 Offset: 0x315B668 VA: 0x315B668
	private IEnumerator FlashingRoutine4() { }

	// RVA: 0x3159AB8 Offset: 0x3159AB8 VA: 0x3159AB8
	private void StartFlashing3() { }

	[IteratorStateMachine]
	// RVA: 0x315B744 Offset: 0x315B744 VA: 0x315B744
	private IEnumerator FlashingRoutine3() { }

	// RVA: 0x315A1F0 Offset: 0x315A1F0 VA: 0x315A1F0
	private void PlayGrandPrizeDrawAnim() { }

	[IteratorStateMachine]
	// RVA: 0x315B820 Offset: 0x315B820 VA: 0x315B820
	private IEnumerator PlayUnlockAnim() { }

	// RVA: 0x315B8FC Offset: 0x315B8FC VA: 0x315B8FC
	private void ClearAllCommonRewards() { }

	// RVA: 0x315BE64 Offset: 0x315BE64 VA: 0x315BE64 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x3156A2C Offset: 0x3156A2C VA: 0x3156A2C
	private void RefreshCDN() { }

	// RVA: 0x3156C38 Offset: 0x3156C38 VA: 0x3156C38
	private void RefreshProbabilityTipsLabel() { }

	// RVA: 0x3156CB8 Offset: 0x3156CB8 VA: 0x3156CB8
	private void RefreshCountDownLabel() { }

	// RVA: 0x315BF50 Offset: 0x315BF50 VA: 0x315BF50
	private void OnKeyButtonClick() { }

	// RVA: 0x315C17C Offset: 0x315C17C VA: 0x315C17C
	private void OnPriceNoticeBtnClick() { }

	// RVA: 0x315C308 Offset: 0x315C308 VA: 0x315C308
	private void OnPropertyBtnClick() { }

	// RVA: 0x315C45C Offset: 0x315C45C VA: 0x315C45C
	private void OnRareProbabilityClick() { }

	// RVA: 0x315C4B8 Offset: 0x315C4B8 VA: 0x315C4B8
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x315C548 Offset: 0x315C548 VA: 0x315C548
	private void ShowRareProbabilityTips(object[] param) { }

	// RVA: 0x315C5AC Offset: 0x315C5AC VA: 0x315C5AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x315C808 Offset: 0x315C808 VA: 0x315C808
	private void <ShowNewBieGuideThirdStep>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x315C878 Offset: 0x315C878 VA: 0x315C878
	private void <CarouselShowPreview>b__52_0() { }

	[CompilerGenerated]
	// RVA: 0x315C880 Offset: 0x315C880 VA: 0x315C880
	private void <RefreshBG>b__60_0() { }

	[CompilerGenerated]
	// RVA: 0x315C8B8 Offset: 0x315C8B8 VA: 0x315C8B8
	private void <RefreshCDN>b__98_0() { }

	[CompilerGenerated]
	// RVA: 0x315C960 Offset: 0x315C960 VA: 0x315C960
	private void <RefreshCountDownLabel>b__100_0() { }

	// RVA: 0x315CA20 Offset: 0x315CA20 VA: 0x315CA20
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x315CA28 Offset: 0x315CA28 VA: 0x315CA28
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x315CA30 Offset: 0x315CA30 VA: 0x315CA30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x315CA38 Offset: 0x315CA38 VA: 0x315CA38
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x315CA40 Offset: 0x315CA40 VA: 0x315CA40
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x315CA48 Offset: 0x315CA48 VA: 0x315CA48
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x315CA50 Offset: 0x315CA50 VA: 0x315CA50
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x315CA58 Offset: 0x315CA58 VA: 0x315CA58
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x315CA60 Offset: 0x315CA60 VA: 0x315CA60
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x315CA68 Offset: 0x315CA68 VA: 0x315CA68
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0, bool P1) { }

	// RVA: 0x315CA70 Offset: 0x315CA70 VA: 0x315CA70
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x315CA78 Offset: 0x315CA78 VA: 0x315CA78
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20588
{

	// Fields
	public static readonly UIGachaDoubleWheelContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__38_0; // 0x8
	public static EventDelegate.Callback <>9__39_0; // 0x10
	public static Comparison<GachaShowItem> <>9__67_0; // 0x18

	// Methods

	// RVA: 0x315CA80 Offset: 0x315CA80 VA: 0x315CA80
	private static void .cctor() { }

	// RVA: 0x315CAE4 Offset: 0x315CAE4 VA: 0x315CAE4
	public void .ctor() { }

	// RVA: 0x315CAEC Offset: 0x315CAEC VA: 0x315CAEC
	internal void <ShowNewBieGuideFirstStep>b__38_0() { }

	// RVA: 0x315CB48 Offset: 0x315CB48 VA: 0x315CB48
	internal void <ShowNewBieGuideSecondStep>b__39_0() { }

	// RVA: 0x315CBA4 Offset: 0x315CBA4 VA: 0x315CBA4
	internal int <RefreshRewardPool>b__67_0(GachaShowItem x, GachaShowItem y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 20589
{

	// Fields
	public GachaDoubleWheelInfo dwInfo; // 0x10

	// Methods

	// RVA: 0x315CBD0 Offset: 0x315CBD0 VA: 0x315CBD0
	public void .ctor() { }

	// RVA: 0x315CBD8 Offset: 0x315CBD8 VA: 0x315CBD8
	internal bool <FlashingRoutine>b__0(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 20590
{

	// Fields
	public GachaDoubleWheelInfo dwInfo; // 0x10

	// Methods

	// RVA: 0x315CC08 Offset: 0x315CC08 VA: 0x315CC08
	public void .ctor() { }

	// RVA: 0x315CC10 Offset: 0x315CC10 VA: 0x315CC10
	internal bool <FlashingRoutine2>b__0(GachaShowItem x) { }

	// RVA: 0x315CC40 Offset: 0x315CC40 VA: 0x315CC40
	internal bool <FlashingRoutine2>b__1(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 20591
{

	// Fields
	public GachaResultInfo result; // 0x10
	public int j; // 0x18
	public Predicate<GachaShowItem> <>9__0; // 0x20

	// Methods

	// RVA: 0x315CC70 Offset: 0x315CC70 VA: 0x315CC70
	public void .ctor() { }

	// RVA: 0x315CC78 Offset: 0x315CC78 VA: 0x315CC78
	internal bool <FlashingRoutine3>b__0(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 20592
{

	// Fields
	public GachaShowItem showItem; // 0x10

	// Methods

	// RVA: 0x315BE5C Offset: 0x315BE5C VA: 0x315BE5C
	public void .ctor() { }

	// RVA: 0x315CCF8 Offset: 0x315CCF8 VA: 0x315CCF8
	internal bool <ClearAllCommonRewards>b__0(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowRefundRuleTips>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20593
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3154BF4 Offset: 0x3154BF4 VA: 0x3154BF4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315CD28 Offset: 0x315CD28 VA: 0x315CD28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315CD2C Offset: 0x315CD2C VA: 0x315CD2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315CE30 Offset: 0x315CE30 VA: 0x315CE30 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315CE38 Offset: 0x315CE38 VA: 0x315CE38 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315CE78 Offset: 0x315CE78 VA: 0x315CE78 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FlashingRoutine2>d__86 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20594
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelContentController <>4__this; // 0x20
	private UIGachaDoubleWheelContentController.<>c__DisplayClass86_0 <>8__1; // 0x28
	private List<float> <intervalList>5__2; // 0x30
	private List<int> <randomList>5__3; // 0x38
	private int <i>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x315B090 Offset: 0x315B090 VA: 0x315B090
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315CE80 Offset: 0x315CE80 VA: 0x315CE80 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315CE84 Offset: 0x315CE84 VA: 0x315CE84 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315D704 Offset: 0x315D704 VA: 0x315D704 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315D70C Offset: 0x315D70C VA: 0x315D70C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315D74C Offset: 0x315D74C VA: 0x315D74C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FlashingRoutine3>d__93 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20595
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelContentController <>4__this; // 0x20
	private UIGachaDoubleWheelContentController.<>c__DisplayClass93_0 <>8__1; // 0x28
	private GachaDoubleWheelInfo <dwInfo>5__2; // 0x30
	private List<float> <intervalList>5__3; // 0x38
	private bool <first>5__4; // 0x40
	private int <i>5__5; // 0x44
	private int <index>5__6; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x315B7F4 Offset: 0x315B7F4 VA: 0x315B7F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315D754 Offset: 0x315D754 VA: 0x315D754 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315D758 Offset: 0x315D758 VA: 0x315D758 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315DEB4 Offset: 0x315DEB4 VA: 0x315DEB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315DEBC Offset: 0x315DEBC VA: 0x315DEBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315DEFC Offset: 0x315DEFC VA: 0x315DEFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FlashingRoutine4>d__91 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20596
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelContentController <>4__this; // 0x20
	private int <lastIndex>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x315B718 Offset: 0x315B718 VA: 0x315B718
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315DF04 Offset: 0x315DF04 VA: 0x315DF04 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315DF08 Offset: 0x315DF08 VA: 0x315DF08 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315E340 Offset: 0x315E340 VA: 0x315E340 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315E348 Offset: 0x315E348 VA: 0x315E348 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315E388 Offset: 0x315E388 VA: 0x315E388 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FlashingRoutine>d__76 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20597
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelContentController <>4__this; // 0x20
	private UIGachaDoubleWheelContentController.<>c__DisplayClass76_0 <>8__1; // 0x28
	private int <lastIndex>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x315A310 Offset: 0x315A310 VA: 0x315A310
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315E390 Offset: 0x315E390 VA: 0x315E390 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315E394 Offset: 0x315E394 VA: 0x315E394 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315E830 Offset: 0x315E830 VA: 0x315E830 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315E838 Offset: 0x315E838 VA: 0x315E838 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315E878 Offset: 0x315E878 VA: 0x315E878 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayPrizeSelectedSound>d__89 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20598
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x315B63C Offset: 0x315B63C VA: 0x315B63C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315E880 Offset: 0x315E880 VA: 0x315E880 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315E884 Offset: 0x315E884 VA: 0x315E884 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315E9C0 Offset: 0x315E9C0 VA: 0x315E9C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315E9C8 Offset: 0x315E9C8 VA: 0x315E9C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315EA08 Offset: 0x315EA08 VA: 0x315EA08 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayUnlockAnim>d__95 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20599
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x315B8D0 Offset: 0x315B8D0 VA: 0x315B8D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x315EA10 Offset: 0x315EA10 VA: 0x315EA10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x315EA14 Offset: 0x315EA14 VA: 0x315EA14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x315ECF8 Offset: 0x315ECF8 VA: 0x315ECF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x315ED00 Offset: 0x315ED00 VA: 0x315ED00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x315ED40 Offset: 0x315ED40 VA: 0x315ED40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

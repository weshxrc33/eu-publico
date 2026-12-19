// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetLuckyDrawWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 19198
{

	// Fields
	private UISparkPetLuckyDrawWndView m_View; // 0xF0
	private UIModelSparkPet m_ModelSparkPet; // 0xF8
	private List<SparkGachaPoolRewardInfo> m_RewardList; // 0x100
	private Coroutine m_DrawAnimationCoroutine; // 0x108
	private bool m_IsDrawAnimating; // 0x110
	private bool m_DrawResultReceived; // 0x111
	private bool m_DrawResultSuccess; // 0x112
	private bool m_IsMockDraw; // 0x113
	private SparkGachaPoolRewardInfo m_DrawReward; // 0x118
	private ExchangeChangeData m_DrawRewards; // 0x120
	private const int LUCKY_DRAW_POPUP_MIN_DEPTH = 70;

	// Methods

	// RVA: 0x2A985BC Offset: 0x2A985BC VA: 0x2A985BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A98670 Offset: 0x2A98670 VA: 0x2A98670 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x2A986D0 Offset: 0x2A986D0 VA: 0x2A986D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A98E98 Offset: 0x2A98E98 VA: 0x2A98E98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A9908C Offset: 0x2A9908C VA: 0x2A9908C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A98BA4 Offset: 0x2A98BA4 VA: 0x2A98BA4
	private void RefreshView(bool resetScroll = false) { }

	// RVA: 0x2A9922C Offset: 0x2A9922C VA: 0x2A9922C
	private void RefreshNonListView(bool refreshDrawButtonState) { }

	// RVA: 0x2A99800 Offset: 0x2A99800 VA: 0x2A99800
	private void RefreshDrawButtonState(SparkGachaPoolInfo poolInfo) { }

	// RVA: 0x2A99918 Offset: 0x2A99918 VA: 0x2A99918
	private void OnDrawBtnClick() { }

	// RVA: 0x2A99C90 Offset: 0x2A99C90 VA: 0x2A99C90
	private void OnDrawBtnDisableClick() { }

	// RVA: 0x2A99A5C Offset: 0x2A99A5C VA: 0x2A99A5C
	private void StartDrawAnimation(bool isMock) { }

	// RVA: 0x2A9A188 Offset: 0x2A9A188 VA: 0x2A9A188 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A9A440 Offset: 0x2A9A440 VA: 0x2A9A440 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A9A4CC Offset: 0x2A9A4CC VA: 0x2A9A4CC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2A9A5AC Offset: 0x2A9A5AC VA: 0x2A9A5AC Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2A99D8C Offset: 0x2A99D8C VA: 0x2A99D8C
	private void HideAllRewardHighlights() { }

	[IteratorStateMachine]
	// RVA: 0x2A9A0D8 Offset: 0x2A9A0D8 VA: 0x2A9A0D8
	private IEnumerator PlayDrawAnimation() { }

	// RVA: 0x2A9A648 Offset: 0x2A9A648 VA: 0x2A9A648
	private bool ScrollToRewardItem(SparkGachaPoolRewardInfo reward, float maxDuration, Action onFinished) { }

	// RVA: 0x2A9A9D4 Offset: 0x2A9A9D4 VA: 0x2A9A9D4
	private UISparkPetLuckDrawItemController GetRewardItemController(SparkGachaPoolRewardInfo reward) { }

	// RVA: 0x2A9A748 Offset: 0x2A9A748 VA: 0x2A9A748
	private int GetRewardIndex(SparkGachaPoolRewardInfo reward) { }

	// RVA: 0x2A9AAB0 Offset: 0x2A9AAB0 VA: 0x2A9AAB0
	private void SyncRewardListDataFromModel() { }

	// RVA: 0x2A9AD38 Offset: 0x2A9AD38 VA: 0x2A9AD38
	private void ShowCommonRewardWnd(SparkGachaPoolRewardInfo reward, ExchangeChangeData rewards) { }

	// RVA: 0x2A9AF44 Offset: 0x2A9AF44 VA: 0x2A9AF44
	private List<CommonRewardItemInfo> BuildRewardInfoList(SparkGachaPoolRewardInfo reward, ExchangeChangeData rewards) { }

	// RVA: 0x2A9B3C4 Offset: 0x2A9B3C4 VA: 0x2A9B3C4
	private void RefreshDrawRewardObtained(SparkGachaPoolRewardInfo reward) { }

	// RVA: 0x2A99EE8 Offset: 0x2A99EE8 VA: 0x2A99EE8
	private void SetDrawButtonBusy(bool isBusy) { }

	// RVA: 0x2A99158 Offset: 0x2A99158 VA: 0x2A99158
	private void ClearDrawEffects() { }

	// RVA: 0x2A99778 Offset: 0x2A99778 VA: 0x2A99778
	private SparkGachaPoolInfo GetSparkGachaPoolInfo() { }

	// RVA: 0x2A9B56C Offset: 0x2A9B56C VA: 0x2A9B56C
	private SparkPetDisplaySettings GetDisplaySettings() { }

	// RVA: 0x2A9B5D4 Offset: 0x2A9B5D4 VA: 0x2A9B5D4
	private float GetLuckyDrawWinningVfxDuration() { }

	// RVA: 0x2A9B710 Offset: 0x2A9B710 VA: 0x2A9B710
	private float GetLuckyDrawHighlightVfxDuration() { }

	// RVA: 0x2A9A898 Offset: 0x2A9A898 VA: 0x2A9A898
	private float GetLuckyDrawPrizeScrollSpringStrength() { }

	// RVA: 0x2A9B850 Offset: 0x2A9B850 VA: 0x2A9B850
	private float GetLuckyDrawPrizeScrollMaxDuration() { }

	// RVA: 0x2A9B990 Offset: 0x2A9B990 VA: 0x2A9B990
	private void ShowDrawFailedTips() { }

	// RVA: 0x2A99FDC Offset: 0x2A99FDC VA: 0x2A99FDC
	private void MockDrawAnimationResult() { }

	// RVA: 0x2A99004 Offset: 0x2A99004 VA: 0x2A99004
	private void StopDrawAnimationCoroutine() { }

	// RVA: 0x2A9BA78 Offset: 0x2A9BA78 VA: 0x2A9BA78
	public void .ctor() { }

	// RVA: 0x2A9BB04 Offset: 0x2A9BB04 VA: 0x2A9BB04
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x2A9BB0C Offset: 0x2A9BB0C VA: 0x2A9BB0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A9BB14 Offset: 0x2A9BB14 VA: 0x2A9BB14
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2A9BB1C Offset: 0x2A9BB1C VA: 0x2A9BB1C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19194
{

	// Fields
	public static readonly UISparkPetLuckyDrawWndController.<>c <>9; // 0x0
	public static Comparison<SparkGachaPoolRewardInfo> <>9__16_0; // 0x8
	public static Comparison<SparkGachaPoolRewardInfo> <>9__31_0; // 0x10

	// Methods

	// RVA: 0x2A9BB24 Offset: 0x2A9BB24 VA: 0x2A9BB24
	private static void .cctor() { }

	// RVA: 0x2A9BB88 Offset: 0x2A9BB88 VA: 0x2A9BB88
	public void .ctor() { }

	// RVA: 0x2A9BB90 Offset: 0x2A9BB90 VA: 0x2A9BB90
	internal int <RefreshView>b__16_0(SparkGachaPoolRewardInfo x, SparkGachaPoolRewardInfo y) { }

	// RVA: 0x2A9BBC4 Offset: 0x2A9BBC4 VA: 0x2A9BBC4
	internal int <SyncRewardListDataFromModel>b__31_0(SparkGachaPoolRewardInfo x, SparkGachaPoolRewardInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 19195
{

	// Fields
	public bool scrollFinished; // 0x10

	// Methods

	// RVA: 0x2A9BBF8 Offset: 0x2A9BBF8 VA: 0x2A9BBF8
	public void .ctor() { }

	// RVA: 0x2A9BC00 Offset: 0x2A9BC00 VA: 0x2A9BC00
	internal void <PlayDrawAnimation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 19196
{

	// Fields
	public UISparkPetLuckyDrawWndController <>4__this; // 0x10
	public SparkGachaPoolRewardInfo reward; // 0x18

	// Methods

	// RVA: 0x2A9AF3C Offset: 0x2A9AF3C VA: 0x2A9AF3C
	public void .ctor() { }

	// RVA: 0x2A9BC0C Offset: 0x2A9BC0C VA: 0x2A9BC0C
	internal void <ShowCommonRewardWnd>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDrawAnimation>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19197
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISparkPetLuckyDrawWndController <>4__this; // 0x20
	private UISparkPetLuckyDrawWndController.<>c__DisplayClass27_0 <>8__1; // 0x28
	private float <scrollMaxDuration>5__2; // 0x30
	private float <scrollStartTime>5__3; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A9A61C Offset: 0x2A9A61C VA: 0x2A9A61C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A9BC2C Offset: 0x2A9BC2C VA: 0x2A9BC2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A9BC30 Offset: 0x2A9BC30 VA: 0x2A9BC30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A9C0E0 Offset: 0x2A9C0E0 VA: 0x2A9C0E0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A9C0E8 Offset: 0x2A9C0E8 VA: 0x2A9C0E8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A9C128 Offset: 0x2A9C128 VA: 0x2A9C128 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

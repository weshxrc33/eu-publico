// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSPeakLadderMatchResultController : UIPopupWindowController // TypeDefIndex: 17827
{

	// Fields
	private UIHudCSPeakLadderMatchResultView m_View; // 0xF0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeak; // 0xF8
	private const string ANIMATION_ENTER = "UIHudCSPeakLadderMatchResult_In";
	private const string ANIMATION_RANK_UP = "UIFX_CSPeak_RankUp";
	private const string ANIMATION_RANK_DOWN = "UIFX_CSPeak_RankDown";
	private const string ANIMATION_FIRST_REACH = "UIFX_CSPeak_RankUpFirstReach";
	private const float RANK_UPDATE_WAIT_TIME = 0.1;
	private JAOINJHFCPM m_MatchMode; // 0x100
	private bool m_IsWin; // 0x104
	private int m_PointsBefore; // 0x108
	private int m_PointsAfter; // 0x10C
	private int m_EnergyPointBefore; // 0x110
	private int m_EnergyPointAfter; // 0x114
	private int m_EnergyPointConsume; // 0x118
	private int m_EnergyPointDelta; // 0x11C
	private int m_MvpBonus; // 0x120
	private int m_DailyTaskPoints; // 0x124
	private bool m_IsEnergyFreeze; // 0x128
	private bool m_IsEnergyHide; // 0x129
	private bool m_IsEnergyFirstFreeze; // 0x12A
	private CSPeakTournamentData CurrentLevelData; // 0x130
	private CSPeakTournamentData OldLevelData; // 0x138
	private bool m_IsFirstReach; // 0x140
	private MatchIncome m_MatchIncome; // 0x148
	private MatchStats m_MatchStats; // 0x150
	private bool m_BehaviorBanDrop; // 0x158
	private bool m_CanCloseFlag; // 0x159
	private string m_WeaponPowerTipDesc; // 0x160
	private bool m_IsWinNoStar; // 0x168
	private UIHudCSPeakLadderMatchResultController.ERankChangeState m_RankChangeState; // 0x16C
	private int m_PointsDelta; // 0x170
	private const float ENERGY_CONSUME_ANIM_TIME = 0.5;
	protected VisualInstanceHolder m_CSPeakEnergyVFX; // 0x178
	protected VisualInstanceHolder m_CSPeakBurstVFX; // 0x180
	private int m_PenaltyPoints; // 0x188
	private int m_CompensationPoints; // 0x18C

	// Methods

	// RVA: 0x2466348 Offset: 0x2466348 VA: 0x2466348
	public static ResourceID GetResourceID() { }

	// RVA: 0x24663FC Offset: 0x24663FC VA: 0x24663FC
	public void SetResultData(MatchIncome incomeData, MatchStats statsData, JAOINJHFCPM matchMode = 6) { }

	// RVA: 0x246724C Offset: 0x246724C VA: 0x246724C
	public void ShowTestCSPeakUI(bool isWin = true, int rankBefore = 1300, int rankafter = 1316, int energyBefore = 500, int energyAfter = 520, int consumeEnergy = 8, bool isFirstReach = false, int mvpBonus = 0, int dailyTaskBonus = 0, int penaltyPoints = 0, int compensationPoints = 0) { }

	// RVA: 0x24673F0 Offset: 0x24673F0 VA: 0x24673F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2467B7C Offset: 0x2467B7C VA: 0x2467B7C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2467C7C Offset: 0x2467C7C VA: 0x2467C7C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2467D4C Offset: 0x2467D4C VA: 0x2467D4C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2467E88 Offset: 0x2467E88 VA: 0x2467E88
	private void OnWeaponPowerTitleTip() { }

	// RVA: 0x2467F68 Offset: 0x2467F68 VA: 0x2467F68
	private void OnOccupationUpdateTipClick() { }

	// RVA: 0x2468094 Offset: 0x2468094 VA: 0x2468094
	private void OnCSPeakEnergyTitleTipClick() { }

	// RVA: 0x2468308 Offset: 0x2468308 VA: 0x2468308
	private void OnCSPeakWinStatTipClick() { }

	// RVA: 0x2468458 Offset: 0x2468458 VA: 0x2468458
	private void SetOccupationUpdate() { }

	// RVA: 0x24686BC Offset: 0x24686BC VA: 0x24686BC
	private CSPeakTournamentData GetRankDataByPoints(int points) { }

	// RVA: 0x2468768 Offset: 0x2468768 VA: 0x2468768
	private void OnMaskClick() { }

	[IteratorStateMachine]
	// RVA: 0x2468A0C Offset: 0x2468A0C VA: 0x2468A0C
	private IEnumerator PlayCSPeakEnergyConsumeAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2468AC0 Offset: 0x2468AC0 VA: 0x2468AC0
	private IEnumerator StartLadderResultAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x2468B74 Offset: 0x2468B74 VA: 0x2468B74
	private IEnumerator DelayHideRankMiddleVfx(float delay) { }

	// RVA: 0x2466580 Offset: 0x2466580 VA: 0x2466580
	private void InitRankInfo() { }

	[IteratorStateMachine]
	// RVA: 0x2468C40 Offset: 0x2468C40 VA: 0x2468C40
	private IEnumerator PlayScoreAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x2468CF4 Offset: 0x2468CF4 VA: 0x2468CF4
	private IEnumerator PlayAndWaitingForAnimationOver(Animation animationCom, string animation) { }

	// RVA: 0x24669A8 Offset: 0x24669A8 VA: 0x24669A8
	private void SetInvalidMatch() { }

	// RVA: 0x2466848 Offset: 0x2466848 VA: 0x2466848
	private void SetScoreInfoPanel() { }

	// RVA: 0x2468DD4 Offset: 0x2468DD4 VA: 0x2468DD4
	private bool IsInvalidMatch() { }

	// RVA: 0x2468E88 Offset: 0x2468E88 VA: 0x2468E88
	private void SetCSPeakRankCon() { }

	// RVA: 0x2469184 Offset: 0x2469184 VA: 0x2469184
	private void SetScoreInfo() { }

	// RVA: 0x24699E0 Offset: 0x24699E0 VA: 0x24699E0
	private void SetSpecialBonus() { }

	// RVA: 0x246A07C Offset: 0x246A07C VA: 0x246A07C
	private void SetSpecialBonusItemViewData(uint bounsType, UIHudMatchResultSpecialBonusItemController ItemCtr) { }

	// RVA: 0x2469BA0 Offset: 0x2469BA0 VA: 0x2469BA0
	private void SetWeaponPower() { }

	// RVA: 0x24687E4 Offset: 0x24687E4 VA: 0x24687E4
	private void SetToFinalState() { }

	// RVA: 0x2466A9C Offset: 0x2466A9C VA: 0x2466A9C
	private void SetCSPeakEnergy() { }

	// RVA: 0x246A14C Offset: 0x246A14C VA: 0x246A14C
	private void SetCSPeakEnergyVFX() { }

	// RVA: 0x2467E04 Offset: 0x2467E04 VA: 0x2467E04
	private void TryReleaseCSPeakEnergyVFX() { }

	// RVA: 0x246A300 Offset: 0x246A300 VA: 0x246A300
	private void SetCSPeakBurstVFX() { }

	// RVA: 0x246A49C Offset: 0x246A49C VA: 0x246A49C
	private void TryReleaseCSPeakBurstVFX() { }

	// RVA: 0x24678FC Offset: 0x24678FC VA: 0x24678FC
	private void SetCDNBG() { }

	// RVA: 0x246A520 Offset: 0x246A520 VA: 0x246A520
	public void .ctor() { }

	// RVA: 0x246A528 Offset: 0x246A528 VA: 0x246A528
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x246A530 Offset: 0x246A530 VA: 0x246A530
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x246A538 Offset: 0x246A538 VA: 0x246A538
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x246A540 Offset: 0x246A540 VA: 0x246A540
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERankChangeState // TypeDefIndex: 17820
{

	// Fields
	public int value__; // 0x0
	public const UIHudCSPeakLadderMatchResultController.ERankChangeState None = 0;
	public const UIHudCSPeakLadderMatchResultController.ERankChangeState RankUp = 1;
	public const UIHudCSPeakLadderMatchResultController.ERankChangeState RankDown = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 17821
{

	// Fields
	public UIHudCSPeakLadderMatchResultController <>4__this; // 0x10
	public Vector2 fitSize; // 0x18

	// Methods

	// RVA: 0x246A59C Offset: 0x246A59C VA: 0x246A59C
	public void .ctor() { }

	// RVA: 0x246A5A4 Offset: 0x246A5A4 VA: 0x246A5A4
	internal void <SetCDNBG>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideRankMiddleVfx>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17822
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UIHudCSPeakLadderMatchResultController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x246A688 Offset: 0x246A688 VA: 0x246A688
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246A6B4 Offset: 0x246A6B4 VA: 0x246A6B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x246A6B8 Offset: 0x246A6B8 VA: 0x246A6B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x246A7A0 Offset: 0x246A7A0 VA: 0x246A7A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x246A7A8 Offset: 0x246A7A8 VA: 0x246A7A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x246A7E8 Offset: 0x246A7E8 VA: 0x246A7E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAndWaitingForAnimationOver>d__56 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17823
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Animation animationCom; // 0x20
	public string animation; // 0x28
	private float <aniamtionTime>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x246A7F0 Offset: 0x246A7F0 VA: 0x246A7F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246A81C Offset: 0x246A81C VA: 0x246A81C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x246A820 Offset: 0x246A820 VA: 0x246A820 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x246A9B8 Offset: 0x246A9B8 VA: 0x246A9B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x246A9C0 Offset: 0x246A9C0 VA: 0x246A9C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x246AA00 Offset: 0x246AA00 VA: 0x246AA00 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayCSPeakEnergyConsumeAnim>d__51 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17824
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSPeakLadderMatchResultController <>4__this; // 0x20
	private float <deltaTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x246AA08 Offset: 0x246AA08 VA: 0x246AA08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246AA34 Offset: 0x246AA34 VA: 0x246AA34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x246AA38 Offset: 0x246AA38 VA: 0x246AA38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x246ACC8 Offset: 0x246ACC8 VA: 0x246ACC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x246ACD0 Offset: 0x246ACD0 VA: 0x246ACD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x246AD10 Offset: 0x246AD10 VA: 0x246AD10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayScoreAnimation>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17825
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSPeakLadderMatchResultController <>4__this; // 0x20
	private float <animationDuration>5__2; // 0x28
	private float <elapsedTime>5__3; // 0x2C
	private int <startScore>5__4; // 0x30
	private int <endScore>5__5; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x246AD18 Offset: 0x246AD18 VA: 0x246AD18
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246AD44 Offset: 0x246AD44 VA: 0x246AD44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x246AD48 Offset: 0x246AD48 VA: 0x246AD48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x246B058 Offset: 0x246B058 VA: 0x246B058 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x246B060 Offset: 0x246B060 VA: 0x246B060 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x246B0A0 Offset: 0x246B0A0 VA: 0x246B0A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLadderResultAnimation>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17826
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSPeakLadderMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x246B0A8 Offset: 0x246B0A8 VA: 0x246B0A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246B0D4 Offset: 0x246B0D4 VA: 0x246B0D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x246B0D8 Offset: 0x246B0D8 VA: 0x246B0D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x246B60C Offset: 0x246B60C VA: 0x246B60C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x246B614 Offset: 0x246B614 VA: 0x246B614 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x246B654 Offset: 0x246B654 VA: 0x246B654 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

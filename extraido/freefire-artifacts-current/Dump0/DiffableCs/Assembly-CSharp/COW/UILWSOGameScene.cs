// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UILWSOGameScene : UIInGameScene // TypeDefIndex: 27714
{

	// Fields
	private UIHudLWSORoundResultController m_RoundResultController; // 0x1160
	private UIHudLWSORoundStartController m_RoundStartController; // 0x1168
	private UIHudCSShopEntryController m_LWSOShopEntryCtrl; // 0x1170
	private UIHudLWSOLeaderBoardController m_LeaderBoardCtrl; // 0x1178
	private UIHudLWSOBattleInfoController m_BattleInfoCtrl; // 0x1180
	private uint m_HideCSShopDelayCallID; // 0x1188
	private uint m_ShowRoundResultMaskDelayCall; // 0x118C

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4F00F74 Offset: 0x4F00F74 VA: 0x4F00F74 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F01050 Offset: 0x4F01050 VA: 0x4F01050 Slot: 26
	protected override void ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4F01104 Offset: 0x4F01104 VA: 0x4F01104
	public void OnNewPhaseStarted(CBIJELCGDNM phase) { }

	// RVA: 0x4F01550 Offset: 0x4F01550 VA: 0x4F01550
	private void OnMatchMakingPhaseStart(bool matchMaking, bool canWaitMatchEnd) { }

	// RVA: 0x4F01688 Offset: 0x4F01688 VA: 0x4F01688
	public void OnMiniGameNewPhaseStarted(MCLAOLAEIOI phase) { }

	// RVA: 0x4F01DE0 Offset: 0x4F01DE0 VA: 0x4F01DE0
	private void HideShopEntry() { }

	// RVA: 0x4F01F9C Offset: 0x4F01F9C VA: 0x4F01F9C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F02204 Offset: 0x4F02204 VA: 0x4F02204 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F0246C Offset: 0x4F0246C VA: 0x4F0246C
	private void ShowLeaderBoard() { }

	// RVA: 0x4F01F30 Offset: 0x4F01F30 VA: 0x4F01F30
	private void ShowRoundResult(bool show) { }

	// RVA: 0x4F01EC4 Offset: 0x4F01EC4 VA: 0x4F01EC4
	private void ShowRoundStart(bool show) { }

	// RVA: 0x4F02614 Offset: 0x4F02614 VA: 0x4F02614
	public void OnSyncRoundResult(UiHudShowLwsoroundresultContext ctx) { }

	// RVA: 0x4F0268C Offset: 0x4F0268C VA: 0x4F0268C Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4F026E8 Offset: 0x4F026E8 VA: 0x4F026E8 Slot: 60
	protected override bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x4F02744 Offset: 0x4F02744 VA: 0x4F02744
	protected void ShowShop(UiHudShowCsshopContext data) { }

	// RVA: 0x4F02988 Offset: 0x4F02988 VA: 0x4F02988 Slot: 66
	protected override void OnOpenHudInPregame() { }

	// RVA: 0x4F02C50 Offset: 0x4F02C50 VA: 0x4F02C50 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F02D18 Offset: 0x4F02D18 VA: 0x4F02D18
	public void SyncLWSORoundResult() { }

	// RVA: 0x4F02DE8 Offset: 0x4F02DE8 VA: 0x4F02DE8
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F02E70 Offset: 0x4F02E70 VA: 0x4F02E70
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4F02E78 Offset: 0x4F02E78 VA: 0x4F02E78
	private void <OnOpenHudInPregame>b__22_0() { }

	// RVA: 0x4F02F54 Offset: 0x4F02F54 VA: 0x4F02F54
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F02F5C Offset: 0x4F02F5C VA: 0x4F02F5C
	public void <>iFixBaseProxy_ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4F02F64 Offset: 0x4F02F64 VA: 0x4F02F64
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F02F6C Offset: 0x4F02F6C VA: 0x4F02F6C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F02F74 Offset: 0x4F02F74 VA: 0x4F02F74
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4F02F7C Offset: 0x4F02F7C VA: 0x4F02F7C
	public bool <>iFixBaseProxy_IsNeedSafeZoneInfoController() { }

	// RVA: 0x4F02F84 Offset: 0x4F02F84 VA: 0x4F02F84
	public void <>iFixBaseProxy_OnOpenHudInPregame() { }

	// RVA: 0x4F02F8C Offset: 0x4F02F8C VA: 0x4F02F8C
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27712
{

	// Fields
	public static readonly UILWSOGameScene.<>c <>9; // 0x0
	public static Action <>9__11_0; // 0x8

	// Methods

	// RVA: 0x4F02F94 Offset: 0x4F02F94 VA: 0x4F02F94
	private static void .cctor() { }

	// RVA: 0x4F02FF8 Offset: 0x4F02FF8 VA: 0x4F02FF8
	public void .ctor() { }

	// RVA: 0x4F03000 Offset: 0x4F03000 VA: 0x4F03000
	internal void <OnMiniGameNewPhaseStarted>b__11_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27713
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILWSOGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F01024 Offset: 0x4F01024 VA: 0x4F01024
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F03070 Offset: 0x4F03070 VA: 0x4F03070 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F03074 Offset: 0x4F03074 VA: 0x4F03074 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F033F4 Offset: 0x4F033F4 VA: 0x4F033F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F033FC Offset: 0x4F033FC VA: 0x4F033FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F0343C Offset: 0x4F0343C VA: 0x4F0343C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

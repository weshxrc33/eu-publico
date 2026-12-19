// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UICSStrikeOutGameScene : UIInGameScene // TypeDefIndex: 27643
{

	// Fields
	private UIHudCSShopEntryController m_CSSOShopEntryCtrl; // 0x1160
	private UIHudCSSORoundResultController m_RoundResultController; // 0x1168
	private UIHudCSSORoundStartController m_RoundStartController; // 0x1170
	private UIHudCSSOLeaderboardController m_CSSOLeaderBoardCtrl; // 0x1178
	private UIHudCSSOHoldController m_CSSOHoldCtrl; // 0x1180
	private uint m_HideCSShopDelayCallID; // 0x1188
	private uint m_ShowRoundResultMaskDelayCall; // 0x118C

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4EBB550 Offset: 0x4EBB550 VA: 0x4EBB550 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EBB62C Offset: 0x4EBB62C VA: 0x4EBB62C Slot: 26
	protected override void ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4EBB71C Offset: 0x4EBB71C VA: 0x4EBB71C
	public void OnNewPhaseStarted(MLDPHNBPFKM phase) { }

	// RVA: 0x4EBB848 Offset: 0x4EBB848 VA: 0x4EBB848
	private void OnMatchMakingPhaseStart() { }

	// RVA: 0x4EBBAB0 Offset: 0x4EBBAB0 VA: 0x4EBBAB0
	public void OnMiniGameNewPhaseStarted(NHFHINECEAO phase) { }

	// RVA: 0x4EBC2D8 Offset: 0x4EBC2D8 VA: 0x4EBC2D8
	public void OnMatchEnd() { }

	// RVA: 0x4EBC11C Offset: 0x4EBC11C VA: 0x4EBC11C
	private void HideShopEntry() { }

	// RVA: 0x4EBC3EC Offset: 0x4EBC3EC VA: 0x4EBC3EC Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EBC6B8 Offset: 0x4EBC6B8 VA: 0x4EBC6B8 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EBC984 Offset: 0x4EBC984 VA: 0x4EBC984
	private void ShowLeaderBoard() { }

	// RVA: 0x4EBC26C Offset: 0x4EBC26C VA: 0x4EBC26C
	private void ShowRoundResult(bool show) { }

	// RVA: 0x4EBC200 Offset: 0x4EBC200 VA: 0x4EBC200
	private void ShowRoundStart(bool show) { }

	// RVA: 0x4EBCBEC Offset: 0x4EBCBEC VA: 0x4EBCBEC
	private void ShowHold() { }

	// RVA: 0x4EBCC68 Offset: 0x4EBCC68 VA: 0x4EBCC68
	public void OnSyncRoundResult(SyncCssoroundresultContext ctx) { }

	// RVA: 0x4EBCCE0 Offset: 0x4EBCCE0 VA: 0x4EBCCE0 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4EBCD3C Offset: 0x4EBCD3C VA: 0x4EBCD3C Slot: 60
	protected override bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x4EBCD98 Offset: 0x4EBCD98 VA: 0x4EBCD98 Slot: 66
	protected override void OnOpenHudInPregame() { }

	// RVA: 0x4EBD060 Offset: 0x4EBD060 VA: 0x4EBD060 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EBD0C0 Offset: 0x4EBD0C0 VA: 0x4EBD0C0
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4EBD148 Offset: 0x4EBD148 VA: 0x4EBD148
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4EBD150 Offset: 0x4EBD150 VA: 0x4EBD150
	private void <OnOpenHudInPregame>b__23_0() { }

	// RVA: 0x4EBD22C Offset: 0x4EBD22C VA: 0x4EBD22C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EBD234 Offset: 0x4EBD234 VA: 0x4EBD234
	public void <>iFixBaseProxy_ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4EBD23C Offset: 0x4EBD23C VA: 0x4EBD23C
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EBD244 Offset: 0x4EBD244 VA: 0x4EBD244
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EBD24C Offset: 0x4EBD24C VA: 0x4EBD24C
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4EBD254 Offset: 0x4EBD254 VA: 0x4EBD254
	public bool <>iFixBaseProxy_IsNeedSafeZoneInfoController() { }

	// RVA: 0x4EBD25C Offset: 0x4EBD25C VA: 0x4EBD25C
	public void <>iFixBaseProxy_OnOpenHudInPregame() { }

	// RVA: 0x4EBD264 Offset: 0x4EBD264 VA: 0x4EBD264
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27641
{

	// Fields
	public static readonly UICSStrikeOutGameScene.<>c <>9; // 0x0
	public static Action <>9__11_0; // 0x8

	// Methods

	// RVA: 0x4EBD26C Offset: 0x4EBD26C VA: 0x4EBD26C
	private static void .cctor() { }

	// RVA: 0x4EBD2D0 Offset: 0x4EBD2D0 VA: 0x4EBD2D0
	public void .ctor() { }

	// RVA: 0x4EBD2D8 Offset: 0x4EBD2D8 VA: 0x4EBD2D8
	internal void <OnMiniGameNewPhaseStarted>b__11_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27642
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICSStrikeOutGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EBB600 Offset: 0x4EBB600 VA: 0x4EBB600
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EBD348 Offset: 0x4EBD348 VA: 0x4EBD348 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EBD34C Offset: 0x4EBD34C VA: 0x4EBD34C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EBD974 Offset: 0x4EBD974 VA: 0x4EBD974 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EBD97C Offset: 0x4EBD97C VA: 0x4EBD97C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EBD9BC Offset: 0x4EBD9BC VA: 0x4EBD9BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

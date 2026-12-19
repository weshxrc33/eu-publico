// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIBombGameScene : UIInGameScene // TypeDefIndex: 27612
{

	// Fields
	protected UIHudBombMatchInfoController m_BombMatchInfoInfoCtrl; // 0x1160
	public Dictionary<uint, UIHudBombZoneMarkController> m_BombZoneMarkList; // 0x1168
	private uint m_HideCSShopDelayCallID; // 0x1170
	private uint m_ShowCSShopDelayCallID; // 0x1174
	private GGMPKDLILFJ m_CurrentPhase; // 0x1178

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4E773D0 Offset: 0x4E773D0 VA: 0x4E773D0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4E774AC Offset: 0x4E774AC VA: 0x4E774AC Slot: 26
	protected override void ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4E7799C Offset: 0x4E7799C VA: 0x4E7799C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4E77E9C Offset: 0x4E77E9C VA: 0x4E77E9C Slot: 4
	public override void Destory() { }

	// RVA: 0x4E78338 Offset: 0x4E78338 VA: 0x4E78338
	private void OnBombNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4E787D4 Offset: 0x4E787D4 VA: 0x4E787D4 Slot: 45
	protected override void ShowCSShop(UiHudShowCsshopContext data) { }

	// RVA: 0x4E78A80 Offset: 0x4E78A80 VA: 0x4E78A80 Slot: 46
	protected override void ShowCSShopProcess() { }

	// RVA: 0x4E78648 Offset: 0x4E78648 VA: 0x4E78648
	private bool IsFactionChangeRound() { }

	// RVA: 0x4E78D10 Offset: 0x4E78D10 VA: 0x4E78D10
	public void OnPlayerGetBomb() { }

	// RVA: 0x4E78ECC Offset: 0x4E78ECC VA: 0x4E78ECC
	public void OnBombSettled(UiBombSettledContext ctx) { }

	// RVA: 0x4E79090 Offset: 0x4E79090 VA: 0x4E79090
	public void OnBombZoneInfoChanged() { }

	// RVA: 0x4E794B4 Offset: 0x4E794B4 VA: 0x4E794B4 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4E7957C Offset: 0x4E7957C VA: 0x4E7957C Slot: 81
	public override bool UsePlayerUpMiniMap() { }

	// RVA: 0x4E795DC Offset: 0x4E795DC VA: 0x4E795DC
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4E79698 Offset: 0x4E79698 VA: 0x4E79698
	private IEnumerator <>n__0() { }

	// RVA: 0x4E796A0 Offset: 0x4E796A0 VA: 0x4E796A0
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4E796A8 Offset: 0x4E796A8 VA: 0x4E796A8
	public void <>iFixBaseProxy_ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4E796B0 Offset: 0x4E796B0 VA: 0x4E796B0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4E796B8 Offset: 0x4E796B8 VA: 0x4E796B8
	public void <>iFixBaseProxy_Destory() { }

	// RVA: 0x4E796C0 Offset: 0x4E796C0 VA: 0x4E796C0
	public void <>iFixBaseProxy_ShowCSShop(UiHudShowCsshopContext P0) { }

	// RVA: 0x4E796C8 Offset: 0x4E796C8 VA: 0x4E796C8
	public void <>iFixBaseProxy_ShowCSShopProcess() { }

	// RVA: 0x4E796D0 Offset: 0x4E796D0 VA: 0x4E796D0
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4E796D8 Offset: 0x4E796D8 VA: 0x4E796D8
	public bool <>iFixBaseProxy_UsePlayerUpMiniMap() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27611
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBombGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4E77480 Offset: 0x4E77480 VA: 0x4E77480
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4E796E0 Offset: 0x4E796E0 VA: 0x4E796E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4E796E4 Offset: 0x4E796E4 VA: 0x4E796E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4E79E88 Offset: 0x4E79E88 VA: 0x4E79E88 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4E79E90 Offset: 0x4E79E90 VA: 0x4E79E90 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4E79ED0 Offset: 0x4E79ED0 VA: 0x4E79ED0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIWeRunGameScene : UIInGameScene // TypeDefIndex: 27766
{

	// Fields
	private UIHudWeRunModeCountdownController m_CountDownCtrl; // 0x1160
	private UIHudWeRunRetreatRetreatCountdownController m_RetreatCountDownCtrl; // 0x1168
	private UIHudCDNGuideController m_CdnGuideEntryCtrl; // 0x1170
	private UIHudHippoCrisisGameInfoController m_GameInfoController; // 0x1178
	private Dictionary<uint, UIHudHippoCrisisRetreatPointMarkShowController> m_RetreatPointMarks; // 0x1180
	private FDCCCNCBBIP m_CurPhase; // 0x1188
	private UIBaseController m_CurOserverRevivePanel; // 0x1190

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4F5B880 Offset: 0x4F5B880 VA: 0x4F5B880 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F5B95C Offset: 0x4F5B95C VA: 0x4F5B95C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F5BD48 Offset: 0x4F5BD48 VA: 0x4F5BD48 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F5C134 Offset: 0x4F5C134 VA: 0x4F5C134 Slot: 35
	protected override Type GetMatchResultType() { }

	[IteratorStateMachine]
	// RVA: 0x4F5C1FC Offset: 0x4F5C1FC VA: 0x4F5C1FC Slot: 25
	public override IEnumerator OpenHud() { }

	// RVA: 0x4F5C2D8 Offset: 0x4F5C2D8 VA: 0x4F5C2D8
	private void OnPhaseChanged(UiHudWerunGamephasechangedContext ctx) { }

	// RVA: 0x4F5C7EC Offset: 0x4F5C7EC VA: 0x4F5C7EC
	private void OnRetreatTimeChanged(uint id, bool isPlayerGameEnd) { }

	// RVA: 0x4F5C8CC Offset: 0x4F5C8CC VA: 0x4F5C8CC
	private void OnLocalPlayerRevive() { }

	// RVA: 0x4F5CB4C Offset: 0x4F5CB4C VA: 0x4F5CB4C
	private void OnAddObserver(uint data) { }

	// RVA: 0x4F5CC4C Offset: 0x4F5CC4C VA: 0x4F5CC4C
	private void OnStartBannerEnd() { }

	// RVA: 0x4F5CE70 Offset: 0x4F5CE70 VA: 0x4F5CE70
	private void OnRetreatPointChanged(uint retreatPointID, bool isShow) { }

	// RVA: 0x4F5C40C Offset: 0x4F5C40C VA: 0x4F5C40C
	private void UpdateGuide() { }

	// RVA: 0x4F5C9C4 Offset: 0x4F5C9C4 VA: 0x4F5C9C4
	public void UpdateCdnGuideEntryVisible(bool b) { }

	// RVA: 0x4F5C358 Offset: 0x4F5C358 VA: 0x4F5C358
	private void UpdateTimeUI(uint phaseEndTime, uint phaseStartTime) { }

	// RVA: 0x4F5D0C8 Offset: 0x4F5D0C8 VA: 0x4F5D0C8
	private void OnLocalPlayerGameEnd() { }

	// RVA: 0x4F5D308 Offset: 0x4F5D308 VA: 0x4F5D308 Slot: 69
	protected override Type GetMatchEndShowHUD() { }

	// RVA: 0x4F5D3D0 Offset: 0x4F5D3D0 VA: 0x4F5D3D0
	public Vector3 GetRetreatPointPosInDirRuler(uint retreatPointID) { }

	// RVA: 0x4F5D4FC Offset: 0x4F5D4FC VA: 0x4F5D4FC Slot: 28
	protected override void OpenObserverHud(ObserverSwitchContext ctx) { }

	// RVA: 0x4F5D698 Offset: 0x4F5D698 VA: 0x4F5D698
	public UIHudWeRunModeCountdownController GetCountDownCtrl() { }

	// RVA: 0x4F5D6F8 Offset: 0x4F5D6F8 VA: 0x4F5D6F8 Slot: 87
	protected override void OnPreOpenMatchResult() { }

	// RVA: 0x4F5D78C Offset: 0x4F5D78C VA: 0x4F5D78C
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4F5D848 Offset: 0x4F5D848 VA: 0x4F5D848
	private IEnumerator <>n__0() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F5D850 Offset: 0x4F5D850 VA: 0x4F5D850
	private IEnumerator <>n__1() { }

	// RVA: 0x4F5D858 Offset: 0x4F5D858 VA: 0x4F5D858
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F5D860 Offset: 0x4F5D860 VA: 0x4F5D860
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F5D868 Offset: 0x4F5D868 VA: 0x4F5D868
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F5D870 Offset: 0x4F5D870 VA: 0x4F5D870
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4F5D878 Offset: 0x4F5D878 VA: 0x4F5D878
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4F5D880 Offset: 0x4F5D880 VA: 0x4F5D880
	public Type <>iFixBaseProxy_GetMatchEndShowHUD() { }

	// RVA: 0x4F5D888 Offset: 0x4F5D888 VA: 0x4F5D888
	public void <>iFixBaseProxy_OpenObserverHud(ObserverSwitchContext P0) { }

	// RVA: 0x4F5D890 Offset: 0x4F5D890 VA: 0x4F5D890
	public void <>iFixBaseProxy_OnPreOpenMatchResult() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27764
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeRunGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F5B930 Offset: 0x4F5B930 VA: 0x4F5B930
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F5D898 Offset: 0x4F5D898 VA: 0x4F5D898 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F5D89C Offset: 0x4F5D89C VA: 0x4F5D89C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F5DD80 Offset: 0x4F5DD80 VA: 0x4F5DD80 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F5DD88 Offset: 0x4F5DD88 VA: 0x4F5DD88 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F5DDC8 Offset: 0x4F5DDC8 VA: 0x4F5DDC8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27765
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeRunGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F5C2AC Offset: 0x4F5C2AC VA: 0x4F5C2AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F5DDD0 Offset: 0x4F5DDD0 VA: 0x4F5DDD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F5DDD4 Offset: 0x4F5DDD4 VA: 0x4F5DDD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F5DE44 Offset: 0x4F5DE44 VA: 0x4F5DE44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F5DE4C Offset: 0x4F5DE4C VA: 0x4F5DE4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F5DE8C Offset: 0x4F5DE8C VA: 0x4F5DE8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

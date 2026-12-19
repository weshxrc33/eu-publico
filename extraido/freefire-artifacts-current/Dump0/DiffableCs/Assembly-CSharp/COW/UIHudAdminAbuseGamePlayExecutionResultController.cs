// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayExecutionResultController : UIHudAdminAbuseSubPanelBase // TypeDefIndex: 15735
{

	// Fields
	private const float AutoCloseSeconds = 3;
	private const float RollTotalSeconds = 1.2;
	private const float RollMaxWaitSeconds = 3;
	private const float RollMinInterval = 0.04;
	private const float RollMaxInterval = 0.25;
	private const float RollHighlightScale = 1.2;
	private const float RollHighlightDuration = 0.15;
	private UIHudAdminAbuseGamePlayExecutionResultView m_View; // 0xB0
	private UIHudAdminAbuseGamePlayPresetItemController m_PresetItem; // 0xB8
	private uint m_AutoCloseDelayCallID; // 0xC0
	private List<string> m_RollNames; // 0xC8
	private Coroutine m_RollCoroutine; // 0xD0
	private string m_FinalPlayerName; // 0xD8
	private string m_FallbackPlayerName; // 0xE0
	private int m_LastRollNameIndex; // 0xE8
	private bool m_RollPlayerName; // 0xEC
	public Action OnAutoClosed; // 0xF0

	// Methods

	// RVA: 0x1A8F7E4 Offset: 0x1A8F7E4 VA: 0x1A8F7E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A8F890 Offset: 0x1A8F890 VA: 0x1A8F890 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A8FB14 Offset: 0x1A8FB14 VA: 0x1A8FB14 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A8A0D8 Offset: 0x1A8A0D8 VA: 0x1A8A0D8
	public void SetViewData(NJNJIKMMBGK config, string randomPlayerName, string executionDetail, bool rollPlayerName, string confirmedTargetPlayerName) { }

	// RVA: 0x1A90008 Offset: 0x1A90008 VA: 0x1A90008 Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1A9007C Offset: 0x1A9007C VA: 0x1A9007C Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1A8FCDC Offset: 0x1A8FCDC VA: 0x1A8FCDC
	private void StartRollPlayerName() { }

	// RVA: 0x1A8FC7C Offset: 0x1A8FC7C VA: 0x1A8FC7C
	private void StopRollPlayerName() { }

	[IteratorStateMachine]
	// RVA: 0x1A9034C Offset: 0x1A9034C VA: 0x1A9034C
	private IEnumerator RollPlayerNameCO() { }

	// RVA: 0x1A90420 Offset: 0x1A90420 VA: 0x1A90420
	private string PickNextRollName() { }

	// RVA: 0x1A90510 Offset: 0x1A90510 VA: 0x1A90510
	private void OnExecutionTargetConfirmed(uint targetPlayerID) { }

	// RVA: 0x1A9013C Offset: 0x1A9013C VA: 0x1A9013C
	private void ShowFinalPlayerName(bool playHighlight) { }

	// RVA: 0x1A905C8 Offset: 0x1A905C8 VA: 0x1A905C8
	private void OnAutoCloseTimeout() { }

	// RVA: 0x1A8FEF0 Offset: 0x1A8FEF0 VA: 0x1A8FEF0
	private void StartAutoClose() { }

	// RVA: 0x1A8FBC8 Offset: 0x1A8FBC8 VA: 0x1A8FBC8
	private void CancelAutoClose() { }

	// RVA: 0x1A90640 Offset: 0x1A90640 VA: 0x1A90640
	public void .ctor() { }

	// RVA: 0x1A90720 Offset: 0x1A90720 VA: 0x1A90720
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A90728 Offset: 0x1A90728 VA: 0x1A90728
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1A90730 Offset: 0x1A90730 VA: 0x1A90730
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1A90738 Offset: 0x1A90738 VA: 0x1A90738
	public void <>iFixBaseProxy_OnPanelHide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RollPlayerNameCO>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15734
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseGamePlayExecutionResultController <>4__this; // 0x20
	private float <startTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A903F4 Offset: 0x1A903F4 VA: 0x1A903F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A90740 Offset: 0x1A90740 VA: 0x1A90740 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A90744 Offset: 0x1A90744 VA: 0x1A90744 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A90A44 Offset: 0x1A90A44 VA: 0x1A90A44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A90A4C Offset: 0x1A90A4C VA: 0x1A90A4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A90A8C Offset: 0x1A90A8C VA: 0x1A90A8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

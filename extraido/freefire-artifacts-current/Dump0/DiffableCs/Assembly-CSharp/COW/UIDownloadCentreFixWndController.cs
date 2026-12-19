// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIDownloadCentreFixWndController : UIPopupWindowController // TypeDefIndex: 16487
{

	// Fields
	private UIDownloadCentreFixWndView m_View; // 0xF0
	private ResUpdateDownloadEngine.VersionCheckState m_LastVersionCheckState; // 0xF8
	private ResUpdateDownloadEngine.VersionCheckState m_NowVersionCheckState; // 0xFC
	private UIDownloadCentreController m_Parent; // 0x100

	// Methods

	// RVA: 0x1DC0434 Offset: 0x1DC0434 VA: 0x1DC0434
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DC04D8 Offset: 0x1DC04D8 VA: 0x1DC04D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DC07D0 Offset: 0x1DC07D0 VA: 0x1DC07D0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1DC0C30 Offset: 0x1DC0C30 VA: 0x1DC0C30 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1DC0C8C Offset: 0x1DC0C8C VA: 0x1DC0C8C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1DC08D0 Offset: 0x1DC08D0 VA: 0x1DC08D0
	private void InitFixWndShpwState(ResUpdateDownloadEngine.VersionCheckState versionState, bool isInit = false) { }

	// RVA: 0x1DC0CE8 Offset: 0x1DC0CE8 VA: 0x1DC0CE8
	private void RefreshRepairUpdareState() { }

	// RVA: 0x1DC0E34 Offset: 0x1DC0E34 VA: 0x1DC0E34
	private void Update() { }

	// RVA: 0x1DC0EEC Offset: 0x1DC0EEC VA: 0x1DC0EEC
	private void OnCloseBtnClick() { }

	// RVA: 0x1DC0F48 Offset: 0x1DC0F48 VA: 0x1DC0F48 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x1DC0FA0 Offset: 0x1DC0FA0 VA: 0x1DC0FA0
	private void OnRepairBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x1DC1008 Offset: 0x1DC1008 VA: 0x1DC1008
	private IEnumerator StartRepair() { }

	// RVA: 0x1DC10CC Offset: 0x1DC10CC VA: 0x1DC10CC
	public void .ctor() { }

	// RVA: 0x1DC10D4 Offset: 0x1DC10D4 VA: 0x1DC10D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DC10DC Offset: 0x1DC10DC VA: 0x1DC10DC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1DC10E4 Offset: 0x1DC10E4 VA: 0x1DC10E4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1DC10EC Offset: 0x1DC10EC VA: 0x1DC10EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1DC10F4 Offset: 0x1DC10F4 VA: 0x1DC10F4
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartRepair>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16486
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DC10A0 Offset: 0x1DC10A0 VA: 0x1DC10A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DC10FC Offset: 0x1DC10FC VA: 0x1DC10FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DC1100 Offset: 0x1DC1100 VA: 0x1DC1100 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DC1230 Offset: 0x1DC1230 VA: 0x1DC1230 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DC1238 Offset: 0x1DC1238 VA: 0x1DC1238 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DC1278 Offset: 0x1DC1278 VA: 0x1DC1278 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

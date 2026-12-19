// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudReplayBtnCtrlController : UIBaseController // TypeDefIndex: 21888
{

	// Fields
	private UIHudReplayBtnCtrlView m_View; // 0xB0
	private bool m_Show; // 0xB8
	private bool m_play; // 0xB9
	private uint m_DelayCallID; // 0xBC
	private bool m_HighlightOver; // 0xC0
	private bool needShowPreview; // 0xC1
	private UIRecordStateController m_RecordCtrl; // 0xC8
	private UIHudSingleHighlightBtnCtrlController m_SingleHighlightBtnCtrl; // 0xD0

	// Methods

	// RVA: 0x3836554 Offset: 0x3836554 VA: 0x3836554
	public static ResourceID GetResourceID() { }

	// RVA: 0x3836600 Offset: 0x3836600 VA: 0x3836600 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38372F4 Offset: 0x38372F4 VA: 0x38372F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3837194 Offset: 0x3837194 VA: 0x3837194
	private void StartHide() { }

	// RVA: 0x3837474 Offset: 0x3837474 VA: 0x3837474
	private void OnPlayClcik() { }

	// RVA: 0x383751C Offset: 0x383751C VA: 0x383751C
	private void OnPauseClcik() { }

	// RVA: 0x3836F1C Offset: 0x3836F1C VA: 0x3836F1C
	private void RefershBtn() { }

	// RVA: 0x38376B8 Offset: 0x38376B8 VA: 0x38376B8
	private void CheckAndRestorePlayState() { }

	// RVA: 0x383772C Offset: 0x383772C VA: 0x383772C
	private void OnJumpClick() { }

	// RVA: 0x3837B34 Offset: 0x3837B34 VA: 0x3837B34
	private void OnRewindClick() { }

	// RVA: 0x3837DC0 Offset: 0x3837DC0 VA: 0x3837DC0
	private void StartReloadCor(float timeRatio) { }

	[IteratorStateMachine]
	// RVA: 0x3837E48 Offset: 0x3837E48 VA: 0x3837E48
	private IEnumerator ReloadWithPic(float timeRatio) { }

	// RVA: 0x3837F2C Offset: 0x3837F2C VA: 0x3837F2C
	private void OnClickResetBtn() { }

	// RVA: 0x3838218 Offset: 0x3838218 VA: 0x3838218
	private void OnClickReplayToggle(bool flag) { }

	// RVA: 0x38382A8 Offset: 0x38382A8 VA: 0x38382A8
	private void OnHudReplayStartHide() { }

	// RVA: 0x3838308 Offset: 0x3838308 VA: 0x3838308
	private void CancelHideDelayCall() { }

	// RVA: 0x38383C4 Offset: 0x38383C4 VA: 0x38383C4
	private void ShowLoadingLabel() { }

	// RVA: 0x38384B8 Offset: 0x38384B8 VA: 0x38384B8
	private void OnReplayPressStateChanged(bool isPressed) { }

	// RVA: 0x38385F4 Offset: 0x38385F4 VA: 0x38385F4
	private void OnSingleHighlightClickExit() { }

	// RVA: 0x38387FC Offset: 0x38387FC VA: 0x38387FC
	private void OnHighlightOverCallback() { }

	// RVA: 0x3838924 Offset: 0x3838924 VA: 0x3838924
	private void StartRecord(bool delayRecordHighlight) { }

	// RVA: 0x3838B1C Offset: 0x3838B1C VA: 0x3838B1C
	private void StartAutoRecord() { }

	// RVA: 0x3838C74 Offset: 0x3838C74 VA: 0x3838C74
	private void OnVideoRecordStopCallback(ReplayKitVideoInfo ctx) { }

	// RVA: 0x38390BC Offset: 0x38390BC VA: 0x38390BC
	private void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x3839150 Offset: 0x3839150 VA: 0x3839150
	private void OnStopRecordCallback(bool result, string message) { }

	// RVA: 0x38391D4 Offset: 0x38391D4 VA: 0x38391D4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x383926C Offset: 0x383926C VA: 0x383926C
	private void <StartHide>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x38392B0 Offset: 0x38392B0 VA: 0x38392B0
	private void <StartAutoRecord>b__29_0(bool permission) { }

	// RVA: 0x38394E4 Offset: 0x38394E4 VA: 0x38394E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38394EC Offset: 0x38394EC VA: 0x38394EC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21886
{

	// Fields
	public static readonly UIHudReplayBtnCtrlController.<>c <>9; // 0x0
	public static UIUtils.OnSavedScreenshot <>9__19_0; // 0x8
	public static Action <>9__20_0; // 0x10

	// Methods

	// RVA: 0x38394F4 Offset: 0x38394F4 VA: 0x38394F4
	private static void .cctor() { }

	// RVA: 0x3839558 Offset: 0x3839558 VA: 0x3839558
	public void .ctor() { }

	// RVA: 0x3839560 Offset: 0x3839560 VA: 0x3839560
	internal void <ReloadWithPic>b__19_0(bool saved, Texture2D screenshot) { }

	// RVA: 0x3839564 Offset: 0x3839564 VA: 0x3839564
	internal void <OnClickResetBtn>b__20_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReloadWithPic>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21887
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float timeRatio; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3837F00 Offset: 0x3837F00 VA: 0x3837F00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3839680 Offset: 0x3839680 VA: 0x3839680 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3839684 Offset: 0x3839684 VA: 0x3839684 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x383994C Offset: 0x383994C VA: 0x383994C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3839954 Offset: 0x3839954 VA: 0x3839954 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3839994 Offset: 0x3839994 VA: 0x3839994 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleLevelSelectBuildPopupWndController : UIPopupWindowController // TypeDefIndex: 16244
{

	// Fields
	private const float m_RedColorStartSecs = 10;
	private const int m_CountdownSoundStartSecs = 5;
	private const int m_PreviousSupportedBuildCount = 3;
	private int m_CountdownTargetTime; // 0xF0
	private byte m_CurrentPreviewSelectedBuild; // 0xF4
	private byte m_RecordSelectedBuild; // 0xF5
	private UIHudBattleLevelSelectBuildPopupWndView m_View; // 0xF8
	private BJEJIPHIAKJ m_BattleLevelModule; // 0x100
	private UITimeLabelHelper m_TimeLabelHelper; // 0x108
	private Coroutine m_SelectBuildCountdownCoroutine; // 0x110
	private Coroutine m_SendSelectionChangeCoroutine; // 0x118
	private readonly WaitForSeconds m_SendSelectionChangeIntervalSecs; // 0x120
	private readonly WaitForSeconds m_ClosePopupAfterLocalConfirmSecs; // 0x128
	private readonly Dictionary<byte, int> m_BuildToSelectCountTmp; // 0x130
	private readonly Dictionary<byte, UIHudBattleLevelSelectBuildItemController> m_SelectBuildItemControllers; // 0x138

	// Methods

	// RVA: 0x1C99AEC Offset: 0x1C99AEC VA: 0x1C99AEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C99B90 Offset: 0x1C99B90 VA: 0x1C99B90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C9A014 Offset: 0x1C9A014 VA: 0x1C9A014
	private void RefreshSpecialShow() { }

	// RVA: 0x1C9A7F8 Offset: 0x1C9A7F8 VA: 0x1C9A7F8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C9A97C Offset: 0x1C9A97C VA: 0x1C9A97C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C9AAC0 Offset: 0x1C9AAC0 VA: 0x1C9AAC0
	private void Update() { }

	// RVA: 0x1C9AB20 Offset: 0x1C9AB20 VA: 0x1C9AB20
	private void OnLocalPlayerSelectionConfirm() { }

	// RVA: 0x1C9B058 Offset: 0x1C9B058 VA: 0x1C9B058
	private void OnOtherPlayerSelectionChange() { }

	// RVA: 0x1C9A6FC Offset: 0x1C9A6FC VA: 0x1C9A6FC
	private void AddEventDelegates() { }

	// RVA: 0x1C99EA4 Offset: 0x1C99EA4 VA: 0x1C99EA4
	private void SetupDefaultState() { }

	// RVA: 0x1C99F4C Offset: 0x1C99F4C VA: 0x1C99F4C
	private void SetupTimeLabelHelper() { }

	// RVA: 0x1C9ADE0 Offset: 0x1C9ADE0 VA: 0x1C9ADE0
	private bool IsConfirmSelectionAvailable() { }

	// RVA: 0x1C9AEB8 Offset: 0x1C9AEB8 VA: 0x1C9AEB8
	private void RefreshConfirmButtonGroup(bool buildSelected) { }

	// RVA: 0x1C9A154 Offset: 0x1C9A154 VA: 0x1C9A154
	private void RefreshDisplayedBuilds() { }

	// RVA: 0x1C9AA40 Offset: 0x1C9AA40 VA: 0x1C9AA40
	private void TryStopSendSelectionChangeCoroutine() { }

	// RVA: 0x1C9A630 Offset: 0x1C9A630 VA: 0x1C9A630
	private void StartSendSelectionChangeCoroutine() { }

	// RVA: 0x1C9A88C Offset: 0x1C9A88C VA: 0x1C9A88C
	private bool SendSelectionIfChangeRecorded() { }

	[IteratorStateMachine]
	// RVA: 0x1C9B250 Offset: 0x1C9B250 VA: 0x1C9B250
	private IEnumerator SendSelectionChange() { }

	[IteratorStateMachine]
	// RVA: 0x1C9AFB0 Offset: 0x1C9AFB0 VA: 0x1C9AFB0
	private IEnumerator CloseSelectBuildPopup() { }

	// RVA: 0x1C9B350 Offset: 0x1C9B350 VA: 0x1C9B350
	private void OnConfirmButtonClick() { }

	// RVA: 0x1C9B4F0 Offset: 0x1C9B4F0 VA: 0x1C9B4F0
	public void SetCountdownTargetTime(int targetTime) { }

	// RVA: 0x1C9B7A0 Offset: 0x1C9B7A0 VA: 0x1C9B7A0
	public void OnBuildItemSelected(UIHudBattleLevelSelectBuildItemController selectedCtrl) { }

	// RVA: 0x1C9B9D4 Offset: 0x1C9B9D4 VA: 0x1C9B9D4
	public void .ctor() { }

	// RVA: 0x1C9BB28 Offset: 0x1C9BB28 VA: 0x1C9BB28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C9BB30 Offset: 0x1C9BB30 VA: 0x1C9BB30
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1C9BB38 Offset: 0x1C9BB38 VA: 0x1C9BB38
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseSelectBuildPopup>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16242
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleLevelSelectBuildPopupWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C9B324 Offset: 0x1C9B324 VA: 0x1C9B324
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C9BB40 Offset: 0x1C9BB40 VA: 0x1C9BB40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C9BB44 Offset: 0x1C9BB44 VA: 0x1C9BB44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C9BC0C Offset: 0x1C9BC0C VA: 0x1C9BC0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C9BC14 Offset: 0x1C9BC14 VA: 0x1C9BC14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C9BC54 Offset: 0x1C9BC54 VA: 0x1C9BC54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SendSelectionChange>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16243
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleLevelSelectBuildPopupWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C9B2F8 Offset: 0x1C9B2F8 VA: 0x1C9B2F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C9BC5C Offset: 0x1C9BC5C VA: 0x1C9BC5C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C9BC60 Offset: 0x1C9BC60 VA: 0x1C9BC60 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C9BCE0 Offset: 0x1C9BCE0 VA: 0x1C9BCE0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C9BCE8 Offset: 0x1C9BCE8 VA: 0x1C9BCE8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C9BD28 Offset: 0x1C9BD28 VA: 0x1C9BD28 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

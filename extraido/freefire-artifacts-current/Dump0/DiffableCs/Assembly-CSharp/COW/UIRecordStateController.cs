// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRecordStateController : UIBaseController // TypeDefIndex: 23236
{

	// Fields
	private UIRecordStateView m_View; // 0xB0
	private bool mbReplayKitInitialise; // 0xB8
	private Coroutine m_RecordEnumerator; // 0xC0
	private EventLogger.ReplayVideoInfo m_CurReplayVideoInfo; // 0xC8
	private ReplayKitVideoInfo m_RecordVideoInfo; // 0xD0

	// Methods

	// RVA: 0x3EACAC8 Offset: 0x3EACAC8 VA: 0x3EACAC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EACB74 Offset: 0x3EACB74 VA: 0x3EACB74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EAD050 Offset: 0x3EAD050 VA: 0x3EAD050 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EAD304 Offset: 0x3EAD304 VA: 0x3EAD304
	public void StartRecord(ERecordReplayVideoType videoType, int curTotalTime) { }

	// RVA: 0x3EAD608 Offset: 0x3EAD608 VA: 0x3EAD608
	private void ClickStopRecord() { }

	// RVA: 0x3EAD66C Offset: 0x3EAD66C VA: 0x3EAD66C
	public void StopRecord(ERecordVideoStopReson stopReson = 5) { }

	// RVA: 0x3EAD77C Offset: 0x3EAD77C VA: 0x3EAD77C
	private void RefershContentLabel() { }

	[IteratorStateMachine]
	// RVA: 0x3EAD974 Offset: 0x3EAD974 VA: 0x3EAD974
	private IEnumerator UpdateRecordTime() { }

	// RVA: 0x3EADA50 Offset: 0x3EADA50 VA: 0x3EADA50
	private void OnInitialiseCallback(ReplayKitInitialisationState state, string message) { }

	// RVA: 0x3EADB2C Offset: 0x3EADB2C VA: 0x3EADB2C
	private void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x3EADD68 Offset: 0x3EADD68 VA: 0x3EADD68
	private void OnStopRecordCallback(bool result, string message) { }

	// RVA: 0x3EADE04 Offset: 0x3EADE04 VA: 0x3EADE04
	private void OnRecordAvailableCallback(bool result, string message) { }

	// RVA: 0x3EADEB0 Offset: 0x3EADEB0 VA: 0x3EADEB0
	private void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x3EADF5C Offset: 0x3EADF5C VA: 0x3EADF5C
	private void OnVideoMuxerActionCallback(int result, int progress) { }

	// RVA: 0x3EADFD4 Offset: 0x3EADFD4 VA: 0x3EADFD4
	private void OnAudioEncodeProgressCallback(int progress) { }

	// RVA: 0x3EADC6C Offset: 0x3EADC6C VA: 0x3EADC6C
	private void ControlTween(bool play) { }

	// RVA: 0x3EAE094 Offset: 0x3EAE094 VA: 0x3EAE094
	private void OnVideoRecordSuccessCallback(object[] args) { }

	// RVA: 0x3EAE188 Offset: 0x3EAE188 VA: 0x3EAE188
	private void OnGetVideoInfoCallback(object[] args) { }

	// RVA: 0x3EAE334 Offset: 0x3EAE334 VA: 0x3EAE334
	private void OnVideoRecordStopCallback(ReplayKitVideoInfo ctx) { }

	// RVA: 0x3EAE490 Offset: 0x3EAE490 VA: 0x3EAE490
	public void .ctor() { }

	// RVA: 0x3EAE518 Offset: 0x3EAE518 VA: 0x3EAE518
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EAE520 Offset: 0x3EAE520 VA: 0x3EAE520
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateRecordTime>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23235
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRecordStateController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EADA24 Offset: 0x3EADA24 VA: 0x3EADA24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EAE528 Offset: 0x3EAE528 VA: 0x3EAE528 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EAE52C Offset: 0x3EAE52C VA: 0x3EAE52C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EAE75C Offset: 0x3EAE75C VA: 0x3EAE75C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EAE764 Offset: 0x3EAE764 VA: 0x3EAE764 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EAE7A4 Offset: 0x3EAE7A4 VA: 0x3EAE7A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSceneEdit_CDNUpload : MonoBehaviour // TypeDefIndex: 13857
{

	// Fields
	private MGOHEECJAHP m_cachedInfo; // 0x20
	private bool m_IsUpdate; // 0x28
	private EWorkshop.SlotType m_SlotType; // 0x2C
	private EWorkshop.SlotState m_SlotState; // 0x30
	private string m_lastUploadError; // 0x38

	// Methods

	// RVA: 0x6B58938 Offset: 0x6B58938 VA: 0x6B58938
	public static UIModelSceneEdit_CDNUpload BeginUpload(MGOHEECJAHP info, CSGetUploadWorkshopURLRes urlRes, byte[] runtimeData, byte[] projectData, byte[] coverData, byte[] clientRuntimeData, bool update, EWorkshop.SlotType slotType, EWorkshop.SlotState slotState) { }

	[IteratorStateMachine]
	// RVA: 0x6B58C5C Offset: 0x6B58C5C VA: 0x6B58C5C
	private IEnumerator UploadOneFileWithRetry(string url, byte[] data) { }

	[IteratorStateMachine]
	// RVA: 0x6B58B14 Offset: 0x6B58B14 VA: 0x6B58B14
	private IEnumerator Upload(CSGetUploadWorkshopURLRes urlRes, byte[] runtimeData, byte[] projectData, byte[] coverData, byte[] clientRuntimeData, uint localSlotId) { }

	// RVA: 0x6B58D98 Offset: 0x6B58D98 VA: 0x6B58D98
	private void NotifySucc(long timekey) { }

	// RVA: 0x6B58F80 Offset: 0x6B58F80 VA: 0x6B58F80
	private void NotifyFail(CSGetUploadWorkshopURLRes urlRes) { }

	// RVA: 0x6B59074 Offset: 0x6B59074 VA: 0x6B59074
	private void OnDestroy() { }

	// RVA: 0x6B59128 Offset: 0x6B59128 VA: 0x6B59128
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6B5918C Offset: 0x6B5918C VA: 0x6B5918C
	private void <NotifySucc>b__8_0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Upload>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13855
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModelSceneEdit_CDNUpload <>4__this; // 0x20
	public CSGetUploadWorkshopURLRes urlRes; // 0x28
	public byte[] runtimeData; // 0x30
	public byte[] clientRuntimeData; // 0x38
	public uint localSlotId; // 0x40
	public byte[] projectData; // 0x48
	public byte[] coverData; // 0x50
	private List<byte[]> <screen_shot_bytes>5__2; // 0x58
	private int <i>5__3; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6B58D6C Offset: 0x6B58D6C VA: 0x6B58D6C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6B5922C Offset: 0x6B5922C VA: 0x6B5922C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6B59230 Offset: 0x6B59230 VA: 0x6B59230 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6B598F0 Offset: 0x6B598F0 VA: 0x6B598F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6B598F8 Offset: 0x6B598F8 VA: 0x6B598F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6B59938 Offset: 0x6B59938 VA: 0x6B59938 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadOneFileWithRetry>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13856
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public byte[] data; // 0x28
	public UIModelSceneEdit_CDNUpload <>4__this; // 0x30
	private bool <isSucc>5__2; // 0x38
	private float <retryDuration>5__3; // 0x3C
	private int <retryCount>5__4; // 0x40
	private double <recordTime>5__5; // 0x48
	private UnityWebRequest <www>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6B58D40 Offset: 0x6B58D40 VA: 0x6B58D40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6B59940 Offset: 0x6B59940 VA: 0x6B59940 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6B59944 Offset: 0x6B59944 VA: 0x6B59944 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6B59FC0 Offset: 0x6B59FC0 VA: 0x6B59FC0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6B59FC8 Offset: 0x6B59FC8 VA: 0x6B59FC8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6B5A008 Offset: 0x6B5A008 VA: 0x6B5A008 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

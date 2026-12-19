// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDebugUploadder : MonoBehaviour // TypeDefIndex: 20350
{

	// Fields
	private const int RETRY_MAX_COUNT = 3;
	private static FileInfo m_FileInfo; // 0x0
	private static bool m_DuringUpload; // 0x8
	private string m_LatestError; // 0x20
	private static bool m_AutoUploadSuccess; // 0x9

	// Properties
	public static bool DuringUpload { get; }
	public static bool AutoUploadSuccess { get; set; }

	// Methods

	// RVA: 0x3045BA8 Offset: 0x3045BA8 VA: 0x3045BA8
	public static bool get_DuringUpload() { }

	// RVA: 0x3045C30 Offset: 0x3045C30 VA: 0x3045C30
	public static bool get_AutoUploadSuccess() { }

	// RVA: 0x3045CB8 Offset: 0x3045CB8 VA: 0x3045CB8
	public static void set_AutoUploadSuccess(bool value) { }

	// RVA: 0x3045D58 Offset: 0x3045D58 VA: 0x3045D58
	public static void AutoTaskDebugUpload(FileInfo fileInfo) { }

	// RVA: 0x3045DC4 Offset: 0x3045DC4 VA: 0x3045DC4
	public static void DebugUpload(FileInfo fileInfo, ECloudStorage.ClientDebuggerType type, bool showTips = true, bool isAutoUpload = false) { }

	// RVA: 0x30460E8 Offset: 0x30460E8 VA: 0x30460E8
	private void ProcessUpload(ECloudStorage.ClientDebuggerType type, bool showTips, bool isAutoUpload) { }

	[IteratorStateMachine]
	// RVA: 0x3046674 Offset: 0x3046674 VA: 0x3046674
	private IEnumerator UploadOneFileWithRetry(string url, byte[] data, bool deleteAfterSuccess, bool showTips, bool isAutoUpload) { }

	// RVA: 0x30467C8 Offset: 0x30467C8 VA: 0x30467C8
	private void OnDestroy() { }

	// RVA: 0x3046858 Offset: 0x3046858 VA: 0x3046858
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 20348
{

	// Fields
	public UIDebugUploadder <>4__this; // 0x10
	public byte[] data; // 0x18
	public bool showTips; // 0x20
	public bool isAutoUpload; // 0x21

	// Methods

	// RVA: 0x304666C Offset: 0x304666C VA: 0x304666C
	public void .ctor() { }

	// RVA: 0x30468C4 Offset: 0x30468C4 VA: 0x30468C4
	internal void <ProcessUpload>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadOneFileWithRetry>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20349
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public byte[] data; // 0x28
	public UIDebugUploadder <>4__this; // 0x30
	public bool isAutoUpload; // 0x38
	public bool showTips; // 0x39
	public bool deleteAfterSuccess; // 0x3A
	private bool <isSucc>5__2; // 0x3B
	private float <retryDuration>5__3; // 0x3C
	private int <retryCount>5__4; // 0x40
	private UnityWebRequest <www>5__5; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x304679C Offset: 0x304679C VA: 0x304679C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3046A44 Offset: 0x3046A44 VA: 0x3046A44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3046A48 Offset: 0x3046A48 VA: 0x3046A48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3047130 Offset: 0x3047130 VA: 0x3047130 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3047138 Offset: 0x3047138 VA: 0x3047138 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3047178 Offset: 0x3047178 VA: 0x3047178 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

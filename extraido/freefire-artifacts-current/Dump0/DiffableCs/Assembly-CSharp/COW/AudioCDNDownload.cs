// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AudioCDNDownload : MonoBehaviour // TypeDefIndex: 18239
{

	// Fields
	private string m_CDNAddr; // 0x20
	public string m_DestCDNURL; // 0x28
	public AudioType m_AudioType; // 0x30
	private Action<bool, uint, AudioClip> m_OnDownloadCallback; // 0x38

	// Methods

	// RVA: 0x26C3124 Offset: 0x26C3124 VA: 0x26C3124
	private void Awake() { }

	// RVA: 0x26C31FC Offset: 0x26C31FC VA: 0x26C31FC
	public void PlayAudioFile(string url, uint id, Action<bool, uint, AudioClip> onDownloadCallback, AudioType audioType = 13) { }

	[IteratorStateMachine]
	// RVA: 0x26C3380 Offset: 0x26C3380 VA: 0x26C3380
	private IEnumerator PlayAudioFileCoroutine(string url, uint id) { }

	[IteratorStateMachine]
	// RVA: 0x26C348C Offset: 0x26C348C VA: 0x26C348C
	private IEnumerator PlayFromLocalFile(string filePath, uint id) { }

	[IteratorStateMachine]
	// RVA: 0x26C3598 Offset: 0x26C3598 VA: 0x26C3598
	private IEnumerator DownloadAndPlayFile(string filePath, uint id) { }

	// RVA: 0x26C36A4 Offset: 0x26C36A4 VA: 0x26C36A4
	private void OnDownloadRes(bool success, uint id, AudioClip clip) { }

	// RVA: 0x26C3754 Offset: 0x26C3754 VA: 0x26C3754
	public void Reset() { }

	// RVA: 0x26C37B8 Offset: 0x26C37B8 VA: 0x26C37B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownloadAndPlayFile>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18236
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioCDNDownload <>4__this; // 0x20
	public string filePath; // 0x28
	public uint id; // 0x30
	private UnityWebRequest <www>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26C3678 Offset: 0x26C3678 VA: 0x26C3678
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26C37C8 Offset: 0x26C37C8 VA: 0x26C37C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26C394C Offset: 0x26C394C VA: 0x26C394C Slot: 6
	private bool MoveNext() { }

	// RVA: 0x26C43CC Offset: 0x26C43CC VA: 0x26C43CC
	private void <>m__Finally1() { }

	// RVA: 0x26C44AC Offset: 0x26C44AC VA: 0x26C44AC
	private void <>m__Finally2() { }

	[DebuggerHidden]
	// RVA: 0x26C45C0 Offset: 0x26C45C0 VA: 0x26C45C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26C45C8 Offset: 0x26C45C8 VA: 0x26C45C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26C4608 Offset: 0x26C4608 VA: 0x26C4608 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAudioFileCoroutine>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18237
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public AudioCDNDownload <>4__this; // 0x28
	public uint id; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26C3460 Offset: 0x26C3460 VA: 0x26C3460
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26C4610 Offset: 0x26C4610 VA: 0x26C4610 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26C4614 Offset: 0x26C4614 VA: 0x26C4614 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26C47D0 Offset: 0x26C47D0 VA: 0x26C47D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26C47D8 Offset: 0x26C47D8 VA: 0x26C47D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26C4818 Offset: 0x26C4818 VA: 0x26C4818 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayFromLocalFile>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18238
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string filePath; // 0x20
	public AudioCDNDownload <>4__this; // 0x28
	public uint id; // 0x30
	private UnityWebRequest <www>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26C356C Offset: 0x26C356C VA: 0x26C356C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26C4820 Offset: 0x26C4820 VA: 0x26C4820 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26C4918 Offset: 0x26C4918 VA: 0x26C4918 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x26C4FD0 Offset: 0x26C4FD0 VA: 0x26C4FD0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x26C50E4 Offset: 0x26C50E4 VA: 0x26C50E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26C50EC Offset: 0x26C50EC VA: 0x26C50EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26C512C Offset: 0x26C512C VA: 0x26C512C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

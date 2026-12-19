// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public class ReplayKitDefaultPlatform : MonoBehaviour, INativeService // TypeDefIndex: 1038
{

	// Fields
	private INativeCallbackListener m_listener; // 0x20
	private bool m_isRecording; // 0x28
	private bool m_isPreviewAvailable; // 0x29
	private string m_previewVideoFile; // 0x30

	// Methods

	// RVA: 0x17C9D54 Offset: 0x17C9D54 VA: 0x17C9D54 Slot: 4
	public void Initialise(INativeCallbackListener listener) { }

	// RVA: 0x17C9E48 Offset: 0x17C9E48 VA: 0x17C9E48 Slot: 8
	public bool IsCameraEnabled() { }

	// RVA: 0x17C9E50 Offset: 0x17C9E50 VA: 0x17C9E50 Slot: 7
	public bool IsPreviewAvailable() { }

	// RVA: 0x17C9E58 Offset: 0x17C9E58 VA: 0x17C9E58 Slot: 6
	public bool IsRecording() { }

	// RVA: 0x17C9E40 Offset: 0x17C9E40 VA: 0x17C9E40 Slot: 5
	public bool IsRecordingAPIAvailable() { }

	// RVA: 0x17C9E60 Offset: 0x17C9E60 VA: 0x17C9E60 Slot: 9
	public bool IsExistVideo(string filePath) { }

	// RVA: 0x17C9E68 Offset: 0x17C9E68 VA: 0x17C9E68 Slot: 10
	public void SetMicrophoneStatus(bool enable) { }

	// RVA: 0x17C9E6C Offset: 0x17C9E6C VA: 0x17C9E6C Slot: 11
	public void SetRecordingUIVisibility(bool show) { }

	// RVA: 0x17C9F00 Offset: 0x17C9F00 VA: 0x17C9F00 Slot: 12
	public void PrepareRecording() { }

	// RVA: 0x17C9F94 Offset: 0x17C9F94 VA: 0x17C9F94 Slot: 13
	public void StartRecording(string video_path) { }

	// RVA: 0x17CA06C Offset: 0x17CA06C VA: 0x17CA06C Slot: 14
	public void SetAudio(string filePath, int sampleRate, int channels) { }

	// RVA: 0x17CA070 Offset: 0x17CA070 VA: 0x17CA070 Slot: 15
	public void WriteAudio(float[] data, int channels) { }

	// RVA: 0x17CA074 Offset: 0x17CA074 VA: 0x17CA074 Slot: 16
	public void WriteRecordoPauseTime(long microsecond) { }

	// RVA: 0x17CA078 Offset: 0x17CA078 VA: 0x17CA078 Slot: 17
	public void StopRecording(string sandbox_video_path) { }

	// RVA: 0x17CA1C0 Offset: 0x17CA1C0 VA: 0x17CA1C0 Slot: 18
	public bool Preview() { }

	// RVA: 0x17CA1C8 Offset: 0x17CA1C8 VA: 0x17CA1C8 Slot: 19
	public bool Discard(string filePath) { }

	// RVA: 0x17CA1D4 Offset: 0x17CA1D4 VA: 0x17CA1D4 Slot: 20
	public bool Discard() { }

	// RVA: 0x17CA1E0 Offset: 0x17CA1E0 VA: 0x17CA1E0 Slot: 21
	public string GetPreviewFilePath() { }

	// RVA: 0x17CA1FC Offset: 0x17CA1FC VA: 0x17CA1FC Slot: 22
	public void SavePreview(string filename, string outputPath) { }

	[IteratorStateMachine]
	// RVA: 0x17CA290 Offset: 0x17CA290 VA: 0x17CA290
	private IEnumerator SavingVideo(string filename) { }

	// RVA: 0x17CA348 Offset: 0x17CA348 VA: 0x17CA348 Slot: 23
	public void SharePreview(string text, string subject) { }

	// RVA: 0x17CA418 Offset: 0x17CA418 VA: 0x17CA418 Slot: 24
	public void DiscardVideo(string filePath) { }

	// RVA: 0x17CA4DC Offset: 0x17CA4DC VA: 0x17CA4DC Slot: 25
	public void PreviewVideo(string input) { }

	// RVA: 0x17CA61C Offset: 0x17CA61C VA: 0x17CA61C Slot: 26
	public void GetThumbnail(string input, int kind, string output) { }

	// RVA: 0x17CA6F0 Offset: 0x17CA6F0 VA: 0x17CA6F0 Slot: 27
	public void GetVideoInfo(string filePath) { }

	// RVA: 0x17CA7F4 Offset: 0x17CA7F4 VA: 0x17CA7F4
	public string GetDeviceHardWare() { }

	// RVA: 0x17CA7FC Offset: 0x17CA7FC VA: 0x17CA7FC Slot: 28
	public void PreviewVideoFinish() { }

	// RVA: 0x17CA800 Offset: 0x17CA800 VA: 0x17CA800
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SavingVideo>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1037
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ReplayKitDefaultPlatform <>4__this; // 0x20
	public string filename; // 0x28
	private int <progress>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17CA31C Offset: 0x17CA31C VA: 0x17CA31C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17CA864 Offset: 0x17CA864 VA: 0x17CA864 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17CA868 Offset: 0x17CA868 VA: 0x17CA868 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17CAB58 Offset: 0x17CAB58 VA: 0x17CAB58 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17CAB60 Offset: 0x17CAB60 VA: 0x17CAB60 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17CABA0 Offset: 0x17CABA0 VA: 0x17CABA0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit
internal class ReplayKitInternal : SingletonPattern<ReplayKitInternal>, INativeCallbackListener // TypeDefIndex: 1022
{

	// Fields
	private INativeService m_service; // 0x38
	private ReplayKitDelegates.OnRecordActionCallback m_InitialiseCallback; // 0x40
	private ReplayKitDelegates.OnRecordActionCallback m_startRecordCallback; // 0x48
	private ReplayKitDelegates.OnRecordActionCallback m_stopRecordCallback; // 0x50
	private ReplayKitDelegates.OnRecordActionCallback m_stopRecordAvailableCallback; // 0x58
	private ReplayKitDelegates.OnRecordActionCallback m_saveVideoCallback; // 0x60
	private ReplayKitDelegates.OnRecordActionCallback m_discardVideoCallback; // 0x68
	private ReplayKitDelegates.OnRecordActionCallback m_previewVideoCallback; // 0x70
	private ReplayKitDelegates.OnVideoMuxerActionCallback m_muxerVideoCallback; // 0x78
	private ReplayKitDelegates.OnThumbnailCallback m_thumbnailCallback; // 0x80
	private ReplayKitDelegates.OnVideoInfoCallback m_videoInfoCallback; // 0x88
	private ReplayKitDelegates.OnAudioEncodeProgressCallback m_audioEncodeProgressCallback; // 0x90
	private bool m_audioListenerStatus; // 0x98
	private bool m_isInitialised; // 0x99
	[CompilerGenerated]
	private ReplayKitRecordingState <recordingState>k__BackingField; // 0x9C

	// Properties
	public ReplayKitRecordingState recordingState { get; set; }

	// Methods

	// RVA: 0x17C580C Offset: 0x17C580C VA: 0x17C580C
	protected static extern int UnityShouldAutorotate() { }

	[CompilerGenerated]
	// RVA: 0x17C5810 Offset: 0x17C5810 VA: 0x17C5810
	public ReplayKitRecordingState get_recordingState() { }

	[CompilerGenerated]
	// RVA: 0x17C5818 Offset: 0x17C5818 VA: 0x17C5818
	public void set_recordingState(ReplayKitRecordingState value) { }

	// RVA: 0x17C5820 Offset: 0x17C5820 VA: 0x17C5820
	public void RegisterMuxerAction(ReplayKitDelegates.OnVideoMuxerActionCallback callback) { }

	// RVA: 0x17C58D4 Offset: 0x17C58D4 VA: 0x17C58D4
	public void UnregisterMuxerAction(ReplayKitDelegates.OnVideoMuxerActionCallback callback) { }

	// RVA: 0x17C5988 Offset: 0x17C5988 VA: 0x17C5988
	public void RegisterAudioEncodeAction(ReplayKitDelegates.OnAudioEncodeProgressCallback callback) { }

	// RVA: 0x17C5A3C Offset: 0x17C5A3C VA: 0x17C5A3C
	public void UnregisterAudioEncodeAction(ReplayKitDelegates.OnAudioEncodeProgressCallback callback) { }

	// RVA: 0x17C5AF0 Offset: 0x17C5AF0 VA: 0x17C5AF0
	public void Initialise(ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x17C5BCC Offset: 0x17C5BCC VA: 0x17C5BCC
	public bool IsInitialised() { }

	// RVA: 0x17C5BD4 Offset: 0x17C5BD4 VA: 0x17C5BD4
	public bool IsRecordingAPIAvailable() { }

	// RVA: 0x17C5CA4 Offset: 0x17C5CA4 VA: 0x17C5CA4
	public bool IsCameraEnabled() { }

	// RVA: 0x17C5D74 Offset: 0x17C5D74 VA: 0x17C5D74
	public bool IsRecording() { }

	// RVA: 0x17C5E44 Offset: 0x17C5E44 VA: 0x17C5E44
	public bool IsMicrophoneEnabled() { }

	// RVA: 0x17C5E54 Offset: 0x17C5E54 VA: 0x17C5E54
	public bool IsPreviewAvailable() { }

	// RVA: 0x17C5F24 Offset: 0x17C5F24 VA: 0x17C5F24
	public bool IsExistVideo(string filePath) { }

	// RVA: 0x17C5FE8 Offset: 0x17C5FE8 VA: 0x17C5FE8
	public void SetRecordingUIVisibility(bool visible) { }

	// RVA: 0x17C60AC Offset: 0x17C60AC VA: 0x17C60AC
	public void PrepareRecording() { }

	// RVA: 0x17C61F8 Offset: 0x17C61F8 VA: 0x17C61F8
	public void StartRecording(string video_path, ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x17C62F0 Offset: 0x17C62F0 VA: 0x17C62F0
	public void StopRecording(string sandbox_video_path, ReplayKitDelegates.OnRecordActionCallback stopCallback, ReplayKitDelegates.OnRecordActionCallback recordAvailableCallback) { }

	// RVA: 0x17C640C Offset: 0x17C640C VA: 0x17C640C
	public bool Preview() { }

	// RVA: 0x17C64DC Offset: 0x17C64DC VA: 0x17C64DC
	public string GetPreviewFilePath() { }

	// RVA: 0x17C65AC Offset: 0x17C65AC VA: 0x17C65AC
	public bool Discard(string filePath) { }

	// RVA: 0x17C6670 Offset: 0x17C6670 VA: 0x17C6670
	public void SavePreview(string filename, string outputPath, ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x17C6780 Offset: 0x17C6780 VA: 0x17C6780
	public void SharePreview(string text, string subject) { }

	// RVA: 0x17C6854 Offset: 0x17C6854 VA: 0x17C6854
	public void SetVideoQuality(VideoQuality quality) { }

	// RVA: 0x17C6904 Offset: 0x17C6904 VA: 0x17C6904
	public void GetVideoInfo(string filePath, ReplayKitDelegates.OnVideoInfoCallback callback) { }

	// RVA: 0x17C69FC Offset: 0x17C69FC VA: 0x17C69FC
	public void DiscardVideo(string filePath, ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x17C6B38 Offset: 0x17C6B38 VA: 0x17C6B38
	public void PreviewVideo(string filePath, ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x17C6C74 Offset: 0x17C6C74 VA: 0x17C6C74
	public void PreviewVideoFinish() { }

	// RVA: 0x17C6D44 Offset: 0x17C6D44 VA: 0x17C6D44
	public void GetThumbnail(string input, int kind, string output, ReplayKitDelegates.OnThumbnailCallback callback) { }

	// RVA: 0x17C6E58 Offset: 0x17C6E58 VA: 0x17C6E58
	public void SetAudio(string filePath, int sampleRate, int channels) { }

	// RVA: 0x17C6F34 Offset: 0x17C6F34 VA: 0x17C6F34
	public void WriteAudio(float[] data, int channels) { }

	// RVA: 0x17C7008 Offset: 0x17C7008 VA: 0x17C7008
	public void WriteRecordoPauseTime(long microsecond) { }

	// RVA: 0x17C70CC Offset: 0x17C70CC VA: 0x17C70CC
	public string GetDeviceHardWare() { }

	// RVA: 0x17C70D4 Offset: 0x17C70D4 VA: 0x17C70D4 Slot: 10
	protected override void Init() { }

	// RVA: 0x17C720C Offset: 0x17C720C VA: 0x17C720C
	private void OnApplicationPause(bool pauseStatus) { }

	// RVA: 0x17C734C Offset: 0x17C734C VA: 0x17C734C Slot: 11
	public void OnInitialiseSuccess() { }

	// RVA: 0x17C73D4 Offset: 0x17C73D4 VA: 0x17C73D4 Slot: 12
	public void OnInitialiseFailed(string message) { }

	// RVA: 0x17C74B8 Offset: 0x17C74B8 VA: 0x17C74B8 Slot: 13
	public void OnRecordingStarted() { }

	// RVA: 0x17C754C Offset: 0x17C754C VA: 0x17C754C Slot: 14
	public void OnRecordingStopped() { }

	// RVA: 0x17C75E8 Offset: 0x17C75E8 VA: 0x17C75E8 Slot: 15
	public void OnRecordingFailed(string message) { }

	// RVA: 0x17C76D0 Offset: 0x17C76D0 VA: 0x17C76D0 Slot: 16
	public void OnRecordingAvailable(string message) { }

	// RVA: 0x17C77C8 Offset: 0x17C77C8 VA: 0x17C77C8 Slot: 17
	public void OnPreviewOpened() { }

	// RVA: 0x17C77CC Offset: 0x17C77CC VA: 0x17C77CC Slot: 18
	public void OnPreviewClosed() { }

	// RVA: 0x17C77D0 Offset: 0x17C77D0 VA: 0x17C77D0
	public void OnPreviewPlayed() { }

	// RVA: 0x17C77D4 Offset: 0x17C77D4 VA: 0x17C77D4 Slot: 19
	public void OnPreviewShared() { }

	// RVA: 0x17C77D8 Offset: 0x17C77D8 VA: 0x17C77D8 Slot: 20
	public void OnPreviewSaveScuessed(string filePath) { }

	// RVA: 0x17C78CC Offset: 0x17C78CC VA: 0x17C78CC Slot: 21
	public void OnPreviewSaveFailed(string error) { }

	// RVA: 0x17C79B4 Offset: 0x17C79B4 VA: 0x17C79B4 Slot: 22
	public void OnPreviewVideo(string filePath) { }

	// RVA: 0x17C7A98 Offset: 0x17C7A98 VA: 0x17C7A98 Slot: 23
	public void OnDiscardVideo(string filePath) { }

	// RVA: 0x17C7B7C Offset: 0x17C7B7C VA: 0x17C7B7C Slot: 24
	public void OnThumbnail(string input, string output) { }

	// RVA: 0x17C7C9C Offset: 0x17C7C9C VA: 0x17C7C9C Slot: 25
	public void OnVideoInfo(string filePath, string size, string duration) { }

	// RVA: 0x17C7DD0 Offset: 0x17C7DD0 VA: 0x17C7DD0 Slot: 26
	public void OnVideoMuxerStart() { }

	// RVA: 0x17C7E50 Offset: 0x17C7E50 VA: 0x17C7E50 Slot: 27
	public void OnVideoMuxerProgress(int iValue) { }

	// RVA: 0x17C7F28 Offset: 0x17C7F28 VA: 0x17C7F28 Slot: 28
	public void OnVideoMuxerEnd() { }

	// RVA: 0x17C7FA8 Offset: 0x17C7FA8 VA: 0x17C7FA8 Slot: 29
	public void OnAudioEncodeProgress(int iValue) { }

	// RVA: 0x17C73CC Offset: 0x17C73CC VA: 0x17C73CC
	private void Dispatch(Action action) { }

	// RVA: 0x17C8148 Offset: 0x17C8148 VA: 0x17C8148
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17C81EC Offset: 0x17C81EC VA: 0x17C81EC
	private void <OnInitialiseSuccess>b__52_0() { }

	[CompilerGenerated]
	// RVA: 0x17C8264 Offset: 0x17C8264 VA: 0x17C8264
	private void <OnRecordingStarted>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x17C82DC Offset: 0x17C82DC VA: 0x17C82DC
	private void <OnRecordingStopped>b__55_0() { }

	[CompilerGenerated]
	// RVA: 0x17C8354 Offset: 0x17C8354 VA: 0x17C8354
	private void <OnVideoMuxerStart>b__68_0() { }

	[CompilerGenerated]
	// RVA: 0x17C8378 Offset: 0x17C8378 VA: 0x17C8378
	private void <OnVideoMuxerEnd>b__70_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 1011
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string message; // 0x18

	// Methods

	// RVA: 0x17C74B0 Offset: 0x17C74B0 VA: 0x17C74B0
	public void .ctor() { }

	// RVA: 0x17C839C Offset: 0x17C839C VA: 0x17C839C
	internal void <OnInitialiseFailed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 1012
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string message; // 0x18

	// Methods

	// RVA: 0x17C76C8 Offset: 0x17C76C8 VA: 0x17C76C8
	public void .ctor() { }

	// RVA: 0x17C83FC Offset: 0x17C83FC VA: 0x17C83FC
	internal void <OnRecordingFailed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 1013
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string message; // 0x18

	// Methods

	// RVA: 0x17C77C0 Offset: 0x17C77C0 VA: 0x17C77C0
	public void .ctor() { }

	// RVA: 0x17C8458 Offset: 0x17C8458 VA: 0x17C8458
	internal void <OnRecordingAvailable>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 1014
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string filePath; // 0x18

	// Methods

	// RVA: 0x17C78C4 Offset: 0x17C78C4 VA: 0x17C78C4
	public void .ctor() { }

	// RVA: 0x17C84B4 Offset: 0x17C84B4 VA: 0x17C84B4
	internal void <OnPreviewSaveScuessed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 1015
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string error; // 0x18

	// Methods

	// RVA: 0x17C79AC Offset: 0x17C79AC VA: 0x17C79AC
	public void .ctor() { }

	// RVA: 0x17C8510 Offset: 0x17C8510 VA: 0x17C8510
	internal void <OnPreviewSaveFailed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 1016
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string filePath; // 0x18

	// Methods

	// RVA: 0x17C7A90 Offset: 0x17C7A90 VA: 0x17C7A90
	public void .ctor() { }

	// RVA: 0x17C856C Offset: 0x17C856C VA: 0x17C856C
	internal void <OnPreviewVideo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 1017
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string filePath; // 0x18

	// Methods

	// RVA: 0x17C7B74 Offset: 0x17C7B74 VA: 0x17C7B74
	public void .ctor() { }

	// RVA: 0x17C8630 Offset: 0x17C8630 VA: 0x17C8630
	internal void <OnDiscardVideo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 1018
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string input; // 0x18
	public string output; // 0x20

	// Methods

	// RVA: 0x17C7C94 Offset: 0x17C7C94 VA: 0x17C7C94
	public void .ctor() { }

	// RVA: 0x17C86F4 Offset: 0x17C86F4 VA: 0x17C86F4
	internal void <OnThumbnail>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 1019
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public string filePath; // 0x18
	public string size; // 0x20
	public string duration; // 0x28

	// Methods

	// RVA: 0x17C7DC8 Offset: 0x17C7DC8 VA: 0x17C7DC8
	public void .ctor() { }

	// RVA: 0x17C8758 Offset: 0x17C8758 VA: 0x17C8758
	internal void <OnVideoInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 1020
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public int iValue; // 0x18

	// Methods

	// RVA: 0x17C7F20 Offset: 0x17C7F20 VA: 0x17C7F20
	public void .ctor() { }

	// RVA: 0x17C87C0 Offset: 0x17C87C0 VA: 0x17C87C0
	internal void <OnVideoMuxerProgress>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 1021
{

	// Fields
	public ReplayKitInternal <>4__this; // 0x10
	public int iValue; // 0x18

	// Methods

	// RVA: 0x17C8078 Offset: 0x17C8078 VA: 0x17C8078
	public void .ctor() { }

	// RVA: 0x17C87F8 Offset: 0x17C87F8 VA: 0x17C87F8
	internal void <OnAudioEncodeProgress>b__0() { }
}

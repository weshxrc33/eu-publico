// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public abstract class ReplayKitIOS : MonoBehaviour, INativeService // TypeDefIndex: 1039
{

	// Fields
	protected INativeCallbackListener m_listener; // 0x20
	protected bool m_isMicrophoneEnabeld; // 0x28

	// Methods

	// RVA: 0x17CABA8 Offset: 0x17CABA8 VA: 0x17CABA8
	protected static extern void replaykit_prepareRecording() { }

	// RVA: 0x17CABAC Offset: 0x17CABAC VA: 0x17CABAC
	protected static extern void replaykit_startRecording(int quality) { }

	// RVA: 0x17CABB0 Offset: 0x17CABB0 VA: 0x17CABB0
	protected static extern void replaykit_stopRecording() { }

	// RVA: 0x17CABB4 Offset: 0x17CABB4 VA: 0x17CABB4
	protected static extern string replaykit_getPreviewFilePath() { }

	// RVA: 0x17CABE8 Offset: 0x17CABE8 VA: 0x17CABE8
	protected static extern bool replaykit_isAPIAvailable() { }

	// RVA: 0x17CAC04 Offset: 0x17CAC04 VA: 0x17CAC04
	protected static extern bool replaykit_isRecording() { }

	// RVA: 0x17CAC20 Offset: 0x17CAC20 VA: 0x17CAC20
	protected static extern bool replaykit_isPreviewAvailable() { }

	// RVA: 0x17CAC3C Offset: 0x17CAC3C VA: 0x17CAC3C
	protected static extern bool replaykit_isExistVideo(string path) { }

	// RVA: 0x17CAC74 Offset: 0x17CAC74 VA: 0x17CAC74
	protected static extern bool replaykit_previewRecording() { }

	// RVA: 0x17CAC90 Offset: 0x17CAC90 VA: 0x17CAC90
	protected static extern void replaykit_sharePreview(string text, string subject) { }

	// RVA: 0x17CACD8 Offset: 0x17CACD8 VA: 0x17CACD8
	protected static extern void replaykit_savePreview(string filename) { }

	// RVA: 0x17CAD00 Offset: 0x17CAD00 VA: 0x17CAD00
	protected static extern bool replaykit_discardRecording(string path) { }

	// RVA: 0x17CAD38 Offset: 0x17CAD38 VA: 0x17CAD38
	protected static extern void replaykit_setRecordingUIVisibility(bool visible) { }

	// RVA: 0x17CAD3C Offset: 0x17CAD3C VA: 0x17CAD3C
	protected static extern void replaykit_setMicrophoneStatus(bool isEnabled) { }

	// RVA: 0x17CAD40 Offset: 0x17CAD40 VA: 0x17CAD40
	protected static extern void replaykit_discardvideo(string path) { }

	// RVA: 0x17CAD68 Offset: 0x17CAD68 VA: 0x17CAD68
	protected static extern void replaykit_getThumbnail(string input, string output) { }

	// RVA: 0x17CADB0 Offset: 0x17CADB0 VA: 0x17CADB0
	protected static extern void replaykit_getvideoInfo(string path) { }

	// RVA: 0x17CADD8 Offset: 0x17CADD8 VA: 0x17CADD8
	protected static extern void replaykit_previewvideo(string path) { }

	// RVA: 0x17CAE00 Offset: 0x17CAE00 VA: 0x17CAE00
	protected static extern void replaykit_previewvideofinsh() { }

	// RVA: 0x17CAE04 Offset: 0x17CAE04 VA: 0x17CAE04 Slot: 4
	public void Initialise(INativeCallbackListener listener) { }

	//  Slot: 29
	public abstract bool IsRecordingAPIAvailable();

	//  Slot: 30
	public abstract bool IsRecording();

	//  Slot: 31
	public abstract bool IsPreviewAvailable();

	// RVA: 0x17CAF04 Offset: 0x17CAF04 VA: 0x17CAF04 Slot: 9
	public bool IsExistVideo(string filePath) { }

	//  Slot: 32
	public abstract void PrepareRecording();

	//  Slot: 33
	public abstract void StartRecording(string video_path);

	//  Slot: 34
	public abstract void StopRecording(string sandbox_video_path);

	//  Slot: 35
	public abstract bool Preview();

	//  Slot: 36
	public abstract bool Discard(string path);

	//  Slot: 37
	public abstract bool Discard();

	//  Slot: 38
	public abstract string GetPreviewFilePath();

	//  Slot: 39
	public abstract void SavePreview(string filename, string outputPath);

	//  Slot: 40
	public abstract void SharePreview(string text, string subject);

	//  Slot: 41
	public abstract void SetRecordingUIVisibility(bool visible);

	// RVA: 0x17CAF64 Offset: 0x17CAF64 VA: 0x17CAF64 Slot: 14
	public void SetAudio(string filePath, int sampleRate, int channels) { }

	// RVA: 0x17CAF68 Offset: 0x17CAF68 VA: 0x17CAF68 Slot: 15
	public void WriteAudio(float[] data, int channels) { }

	// RVA: 0x17CAF6C Offset: 0x17CAF6C VA: 0x17CAF6C Slot: 16
	public void WriteRecordoPauseTime(long microsecond) { }

	// RVA: 0x17CAF70 Offset: 0x17CAF70 VA: 0x17CAF70 Slot: 42
	public virtual void SetMicrophoneStatus(bool enable) { }

	// RVA: 0x17CAF78 Offset: 0x17CAF78 VA: 0x17CAF78 Slot: 8
	public bool IsCameraEnabled() { }

	//  Slot: 43
	public abstract void DiscardVideo(string filePath);

	//  Slot: 44
	public abstract void PreviewVideo(string filePath);

	//  Slot: 45
	public abstract void GetThumbnail(string input, int kind, string output);

	//  Slot: 46
	public abstract void GetVideoInfo(string filePath);

	//  Slot: 47
	public abstract void PreviewVideoFinish();

	// RVA: 0x17CAF80 Offset: 0x17CAF80 VA: 0x17CAF80
	public void OnReplayKitRecordingStopped(string message) { }

	// RVA: 0x17CB050 Offset: 0x17CB050 VA: 0x17CB050
	public void OnReplayKitRecordingStarted(string message) { }

	// RVA: 0x17CB120 Offset: 0x17CB120 VA: 0x17CB120
	public void OnReplayKitSaveToGalleryScuess(string message) { }

	// RVA: 0x17CB1E4 Offset: 0x17CB1E4 VA: 0x17CB1E4
	public void OnReplayKitSaveToGalleryFailed(string message) { }

	// RVA: 0x17CB2A8 Offset: 0x17CB2A8 VA: 0x17CB2A8
	public void OnReplayKitRecordingAvailable(string message) { }

	// RVA: 0x17CB36C Offset: 0x17CB36C VA: 0x17CB36C
	public void OnReplayKitRecordingFailed(string message) { }

	// RVA: 0x17CB430 Offset: 0x17CB430 VA: 0x17CB430
	public void OnReplayKitRecordingUIStartAction(string message) { }

	// RVA: 0x17CB434 Offset: 0x17CB434 VA: 0x17CB434
	public void OnReplayKitRecordingUIStopAction(string message) { }

	// RVA: 0x17CB438 Offset: 0x17CB438 VA: 0x17CB438
	public void OnReplayKitDiscardVideoFinished(string message) { }

	// RVA: 0x17CB4FC Offset: 0x17CB4FC VA: 0x17CB4FC
	public void OnReplayKitGetThumbnail(string message) { }

	// RVA: 0x17CB6C4 Offset: 0x17CB6C4 VA: 0x17CB6C4
	public void OnReplayKitGetVideoInfo(string message) { }

	// RVA: 0x17CB898 Offset: 0x17CB898 VA: 0x17CB898
	public void OnReplayKitPreviewVideo(string message) { }

	// RVA: 0x17CB95C Offset: 0x17CB95C VA: 0x17CB95C
	protected void .ctor() { }
}

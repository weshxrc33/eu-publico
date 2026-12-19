// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public interface INativeService // TypeDefIndex: 1034
{

	// Methods

	//  Slot: 0
	public abstract void Initialise(INativeCallbackListener listener);

	//  Slot: 1
	public abstract bool IsRecordingAPIAvailable();

	//  Slot: 2
	public abstract bool IsRecording();

	//  Slot: 3
	public abstract bool IsPreviewAvailable();

	//  Slot: 4
	public abstract bool IsCameraEnabled();

	//  Slot: 5
	public abstract bool IsExistVideo(string filePath);

	//  Slot: 6
	public abstract void SetMicrophoneStatus(bool enable);

	//  Slot: 7
	public abstract void SetRecordingUIVisibility(bool show);

	//  Slot: 8
	public abstract void PrepareRecording();

	//  Slot: 9
	public abstract void StartRecording(string video_path);

	//  Slot: 10
	public abstract void SetAudio(string filePath, int sampleRate, int channels);

	//  Slot: 11
	public abstract void WriteAudio(float[] data, int channels);

	//  Slot: 12
	public abstract void WriteRecordoPauseTime(long millisecond);

	//  Slot: 13
	public abstract void StopRecording(string sandbox_video_path);

	//  Slot: 14
	public abstract bool Preview();

	//  Slot: 15
	public abstract bool Discard(string filePath);

	//  Slot: 16
	public abstract bool Discard();

	//  Slot: 17
	public abstract string GetPreviewFilePath();

	//  Slot: 18
	public abstract void SavePreview(string filename, string outputPath);

	//  Slot: 19
	public abstract void SharePreview(string text, string subject);

	//  Slot: 20
	public abstract void DiscardVideo(string filePath);

	//  Slot: 21
	public abstract void PreviewVideo(string filePath);

	//  Slot: 22
	public abstract void GetThumbnail(string input, int kind, string output);

	//  Slot: 23
	public abstract void GetVideoInfo(string filePath);

	//  Slot: 24
	public abstract void PreviewVideoFinish();
}

// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public interface INativeCallbackListener // TypeDefIndex: 1033
{

	// Methods

	//  Slot: 0
	public abstract void OnInitialiseSuccess();

	//  Slot: 1
	public abstract void OnInitialiseFailed(string message);

	//  Slot: 2
	public abstract void OnRecordingStarted();

	//  Slot: 3
	public abstract void OnRecordingStopped();

	//  Slot: 4
	public abstract void OnRecordingFailed(string message);

	//  Slot: 5
	public abstract void OnRecordingAvailable(string message);

	//  Slot: 6
	public abstract void OnPreviewOpened();

	//  Slot: 7
	public abstract void OnPreviewClosed();

	//  Slot: 8
	public abstract void OnPreviewShared();

	//  Slot: 9
	public abstract void OnPreviewSaveScuessed(string filePath);

	//  Slot: 10
	public abstract void OnPreviewSaveFailed(string error);

	//  Slot: 11
	public abstract void OnPreviewVideo(string filePath);

	//  Slot: 12
	public abstract void OnDiscardVideo(string filePath);

	//  Slot: 13
	public abstract void OnThumbnail(string input, string output);

	//  Slot: 14
	public abstract void OnVideoInfo(string filePath, string size, string duration);

	//  Slot: 15
	public abstract void OnVideoMuxerStart();

	//  Slot: 16
	public abstract void OnVideoMuxerProgress(int iValue);

	//  Slot: 17
	public abstract void OnVideoMuxerEnd();

	//  Slot: 18
	public abstract void OnAudioEncodeProgress(int iValue);
}

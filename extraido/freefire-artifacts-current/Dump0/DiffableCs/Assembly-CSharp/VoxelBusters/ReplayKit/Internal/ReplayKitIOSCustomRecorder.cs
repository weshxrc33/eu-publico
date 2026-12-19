// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public class ReplayKitIOSCustomRecorder : ReplayKitIOS // TypeDefIndex: 1040
{

	// Methods

	// RVA: 0x17CB964 Offset: 0x17CB964 VA: 0x17CB964 Slot: 29
	public override bool IsRecordingAPIAvailable() { }

	// RVA: 0x17CB980 Offset: 0x17CB980 VA: 0x17CB980 Slot: 30
	public override bool IsRecording() { }

	// RVA: 0x17CB99C Offset: 0x17CB99C VA: 0x17CB99C Slot: 31
	public override bool IsPreviewAvailable() { }

	// RVA: 0x17CB9B8 Offset: 0x17CB9B8 VA: 0x17CB9B8 Slot: 32
	public override void PrepareRecording() { }

	// RVA: 0x17CB9BC Offset: 0x17CB9BC VA: 0x17CB9BC Slot: 33
	public override void StartRecording(string video_path) { }

	// RVA: 0x17CBAE4 Offset: 0x17CBAE4 VA: 0x17CBAE4 Slot: 34
	public override void StopRecording(string sandbox_video_path) { }

	// RVA: 0x17CBAE8 Offset: 0x17CBAE8 VA: 0x17CBAE8 Slot: 35
	public override bool Preview() { }

	// RVA: 0x17CBB04 Offset: 0x17CBB04 VA: 0x17CBB04 Slot: 36
	public override bool Discard(string path) { }

	// RVA: 0x17CBB40 Offset: 0x17CBB40 VA: 0x17CBB40 Slot: 37
	public override bool Discard() { }

	// RVA: 0x17CBB48 Offset: 0x17CBB48 VA: 0x17CBB48 Slot: 38
	public override string GetPreviewFilePath() { }

	// RVA: 0x17CBB7C Offset: 0x17CBB7C VA: 0x17CBB7C Slot: 39
	public override void SavePreview(string filename, string outputPat) { }

	// RVA: 0x17CBC4C Offset: 0x17CBC4C VA: 0x17CBC4C Slot: 40
	public override void SharePreview(string text, string subject) { }

	// RVA: 0x17CBC98 Offset: 0x17CBC98 VA: 0x17CBC98 Slot: 42
	public override void SetMicrophoneStatus(bool enable) { }

	// RVA: 0x17CBCA4 Offset: 0x17CBCA4 VA: 0x17CBCA4 Slot: 41
	public override void SetRecordingUIVisibility(bool visible) { }

	// RVA: 0x17CBCAC Offset: 0x17CBCAC VA: 0x17CBCAC Slot: 43
	public override void DiscardVideo(string filePath) { }

	// RVA: 0x17CBCD8 Offset: 0x17CBCD8 VA: 0x17CBCD8 Slot: 44
	public override void PreviewVideo(string filePath) { }

	// RVA: 0x17CBD04 Offset: 0x17CBD04 VA: 0x17CBD04 Slot: 45
	public override void GetThumbnail(string input, int kind, string output) { }

	// RVA: 0x17CBD50 Offset: 0x17CBD50 VA: 0x17CBD50 Slot: 46
	public override void GetVideoInfo(string filePath) { }

	// RVA: 0x17CBD7C Offset: 0x17CBD7C VA: 0x17CBD7C Slot: 47
	public override void PreviewVideoFinish() { }

	// RVA: 0x17CBD80 Offset: 0x17CBD80 VA: 0x17CBD80
	public void .ctor() { }
}

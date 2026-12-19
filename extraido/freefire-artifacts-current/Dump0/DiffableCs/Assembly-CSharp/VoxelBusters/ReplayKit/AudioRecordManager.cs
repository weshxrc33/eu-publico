// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit
public class AudioRecordManager : SingletonPattern<AudioRecordManager> // TypeDefIndex: 1005
{

	// Fields
	private AudioRecordManager.RecordState mRecordState; // 0x34
	private const int WAIT_FRAME_HIGH = 30;
	private const int WAIT_FRAME_NORMAL = 60;
	private float[] sample_data; // 0x38
	private int m_WaitFrame; // 0x40
	private long mLastRecordPoint; // 0x48
	private long mResumeTicks; // 0x50
	private AudioListener mAudioListener; // 0x58
	private AudioRecordListener listener; // 0x60

	// Properties
	public bool isRecording { get; }

	// Methods

	// RVA: 0x17C47F4 Offset: 0x17C47F4 VA: 0x17C47F4
	public bool get_isRecording() { }

	// RVA: 0x17C4804 Offset: 0x17C4804 VA: 0x17C4804 Slot: 10
	protected override void Init() { }

	// RVA: 0x17C48AC Offset: 0x17C48AC VA: 0x17C48AC
	public void StartRecord(string filePath) { }

	// RVA: 0x17C4CD8 Offset: 0x17C4CD8 VA: 0x17C4CD8
	public void PauseRecord() { }

	// RVA: 0x17C50CC Offset: 0x17C50CC VA: 0x17C50CC
	public void ResumeRecord() { }

	// RVA: 0x17C50E8 Offset: 0x17C50E8 VA: 0x17C50E8
	private void Update() { }

	// RVA: 0x17C3CEC Offset: 0x17C3CEC VA: 0x17C3CEC
	public void WriteData(float[] data, int channels) { }

	// RVA: 0x17C5510 Offset: 0x17C5510 VA: 0x17C5510
	public void EndRecord() { }

	// RVA: 0x17C55E4 Offset: 0x17C55E4 VA: 0x17C55E4 Slot: 9
	protected override void OnDestroy() { }

	// RVA: 0x17C574C Offset: 0x17C574C VA: 0x17C574C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RecordState // TypeDefIndex: 1004
{

	// Fields
	public int value__; // 0x0
	public const AudioRecordManager.RecordState None = 0;
	public const AudioRecordManager.RecordState Normal = 1;
	public const AudioRecordManager.RecordState Pause = 2;
	public const AudioRecordManager.RecordState Pause_Resume = 3;
}

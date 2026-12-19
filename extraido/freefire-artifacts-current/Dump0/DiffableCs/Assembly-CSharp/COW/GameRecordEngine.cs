// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameRecordEngine : SingletonModule<GameRecordEngine> // TypeDefIndex: 14276
{

	// Fields
	private string m_CurrentMicrophone; // 0x18
	private int m_RecordedSamples; // 0x20
	private AudioClip m_CurrentRecordAudioClip; // 0x28
	private uint m_FinishRecordingDelayCall; // 0x30
	private bool m_IsUsingMicrophone; // 0x34
	private bool m_IsConverting; // 0x35
	private Thread m_ConvertBase64Thread; // 0x38
	public const float ConvertTimeOut = 2;
	private int m_BufferInUse; // 0x40
	private float[] m_PcmDataBuffer; // 0x48
	private float[] m_StereoDataBuffer; // 0x50
	private short[] m_PcmShortBuffer; // 0x58
	private byte[] m_Mp3Buffer; // 0x60
	private byte[] m_Mp3FlushBuffer; // 0x68
	private byte[] m_WavBuffer; // 0x70
	private static readonly int[] _MicPermissions; // 0x0
	[CompilerGenerated]
	private bool <EnableASRDebugSave>k__BackingField; // 0x78

	// Properties
	public bool IsUsingMicrophone { get; }
	public bool IsConverting { get; set; }
	public bool EnableASRDebugSave { get; set; }

	// Methods

	// RVA: 0x77E26E8 Offset: 0x77E26E8 VA: 0x77E26E8
	public bool get_IsUsingMicrophone() { }

	// RVA: 0x77E2740 Offset: 0x77E2740 VA: 0x77E2740
	public bool get_IsConverting() { }

	// RVA: 0x77E27A0 Offset: 0x77E27A0 VA: 0x77E27A0
	public void set_IsConverting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77E2804 Offset: 0x77E2804 VA: 0x77E2804
	public bool get_EnableASRDebugSave() { }

	[CompilerGenerated]
	// RVA: 0x77E280C Offset: 0x77E280C VA: 0x77E280C
	public void set_EnableASRDebugSave(bool value) { }

	// RVA: 0x77E2814 Offset: 0x77E2814 VA: 0x77E2814 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x77E2868 Offset: 0x77E2868 VA: 0x77E2868 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x77E2A6C Offset: 0x77E2A6C VA: 0x77E2A6C Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x77E2AC4 Offset: 0x77E2AC4 VA: 0x77E2AC4
	public bool CheckMicrophoneValid() { }

	// RVA: 0x77E2CDC Offset: 0x77E2CDC VA: 0x77E2CDC
	public void StartRecordingWithRequestPermission(Action SuccessAction) { }

	// RVA: 0x77E2E38 Offset: 0x77E2E38 VA: 0x77E2E38
	public void StartRecordingWithAudioMute() { }

	[IteratorStateMachine]
	// RVA: 0x77E2FEC Offset: 0x77E2FEC VA: 0x77E2FEC
	public IEnumerator StartRecording(int lengthSec, int frequency, Action onMicrophoneReadyAction, Action onFinishAction, Action onFailedAction) { }

	// RVA: 0x77E3118 Offset: 0x77E3118 VA: 0x77E3118
	public void StopRecording() { }

	// RVA: 0x77E334C Offset: 0x77E334C VA: 0x77E334C
	public void StopRecordingNoResumeBGM() { }

	// RVA: 0x77E33C8 Offset: 0x77E33C8 VA: 0x77E33C8
	public void FinishRecording() { }

	// RVA: 0x77E351C Offset: 0x77E351C VA: 0x77E351C
	public byte[] GetCurrentRecordAudioClipData(EAudioDataFormat format, float[] samples, out int audioSize, int frequency, int bitRate = 16, bool isStereo = false) { }

	// RVA: 0x77E3958 Offset: 0x77E3958 VA: 0x77E3958
	public void ConvertRecordAudioClipBase64DataInThread(EAudioDataFormat format, ConvertAudioReturnParams result, int bitRate = 16, bool isStereo = false) { }

	// RVA: 0x77E3E00 Offset: 0x77E3E00 VA: 0x77E3E00
	private void ConvertRecordAudioClipBase64DataInThreadInternal(object obj) { }

	// RVA: 0x77E41D4 Offset: 0x77E41D4 VA: 0x77E41D4
	public void ConvertRecordAudioClipRawData(EAudioDataFormat format, ConvertAudioReturnParams result, int bitRate = 16, bool isStereo = false) { }

	// RVA: 0x77E36A4 Offset: 0x77E36A4 VA: 0x77E36A4
	public byte[] GetRecordAudioClipWAVData(float[] samples, int recordedSamples, out int wavSize, int frequency, bool isStereo = false) { }

	// RVA: 0x77E375C Offset: 0x77E375C VA: 0x77E375C
	public byte[] GetRecordAudioClipMP3Data(float[] samples, int recordedSamples, out int mp3Size, int bitRate, int frequency, bool isStereo = false) { }

	// RVA: 0x77E319C Offset: 0x77E319C VA: 0x77E319C
	public void ResumeTeamVoiceAndRecoverBGM() { }

	// RVA: 0x77E29DC Offset: 0x77E29DC VA: 0x77E29DC
	public void SafeCancelConvertThread() { }

	// RVA: 0x77E4A94 Offset: 0x77E4A94 VA: 0x77E4A94
	public void SaveAudioToFile(byte[] audioBytes, int audioSize, bool isMp3) { }

	// RVA: 0x77E5288 Offset: 0x77E5288 VA: 0x77E5288
	public void SaveSerializedDataToFile(byte[] data, int dataSize) { }

	// RVA: 0x77E3C60 Offset: 0x77E3C60 VA: 0x77E3C60
	private float[] GetPCMData(AudioClip audioClip, bool isStereo) { }

	// RVA: 0x77E5888 Offset: 0x77E5888 VA: 0x77E5888
	private float[] ConvertToStereo(float[] data, int dataLength) { }

	// RVA: 0x77E59EC Offset: 0x77E59EC VA: 0x77E59EC
	private float[] ConvertToMono(float[] data, int dataLength) { }

	// RVA: 0x77E3294 Offset: 0x77E3294 VA: 0x77E3294
	private void ResetRecordingState() { }

	// RVA: 0x77E2F0C Offset: 0x77E2F0C VA: 0x77E2F0C
	private bool PauseTeamVoiceAndMuteBGM() { }

	// RVA: 0x77E5B60 Offset: 0x77E5B60 VA: 0x77E5B60
	private void MuteGameBGM() { }

	// RVA: 0x77E4940 Offset: 0x77E4940 VA: 0x77E4940
	private void RecoverGameBGM() { }

	// RVA: -1 Offset: -1
	private static void EnsureBufferCapacity<T>(ref T[] buffer, int requiredSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952740 Offset: 0x7952740 VA: 0x7952740
	|-GameRecordEngine.EnsureBufferCapacity<byte>
	|
	|-RVA: 0x79527EC Offset: 0x79527EC VA: 0x79527EC
	|-GameRecordEngine.EnsureBufferCapacity<short>
	|
	|-RVA: 0x7952898 Offset: 0x7952898 VA: 0x7952898
	|-GameRecordEngine.EnsureBufferCapacity<float>
	|
	|-RVA: 0x7952944 Offset: 0x7952944 VA: 0x7952944
	|-GameRecordEngine.EnsureBufferCapacity<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x77E5C44 Offset: 0x77E5C44 VA: 0x77E5C44
	private static void WriteInt32ToBuffer(byte[] buffer, int offset, int value) { }

	// RVA: 0x77E5D18 Offset: 0x77E5D18 VA: 0x77E5D18
	private static void WriteInt16ToBuffer(byte[] buffer, int offset, short value) { }

	// RVA: 0x77E5DBC Offset: 0x77E5DBC VA: 0x77E5DBC
	private static void WriteFourCC(byte[] buffer, int offset, string tag) { }

	// RVA: 0x77E4474 Offset: 0x77E4474 VA: 0x77E4474
	private byte[] ConvertToWAV(float[] samples, int sampleSize, int channels, int frequency, out int wavDataSize) { }

	// RVA: 0x77E474C Offset: 0x77E474C VA: 0x77E474C
	private byte[] ConvertToMp3(float[] samples, int recordedSamples, int channels, int frequency, int bitRate, out int mp3Size) { }

	// RVA: 0x77E5EC8 Offset: 0x77E5EC8 VA: 0x77E5EC8
	private int ConvertToMp3Internal(float[] pcmData, int pcmSize, out byte[] mp3Data, out int mp3Size, int sampleRate, int channels, int bitRate) { }

	// RVA: 0x77E6404 Offset: 0x77E6404 VA: 0x77E6404
	public void .ctor() { }

	// RVA: 0x77E645C Offset: 0x77E645C VA: 0x77E645C
	private static void .cctor() { }

	// RVA: 0x77E64E8 Offset: 0x77E64E8 VA: 0x77E64E8
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 14273
{

	// Fields
	public Action SuccessAction; // 0x10

	// Methods

	// RVA: 0x77E6540 Offset: 0x77E6540 VA: 0x77E6540
	public void .ctor() { }

	// RVA: 0x77E6548 Offset: 0x77E6548 VA: 0x77E6548
	internal void <StartRecordingWithRequestPermission>b__0(Dictionary<int, bool> results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 14274
{

	// Fields
	public GameRecordEngine <>4__this; // 0x10
	public Action onFinishAction; // 0x18

	// Methods

	// RVA: 0x77E6750 Offset: 0x77E6750 VA: 0x77E6750
	public void .ctor() { }

	// RVA: 0x77E6758 Offset: 0x77E6758 VA: 0x77E6758
	internal void <StartRecording>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartRecording>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14275
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameRecordEngine <>4__this; // 0x20
	public Action onFinishAction; // 0x28
	public Action onFailedAction; // 0x30
	public int lengthSec; // 0x38
	public int frequency; // 0x3C
	public Action onMicrophoneReadyAction; // 0x40
	private GameRecordEngine.<>c__DisplayClass31_0 <>8__1; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x77E679C Offset: 0x77E679C VA: 0x77E679C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x77E67C8 Offset: 0x77E67C8 VA: 0x77E67C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x77E67CC Offset: 0x77E67CC VA: 0x77E67CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x77E6BB4 Offset: 0x77E6BB4 VA: 0x77E6BB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x77E6BBC Offset: 0x77E6BBC VA: 0x77E6BBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x77E6BFC Offset: 0x77E6BFC VA: 0x77E6BFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

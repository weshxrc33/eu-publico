// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VoiceToTextComponent // TypeDefIndex: 14354
{

	// Fields
	private static readonly Dictionary<uint, string> s_ErrorKeyMap; // 0x0
	private int m_MaxRecordingLengthSec; // 0x10
	private int m_SampleRate; // 0x14
	private float m_MinValidRecordingLength; // 0x18
	private const float RECORDING_PROGRESS_DELAY_TIME = 0.03;
	private VoiceToTextComponent.EVoiceToTextState m_State; // 0x1C
	private IVoiceToText m_VoiceToTextCallback; // 0x20
	private VoiceToTextGIConfig m_GIConfig; // 0x28
	private uint m_WaitChannelPauseDelayCall; // 0x30
	private uint m_RecordingProgressDelayCall; // 0x34
	private Coroutine m_RecordingCoroutine; // 0x38
	private Coroutine m_ConvertCoroutine; // 0x40
	private float m_CurrentRecordingLength; // 0x48
	private float m_RecordingStartRealtime; // 0x4C
	private UnityHttpRequest m_HttpRequest; // 0x50
	private string m_RecognizedText; // 0x58
	private bool m_IsInited; // 0x60
	private bool m_IsEnabled; // 0x61
	private byte[] m_BinaryBuffer; // 0x68
	private byte[] m_LangBytesCache; // 0x70
	private int m_LastSerializedSize; // 0x78

	// Properties
	public VoiceToTextComponent.EVoiceToTextState State { get; }
	public float CurrentRecordingLength { get; }
	public float MaxRecordingLength { get; }
	public bool IsRecording { get; }
	public bool IsConverting { get; }
	public bool IsSending { get; }
	public bool IsIdle { get; }
	public bool IsBusy { get; }
	public bool IsInited { get; }
	public VoiceToTextGIConfig GIConfig { get; }

	// Methods

	// RVA: 0x15B36C8 Offset: 0x15B36C8 VA: 0x15B36C8
	public static string GetErrorKey(VoiceToTextComponent.EVoiceToTextError error) { }

	// RVA: 0x15B37D0 Offset: 0x15B37D0 VA: 0x15B37D0
	public VoiceToTextComponent.EVoiceToTextState get_State() { }

	// RVA: 0x15B3828 Offset: 0x15B3828 VA: 0x15B3828
	public float get_CurrentRecordingLength() { }

	// RVA: 0x15B3880 Offset: 0x15B3880 VA: 0x15B3880
	public float get_MaxRecordingLength() { }

	// RVA: 0x15B38DC Offset: 0x15B38DC VA: 0x15B38DC
	public bool get_IsRecording() { }

	// RVA: 0x15B393C Offset: 0x15B393C VA: 0x15B393C
	public bool get_IsConverting() { }

	// RVA: 0x15B399C Offset: 0x15B399C VA: 0x15B399C
	public bool get_IsSending() { }

	// RVA: 0x15B39FC Offset: 0x15B39FC VA: 0x15B39FC
	public bool get_IsIdle() { }

	// RVA: 0x15B3A5C Offset: 0x15B3A5C VA: 0x15B3A5C
	public bool get_IsBusy() { }

	// RVA: 0x15B3ABC Offset: 0x15B3ABC VA: 0x15B3ABC
	public bool get_IsInited() { }

	// RVA: 0x15B3B14 Offset: 0x15B3B14 VA: 0x15B3B14
	public VoiceToTextGIConfig get_GIConfig() { }

	// RVA: 0x15B3B94 Offset: 0x15B3B94 VA: 0x15B3B94
	public void OnEnable() { }

	// RVA: 0x15B3BF8 Offset: 0x15B3BF8 VA: 0x15B3BF8
	public void OnDisable() { }

	// RVA: 0x15B3D6C Offset: 0x15B3D6C VA: 0x15B3D6C
	public void OnDestroy() { }

	// RVA: 0x15B3E20 Offset: 0x15B3E20 VA: 0x15B3E20
	public void InitVoiceToText(IVoiceToText voiceToTextCallback) { }

	// RVA: 0x15B3F5C Offset: 0x15B3F5C VA: 0x15B3F5C
	public void ConfigureRecording(int maxRecordingLengthSec, int sampleRate, float minValidLength) { }

	// RVA: 0x15B3FE8 Offset: 0x15B3FE8 VA: 0x15B3FE8
	public bool StartRecording() { }

	// RVA: 0x15B45A0 Offset: 0x15B45A0 VA: 0x15B45A0
	public void StopRecordingAndSend() { }

	// RVA: 0x15B4B94 Offset: 0x15B4B94 VA: 0x15B4B94
	public void CancelRecording() { }

	// RVA: 0x15B4D3C Offset: 0x15B4D3C VA: 0x15B4D3C
	public void OnGameVoiceChannelPaused(bool isSuccess) { }

	// RVA: 0x15B53F4 Offset: 0x15B53F4 VA: 0x15B53F4
	public void OnApplicationPause(bool isPause) { }

	// RVA: 0x15B5684 Offset: 0x15B5684 VA: 0x15B5684
	private void OnPermissionGranted() { }

	// RVA: 0x15B4F34 Offset: 0x15B4F34 VA: 0x15B4F34
	private void CancelWaitChannelPauseDelayCall() { }

	// RVA: 0x15B4FE8 Offset: 0x15B4FE8 VA: 0x15B4FE8
	private void StartRecordingInternal() { }

	// RVA: 0x15B57C8 Offset: 0x15B57C8 VA: 0x15B57C8
	private void OnRecordingReady() { }

	// RVA: 0x15B5A30 Offset: 0x15B5A30 VA: 0x15B5A30
	private void OnRecordingTimeOut() { }

	// RVA: 0x15B5B34 Offset: 0x15B5B34 VA: 0x15B5B34
	private void OnRecordingFailed() { }

	// RVA: 0x15B47FC Offset: 0x15B47FC VA: 0x15B47FC
	private void CancelRecordingProgressDelayCall() { }

	// RVA: 0x15B48B0 Offset: 0x15B48B0 VA: 0x15B48B0
	private void ConvertAndSend() { }

	// RVA: 0x15B5D0C Offset: 0x15B5D0C VA: 0x15B5D0C
	private void ConvertRawDataAndSend() { }

	// RVA: 0x15B601C Offset: 0x15B601C VA: 0x15B601C
	private void ConvertBase64DataAndSend() { }

	[IteratorStateMachine]
	// RVA: 0x15B6578 Offset: 0x15B6578 VA: 0x15B6578
	private IEnumerator WaitForBase64DataAndSend(ConvertAudioReturnParams convertResult) { }

	// RVA: 0x15B6670 Offset: 0x15B6670 VA: 0x15B6670
	private void SendToGIServer(string base64AudioData) { }

	// RVA: 0x15B61F8 Offset: 0x15B61F8 VA: 0x15B61F8
	private void SendToGIServerBinary(byte[] rawAudioData, int audioSize) { }

	// RVA: 0x15B69E4 Offset: 0x15B69E4 VA: 0x15B69E4
	private byte[] SerializeASRBinaryRequest(byte[] rawAudioData, int audioSize) { }

	// RVA: 0x15B6E8C Offset: 0x15B6E8C VA: 0x15B6E8C
	private void OnGIResponseFinish(AIAssistantResponse info) { }

	// RVA: 0x15B5218 Offset: 0x15B5218 VA: 0x15B5218
	private void CleanupDelayCallsAndCoroutines() { }

	// RVA: 0x15B3C68 Offset: 0x15B3C68 VA: 0x15B3C68
	private void CleanupAll() { }

	// RVA: 0x15B75B4 Offset: 0x15B75B4 VA: 0x15B75B4
	public void .ctor() { }

	// RVA: 0x15B7634 Offset: 0x15B7634 VA: 0x15B7634
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x15B7814 Offset: 0x15B7814 VA: 0x15B7814
	private void <OnPermissionGranted>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x15B79AC Offset: 0x15B79AC VA: 0x15B79AC
	private void <OnRecordingReady>b__57_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EVoiceToTextState // TypeDefIndex: 14351
{

	// Fields
	public int value__; // 0x0
	public const VoiceToTextComponent.EVoiceToTextState Idle = 0;
	public const VoiceToTextComponent.EVoiceToTextState WaitingPermission = 1;
	public const VoiceToTextComponent.EVoiceToTextState WaitingChannelPause = 2;
	public const VoiceToTextComponent.EVoiceToTextState Recording = 3;
	public const VoiceToTextComponent.EVoiceToTextState Converting = 4;
	public const VoiceToTextComponent.EVoiceToTextState SendingToServer = 5;
	public const VoiceToTextComponent.EVoiceToTextState Finished = 6;
	public const VoiceToTextComponent.EVoiceToTextState Error = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EVoiceToTextError // TypeDefIndex: 14352
{

	// Fields
	public int value__; // 0x0
	public const VoiceToTextComponent.EVoiceToTextError None = 0;
	public const VoiceToTextComponent.EVoiceToTextError MicOccupied = 1;
	public const VoiceToTextComponent.EVoiceToTextError MicUnavailable = 2;
	public const VoiceToTextComponent.EVoiceToTextError AudioConverting = 3;
	public const VoiceToTextComponent.EVoiceToTextError ChannelPauseFailed = 4;
	public const VoiceToTextComponent.EVoiceToTextError RecordingTooShort = 5;
	public const VoiceToTextComponent.EVoiceToTextError ConvertFailed = 6;
	public const VoiceToTextComponent.EVoiceToTextError ServerError = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForBase64DataAndSend>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14353
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ConvertAudioReturnParams convertResult; // 0x20
	public VoiceToTextComponent <>4__this; // 0x28
	private float <elapsedTime>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x15B6644 Offset: 0x15B6644 VA: 0x15B6644
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x15B7AA4 Offset: 0x15B7AA4 VA: 0x15B7AA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x15B7AA8 Offset: 0x15B7AA8 VA: 0x15B7AA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x15B7DE0 Offset: 0x15B7DE0 VA: 0x15B7DE0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x15B7DE8 Offset: 0x15B7DE8 VA: 0x15B7DE8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x15B7E28 Offset: 0x15B7E28 VA: 0x15B7E28 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

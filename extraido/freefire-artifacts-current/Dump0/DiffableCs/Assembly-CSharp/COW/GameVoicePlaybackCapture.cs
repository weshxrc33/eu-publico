// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
[DisallowMultipleComponent]
public sealed class GameVoicePlaybackCapture : MonoBehaviour // TypeDefIndex: 14321
{

	// Fields
	[SerializeField]
	private int m_MaxSamplesPerBlock; // 0x20
	private short[] m_Buffer; // 0x28
	private int m_IsActive; // 0x30
	private GameVoicePlaybackCapture.AudioFormat m_Format; // 0x38
	private GameVoicePlaybackCapture.AudioFormat m_AudioFormat; // 0x40
	private int m_Channels; // 0x48
	private int m_StreamVersion; // 0x4C
	private long m_SamplePosition; // 0x50
	private long m_DroppedBlocks; // 0x58
	private long m_DeliveryFaults; // 0x60
	private int m_CaptureEnabled; // 0x68

	// Properties
	public long DroppedBlocks { get; }
	public long DeliveryFaults { get; }
	public bool CaptureEnabled { get; set; }

	// Methods

	// RVA: 0x15A9358 Offset: 0x15A9358 VA: 0x15A9358
	public long get_DroppedBlocks() { }

	// RVA: 0x15A93B4 Offset: 0x15A93B4 VA: 0x15A93B4
	public long get_DeliveryFaults() { }

	// RVA: 0x15A9410 Offset: 0x15A9410 VA: 0x15A9410
	public bool get_CaptureEnabled() { }

	// RVA: 0x15A9474 Offset: 0x15A9474 VA: 0x15A9474
	public void set_CaptureEnabled(bool value) { }

	// RVA: 0x15A94F0 Offset: 0x15A94F0 VA: 0x15A94F0
	private void Awake() { }

	// RVA: 0x15A95C8 Offset: 0x15A95C8 VA: 0x15A95C8
	private void OnEnable() { }

	// RVA: 0x15A9764 Offset: 0x15A9764 VA: 0x15A9764
	private void OnDisable() { }

	// RVA: 0x15A96A0 Offset: 0x15A96A0 VA: 0x15A96A0
	private void RefreshFormat(bool deviceWasChanged) { }

	// RVA: 0x15A9858 Offset: 0x15A9858 VA: 0x15A9858
	private void OnAudioFilterRead(float[] data, int channels) { }

	// RVA: 0x15A9AE8 Offset: 0x15A9AE8 VA: 0x15A9AE8
	private static void ConvertToPcm16(float[] input, short[] output, int count) { }

	// RVA: 0x15A9C90 Offset: 0x15A9C90 VA: 0x15A9C90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class AudioFormat // TypeDefIndex: 14320
{

	// Fields
	public readonly int SampleRate; // 0x10

	// Methods

	// RVA: 0x15A982C Offset: 0x15A982C VA: 0x15A982C
	public void .ctor(int sampleRate) { }
}

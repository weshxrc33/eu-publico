// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[RequireComponent]
public class AudioFFT : MonoBehaviour // TypeDefIndex: 38627
{

	// Fields
	private AudioSource _audioSource; // 0x20
	private AudioMixer _audioMixer; // 0x28
	public AudioClip _audioClip; // 0x30
	[HideInInspector]
	public static float[] _samplesLeft; // 0x0
	[HideInInspector]
	public static float[] _samplesRight; // 0x8
	[HideInInspector]
	public static float[] _freqBand; // 0x10
	[HideInInspector]
	public static float[] _bandBuffer; // 0x18
	private float[] _bufferDecrease; // 0x38
	private float[] _freqBandHightest; // 0x40
	[HideInInspector]
	public static float[] _freqBand64; // 0x20
	[HideInInspector]
	public static float[] _bandBuffer64; // 0x28
	private float[] _bufferDecrease64; // 0x48
	private float[] _freqBandHightest64; // 0x50
	public static float[] _audioBand; // 0x30
	public static float[] _audioBandBuffer; // 0x38
	public static float[] _audioBand64; // 0x40
	public static float[] _audioBandBuffer64; // 0x48
	public static float _Amplitude; // 0x50
	public static float _AmplitudeBuffer; // 0x54
	private float _AmplitudeHighest; // 0x58
	private float _baseAudioVolume; // 0x5C
	public float _audioProfile; // 0x60
	public AudioFFT._channel channel; // 0x64
	private bool m_Inited; // 0x68
	private static AudioFFT m_Instance; // 0x58

	// Properties
	public static AudioFFT instance { get; }

	// Methods

	// RVA: 0x70EC3D8 Offset: 0x70EC3D8 VA: 0x70EC3D8
	public static AudioFFT get_instance() { }

	// RVA: 0x70EC454 Offset: 0x70EC454 VA: 0x70EC454
	private void Awake() { }

	// RVA: 0x70EC4C0 Offset: 0x70EC4C0 VA: 0x70EC4C0
	private void Start() { }

	// RVA: 0x70EC7A4 Offset: 0x70EC7A4 VA: 0x70EC7A4
	public void SetAudioClip(AudioClip clip) { }

	// RVA: 0x70EC85C Offset: 0x70EC85C VA: 0x70EC85C
	public void PlayMusic(float playStartTime = 0) { }

	// RVA: 0x70ECBE0 Offset: 0x70ECBE0 VA: 0x70ECBE0
	public void OnMusiceVolumeChange() { }

	// RVA: 0x70ECAB8 Offset: 0x70ECAB8 VA: 0x70ECAB8
	private void SetVolume(float volume) { }

	// RVA: 0x70ECD0C Offset: 0x70ECD0C VA: 0x70ECD0C
	public AudioSource GetCurMusic() { }

	// RVA: 0x70ECD14 Offset: 0x70ECD14 VA: 0x70ECD14
	private void Update() { }

	// RVA: 0x70EC724 Offset: 0x70EC724 VA: 0x70EC724
	private void AudioProfile(float audioProfile) { }

	// RVA: 0x70EDBB0 Offset: 0x70EDBB0 VA: 0x70EDBB0
	private void GetAmplitude() { }

	// RVA: 0x70ED6D8 Offset: 0x70ED6D8 VA: 0x70ED6D8
	private void CreateAudioBands() { }

	// RVA: 0x70ED944 Offset: 0x70ED944 VA: 0x70ED944
	private void CreateAudioBands64() { }

	// RVA: 0x70ECDE4 Offset: 0x70ECDE4 VA: 0x70ECDE4
	private void GetSpectrumAudioSource() { }

	// RVA: 0x70ED2E8 Offset: 0x70ED2E8 VA: 0x70ED2E8
	private void BandBuffer() { }

	// RVA: 0x70ED4E0 Offset: 0x70ED4E0 VA: 0x70ED4E0
	private void BandBuffer64() { }

	// RVA: 0x70ECE7C Offset: 0x70ECE7C VA: 0x70ECE7C
	private void MakeFrequencyBands() { }

	// RVA: 0x70ED09C Offset: 0x70ED09C VA: 0x70ED09C
	private void MakeFrequencyBands64() { }

	// RVA: 0x70EE068 Offset: 0x70EE068 VA: 0x70EE068
	public void .ctor() { }

	// RVA: 0x70EE12C Offset: 0x70EE12C VA: 0x70EE12C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum _channel // TypeDefIndex: 38626
{

	// Fields
	public int value__; // 0x0
	public const AudioFFT._channel Stereo = 0;
	public const AudioFFT._channel Left = 1;
	public const AudioFFT._channel Right = 2;
}

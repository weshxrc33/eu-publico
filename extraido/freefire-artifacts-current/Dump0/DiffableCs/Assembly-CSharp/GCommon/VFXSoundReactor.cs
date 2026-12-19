// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VFXSoundReactor : MonoBehaviour // TypeDefIndex: 38748
{

	// Fields
	public float Strength; // 0x20
	[SerializeField]
	[Header("AudioSource")]
	private AudioSource m_audio; // 0x28
	public VFXSoundReactor.ChannelType Channel; // 0x30
	[Header("QuickBuild")]
	public GameObject Level; // 0x38
	public VFXSoundReactor.LevelShape Shape; // 0x40
	public VFXSoundReactor.SegmentsType Segment; // 0x44
	public float Spacing; // 0x48
	public List<VFXSoundReactorLevel> CurLevels; // 0x50
	private const int MAX_SAMPLES = 512;
	private float[] m_leftSamples; // 0x58
	private float[] m_rightSamples; // 0x60
	private const float STEREO_MULTIPLIER = 0.5;
	private readonly float[] SEGMENT_MULTIPLIERS; // 0x68
	[CompilerGenerated]
	private float[] <FreqBands>k__BackingField; // 0x70
	private int m_cachedLevelsCount; // 0x78
	private float m_cachedSegmentMultiplier; // 0x7C
	private float[] m_cachedPowValues; // 0x80

	// Properties
	public AudioSource Audio { get; set; }
	public float[] FreqBands { get; set; }

	// Methods

	// RVA: 0x713C668 Offset: 0x713C668 VA: 0x713C668
	public AudioSource get_Audio() { }

	// RVA: 0x713C670 Offset: 0x713C670 VA: 0x713C670
	public void set_Audio(AudioSource value) { }

	[CompilerGenerated]
	// RVA: 0x713C678 Offset: 0x713C678 VA: 0x713C678
	public float[] get_FreqBands() { }

	[CompilerGenerated]
	// RVA: 0x713C680 Offset: 0x713C680 VA: 0x713C680
	public void set_FreqBands(float[] value) { }

	// RVA: 0x713C688 Offset: 0x713C688 VA: 0x713C688
	private int GetLevelsCount() { }

	// RVA: 0x713C6CC Offset: 0x713C6CC VA: 0x713C6CC
	private float GetSegmentMultiplier() { }

	// RVA: 0x713C704 Offset: 0x713C704 VA: 0x713C704
	private void Start() { }

	// RVA: 0x713C7FC Offset: 0x713C7FC VA: 0x713C7FC
	private void CacheValues() { }

	// RVA: 0x713C880 Offset: 0x713C880 VA: 0x713C880
	private void PrecomputePowValues() { }

	// RVA: 0x713CA78 Offset: 0x713CA78 VA: 0x713CA78
	private void Update() { }

	// RVA: 0x713CCA8 Offset: 0x713CCA8 VA: 0x713CCA8
	private void GetSpectrumAudioSource() { }

	// RVA: 0x713CD88 Offset: 0x713CD88 VA: 0x713CD88
	private void MakeFrequencyBands() { }

	// RVA: 0x713D690 Offset: 0x713D690 VA: 0x713D690
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LevelShape // TypeDefIndex: 38745
{

	// Fields
	public int value__; // 0x0
	public const VFXSoundReactor.LevelShape Rectangle = 0;
	public const VFXSoundReactor.LevelShape Circle = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SegmentsType // TypeDefIndex: 38746
{

	// Fields
	public int value__; // 0x0
	public const VFXSoundReactor.SegmentsType Seg8 = 0;
	public const VFXSoundReactor.SegmentsType Seg16 = 1;
	public const VFXSoundReactor.SegmentsType Seg32 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChannelType // TypeDefIndex: 38747
{

	// Fields
	public int value__; // 0x0
	public const VFXSoundReactor.ChannelType Stereo = 0;
	public const VFXSoundReactor.ChannelType Left = 1;
	public const VFXSoundReactor.ChannelType Right = 2;
}

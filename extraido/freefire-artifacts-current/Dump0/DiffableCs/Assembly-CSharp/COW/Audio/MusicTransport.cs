// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public class MusicTransport // TypeDefIndex: 32691
{

	// Fields
	public readonly MusicRhythmData RhythmData; // 0x10
	[CompilerGenerated]
	private AudioResource <AudioRes>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <BarNumber>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <BeatNumber>k__BackingField; // 0x24
	[CompilerGenerated]
	private int <LastBeatSample>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <LastBarSample>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <LastPlayHeadSample>k__BackingField; // 0x30
	[CompilerGenerated]
	private RhythmSection <RhythmSection>k__BackingField; // 0x34
	[CompilerGenerated]
	private MusicTransport.TransportStatus <Status>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <BeatDurationSamples>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <BarDurationSamples>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <IntroDurationSamples>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <TailDurationSamples>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <BaseVolume>k__BackingField; // 0x4C

	// Properties
	public AudioResource AudioRes { get; set; }
	public int BarNumber { get; set; }
	public int BeatNumber { get; set; }
	public int LastBeatSample { get; set; }
	public int LastBarSample { get; set; }
	public int LastPlayHeadSample { get; set; }
	public RhythmSection RhythmSection { get; set; }
	public MusicTransport.TransportStatus Status { get; set; }
	public ResourceID MusicID { get; }
	public string ClipName { get; }
	public AudioSource AudioSource { get; }
	public AudioClip AudioClip { get; }
	public bool IsPlaying { get; }
	private bool IsLoop { get; }
	public float PlayHeadTime { get; }
	public int PlayHeadSample { get; }
	public int TotalSamples { get; }
	public float TotalDuration { get; }
	public int SampleRate { get; }
	public string Category { get; }
	public float Tempo { get; }
	public float BeatDuration { get; }
	public float BarDuration { get; }
	public int BeatsPerBar { get; }
	public float IntroDuration { get; }
	public float TailDuration { get; }
	public int BeatDurationSamples { get; set; }
	public int BarDurationSamples { get; set; }
	public int IntroDurationSamples { get; set; }
	public int TailDurationSamples { get; set; }
	public float BaseVolume { get; set; }

	// Methods

	// RVA: 0x56D6CE0 Offset: 0x56D6CE0 VA: 0x56D6CE0
	public void .ctor(AudioResource audioResource, MusicRhythmData rhythmData) { }

	// RVA: 0x56D932C Offset: 0x56D932C VA: 0x56D932C
	private RhythmSection LocateRhythmSection(int sampleIndex) { }

	[CompilerGenerated]
	// RVA: 0x56D93C8 Offset: 0x56D93C8 VA: 0x56D93C8
	public AudioResource get_AudioRes() { }

	[CompilerGenerated]
	// RVA: 0x56D93D0 Offset: 0x56D93D0 VA: 0x56D93D0
	private void set_AudioRes(AudioResource value) { }

	[CompilerGenerated]
	// RVA: 0x56D93D8 Offset: 0x56D93D8 VA: 0x56D93D8
	public int get_BarNumber() { }

	[CompilerGenerated]
	// RVA: 0x56D93E0 Offset: 0x56D93E0 VA: 0x56D93E0
	private void set_BarNumber(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D93E8 Offset: 0x56D93E8 VA: 0x56D93E8
	public int get_BeatNumber() { }

	[CompilerGenerated]
	// RVA: 0x56D93F0 Offset: 0x56D93F0 VA: 0x56D93F0
	private void set_BeatNumber(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D93F8 Offset: 0x56D93F8 VA: 0x56D93F8
	public int get_LastBeatSample() { }

	[CompilerGenerated]
	// RVA: 0x56D9400 Offset: 0x56D9400 VA: 0x56D9400
	private void set_LastBeatSample(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9408 Offset: 0x56D9408 VA: 0x56D9408
	public int get_LastBarSample() { }

	[CompilerGenerated]
	// RVA: 0x56D9410 Offset: 0x56D9410 VA: 0x56D9410
	private void set_LastBarSample(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9418 Offset: 0x56D9418 VA: 0x56D9418
	public int get_LastPlayHeadSample() { }

	[CompilerGenerated]
	// RVA: 0x56D9420 Offset: 0x56D9420 VA: 0x56D9420
	private void set_LastPlayHeadSample(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9428 Offset: 0x56D9428 VA: 0x56D9428
	public RhythmSection get_RhythmSection() { }

	[CompilerGenerated]
	// RVA: 0x56D9430 Offset: 0x56D9430 VA: 0x56D9430
	private void set_RhythmSection(RhythmSection value) { }

	[CompilerGenerated]
	// RVA: 0x56D9438 Offset: 0x56D9438 VA: 0x56D9438
	public MusicTransport.TransportStatus get_Status() { }

	[CompilerGenerated]
	// RVA: 0x56D9440 Offset: 0x56D9440 VA: 0x56D9440
	private void set_Status(MusicTransport.TransportStatus value) { }

	// RVA: 0x56D6A18 Offset: 0x56D6A18 VA: 0x56D6A18
	public ResourceID get_MusicID() { }

	// RVA: 0x56D42E8 Offset: 0x56D42E8 VA: 0x56D42E8
	public string get_ClipName() { }

	// RVA: 0x56D7098 Offset: 0x56D7098 VA: 0x56D7098
	public AudioSource get_AudioSource() { }

	// RVA: 0x56D4774 Offset: 0x56D4774 VA: 0x56D4774
	public AudioClip get_AudioClip() { }

	// RVA: 0x56D5314 Offset: 0x56D5314 VA: 0x56D5314
	public bool get_IsPlaying() { }

	// RVA: 0x56D9448 Offset: 0x56D9448 VA: 0x56D9448
	private bool get_IsLoop() { }

	// RVA: 0x56D6B58 Offset: 0x56D6B58 VA: 0x56D6B58
	public float get_PlayHeadTime() { }

	// RVA: 0x56D6398 Offset: 0x56D6398 VA: 0x56D6398
	public int get_PlayHeadSample() { }

	// RVA: 0x56D84FC Offset: 0x56D84FC VA: 0x56D84FC
	public int get_TotalSamples() { }

	// RVA: 0x56D95CC Offset: 0x56D95CC VA: 0x56D95CC
	public float get_TotalDuration() { }

	// RVA: 0x56D8058 Offset: 0x56D8058 VA: 0x56D8058
	public int get_SampleRate() { }

	// RVA: 0x56D845C Offset: 0x56D845C VA: 0x56D845C
	public string get_Category() { }

	// RVA: 0x56D96AC Offset: 0x56D96AC VA: 0x56D96AC
	public float get_Tempo() { }

	// RVA: 0x56D81B0 Offset: 0x56D81B0 VA: 0x56D81B0
	public float get_BeatDuration() { }

	// RVA: 0x56D8234 Offset: 0x56D8234 VA: 0x56D8234
	public float get_BarDuration() { }

	// RVA: 0x56D9728 Offset: 0x56D9728 VA: 0x56D9728
	public int get_BeatsPerBar() { }

	// RVA: 0x56D8138 Offset: 0x56D8138 VA: 0x56D8138
	public float get_IntroDuration() { }

	// RVA: 0x56D97A0 Offset: 0x56D97A0 VA: 0x56D97A0
	public float get_TailDuration() { }

	[CompilerGenerated]
	// RVA: 0x56D9818 Offset: 0x56D9818 VA: 0x56D9818
	public int get_BeatDurationSamples() { }

	[CompilerGenerated]
	// RVA: 0x56D9820 Offset: 0x56D9820 VA: 0x56D9820
	private void set_BeatDurationSamples(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9828 Offset: 0x56D9828 VA: 0x56D9828
	public int get_BarDurationSamples() { }

	[CompilerGenerated]
	// RVA: 0x56D9830 Offset: 0x56D9830 VA: 0x56D9830
	private void set_BarDurationSamples(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9838 Offset: 0x56D9838 VA: 0x56D9838
	public int get_IntroDurationSamples() { }

	[CompilerGenerated]
	// RVA: 0x56D9840 Offset: 0x56D9840 VA: 0x56D9840
	private void set_IntroDurationSamples(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9848 Offset: 0x56D9848 VA: 0x56D9848
	public int get_TailDurationSamples() { }

	[CompilerGenerated]
	// RVA: 0x56D9850 Offset: 0x56D9850 VA: 0x56D9850
	private void set_TailDurationSamples(int value) { }

	[CompilerGenerated]
	// RVA: 0x56D9858 Offset: 0x56D9858 VA: 0x56D9858
	public float get_BaseVolume() { }

	[CompilerGenerated]
	// RVA: 0x56D9860 Offset: 0x56D9860 VA: 0x56D9860
	private void set_BaseVolume(float value) { }

	// RVA: 0x56D5B8C Offset: 0x56D5B8C VA: 0x56D5B8C
	public void Play(float fadeTime, Action onFadeEnd) { }

	// RVA: 0x56D5494 Offset: 0x56D5494 VA: 0x56D5494
	public void Stop(float fadeTime, Action onFadeEnd) { }

	// RVA: 0x56D4E74 Offset: 0x56D4E74 VA: 0x56D4E74
	public void Pause(float fadeTime, Action onFadeEnd) { }

	// RVA: 0x56D5708 Offset: 0x56D5708 VA: 0x56D5708
	public void Resume(float fadeTime) { }

	// RVA: 0x56D68D8 Offset: 0x56D68D8 VA: 0x56D68D8
	public void SetVolume(float volume, float fadeTime) { }

	// RVA: 0x56D66A0 Offset: 0x56D66A0 VA: 0x56D66A0
	public void Seek(int sample) { }

	// RVA: 0x56D8DF4 Offset: 0x56D8DF4 VA: 0x56D8DF4
	public int FindNearestBarSample(int sample) { }

	// RVA: 0x56D7110 Offset: 0x56D7110 VA: 0x56D7110
	public void UpdatePlayHead() { }

	// RVA: 0x56D9A68 Offset: 0x56D9A68 VA: 0x56D9A68
	private void OnBeat() { }

	// RVA: 0x56D9B38 Offset: 0x56D9B38 VA: 0x56D9B38
	private void OnBar() { }

	// RVA: 0x56D4668 Offset: 0x56D4668 VA: 0x56D4668
	internal void OnIntro() { }

	// RVA: 0x56D9868 Offset: 0x56D9868 VA: 0x56D9868
	private void OnLoop() { }

	// RVA: 0x56D9970 Offset: 0x56D9970 VA: 0x56D9970
	private void OnTail() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TransportStatus // TypeDefIndex: 32690
{

	// Fields
	public int value__; // 0x0
	public const MusicTransport.TransportStatus Stopped = 0;
	public const MusicTransport.TransportStatus WaitingToPlay = 1;
	public const MusicTransport.TransportStatus Playing = 2;
	public const MusicTransport.TransportStatus Paused = 3;
}

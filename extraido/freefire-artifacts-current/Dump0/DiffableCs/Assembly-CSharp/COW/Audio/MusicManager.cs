// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public class MusicManager // TypeDefIndex: 32685
{

	// Fields
	[CompilerGenerated]
	private MusicTransport <CurrentMusic>k__BackingField; // 0x10
	[CompilerGenerated]
	private MusicTransport <NextMusic>k__BackingField; // 0x18
	private MusicTransport m_Stinger; // 0x20
	private readonly Dictionary<ResourceID, int> m_StoppedTimeDict; // 0x28
	[CompilerGenerated]
	private PlaybackStatus <PlaybackStatus>k__BackingField; // 0x30
	public Action TransitionInitCallback; // 0x38
	public Action TransitionFinishCallback; // 0x40
	public Action PlayCallback; // 0x48
	public Action StopCallback; // 0x50
	[CompilerGenerated]
	private MusicTransitionData <TransitionData>k__BackingField; // 0x58
	private AudioResource m_CachedMusicInQueue; // 0x60

	// Properties
	public MusicTransport CurrentMusic { get; set; }
	public MusicTransport NextMusic { get; set; }
	public PlaybackStatus PlaybackStatus { get; set; }
	public bool IsPlaying { get; }
	private RhythmSection RhythmSection { get; }
	public ResourceID PlayingMusicID { get; }
	public ResourceID NextMusicID { get; }
	public ResourceID StingerID { get; }
	public float PlayHeadTime { get; }
	public MusicTransitionData TransitionData { get; set; }

	// Methods

	// RVA: 0x56D3DE4 Offset: 0x56D3DE4 VA: 0x56D3DE4
	public bool PlayMusic(AudioResource newMusic, uint transitionRuleID = 0) { }

	// RVA: 0x56D4B7C Offset: 0x56D4B7C VA: 0x56D4B7C
	public void PlayHorizontalStinger(AudioResource stinger, bool crossFade = true, float fadeTime = 0.2) { }

	// RVA: 0x56D4F04 Offset: 0x56D4F04 VA: 0x56D4F04
	public bool InterruptHorizontalStinger(bool crossFade = true, float fadeTime = 0.2) { }

	// RVA: 0x56D5794 Offset: 0x56D5794 VA: 0x56D5794
	public bool IsMusicPlaying(ResourceID musicID) { }

	// RVA: 0x56D5B24 Offset: 0x56D5B24 VA: 0x56D5B24
	private void ClearStinger() { }

	// RVA: 0x56D44FC Offset: 0x56D44FC VA: 0x56D44FC
	public void Play(float fadeTime = 0) { }

	// RVA: 0x56D5C60 Offset: 0x56D5C60 VA: 0x56D5C60
	public void Pause(float fadeTime = 0, Action onPaused) { }

	// RVA: 0x56D5E94 Offset: 0x56D5E94 VA: 0x56D5E94
	public void Resume(float fadeTime = 0) { }

	// RVA: 0x56D6054 Offset: 0x56D6054 VA: 0x56D6054
	public void Stop(float fadeTime = 1) { }

	// RVA: 0x56D6518 Offset: 0x56D6518 VA: 0x56D6518
	public void Seek(int sampleIndex) { }

	// RVA: 0x56D6818 Offset: 0x56D6818 VA: 0x56D6818
	public void SetVolume(float volume, float fadeTime = 0) { }

	[CompilerGenerated]
	// RVA: 0x56D6970 Offset: 0x56D6970 VA: 0x56D6970
	public MusicTransport get_CurrentMusic() { }

	[CompilerGenerated]
	// RVA: 0x56D6978 Offset: 0x56D6978 VA: 0x56D6978
	private void set_CurrentMusic(MusicTransport value) { }

	[CompilerGenerated]
	// RVA: 0x56D6980 Offset: 0x56D6980 VA: 0x56D6980
	public MusicTransport get_NextMusic() { }

	[CompilerGenerated]
	// RVA: 0x56D6988 Offset: 0x56D6988 VA: 0x56D6988
	private void set_NextMusic(MusicTransport value) { }

	[CompilerGenerated]
	// RVA: 0x56D6990 Offset: 0x56D6990 VA: 0x56D6990
	public PlaybackStatus get_PlaybackStatus() { }

	[CompilerGenerated]
	// RVA: 0x56D6998 Offset: 0x56D6998 VA: 0x56D6998
	private void set_PlaybackStatus(PlaybackStatus value) { }

	// RVA: 0x56D5E2C Offset: 0x56D5E2C VA: 0x56D5E2C
	public bool get_IsPlaying() { }

	// RVA: 0x56D69A0 Offset: 0x56D69A0 VA: 0x56D69A0
	private RhythmSection get_RhythmSection() { }

	// RVA: 0x56D58CC Offset: 0x56D58CC VA: 0x56D58CC
	public ResourceID get_PlayingMusicID() { }

	// RVA: 0x56D5A5C Offset: 0x56D5A5C VA: 0x56D5A5C
	public ResourceID get_NextMusicID() { }

	// RVA: 0x56D5994 Offset: 0x56D5994 VA: 0x56D5994
	public ResourceID get_StingerID() { }

	// RVA: 0x56D6AE4 Offset: 0x56D6AE4 VA: 0x56D6AE4
	public float get_PlayHeadTime() { }

	// RVA: 0x56D43D0 Offset: 0x56D43D0 VA: 0x56D43D0
	private MusicTransport CreateTransportData(AudioResource musicRes) { }

	// RVA: 0x56D5528 Offset: 0x56D5528 VA: 0x56D5528
	private void ResetToIdle() { }

	// RVA: 0x56D6F00 Offset: 0x56D6F00 VA: 0x56D6F00
	public void RunOneFrame() { }

	// RVA: 0x56D7484 Offset: 0x56D7484 VA: 0x56D7484
	private void PlayCachedMusic() { }

	[CompilerGenerated]
	// RVA: 0x56D7500 Offset: 0x56D7500 VA: 0x56D7500
	public MusicTransitionData get_TransitionData() { }

	[CompilerGenerated]
	// RVA: 0x56D7508 Offset: 0x56D7508 VA: 0x56D7508
	private void set_TransitionData(MusicTransitionData value) { }

	// RVA: 0x56D48F8 Offset: 0x56D48F8 VA: 0x56D48F8
	private void InitTransition(uint transitionRuleID) { }

	// RVA: 0x56D7510 Offset: 0x56D7510 VA: 0x56D7510
	private MusicTransitionRule FindMatchingTransitionRule(uint transitionRuleID) { }

	// RVA: 0x56D7EF4 Offset: 0x56D7EF4 VA: 0x56D7EF4
	private int GetTransitionBaseSamples() { }

	// RVA: 0x56D7298 Offset: 0x56D7298 VA: 0x56D7298
	private void CheckTransitionStatus() { }

	// RVA: 0x56D8644 Offset: 0x56D8644 VA: 0x56D8644
	private void OnTransitionExit() { }

	// RVA: 0x56D897C Offset: 0x56D897C VA: 0x56D897C
	private void OnTransitionEnter() { }

	// RVA: 0x56D8BE0 Offset: 0x56D8BE0 VA: 0x56D8BE0
	private void OnTransitionFinished() { }

	// RVA: 0x56D7CB0 Offset: 0x56D7CB0 VA: 0x56D7CB0
	private void SeekEnterPosition() { }

	// RVA: 0x56D9068 Offset: 0x56D9068 VA: 0x56D9068
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x56D90F4 Offset: 0x56D90F4 VA: 0x56D90F4
	private void <OnTransitionExit>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x56D9108 Offset: 0x56D9108 VA: 0x56D9108
	private void <OnTransitionEnter>b__55_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1_0 // TypeDefIndex: 32683
{

	// Fields
	public MusicManager <>4__this; // 0x10
	public AudioResource stinger; // 0x18
	public float fadeTime; // 0x20

	// Methods

	// RVA: 0x56D4E6C Offset: 0x56D4E6C VA: 0x56D4E6C
	public void .ctor() { }

	// RVA: 0x56D911C Offset: 0x56D911C VA: 0x56D911C
	internal void <PlayHorizontalStinger>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 32684
{

	// Fields
	public MusicManager <>4__this; // 0x10
	public float fadeTime; // 0x18

	// Methods

	// RVA: 0x56D530C Offset: 0x56D530C VA: 0x56D530C
	public void .ctor() { }

	// RVA: 0x56D9158 Offset: 0x56D9158 VA: 0x56D9158
	internal void <InterruptHorizontalStinger>b__0() { }
}

// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[RequireComponent]
[StaticAccessor(played = , totalTime = , Height = , ICON = , _assetBundle = , ItemMaterialNode1_NoAlpha = , m_lastHitFlyTime = , <ThrowsException>k__BackingField = )]
public sealed class AudioSource : AudioBehaviour // TypeDefIndex: 44237
{

	// Properties
	public float volume { get; set; }
	public float pitch { get; set; }
	[NativeProperty("SecPosition")]
	public float time { get; set; }
	[NativeProperty("SamplePosition")]
	public int timeSamples { get; set; }
	[NativeProperty("AudioClip")]
	public AudioClip clip { get; set; }
	public AudioMixerGroup outputAudioMixerGroup { get; set; }
	public bool isPlaying { get; }
	public bool isVirtual { get; }
	public bool loop { get; set; }
	public bool ignoreListenerVolume { get; set; }
	public bool playOnAwake { get; set; }
	public bool ignoreListenerPause { get; set; }
	public AudioVelocityUpdateMode velocityUpdateMode { get; set; }
	[NativeProperty("StereoPan")]
	public float panStereo { get; set; }
	[NativeProperty("SpatialBlendMix")]
	public float spatialBlend { get; set; }
	public bool spatialize { get; set; }
	public bool spatializePostEffects { get; set; }
	public float reverbZoneMix { get; set; }
	public bool bypassEffects { get; set; }
	public bool bypassListenerEffects { get; set; }
	public bool bypassReverbZones { get; set; }
	public float dopplerLevel { get; set; }
	public float spread { get; set; }
	public int priority { get; set; }
	public bool mute { get; set; }
	public float minDistance { get; set; }
	public float maxDistance { get; set; }
	public AudioRolloffMode rolloffMode { get; set; }
	[Obsolete("minVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.", true)]
	public float minVolume { get; set; }
	[Obsolete("maxVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.", true)]
	public float maxVolume { get; set; }
	[Obsolete("rolloffFactor is not supported anymore. Use min-, maxDistance and rolloffMode instead.", true)]
	public float rolloffFactor { get; set; }

	// Methods

	// RVA: 0x8D35C0C Offset: 0x8D35C0C VA: 0x8D35C0C
	private static float GetPitch(AudioSource source) { }

	// RVA: 0x8D35C5C Offset: 0x8D35C5C VA: 0x8D35C5C
	private static void SetPitch(AudioSource source, float pitch) { }

	// RVA: 0x8D35CC0 Offset: 0x8D35CC0 VA: 0x8D35CC0
	private static void PlayHelper(AudioSource source, ulong delay) { }

	// RVA: 0x8D35D24 Offset: 0x8D35D24 VA: 0x8D35D24
	private void Play(double delay) { }

	// RVA: 0x8D35D88 Offset: 0x8D35D88 VA: 0x8D35D88
	private static void PlayOneShotHelper(AudioSource source, AudioClip clip, float volumeScale) { }

	// RVA: 0x8D35E00 Offset: 0x8D35E00 VA: 0x8D35E00
	private void Stop(bool stopOneShots) { }

	[NativeThrows]
	// RVA: 0x8D35E64 Offset: 0x8D35E64 VA: 0x8D35E64
	private static void SetCustomCurveHelper(AudioSource source, AudioSourceCurveType type, AnimationCurve curve) { }

	// RVA: 0x8D35ED0 Offset: 0x8D35ED0 VA: 0x8D35ED0
	private static AnimationCurve GetCustomCurveHelper(AudioSource source, AudioSourceCurveType type) { }

	// RVA: 0x8D35F34 Offset: 0x8D35F34 VA: 0x8D35F34
	private static void GetOutputDataHelper(AudioSource source, [Out] float[] samples, int channel) { }

	[NativeThrows]
	// RVA: 0x8D35FA0 Offset: 0x8D35FA0 VA: 0x8D35FA0
	private static void GetSpectrumDataHelper(AudioSource source, [Out] float[] samples, int channel, FFTWindow window) { }

	// RVA: 0x8D36020 Offset: 0x8D36020 VA: 0x8D36020
	public float get_volume() { }

	// RVA: 0x8D36070 Offset: 0x8D36070 VA: 0x8D36070
	public void set_volume(float value) { }

	// RVA: 0x8D360D4 Offset: 0x8D360D4 VA: 0x8D360D4
	public float get_pitch() { }

	// RVA: 0x8D36124 Offset: 0x8D36124 VA: 0x8D36124
	public void set_pitch(float value) { }

	// RVA: 0x8D36188 Offset: 0x8D36188 VA: 0x8D36188
	public float get_time() { }

	// RVA: 0x8D361D8 Offset: 0x8D361D8 VA: 0x8D361D8
	public void set_time(float value) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3623C Offset: 0x8D3623C VA: 0x8D3623C
	public int get_timeSamples() { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3628C Offset: 0x8D3628C VA: 0x8D3628C
	public void set_timeSamples(int value) { }

	// RVA: 0x8D362F0 Offset: 0x8D362F0 VA: 0x8D362F0
	public AudioClip get_clip() { }

	// RVA: 0x8D36340 Offset: 0x8D36340 VA: 0x8D36340
	public void set_clip(AudioClip value) { }

	// RVA: 0x8D363A4 Offset: 0x8D363A4 VA: 0x8D363A4
	public AudioMixerGroup get_outputAudioMixerGroup() { }

	// RVA: 0x8D363F4 Offset: 0x8D363F4 VA: 0x8D363F4
	public void set_outputAudioMixerGroup(AudioMixerGroup value) { }

	[ExcludeFromDocs]
	// RVA: 0x8D36458 Offset: 0x8D36458 VA: 0x8D36458
	public void Play() { }

	// RVA: 0x8D364B0 Offset: 0x8D364B0 VA: 0x8D364B0
	public void Play(ulong delay) { }

	// RVA: 0x8D36514 Offset: 0x8D36514 VA: 0x8D36514
	public void PlayDelayed(float delay) { }

	// RVA: 0x8D36584 Offset: 0x8D36584 VA: 0x8D36584
	public void PlayScheduled(double time) { }

	[ExcludeFromDocs]
	// RVA: 0x8D365EC Offset: 0x8D365EC VA: 0x8D365EC
	public void PlayOneShot(AudioClip clip) { }

	// RVA: 0x8D365F4 Offset: 0x8D365F4 VA: 0x8D365F4
	public void PlayOneShot(AudioClip clip, float volumeScale) { }

	// RVA: 0x8D36714 Offset: 0x8D36714 VA: 0x8D36714
	public void SetScheduledStartTime(double time) { }

	// RVA: 0x8D36778 Offset: 0x8D36778 VA: 0x8D36778
	public void SetScheduledEndTime(double time) { }

	// RVA: 0x8D367DC Offset: 0x8D367DC VA: 0x8D367DC
	public void Stop() { }

	// RVA: 0x8D36834 Offset: 0x8D36834 VA: 0x8D36834
	public void Pause() { }

	// RVA: 0x8D36884 Offset: 0x8D36884 VA: 0x8D36884
	public void UnPause() { }

	[NativeName("IsPlayingScripting")]
	// RVA: 0x8D368D4 Offset: 0x8D368D4 VA: 0x8D368D4
	public bool get_isPlaying() { }

	[NativeName("GetLastVirtualState")]
	// RVA: 0x8D36924 Offset: 0x8D36924 VA: 0x8D36924
	public bool get_isVirtual() { }

	[ExcludeFromDocs]
	// RVA: 0x8D36974 Offset: 0x8D36974 VA: 0x8D36974
	public static void PlayClipAtPoint(AudioClip clip, Vector3 position) { }

	// RVA: 0x8D3697C Offset: 0x8D3697C VA: 0x8D3697C
	public static void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume) { }

	// RVA: 0x8D36CC0 Offset: 0x8D36CC0 VA: 0x8D36CC0
	public bool get_loop() { }

	// RVA: 0x8D36D10 Offset: 0x8D36D10 VA: 0x8D36D10
	public void set_loop(bool value) { }

	// RVA: 0x8D36D74 Offset: 0x8D36D74 VA: 0x8D36D74
	public bool get_ignoreListenerVolume() { }

	// RVA: 0x8D36DC4 Offset: 0x8D36DC4 VA: 0x8D36DC4
	public void set_ignoreListenerVolume(bool value) { }

	// RVA: 0x8D36E28 Offset: 0x8D36E28 VA: 0x8D36E28
	public bool get_playOnAwake() { }

	// RVA: 0x8D36E78 Offset: 0x8D36E78 VA: 0x8D36E78
	public void set_playOnAwake(bool value) { }

	// RVA: 0x8D36EDC Offset: 0x8D36EDC VA: 0x8D36EDC
	public bool get_ignoreListenerPause() { }

	// RVA: 0x8D36F2C Offset: 0x8D36F2C VA: 0x8D36F2C
	public void set_ignoreListenerPause(bool value) { }

	// RVA: 0x8D36F90 Offset: 0x8D36F90 VA: 0x8D36F90
	public AudioVelocityUpdateMode get_velocityUpdateMode() { }

	// RVA: 0x8D36FE0 Offset: 0x8D36FE0 VA: 0x8D36FE0
	public void set_velocityUpdateMode(AudioVelocityUpdateMode value) { }

	// RVA: 0x8D37044 Offset: 0x8D37044 VA: 0x8D37044
	public float get_panStereo() { }

	// RVA: 0x8D37094 Offset: 0x8D37094 VA: 0x8D37094
	public void set_panStereo(float value) { }

	// RVA: 0x8D370F8 Offset: 0x8D370F8 VA: 0x8D370F8
	public float get_spatialBlend() { }

	// RVA: 0x8D36C5C Offset: 0x8D36C5C VA: 0x8D36C5C
	public void set_spatialBlend(float value) { }

	// RVA: 0x8D37148 Offset: 0x8D37148 VA: 0x8D37148
	public bool get_spatialize() { }

	// RVA: 0x8D37198 Offset: 0x8D37198 VA: 0x8D37198
	public void set_spatialize(bool value) { }

	// RVA: 0x8D371FC Offset: 0x8D371FC VA: 0x8D371FC
	public bool get_spatializePostEffects() { }

	// RVA: 0x8D3724C Offset: 0x8D3724C VA: 0x8D3724C
	public void set_spatializePostEffects(bool value) { }

	// RVA: 0x8D372B0 Offset: 0x8D372B0 VA: 0x8D372B0
	public void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve) { }

	// RVA: 0x8D3731C Offset: 0x8D3731C VA: 0x8D3731C
	public AnimationCurve GetCustomCurve(AudioSourceCurveType type) { }

	// RVA: 0x8D37380 Offset: 0x8D37380 VA: 0x8D37380
	public float get_reverbZoneMix() { }

	// RVA: 0x8D373D0 Offset: 0x8D373D0 VA: 0x8D373D0
	public void set_reverbZoneMix(float value) { }

	// RVA: 0x8D37434 Offset: 0x8D37434 VA: 0x8D37434
	public bool get_bypassEffects() { }

	// RVA: 0x8D37484 Offset: 0x8D37484 VA: 0x8D37484
	public void set_bypassEffects(bool value) { }

	// RVA: 0x8D374E8 Offset: 0x8D374E8 VA: 0x8D374E8
	public bool get_bypassListenerEffects() { }

	// RVA: 0x8D37538 Offset: 0x8D37538 VA: 0x8D37538
	public void set_bypassListenerEffects(bool value) { }

	// RVA: 0x8D3759C Offset: 0x8D3759C VA: 0x8D3759C
	public bool get_bypassReverbZones() { }

	// RVA: 0x8D375EC Offset: 0x8D375EC VA: 0x8D375EC
	public void set_bypassReverbZones(bool value) { }

	// RVA: 0x8D37650 Offset: 0x8D37650 VA: 0x8D37650
	public float get_dopplerLevel() { }

	// RVA: 0x8D376A0 Offset: 0x8D376A0 VA: 0x8D376A0
	public void set_dopplerLevel(float value) { }

	// RVA: 0x8D37704 Offset: 0x8D37704 VA: 0x8D37704
	public float get_spread() { }

	// RVA: 0x8D37754 Offset: 0x8D37754 VA: 0x8D37754
	public void set_spread(float value) { }

	// RVA: 0x8D377B8 Offset: 0x8D377B8 VA: 0x8D377B8
	public int get_priority() { }

	// RVA: 0x8D37808 Offset: 0x8D37808 VA: 0x8D37808
	public void set_priority(int value) { }

	// RVA: 0x8D3786C Offset: 0x8D3786C VA: 0x8D3786C
	public bool get_mute() { }

	// RVA: 0x8D378BC Offset: 0x8D378BC VA: 0x8D378BC
	public void set_mute(bool value) { }

	// RVA: 0x8D37920 Offset: 0x8D37920 VA: 0x8D37920
	public float get_minDistance() { }

	// RVA: 0x8D37970 Offset: 0x8D37970 VA: 0x8D37970
	public void set_minDistance(float value) { }

	// RVA: 0x8D379D4 Offset: 0x8D379D4 VA: 0x8D379D4
	public float get_maxDistance() { }

	// RVA: 0x8D37A24 Offset: 0x8D37A24 VA: 0x8D37A24
	public void set_maxDistance(float value) { }

	// RVA: 0x8D37A88 Offset: 0x8D37A88 VA: 0x8D37A88
	public AudioRolloffMode get_rolloffMode() { }

	// RVA: 0x8D37AD8 Offset: 0x8D37AD8 VA: 0x8D37AD8
	public void set_rolloffMode(AudioRolloffMode value) { }

	[Obsolete("GetOutputData returning a float[] is deprecated, use GetOutputData and pass a pre allocated array instead.")]
	// RVA: 0x8D37B3C Offset: 0x8D37B3C VA: 0x8D37B3C
	public float[] GetOutputData(int numSamples, int channel) { }

	// RVA: 0x8D37BDC Offset: 0x8D37BDC VA: 0x8D37BDC
	public void GetOutputData(float[] samples, int channel) { }

	[Obsolete("GetSpectrumData returning a float[] is deprecated, use GetSpectrumData and pass a pre allocated array instead.")]
	// RVA: 0x8D37C48 Offset: 0x8D37C48 VA: 0x8D37C48
	public float[] GetSpectrumData(int numSamples, int channel, FFTWindow window) { }

	// RVA: 0x8D37CF0 Offset: 0x8D37CF0 VA: 0x8D37CF0
	public void GetSpectrumData(float[] samples, int channel, FFTWindow window) { }

	// RVA: 0x8D37D70 Offset: 0x8D37D70 VA: 0x8D37D70
	public float get_minVolume() { }

	// RVA: 0x8D37DE4 Offset: 0x8D37DE4 VA: 0x8D37DE4
	public void set_minVolume(float value) { }

	// RVA: 0x8D37E78 Offset: 0x8D37E78 VA: 0x8D37E78
	public float get_maxVolume() { }

	// RVA: 0x8D37EEC Offset: 0x8D37EEC VA: 0x8D37EEC
	public void set_maxVolume(float value) { }

	// RVA: 0x8D37F80 Offset: 0x8D37F80 VA: 0x8D37F80
	public float get_rolloffFactor() { }

	// RVA: 0x8D37FF4 Offset: 0x8D37FF4 VA: 0x8D37FF4
	public void set_rolloffFactor(float value) { }

	// RVA: 0x8D38088 Offset: 0x8D38088 VA: 0x8D38088
	public bool SetSpatializerFloat(int index, float value) { }

	// RVA: 0x8D38100 Offset: 0x8D38100 VA: 0x8D38100
	public bool GetSpatializerFloat(int index, out float value) { }

	// RVA: 0x8D3816C Offset: 0x8D3816C VA: 0x8D3816C
	public bool GetAmbisonicDecoderFloat(int index, out float value) { }

	// RVA: 0x8D381D8 Offset: 0x8D381D8 VA: 0x8D381D8
	public bool SetAmbisonicDecoderFloat(int index, float value) { }

	// RVA: 0x8D38250 Offset: 0x8D38250 VA: 0x8D38250
	public void .ctor() { }
}

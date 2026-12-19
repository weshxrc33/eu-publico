// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioEmitterManager_Unity : AudioEmitterManager // TypeDefIndex: 39527
{

	// Fields
	internal readonly SoundInstancePool_Unity Audio2DObjectPool; // 0x28
	internal readonly SoundInstancePool_Unity Audio3DObjectPool; // 0x30
	private AudioListener m_AudioListener; // 0x38
	private readonly Dictionary<ResourceID, int> m_OneShotCountInFrame; // 0x40
	public static bool EnableMaxDistCheckForDefaultAudioSource; // 0x0
	public static float MaxDistForDefaultAudioSource; // 0x4
	private readonly Dictionary<ResourceID, AudioEmitterManager_Unity.MultiPositionPlaybackData> m_MultiPositionSounds; // 0x48

	// Properties
	public static ResourceID DEFAULT_AUDIOSOURCE_3D { get; }
	public static ResourceID DEFAULT_AUDIOSOURCE_2D { get; }

	// Methods

	// RVA: 0x732350C Offset: 0x732350C VA: 0x732350C
	public static ResourceID get_DEFAULT_AUDIOSOURCE_3D() { }

	// RVA: 0x7323590 Offset: 0x7323590 VA: 0x7323590
	public static ResourceID get_DEFAULT_AUDIOSOURCE_2D() { }

	// RVA: 0x7323614 Offset: 0x7323614 VA: 0x7323614 Slot: 5
	public override void RunOneFrame(float deltaTime) { }

	// RVA: 0x732384C Offset: 0x732384C VA: 0x732384C Slot: 6
	public override void OnGameDestroy() { }

	// RVA: 0x73238A8 Offset: 0x73238A8 VA: 0x73238A8 Slot: 9
	protected override void CreateGlobalEmitters() { }

	// RVA: 0x73239E4 Offset: 0x73239E4 VA: 0x73239E4
	public SoundInstance_Unity Create2DSoundInstance(ResourceID soundID, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x7323DD0 Offset: 0x7323DD0 VA: 0x7323DD0
	public SoundInstance_Unity Create3DSoundInstance(ResourceID soundID, ResourceID audioSourceID, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x7323F8C Offset: 0x7323F8C VA: 0x7323F8C Slot: 10
	public override bool IsPlaying(uint playingID) { }

	// RVA: 0x7324074 Offset: 0x7324074 VA: 0x7324074
	internal void RegisterRunningSound(uint playingID, SoundInstance_Unity instance) { }

	// RVA: 0x7324124 Offset: 0x7324124 VA: 0x7324124
	public List<SoundInstance_Unity> FindSoundInstances(bool is3D, Predicate<SoundInstance_Unity> predicate) { }

	// RVA: 0x7324198 Offset: 0x7324198 VA: 0x7324198
	public AudioSource GetRunningAudioSource(uint playingID) { }

	// RVA: 0x7323818 Offset: 0x7323818 VA: 0x7323818
	private void AutoRemoveStoppedInstances() { }

	// RVA: 0x7324388 Offset: 0x7324388 VA: 0x7324388
	public void OnSoundVolumeChanged(float volume) { }

	// RVA: 0x7324798 Offset: 0x7324798 VA: 0x7324798
	public AudioListener GetCurrentListener() { }

	// RVA: 0x7324A0C Offset: 0x7324A0C VA: 0x7324A0C Slot: 11
	public override Vector3 GetListenerPosition() { }

	// RVA: 0x7324B14 Offset: 0x7324B14 VA: 0x7324B14
	public bool IsOneShotLimitExceeded(ResourceID sound) { }

	// RVA: 0x7324C70 Offset: 0x7324C70 VA: 0x7324C70
	public bool Should3DSoundBeDistanceCulled(Vector3 emitterPos, ResourceID audioSourceID) { }

	// RVA: 0x7324C8C Offset: 0x7324C8C VA: 0x7324C8C
	private bool WithinDefaultAudioSourceMaxDist(Vector3 worldPos, ResourceID audioSourceID) { }

	// RVA: 0x7324ED8 Offset: 0x7324ED8 VA: 0x7324ED8
	public AudioSource GetOrCreateMultiPositionEmitter(ResourceID sound, float updateInterval) { }

	// RVA: 0x7325168 Offset: 0x7325168 VA: 0x7325168
	public uint AddMultiPositionSource(ResourceID sound, Vector3 position, float maxAttenuation) { }

	// RVA: 0x7325380 Offset: 0x7325380 VA: 0x7325380
	public void UpdateMultiPositionSound(ResourceID sound, uint playingID, Vector3 newPosition) { }

	// RVA: 0x73254A4 Offset: 0x73254A4 VA: 0x73254A4
	public bool RemoveMultiPositionSource(ResourceID sound, uint playingID) { }

	// RVA: 0x7325794 Offset: 0x7325794 VA: 0x7325794
	public void StopMultiPositionSound(ResourceID sound) { }

	// RVA: 0x7325848 Offset: 0x7325848 VA: 0x7325848
	public Vector3 GetMultiPositionSoundPosition(ResourceID sound) { }

	// RVA: 0x7325924 Offset: 0x7325924 VA: 0x7325924
	public void .ctor() { }

	// RVA: 0x7325B74 Offset: 0x7325B74 VA: 0x7325B74
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MultiPositionPlaybackData // TypeDefIndex: 39525
{

	// Fields
	[CompilerGenerated]
	private List<AudioEmitterManager_Unity.MultiPositionEmitter> <Emitters>k__BackingField; // 0x10
	private readonly float m_UpdateInterval; // 0x18
	private float m_TimeFromLastUpdate; // 0x1C
	[CompilerGenerated]
	private AudioSource <AudioSource>k__BackingField; // 0x20
	[CompilerGenerated]
	private Vector3 <EmitterPosition>k__BackingField; // 0x28

	// Properties
	public List<AudioEmitterManager_Unity.MultiPositionEmitter> Emitters { get; set; }
	public AudioSource AudioSource { get; set; }
	public Vector3 EmitterPosition { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7325BC4 Offset: 0x7325BC4 VA: 0x7325BC4
	public List<AudioEmitterManager_Unity.MultiPositionEmitter> get_Emitters() { }

	[CompilerGenerated]
	// RVA: 0x7325BCC Offset: 0x7325BCC VA: 0x7325BCC
	private void set_Emitters(List<AudioEmitterManager_Unity.MultiPositionEmitter> value) { }

	[CompilerGenerated]
	// RVA: 0x7325BD4 Offset: 0x7325BD4 VA: 0x7325BD4
	public AudioSource get_AudioSource() { }

	[CompilerGenerated]
	// RVA: 0x7325BDC Offset: 0x7325BDC VA: 0x7325BDC
	private void set_AudioSource(AudioSource value) { }

	[CompilerGenerated]
	// RVA: 0x7325BE4 Offset: 0x7325BE4 VA: 0x7325BE4
	public Vector3 get_EmitterPosition() { }

	[CompilerGenerated]
	// RVA: 0x7325BF0 Offset: 0x7325BF0 VA: 0x7325BF0
	private void set_EmitterPosition(Vector3 value) { }

	// RVA: 0x7324FC8 Offset: 0x7324FC8 VA: 0x7324FC8
	public void .ctor(float updateInterval) { }

	// RVA: 0x7325220 Offset: 0x7325220 VA: 0x7325220
	public uint AddEmitter(Vector3 position, float maxAttenuation) { }

	// RVA: 0x73255FC Offset: 0x73255FC VA: 0x73255FC
	public void RemoveEmitter(uint playingID) { }

	// RVA: 0x7325688 Offset: 0x7325688 VA: 0x7325688
	public void ClearAll() { }

	// RVA: 0x7325444 Offset: 0x7325444 VA: 0x7325444
	public void UpdatePosition(uint playingID, Vector3 position) { }

	// RVA: 0x7326324 Offset: 0x7326324 VA: 0x7326324
	private AudioEmitterManager_Unity.MultiPositionEmitter GetEmitterFromID(uint playingID) { }

	// RVA: 0x73237BC Offset: 0x73237BC VA: 0x73237BC
	public void RunOneFrame(float deltaTime) { }

	// RVA: 0x7325C90 Offset: 0x7325C90 VA: 0x7325C90
	private void UpdateEmitterPosition() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MultiPositionEmitter // TypeDefIndex: 39526
{

	// Fields
	public readonly uint PlayingID; // 0x10
	public readonly float MaxAttenuation; // 0x14
	public Vector3 Position; // 0x18
	public Vector3 DirectionToListener; // 0x24
	public float DistanceToListener; // 0x30
	public float VolumeWeight; // 0x34

	// Methods

	// RVA: 0x7325BFC Offset: 0x7325BFC VA: 0x7325BFC
	public void .ctor(Vector3 position, float maxAttenuation) { }
}

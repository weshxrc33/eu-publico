// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AudioEngine_Unity : IAudioEngine // TypeDefIndex: 38644
{

	// Fields
	private readonly AudioResourceManager_Unity m_ResManager; // 0x10
	private readonly AudioEmitterManager_Unity m_EmitterManager; // 0x18
	private readonly AudioGameSyncManager_Unity m_GameSyncManager; // 0x20
	[CompilerGenerated]
	private AudioGroupManager <GroupManager>k__BackingField; // 0x28
	private readonly MusicManager m_MusicManager; // 0x30
	private readonly Dictionary<ResourceID, AudioFadeEffect> m_AudioFadeEffects; // 0x38
	private readonly List<ResourceID> m_FinishFadeEffect; // 0x40
	private bool m_ChangedSoundEffectVolume; // 0x48
	[CompilerGenerated]
	private bool <MusicOn>k__BackingField; // 0x49
	[CompilerGenerated]
	private bool <SoundEffectOn>k__BackingField; // 0x4A
	[CompilerGenerated]
	private float <MusicVolume>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <SoundEffectVolume>k__BackingField; // 0x50
	private GameObject m_OwnedObject; // 0x58
	private readonly ObjectPool<AudioResource> m_AudioResourcePool; // 0x60
	private readonly ObjectPool<AudioResWithCallBackDefault> m_AudioResourceWithCallBackPool; // 0x68
	private HashSet<AudioResource> m_RunningAudioResource; // 0x70
	private readonly HashSet<AudioResWithCallBackDefault> m_PlayingAudioResourceWithCallBack; // 0x78
	private readonly List<AudioResWithCallBackDefault> m_EndedSounds; // 0x80
	private PlayOnAudioAsyncLoaded m_PlayOnClipAsyncLoaded; // 0x88
	private readonly Queue<AudioPlaybackParams> m_PlaybackParamPool; // 0x90
	private ResourceID m_AmbienceResource; // 0x98

	// Properties
	public AudioResourceManager ResManager { get; }
	public AudioEmitterManager EmitterManager { get; }
	public AudioGameSyncManager GameSyncManager { get; }
	public AudioGroupManager GroupManager { get; set; }
	public MusicManager MusicManager { get; }
	public bool MusicOn { get; set; }
	public bool SoundEffectOn { get; set; }
	public float MusicVolume { get; set; }
	public float SoundEffectVolume { get; set; }

	// Methods

	// RVA: 0x70F300C Offset: 0x70F300C VA: 0x70F300C Slot: 6
	public AudioResourceManager get_ResManager() { }

	// RVA: 0x70F36A8 Offset: 0x70F36A8 VA: 0x70F36A8 Slot: 4
	public AudioEmitterManager get_EmitterManager() { }

	// RVA: 0x70FE664 Offset: 0x70FE664 VA: 0x70FE664 Slot: 5
	public AudioGameSyncManager get_GameSyncManager() { }

	[CompilerGenerated]
	// RVA: 0x70FE6C4 Offset: 0x70FE6C4 VA: 0x70FE6C4
	public AudioGroupManager get_GroupManager() { }

	[CompilerGenerated]
	// RVA: 0x70FE6CC Offset: 0x70FE6CC VA: 0x70FE6CC
	private void set_GroupManager(AudioGroupManager value) { }

	// RVA: 0x70FE6D4 Offset: 0x70FE6D4 VA: 0x70FE6D4
	public MusicManager get_MusicManager() { }

	// RVA: 0x70EE7DC Offset: 0x70EE7DC VA: 0x70EE7DC Slot: 7
	public void Init(GameObject ownedObject) { }

	// RVA: 0x70FE7F8 Offset: 0x70FE7F8 VA: 0x70FE7F8 Slot: 9
	public void OnGameDestroy() { }

	// RVA: 0x70FE9FC Offset: 0x70FE9FC VA: 0x70FE9FC Slot: 8
	public void RunOneFrame(float gameTime, float deltaTime) { }

	// RVA: 0x70FEB30 Offset: 0x70FEB30 VA: 0x70FEB30
	private void UpdateFadeEffects(float deltaTime) { }

	[CompilerGenerated]
	// RVA: 0x70FF7FC Offset: 0x70FF7FC VA: 0x70FF7FC Slot: 41
	public bool get_MusicOn() { }

	[CompilerGenerated]
	// RVA: 0x70FF804 Offset: 0x70FF804 VA: 0x70FF804
	private void set_MusicOn(bool value) { }

	[CompilerGenerated]
	// RVA: 0x70FF80C Offset: 0x70FF80C VA: 0x70FF80C Slot: 10
	public bool get_SoundEffectOn() { }

	[CompilerGenerated]
	// RVA: 0x70FF814 Offset: 0x70FF814 VA: 0x70FF814
	private void set_SoundEffectOn(bool value) { }

	[CompilerGenerated]
	// RVA: 0x70FF81C Offset: 0x70FF81C VA: 0x70FF81C Slot: 42
	public float get_MusicVolume() { }

	[CompilerGenerated]
	// RVA: 0x70FF824 Offset: 0x70FF824 VA: 0x70FF824
	private void set_MusicVolume(float value) { }

	[CompilerGenerated]
	// RVA: 0x70FF82C Offset: 0x70FF82C VA: 0x70FF82C Slot: 11
	public float get_SoundEffectVolume() { }

	[CompilerGenerated]
	// RVA: 0x70FF834 Offset: 0x70FF834 VA: 0x70FF834
	private void set_SoundEffectVolume(float value) { }

	// RVA: 0x70FF83C Offset: 0x70FF83C VA: 0x70FF83C Slot: 43
	public void SetMusicOn(bool value) { }

	// RVA: 0x70FF8EC Offset: 0x70FF8EC VA: 0x70FF8EC Slot: 13
	public void SetSoundEffectOn(bool v) { }

	[IDTag(1)]
	// RVA: 0x70F80AC Offset: 0x70F80AC VA: 0x70F80AC Slot: 44
	public void SetMusicVolume(float vol) { }

	[IDTag(0)]
	// RVA: 0x70F7F30 Offset: 0x70F7F30 VA: 0x70F7F30
	public void SetMusicVolume(float vol, float fadeTime) { }

	// RVA: 0x70FF960 Offset: 0x70FF960 VA: 0x70FF960 Slot: 12
	public void SetSoundEffectVolume(float v) { }

	// RVA: 0x70FFB00 Offset: 0x70FFB00 VA: 0x70FFB00 Slot: 14
	public void OnSettingChanged() { }

	// RVA: 0x70F089C Offset: 0x70F089C VA: 0x70F089C
	public void OnAudioConfigurationChanged() { }

	// RVA: 0x70FFDA4 Offset: 0x70FFDA4 VA: 0x70FFDA4 Slot: 51
	public void OnMicStateChanged(bool isMute, float factor) { }

	[IDTag(0)]
	// RVA: 0x710004C Offset: 0x710004C VA: 0x710004C
	public static void RecordAudioMixerUsage(ResourceID resourceID, Object bus) { }

	[IDTag(1)]
	// RVA: 0x7100158 Offset: 0x7100158 VA: 0x7100158
	public static void RecordAudioMixerUsage(string resourceName, Object bus) { }

	[IDTag(0)]
	// RVA: 0x7100264 Offset: 0x7100264 VA: 0x7100264
	private AudioResource AllocAndLoadAudioResourceClip(ResourceID sound, bool loop) { }

	[IDTag(1)]
	// RVA: 0x7100558 Offset: 0x7100558 VA: 0x7100558
	private AudioResWithCallBackDefault AllocAndLoadAudioResourceClip(ResourceID sound, bool loop, AudioEndInternalCallBack callBack) { }

	// RVA: 0x70F0F64 Offset: 0x70F0F64 VA: 0x70F0F64
	public AudioClip LoadAudioClip(ResourceID sound) { }

	// RVA: 0x71007B0 Offset: 0x71007B0 VA: 0x71007B0 Slot: 49
	public void UnloadAudio(ResourceID sound) { }

	// RVA: 0x7100824 Offset: 0x7100824 VA: 0x7100824 Slot: 50
	public void UnloadAudiosByABPath(string abPath) { }

	// RVA: 0x70FF340 Offset: 0x70FF340 VA: 0x70FF340
	private void RecycleAudioResources() { }

	// RVA: 0x70FE72C Offset: 0x70FE72C VA: 0x70FE72C
	private void SetupAsyncPlaybackDelegates() { }

	// RVA: 0x7100918 Offset: 0x7100918 VA: 0x7100918
	private void PlayOnClipAsyncLoaded(AudioAsyncLoadData loadData) { }

	// RVA: 0x71011B4 Offset: 0x71011B4 VA: 0x71011B4
	public void CancelThreeDSoundAsync(uint playingID) { }

	// RVA: 0x70F5690 Offset: 0x70F5690 VA: 0x70F5690 Slot: 15
	public AudioPlaybackParams GetPlaybackParams() { }

	// RVA: 0x70F1654 Offset: 0x70F1654 VA: 0x70F1654 Slot: 16
	public void ReturnPlaybackParams(AudioPlaybackParams playbackParams) { }

	// RVA: 0x7101238 Offset: 0x7101238 VA: 0x7101238 Slot: 32
	public AudioResWithCallBackBase PlayOneShotWithCallBack(ResourceID sound, AudioEndInternalCallBack callBack, float volume = 1) { }

	// RVA: 0x71014C4 Offset: 0x71014C4 VA: 0x71014C4 Slot: 36
	public void StopOneShotWithCallBack(AudioResWithCallBackBase resource) { }

	// RVA: 0x71016A4 Offset: 0x71016A4 VA: 0x71016A4 Slot: 31
	public void PlayOneShotAsync(ResourceID sound, AudioPlaybackParams optionalParams, ResourceManager.LoadPriority lp = 1) { }

	// RVA: 0x7101738 Offset: 0x7101738 VA: 0x7101738 Slot: 30
	public GameObject PlayOneShot(ResourceID sound, AudioPlaybackParams optionalParams) { }

	// RVA: 0x71017D8 Offset: 0x71017D8 VA: 0x71017D8
	public GameObject UGCPlayOneShot(AudioClip soundClip, float volume = 1, int inGameGroup = -1, float speed = 1) { }

	[IDTag(0)]
	// RVA: 0x7101BA4 Offset: 0x7101BA4 VA: 0x7101BA4 Slot: 33
	public void StopPlayShot() { }

	[IDTag(1)]
	// RVA: 0x7101C14 Offset: 0x7101C14 VA: 0x7101C14 Slot: 34
	public void StopPlayShot(GameObject emitter) { }

	// RVA: 0x7101D38 Offset: 0x7101D38 VA: 0x7101D38 Slot: 35
	public void StopSoundByPlayingID(uint playingID, float fadeOutTime = 0, bool autoUnload = false) { }

	// RVA: 0x7101EB4 Offset: 0x7101EB4 VA: 0x7101EB4
	internal void StopSoundInstance(SoundInstance_Unity sound, float fadeOutTime = 0, bool autoUnload = false) { }

	// RVA: 0x7101F74 Offset: 0x7101F74 VA: 0x7101F74 Slot: 20
	public void PauseSound(uint playingID, bool isPaused) { }

	// RVA: 0x7102034 Offset: 0x7102034 VA: 0x7102034 Slot: 21
	public void BreakSound(uint playingID) { }

	// RVA: 0x71020D8 Offset: 0x71020D8 VA: 0x71020D8 Slot: 22
	public void SeekSoundByTime(uint playingID, float time = 0) { }

	// RVA: 0x7102198 Offset: 0x7102198 VA: 0x7102198 Slot: 23
	public void SeekSoundByPercent(uint playingID, float percent = 0) { }

	// RVA: 0x7102258 Offset: 0x7102258 VA: 0x7102258 Slot: 26
	public AudioResource Play2DLoopStart(ResourceID sound, AudioPlaybackParams optionalParams) { }

	// RVA: 0x7102898 Offset: 0x7102898 VA: 0x7102898
	public bool IsRunning2DResource(AudioResource sound) { }

	// RVA: 0x7102A4C Offset: 0x7102A4C VA: 0x7102A4C
	public AudioResource UGCPop2DLoopAudioSource(float volume = 1, ESoundOwner ownerType = 0, int inGameGroup = -1) { }

	// RVA: 0x7102E88 Offset: 0x7102E88 VA: 0x7102E88 Slot: 27
	public void Play2DLoopStop(AudioResource audioSourceObj, bool fade, bool isNeedUnloadAudioData = false, float volumeChangeSpeed = 1) { }

	// RVA: 0x71030F8 Offset: 0x71030F8 VA: 0x71030F8
	private void StopAll2DLoopSound() { }

	// RVA: 0x71033A0 Offset: 0x71033A0 VA: 0x71033A0
	private bool Can2DSoundPlay(ResourceID soundID, AudioGroup group, AudioPlaybackParams_Unity optionalParams) { }

	// RVA: 0x70F57A4 Offset: 0x70F57A4 VA: 0x70F57A4 Slot: 17
	public uint PlaySound2D(ResourceID soundID, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x7100B3C Offset: 0x7100B3C VA: 0x7100B3C
	private SoundInstance_Unity PlaySound2DInternal(uint playingID, ResourceID soundID, AudioClip clip, AudioGroup group, AudioPlaybackParams_Unity optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x7103470 Offset: 0x7103470 VA: 0x7103470
	private PlaySoundResult Can3DSoundPlay(ResourceID soundID, Vector3 worldPos, AudioGroup group, AudioPlaybackParams_Unity optionalParams) { }

	// RVA: 0x710376C Offset: 0x710376C VA: 0x710376C Slot: 18
	public uint PlaySound3D(ResourceID soundID, GameObject emitter, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x7100D1C Offset: 0x7100D1C VA: 0x7100D1C
	private SoundInstance_Unity PlaySound3DInternal(uint playingID, ResourceID soundID, AudioClip clip, GameObject emitter, Vector3 worldPos, AudioGroup group, bool isVirtualized, AudioPlaybackParams_Unity optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x7103D0C Offset: 0x7103D0C VA: 0x7103D0C Slot: 19
	public uint PlaySoundAtLocation(ResourceID soundID, Vector3 worldPos, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x710421C Offset: 0x710421C VA: 0x710421C Slot: 29
	public void Play3DLoopStop(GameObject emitter) { }

	// RVA: 0x710435C Offset: 0x710435C VA: 0x710435C Slot: 24
	public GameObject Play3DShot(ResourceID sound, Transform parent, Vector3 worldPos, AudioPlaybackParams optionalParams, bool allowAsync = true, bool isStoppable = false) { }

	// RVA: 0x7104534 Offset: 0x7104534 VA: 0x7104534 Slot: 28
	public GameObject Play3DLoopStart(ResourceID sound, Transform parent, AudioPlaybackParams optionalParams) { }

	// RVA: 0x7104664 Offset: 0x7104664 VA: 0x7104664
	public AudioSource UGCPop3DLoopAudioSource(Transform parent, ResourceID audioSourceID, float volume = 1, float distance = -1) { }

	// RVA: 0x70FE8EC Offset: 0x70FE8EC VA: 0x70FE8EC Slot: 37
	public void StopAllSounds() { }

	// RVA: 0x71048DC Offset: 0x71048DC VA: 0x71048DC Slot: 25
	public void Stop3DShot(GameObject emitter) { }

	// RVA: 0x70F6918 Offset: 0x70F6918 VA: 0x70F6918 Slot: 38
	public uint PlayMultiPositionSound(ResourceID sound, Vector3 position, float maxAttenuation, int mixerGroup = 22, float updateInterval = 0.5) { }

	// RVA: 0x70F6DB0 Offset: 0x70F6DB0 VA: 0x70F6DB0 Slot: 39
	public void UpdateMultiPositionSound(ResourceID sound, uint playingID, Vector3 newPosition) { }

	// RVA: 0x70F6F60 Offset: 0x70F6F60 VA: 0x70F6F60 Slot: 40
	public bool StopMultiPositionSound(ResourceID sound, uint playingID) { }

	// RVA: 0x7102570 Offset: 0x7102570 VA: 0x7102570
	private float PlaySoundEffectInternal(ResourceID soundID, AudioSource audioSource, AudioClip clip, AudioPlaybackParams_Unity optionalParams) { }

	// RVA: 0x71049E8 Offset: 0x71049E8 VA: 0x71049E8
	internal MultiSound LoadMultiSound(ResourceID soundID) { }

	// RVA: 0x70F1F58 Offset: 0x70F1F58 VA: 0x70F1F58
	internal uint PlayMultiSound(ResourceID soundID, GameObject emitter, bool isLowMemory = false, bool async = false, AudioPlaybackParams_Unity playParams) { }

	// RVA: 0x70F22C8 Offset: 0x70F22C8 VA: 0x70F22C8
	internal void ResetMultiSound(ResourceID soundID, GameObject emitter) { }

	// RVA: 0x7104B14 Offset: 0x7104B14 VA: 0x7104B14 Slot: 45
	public void PlayMusic(ResourceID resourceID, bool loop, int mixerGroup, int priority = -1) { }

	// RVA: 0x70FE97C Offset: 0x70FE97C VA: 0x70FE97C Slot: 46
	public void StopMusic(float fadeOutTime = 1) { }

	// RVA: 0x70F8288 Offset: 0x70F8288 VA: 0x70F8288
	public void PlayHorizontalStinger(ResourceID resourceID) { }

	// RVA: 0x70F85A4 Offset: 0x70F85A4 VA: 0x70F85A4
	public bool InterruptHorizontalStinger(bool crossFade = true, float fadeTime = 0.2) { }

	// RVA: 0x7104E50 Offset: 0x7104E50 VA: 0x7104E50 Slot: 47
	public ResourceID GetCurrentPlayingMusic() { }

	// RVA: 0x7104F48 Offset: 0x7104F48 VA: 0x7104F48 Slot: 48
	public bool IsMusicPlaying(ResourceID resourceID) { }

	// RVA: 0x70F7074 Offset: 0x70F7074 VA: 0x70F7074
	public AudioResource PlayAmbience(ResourceID sound, float fadeTime = 2, bool isNeedUnloadAudioData = false) { }

	// RVA: 0x70F7550 Offset: 0x70F7550 VA: 0x70F7550
	public void StopAmbience(AudioResource sound, float volChangeTime = 2) { }

	// RVA: 0x70EE410 Offset: 0x70EE410 VA: 0x70EE410
	public void .ctor() { }
}

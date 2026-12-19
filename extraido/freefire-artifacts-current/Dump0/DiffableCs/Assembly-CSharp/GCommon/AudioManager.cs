// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AudioManager : MonoBehaviour // TypeDefIndex: 38634
{

	// Fields
	public static bool EnablePlayOneShot; // 0x0
	private static bool s_EnableAsyncLoadForLowest; // 0x1
	private static bool s_EnableAsyncLoadForLow; // 0x2
	private static bool s_EnableAsyncLoadForUltra; // 0x3
	private static float s_AsyncLoadMaxDelay; // 0x4
	private static AudioManager m_Instance; // 0x8
	private GIEBCJDKJJF m_Quality; // 0x20
	private static float m_KillSoundEffectVolume; // 0x10
	private EAudioEngineType m_DefaultEngineType; // 0x24
	private readonly Dictionary<int, IAudioEngine> m_AudioEngineMap; // 0x28
	private AudioChannel[] m_ChannelMap; // 0x30
	private bool m_WwiseDownloadState; // 0x38
	private bool m_HaveInitNeedDuplicateAudio; // 0x39
	private readonly List<ResourceID> m_NeedExceptDuplicateAudio; // 0x40
	private readonly Dictionary<ResourceID, float> m_LastPlaySoundTimeStamp; // 0x48
	private AudioSource m_BotAgentAudioSource; // 0x50
	private bool m_IsBotAgentAudioCSMode; // 0x58
	private AudioClip m_StreamingClip; // 0x60
	private MemoryStream m_StreamingVoiceAudioData; // 0x68
	private int m_StreamingVoiceAudioDataReadPos; // 0x70
	private readonly int m_StreamingVoiceFrequency; // 0x74

	// Properties
	public static AudioManager instance { get; }
	public bool MusicOn { get; }
	public bool SoundEffectOn { get; }
	public float MusicVolume { get; }
	public float SoundEffectVolume { get; }
	public EAudioEngineType DefaultEngineType { get; set; }

	// Methods

	// RVA: 0x70EC9B0 Offset: 0x70EC9B0 VA: 0x70EC9B0
	public static AudioManager get_instance() { }

	// RVA: 0x70EE260 Offset: 0x70EE260 VA: 0x70EE260
	private void Awake() { }

	// RVA: 0x70EEA28 Offset: 0x70EEA28 VA: 0x70EEA28
	private void InitAudioChannel() { }

	// RVA: 0x70EEC40 Offset: 0x70EEC40 VA: 0x70EEC40
	public void OnGameDestroy() { }

	// RVA: 0x70EEF04 Offset: 0x70EEF04 VA: 0x70EEF04
	private void OnDestroy() { }

	// RVA: 0x70EECA0 Offset: 0x70EECA0 VA: 0x70EECA0
	public void ClearAllSound() { }

	// RVA: 0x70EEFD4 Offset: 0x70EEFD4 VA: 0x70EEFD4
	public void RunOneFrame(float gameTime, float deltaTime) { }

	// RVA: 0x70EF218 Offset: 0x70EF218 VA: 0x70EF218
	public bool get_MusicOn() { }

	// RVA: 0x70EF3B8 Offset: 0x70EF3B8 VA: 0x70EF3B8
	public bool get_SoundEffectOn() { }

	// RVA: 0x70ECA54 Offset: 0x70ECA54 VA: 0x70ECA54
	public float get_MusicVolume() { }

	// RVA: 0x70EF41C Offset: 0x70EF41C VA: 0x70EF41C
	public float get_SoundEffectVolume() { }

	// RVA: 0x70EF480 Offset: 0x70EF480 VA: 0x70EF480
	public void SetMusicOn(bool v) { }

	// RVA: 0x70EF6A4 Offset: 0x70EF6A4 VA: 0x70EF6A4
	public void SetMusicVolume(float v) { }

	// RVA: 0x70EF8D4 Offset: 0x70EF8D4 VA: 0x70EF8D4
	public void SetSoundEffectVolume(float v) { }

	// RVA: 0x70EFB04 Offset: 0x70EFB04 VA: 0x70EFB04
	public void SetSoundEffectOn(bool v) { }

	// RVA: 0x70EFD28 Offset: 0x70EFD28 VA: 0x70EFD28
	public void OnSettingChanged() { }

	// RVA: 0x70EFF40 Offset: 0x70EFF40 VA: 0x70EFF40
	public void OnMicStateChange(bool isMute, float factor) { }

	// RVA: 0x70F017C Offset: 0x70F017C VA: 0x70F017C
	public void SetQualityLevel(GIEBCJDKJJF quality) { }

	// RVA: 0x70F051C Offset: 0x70F051C VA: 0x70F051C
	public static void SetAsyncLoad(float maxDelay, bool enableForLowest, bool enableForLow, bool enableForUltra) { }

	// RVA: 0x70F01E0 Offset: 0x70F01E0 VA: 0x70F01E0
	private void UpdateEngineAsyncLoad() { }

	// RVA: 0x70F0684 Offset: 0x70F0684 VA: 0x70F0684
	private void OnAudioConfigurationChanged(bool deviceWasChanged) { }

	// RVA: 0x70F096C Offset: 0x70F096C VA: 0x70F096C
	public EAudioEngineType get_DefaultEngineType() { }

	// RVA: 0x70F09C4 Offset: 0x70F09C4 VA: 0x70F09C4
	public void set_DefaultEngineType(EAudioEngineType value) { }

	// RVA: -1 Offset: -1
	public static T GetInstanceByEngineType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D12D0 Offset: 0x78D12D0 VA: 0x78D12D0
	|-AudioManager.GetInstanceByEngineType<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x70F0A2C Offset: 0x70F0A2C VA: 0x70F0A2C
	private static EAudioEngineType GetAudioEngineKeyByType(Type type) { }

	// RVA: 0x70F0AF8 Offset: 0x70F0AF8 VA: 0x70F0AF8
	public IAudioEngine GetAudioEngineByType(EAudioEngineType targetEngine) { }

	// RVA: 0x70EF284 Offset: 0x70EF284 VA: 0x70EF284
	public AudioEngine_Unity GetUnityEngine() { }

	// RVA: 0x70F0B94 Offset: 0x70F0B94 VA: 0x70F0B94
	public void InitWwiseSoundDownloadState() { }

	// RVA: 0x70F0CF4 Offset: 0x70F0CF4 VA: 0x70F0CF4
	public bool UsedWwiseSound(bool specialProcessForAim = false) { }

	// RVA: 0x70F0E04 Offset: 0x70F0E04 VA: 0x70F0E04
	public float GetAudioClipLengthBySoundRes(ResourceID sound) { }

	// RVA: 0x70F0FD0 Offset: 0x70F0FD0 VA: 0x70F0FD0
	public void UnloadAudio(ResourceID sound, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F11CC Offset: 0x70F11CC VA: 0x70F11CC
	public void UnloadAudiosByABPath(string abPath) { }

	// RVA: 0x70F13F8 Offset: 0x70F13F8 VA: 0x70F13F8
	public AudioPlaybackParams GetPlaybackParams(EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F1574 Offset: 0x70F1574 VA: 0x70F1574
	public void ReturnPlaybackParams(AudioPlaybackParams optionalParams) { }

	// RVA: 0x70F1714 Offset: 0x70F1714 VA: 0x70F1714
	public uint PlaySound2D(ResourceID soundID, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x70F195C Offset: 0x70F195C VA: 0x70F195C
	public uint PlaySound3D(ResourceID soundID, GameObject emitter, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x70F1BB0 Offset: 0x70F1BB0 VA: 0x70F1BB0
	public uint PlaySoundAtLocation(ResourceID soundID, Vector3 location, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback) { }

	// RVA: 0x70F1E3C Offset: 0x70F1E3C VA: 0x70F1E3C
	public uint PlayMultiSound(ResourceID soundID, GameObject emitter, bool isLowMemory = false, bool async = false, AudioPlaybackParams optionalParams) { }

	// RVA: 0x70F21AC Offset: 0x70F21AC VA: 0x70F21AC
	public void ResetMultiSound(ResourceID soundID, GameObject emitter) { }

	// RVA: 0x70F23CC Offset: 0x70F23CC VA: 0x70F23CC
	public void StopSoundByPlayingID(ref uint playingID, float fadeOutTime = 0, bool autoUnload = false) { }

	// RVA: 0x70F2784 Offset: 0x70F2784 VA: 0x70F2784
	public void PauseSound(uint playingID, bool isPaused) { }

	// RVA: 0x70F29C4 Offset: 0x70F29C4 VA: 0x70F29C4
	public void SeekOnSound(uint playingID, float time = 0, bool byPercent = false) { }

	// RVA: 0x70F2CB8 Offset: 0x70F2CB8 VA: 0x70F2CB8
	public void BreakSound(uint playingID) { }

	// RVA: 0x70F2EE8 Offset: 0x70F2EE8 VA: 0x70F2EE8
	public bool IsSoundLoading(uint playingID) { }

	// RVA: 0x70F3064 Offset: 0x70F3064 VA: 0x70F3064
	public bool IsTrackedSoundPlaying(uint playingID) { }

	// RVA: 0x70F32F0 Offset: 0x70F32F0 VA: 0x70F32F0
	public bool IsSoundPlaying(uint playingID) { }

	// RVA: 0x70F3564 Offset: 0x70F3564 VA: 0x70F3564
	public void UpdateVolume(uint playingID, float volume) { }

	// RVA: 0x70F3700 Offset: 0x70F3700 VA: 0x70F3700
	public void UpdatePitch(uint playingID, float pitch) { }

	[Obsolete]
	[IDTag(0)]
	// RVA: 0x70F3844 Offset: 0x70F3844 VA: 0x70F3844
	public GameObject Play3DShot(ResourceID sound, Vector3 worldPos, ResourceID audioSourceID, float volume = 1, ESoundOwner ownerType = 0, EAudioEngineType targetEngine = 0, bool allowAsync = true, bool isStoppable = false, int inGameGroup = -1) { }

	[Obsolete]
	[IDTag(1)]
	// RVA: 0x70F3C34 Offset: 0x70F3C34 VA: 0x70F3C34
	public GameObject Play3DShot(ResourceID sound, Transform parent, ResourceID audioSourceID, float volume = 1, ESoundOwner ownerType = 0, EAudioEngineType targetEngine = 0, bool allowAsync = true, bool isStoppable = false, int inGameGroup = -1) { }

	// RVA: 0x70F3F1C Offset: 0x70F3F1C VA: 0x70F3F1C
	public void Stop3DShot(GameObject emitter) { }

	// RVA: 0x70F4140 Offset: 0x70F4140 VA: 0x70F4140
	public void InitAudioGroupInfo(uint groupID, int limitCount, int maxRange = 25) { }

	// RVA: 0x70F41DC Offset: 0x70F41DC VA: 0x70F41DC
	public void ClearAudioGroupMap() { }

	// RVA: 0x70F4258 Offset: 0x70F4258 VA: 0x70F4258
	public void ClearAudio3DPool() { }

	[Obsolete]
	// RVA: 0x70F437C Offset: 0x70F437C VA: 0x70F437C
	public AudioResource Play2DLoopStart(ResourceID sound, float volume = 1, ESoundOwner ownerType = 0, EAudioEngineType targetEngine = 0, int mixerGroup = -1) { }

	[Obsolete]
	// RVA: 0x70F46CC Offset: 0x70F46CC VA: 0x70F46CC
	public void Play2DLoopStop(AudioResource audioSourceObj, bool fade, bool isNeedUnloadAudioData = false, EAudioEngineType targetEngine = 0, float volumeChangeSpeed = 1) { }

	// RVA: 0x70F4784 Offset: 0x70F4784 VA: 0x70F4784
	private void Play2DLoopStopInternal(AudioResource audioSourceObj, bool fade, bool isNeedUnloadAudioData, EAudioEngineType targetEngine, float volumeChangeSpeed = 1) { }

	[Obsolete]
	// RVA: 0x70F4950 Offset: 0x70F4950 VA: 0x70F4950
	public GameObject Play3DLoopStart(ResourceID sound, Transform parent, ResourceID audioSourceID, float volume = 1, ESoundOwner ownerType = 0, EAudioEngineType targetEngine = 0) { }

	[Obsolete]
	// RVA: 0x70F4CC0 Offset: 0x70F4CC0 VA: 0x70F4CC0
	public void Play3DLoopStop(GameObject audioSourceObj, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F4D3C Offset: 0x70F4D3C VA: 0x70F4D3C
	private void Play3DLoopStopInternal(GameObject audioSourceObj, EAudioEngineType targetEngine) { }

	// RVA: 0x70F4EC4 Offset: 0x70F4EC4 VA: 0x70F4EC4
	public void PlayOneShotWithChannel(ResourceID sound, EAudioChannel channel, AudioManager.AudioEndCallBack callBack, float volume = 1, EAudioEngineType targetEngine = 0) { }

	[Obsolete]
	// RVA: 0x70F4FB8 Offset: 0x70F4FB8 VA: 0x70F4FB8
	public GameObject PlayOneShot(ResourceID sound, float volume = 1, ESoundOwner ownerType = 0, EAudioEngineType targetEngine = 0, int inGameGroup = -1, ResourceID audioSourceRes) { }

	// RVA: 0x70F5448 Offset: 0x70F5448 VA: 0x70F5448
	public uint PlayTrackedOneShotAsync(ResourceID sound) { }

	[Obsolete]
	// RVA: 0x70F5BDC Offset: 0x70F5BDC VA: 0x70F5BDC
	public void PlayOneShotAsync(ResourceID sound, ResourceManager.LoadPriority lp = 1, float volume = 1, ESoundOwner ownerType = 0, EAudioEngineType targetEngine = 0, int inGameGroup = -1, ResourceID audioSourceRes) { }

	// RVA: 0x70F5F58 Offset: 0x70F5F58 VA: 0x70F5F58
	public void RecordPlayingSound(GameObject result, EAudioEngineType targetEngine) { }

	// RVA: 0x70F5FD0 Offset: 0x70F5FD0 VA: 0x70F5FD0
	internal AudioResWithCallBackBase PlayOneShotInternal(ResourceID sound, ref EAudioEngineType targetEngine, AudioEndInternalCallBack callback, float volume = 1) { }

	[IDTag(1)]
	// RVA: 0x70F6214 Offset: 0x70F6214 VA: 0x70F6214
	public void StopPlayShot() { }

	[IDTag(0)]
	// RVA: 0x70F642C Offset: 0x70F642C VA: 0x70F642C
	public void StopPlayShot(GameObject obj, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F6604 Offset: 0x70F6604 VA: 0x70F6604
	public void StopPlayShotWithChannel(EAudioChannel channel) { }

	// RVA: 0x70F6698 Offset: 0x70F6698 VA: 0x70F6698
	internal void StopPlayShotInternal(AudioResWithCallBackBase resource, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F682C Offset: 0x70F682C VA: 0x70F682C
	public uint PlayMultiPositionSound(ResourceID sound, Vector3 position, float attenuation, int mixerGroup = 22, float updateInterval = 0.5) { }

	// RVA: 0x70F6CA0 Offset: 0x70F6CA0 VA: 0x70F6CA0
	public void UpdateMultiPositionSound(ResourceID sound, uint playingID, Vector3 position) { }

	// RVA: 0x70F6E78 Offset: 0x70F6E78 VA: 0x70F6E78
	public bool StopMultiPositionSound(ResourceID sound, uint playingID) { }

	// RVA: 0x70F6FEC Offset: 0x70F6FEC VA: 0x70F6FEC
	public AudioResource PlayAmbience(ResourceID sound, float fadeTime = 2) { }

	// RVA: 0x70F74B8 Offset: 0x70F74B8 VA: 0x70F74B8
	public void StopAmbience(AudioResource sound, float fadeTime = 2) { }

	// RVA: 0x70F7738 Offset: 0x70F7738 VA: 0x70F7738
	public void PlayMusic(ResourceID musicID, bool loop = true, EAudioEngineType targetEngine = 0, int mixerGroup = 0, int priority = -1) { }

	// RVA: 0x70F7AEC Offset: 0x70F7AEC VA: 0x70F7AEC
	public ResourceID GetCurrentPlayingMusic(EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F795C Offset: 0x70F795C VA: 0x70F795C
	public bool IsMusicPlaying(ResourceID audioID, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F7CC4 Offset: 0x70F7CC4 VA: 0x70F7CC4
	public void StopMusic(float fadeOutTime = 1) { }

	// RVA: 0x70F7E54 Offset: 0x70F7E54 VA: 0x70F7E54
	public void PlayCurrentMusicFadeEffect(float targetVolume, bool needOverride = false, EAudioEngineType targetEngine = 0, float fadeTime = 0) { }

	// RVA: 0x70F8208 Offset: 0x70F8208 VA: 0x70F8208
	public void PlayHorizontalStinger(ResourceID resourceID, EAudioEngineType engine = 0) { }

	// RVA: 0x70F849C Offset: 0x70F849C VA: 0x70F849C
	public void InterruptHorizontalStinger(bool crossFade = true, float fadeTime = 0.2) { }

	// RVA: 0x70F8630 Offset: 0x70F8630 VA: 0x70F8630
	public GameObject GetGlobalEmitter(EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F87C4 Offset: 0x70F87C4 VA: 0x70F87C4
	public GameObject GetEmitterFromPlayingID(uint playingID, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x70F8964 Offset: 0x70F8964 VA: 0x70F8964
	public SoundInstance GetSoundInstance(uint playingID) { }

	// RVA: 0x70F8BB4 Offset: 0x70F8BB4 VA: 0x70F8BB4
	public Vector3 GetListenerPosition(EAudioEngineType targetEngine = -1) { }

	// RVA: 0x70F8DF0 Offset: 0x70F8DF0 VA: 0x70F8DF0
	public float GetSquareDistanceToListener(Vector3 worldPos, EAudioEngineType targetEngine = -1) { }

	// RVA: 0x70F9014 Offset: 0x70F9014 VA: 0x70F9014
	public void SetGlobalParameter(uint parameterID, float value, EAudioEngineType engineType) { }

	// RVA: -1 Offset: -1
	public void SetState<TGroupType>(TGroupType value, EAudioEngineType engineType = -1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D1B50 Offset: 0x78D1B50 VA: 0x78D1B50
	|-AudioManager.SetState<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public TGroupType GetState<TGroupType>(EAudioEngineType engineType = -1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D1538 Offset: 0x78D1538 VA: 0x78D1538
	|-AudioManager.GetState<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void SetSwitch<TGroupType>(TGroupType value, GameObject emitter, EAudioEngineType engineType = -1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D2028 Offset: 0x78D2028 VA: 0x78D2028
	|-AudioManager.SetSwitch<Int32Enum>
	|
	|-RVA: 0x78D23AC Offset: 0x78D23AC VA: 0x78D23AC
	|-AudioManager.SetSwitch<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x70F91F4 Offset: 0x70F91F4 VA: 0x70F91F4
	public void SetSwitch(string groupName, string value, GameObject emitter, EAudioEngineType engineType = -1) { }

	// RVA: -1 Offset: -1
	public TGroupType GetSwitch<TGroupType>(GameObject emitter, EAudioEngineType engineType = -1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D177C Offset: 0x78D177C VA: 0x78D177C
	|-AudioManager.GetSwitch<Int32Enum>
	|
	|-RVA: 0x78D1908 Offset: 0x78D1908 VA: 0x78D1908
	|-AudioManager.GetSwitch<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x70F95C8 Offset: 0x70F95C8 VA: 0x70F95C8
	public void SetParameter(uint parameterID, float value, GameObject emitter, EAudioEngineType engineType = -1) { }

	// RVA: 0x70F99A8 Offset: 0x70F99A8 VA: 0x70F99A8
	public float GetParameter(uint parameterID, GameObject emitter, EAudioEngineType engineType = -1) { }

	// RVA: 0x70F5284 Offset: 0x70F5284 VA: 0x70F5284
	internal bool CanPlayOneShot(ResourceID sound) { }

	// RVA: 0x70F9BD8 Offset: 0x70F9BD8 VA: 0x70F9BD8
	private bool CheckCanPlayThisSound(ResourceID resID) { }

	// RVA: 0x70F9DB0 Offset: 0x70F9DB0 VA: 0x70F9DB0
	private void InitNeedDuplicateExceptAudio() { }

	// RVA: 0x70FA258 Offset: 0x70FA258 VA: 0x70FA258
	public void InitBotAgentVoice(bool UGCLLMInit = false, bool isCSMode = false) { }

	// RVA: 0x70FA690 Offset: 0x70FA690 VA: 0x70FA690
	private void OnStreamVoiceAudioRead(float[] data) { }

	// RVA: 0x70FA86C Offset: 0x70FA86C VA: 0x70FA86C
	private void OnStreamVoiceAudioSetPosition(int newPosition) { }

	// RVA: 0x70FA8D0 Offset: 0x70FA8D0 VA: 0x70FA8D0
	public void PlayStreamVoice() { }

	// RVA: 0x70FA9CC Offset: 0x70FA9CC VA: 0x70FA9CC
	public float GetRemainingStreamingVoiceTime() { }

	[IDTag(0)]
	// RVA: 0x70FAAA4 Offset: 0x70FAAA4 VA: 0x70FAAA4
	public void UploadStreamingVoiceData(byte[] data) { }

	[IDTag(1)]
	// RVA: 0x70FAB40 Offset: 0x70FAB40 VA: 0x70FAB40
	public void UploadStreamingVoiceData(int length, byte[] data) { }

	[IDTag(2)]
	// RVA: 0x70FACB4 Offset: 0x70FACB4 VA: 0x70FACB4
	public void UploadStreamingVoiceData(int length, byte[] data, int offset) { }

	// RVA: 0x70FAF38 Offset: 0x70FAF38 VA: 0x70FAF38
	public void StopStreamingVoice() { }

	// RVA: 0x70FAFC8 Offset: 0x70FAFC8 VA: 0x70FAFC8
	public void PlayClip(AudioClip clip) { }

	// RVA: 0x70FB054 Offset: 0x70FB054 VA: 0x70FB054
	public bool IsBotAgentVoicePlaying() { }

	// RVA: 0x70FB17C Offset: 0x70FB17C VA: 0x70FB17C
	public bool IsStreamingAudioClipPlaying() { }

	// RVA: 0x70FB2BC Offset: 0x70FB2BC VA: 0x70FB2BC
	public bool IsBotAgentAduioClipPlaying() { }

	// RVA: 0x70FB3F8 Offset: 0x70FB3F8 VA: 0x70FB3F8
	public void SetBotAgentVoiceVolume(float volume) { }

	// RVA: 0x70FB478 Offset: 0x70FB478 VA: 0x70FB478
	public bool IsBotAgentVoiceCSMode() { }

	// RVA: 0x70FB4D8 Offset: 0x70FB4D8 VA: 0x70FB4D8
	public void ClearBotAgentVoice() { }

	// RVA: 0x70FB5C4 Offset: 0x70FB5C4 VA: 0x70FB5C4
	public void .ctor() { }

	// RVA: 0x70FB744 Offset: 0x70FB744 VA: 0x70FB744
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AudioEndCallBack : MulticastDelegate // TypeDefIndex: 38633
{

	// Methods

	// RVA: 0x70FB83C Offset: 0x70FB83C VA: 0x70FB83C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x70FB8E0 Offset: 0x70FB8E0 VA: 0x70FB8E0 Slot: 13
	public virtual void Invoke(uint playingID, bool endByCancel, ResourceID resID);

	// RVA: 0x70FB8F8 Offset: 0x70FB8F8 VA: 0x70FB8F8 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint playingID, bool endByCancel, ResourceID resID, AsyncCallback callback, object object);

	// RVA: 0x70FBA08 Offset: 0x70FBA08 VA: 0x70FBA08 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

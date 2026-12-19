// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IAudioEngine // TypeDefIndex: 38641
{

	// Properties
	public abstract AudioEmitterManager EmitterManager { get; }
	public abstract AudioGameSyncManager GameSyncManager { get; }
	public abstract AudioResourceManager ResManager { get; }
	public abstract bool SoundEffectOn { get; }
	public abstract float SoundEffectVolume { get; }
	public abstract bool MusicOn { get; }
	public abstract float MusicVolume { get; }

	// Methods

	//  Slot: 0
	public abstract AudioEmitterManager get_EmitterManager();

	//  Slot: 1
	public abstract AudioGameSyncManager get_GameSyncManager();

	//  Slot: 2
	public abstract AudioResourceManager get_ResManager();

	//  Slot: 3
	public abstract void Init(GameObject ownedObject);

	//  Slot: 4
	public abstract void RunOneFrame(float gameTime, float deltaTime);

	//  Slot: 5
	public abstract void OnGameDestroy();

	//  Slot: 6
	public abstract bool get_SoundEffectOn();

	//  Slot: 7
	public abstract float get_SoundEffectVolume();

	//  Slot: 8
	public abstract void SetSoundEffectVolume(float v);

	//  Slot: 9
	public abstract void SetSoundEffectOn(bool v);

	//  Slot: 10
	public abstract void OnSettingChanged();

	//  Slot: 11
	public abstract AudioPlaybackParams GetPlaybackParams();

	//  Slot: 12
	public abstract void ReturnPlaybackParams(AudioPlaybackParams playbackParams);

	//  Slot: 13
	public abstract uint PlaySound2D(ResourceID soundID, bool async, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback);

	//  Slot: 14
	public abstract uint PlaySound3D(ResourceID soundID, GameObject emitter, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback);

	//  Slot: 15
	public abstract uint PlaySoundAtLocation(ResourceID soundID, Vector3 location, bool async = false, AudioPlaybackParams optionalParams, AudioManager.AudioEndCallBack endCallback);

	//  Slot: 16
	public abstract void PauseSound(uint playingID, bool isPaused);

	//  Slot: 17
	public abstract void BreakSound(uint playingID);

	//  Slot: 18
	public abstract void SeekSoundByTime(uint playingID, float time = 0);

	//  Slot: 19
	public abstract void SeekSoundByPercent(uint playingID, float percent = 0);

	//  Slot: 20
	public abstract GameObject Play3DShot(ResourceID sound, Transform parent, Vector3 worldPos, AudioPlaybackParams optionalParams, bool allowAsync = true, bool isStoppable = false);

	//  Slot: 21
	public abstract void Stop3DShot(GameObject emitter);

	//  Slot: 22
	public abstract AudioResource Play2DLoopStart(ResourceID sound, AudioPlaybackParams optionalParams);

	//  Slot: 23
	public abstract void Play2DLoopStop(AudioResource audioSourceObj, bool fade, bool isNeedUnloadAudioData = false, float volumeChangeSpeed = 1);

	//  Slot: 24
	public abstract GameObject Play3DLoopStart(ResourceID sound, Transform parent, AudioPlaybackParams optionalParams);

	//  Slot: 25
	public abstract void Play3DLoopStop(GameObject emitter);

	//  Slot: 26
	public abstract GameObject PlayOneShot(ResourceID sound, AudioPlaybackParams optionalParams);

	//  Slot: 27
	public abstract void PlayOneShotAsync(ResourceID sound, AudioPlaybackParams optionalParams, ResourceManager.LoadPriority lp = 1);

	//  Slot: 28
	public abstract AudioResWithCallBackBase PlayOneShotWithCallBack(ResourceID sound, AudioEndInternalCallBack callBack, float volume = 1);

	//  Slot: 29
	public abstract void StopPlayShot();

	//  Slot: 30
	public abstract void StopPlayShot(GameObject emitter);

	//  Slot: 31
	public abstract void StopSoundByPlayingID(uint playingID, float fadeOutTime = 0, bool autoUnload = false);

	//  Slot: 32
	public abstract void StopOneShotWithCallBack(AudioResWithCallBackBase resource);

	//  Slot: 33
	public abstract void StopAllSounds();

	//  Slot: 34
	public abstract uint PlayMultiPositionSound(ResourceID sound, Vector3 position, float maxAttenuation, int mixerGroup, float updateInterval);

	//  Slot: 35
	public abstract void UpdateMultiPositionSound(ResourceID sound, uint playingID, Vector3 newPosition);

	//  Slot: 36
	public abstract bool StopMultiPositionSound(ResourceID sound, uint playingID);

	//  Slot: 37
	public abstract bool get_MusicOn();

	//  Slot: 38
	public abstract float get_MusicVolume();

	//  Slot: 39
	public abstract void SetMusicOn(bool value);

	//  Slot: 40
	public abstract void SetMusicVolume(float v);

	//  Slot: 41
	public abstract void PlayMusic(ResourceID musicID, bool loop, int mixerGroup, int priority = -1);

	//  Slot: 42
	public abstract void StopMusic(float fadeOutTime);

	//  Slot: 43
	public abstract ResourceID GetCurrentPlayingMusic();

	//  Slot: 44
	public abstract bool IsMusicPlaying(ResourceID audioID);

	//  Slot: 45
	public abstract void UnloadAudio(ResourceID soundID);

	//  Slot: 46
	public abstract void UnloadAudiosByABPath(string abPath);

	//  Slot: 47
	public abstract void OnMicStateChanged(bool isMute, float factor);
}

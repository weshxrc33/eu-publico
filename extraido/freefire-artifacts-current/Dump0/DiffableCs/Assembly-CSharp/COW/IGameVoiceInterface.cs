// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IGameVoiceInterface // TypeDefIndex: 14306
{

	// Properties
	public abstract bool MicrophoneMute { get; set; }
	public abstract bool SpeakerMute { get; set; }

	// Methods

	//  Slot: 0
	public abstract bool get_MicrophoneMute();

	//  Slot: 1
	public abstract void set_MicrophoneMute(bool value);

	//  Slot: 2
	public abstract bool get_SpeakerMute();

	//  Slot: 3
	public abstract void set_SpeakerMute(bool value);

	//  Slot: 4
	public abstract void SetRegion(int region_id, string region_name, string noti_region_name);

	//  Slot: 5
	public abstract void SetAppkeySecret(string appKey, string appSecret, string magicVoiceToken, long voice_app_enc_timestamp);

	//  Slot: 6
	public abstract void SetExtraConfig(object extra_config);

	//  Slot: 7
	public abstract int Init(string callBack_object);

	//  Slot: 8
	public abstract int JoinRoom(RoomInfo info);

	//  Slot: 9
	public abstract int LeaveRoom();

	//  Slot: 10
	public abstract EGameVoiceEvent ParseEventType(int event_id, string param);

	//  Slot: 11
	public abstract string ParseEventName(int event_id);

	//  Slot: 12
	public abstract string ParseErrorCodeName(int error_code);

	//  Slot: 13
	public abstract bool HasError(int error_code);

	//  Slot: 14
	public abstract void SetVolume(uint volume);

	//  Slot: 15
	public abstract void PauseChannel(bool is_pause);

	//  Slot: 16
	public abstract int UnInit();

	//  Slot: 17
	public abstract void OnInited();

	//  Slot: 18
	public abstract void OnJoined(string room_id);

	//  Slot: 19
	public abstract void OnUpdate();

	//  Slot: 20
	public abstract void SetGroupEnvironment(string environment);

	//  Slot: 21
	public abstract void EnableVoiceCaptureCallBack(bool enable);

	//  Slot: 22
	public abstract int MuteTargetPlayer(string player_id, bool is_mute);

	//  Slot: 23
	public abstract int SetReportInfo(int nTimeSec, string language);

	//  Slot: 24
	public abstract int ReportUserAudio(string reportUserID, string customData);

	//  Slot: 25
	public abstract int StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData);

	//  Slot: 26
	public abstract int StopUploadContinuousAudio();

	//  Slot: 27
	public abstract void SetUserVolume(string userId, uint volume);

	//  Slot: 28
	public abstract int SetReciver(string roomId, string reciver);

	//  Slot: 29
	public abstract int UploadLog(string userID, int timeout, Action<int, FFVoiceErrorCode, string> cbProgress, int msCdProgress);

	//  Slot: 30
	public abstract int AbortUploadLog();

	//  Slot: 31
	public abstract bool GetMagicVoiceEffectEnabled();

	//  Slot: 32
	public abstract int ClearMagicVoiceInfo();

	//  Slot: 33
	public abstract int SetMagicVoiceInfo(int effectId);

	//  Slot: 34
	public abstract int SetMagicVoiceEnable(bool enabled);

	//  Slot: 35
	public abstract void InitMagicVoice();

	//  Slot: 36
	public abstract bool SetMagicVoiceConfig(string validDomain, string reportIP);

	//  Slot: 37
	public abstract int GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList);

	//  Slot: 38
	public abstract int StartPreviewMagicVoiceEffect();

	//  Slot: 39
	public abstract int StopPreviewMagicVoiceEffect();

	//  Slot: 40
	public abstract int SetPreviewMagicVoiceInfo(int effectId);

	//  Slot: 41
	public abstract int GetUserMagicVoiceEffectId(ulong aid);

	//  Slot: 42
	public abstract void SetSelfVolumeLevel(int maxVolLevel);

	//  Slot: 43
	public abstract void SetFarendVolumeLevel(int maxVolLevel);

	//  Slot: 44
	public abstract void SetSelfLowVolumeLevel(int threshold);

	//  Slot: 45
	public abstract void SetFarendHighVolumeLevel(int threshold);

	//  Slot: 46
	public abstract void SetVoiceStatusCallbacks(Action<string, string, int> cbVoiceStatus, int msCdVoiceStatus, Action<string, string, int> cbFarendHighVoice, int msCdFarendHighVoice, Action<string, int> cbSelfLowVoice, int msCdSelfLowVoice);

	//  Slot: 47
	public abstract void DeletePcmFiles();

	//  Slot: 48
	public abstract bool IsPcmFileExist();

	//  Slot: 49
	public abstract void OnPcm16Frame(in Pcm16Frame frame);

	//  Slot: 50
	public abstract FFVoiceErrorCode SetServerPingCallback(Action<string> cbServerPing);

	//  Slot: 51
	public abstract FFVoiceErrorCode GetServerPing(string strAreas);

	//  Slot: 52
	public abstract FFVoiceErrorCode AllowHapticsDuringRecording(bool enabled);

	//  Slot: 53
	public abstract void AddSelfAudioVolumeCallback(Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction);
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class GameVoiceFacade // TypeDefIndex: 14319
{

	// Fields
	public static int SDKTag_Vodka; // 0x0
	public static int SDKTag_FFVoice; // 0x4
	private static IGameVoiceInterface m_Impl; // 0x8
	private static GameVoiceImpl_FreeFireVoice _mFreeFireVoiceImpl; // 0x10
	private static GameVoiceImpl_Vodka _mVodkaVoiceImpl; // 0x18

	// Properties
	public static GameVoiceImpl_FreeFireVoice FreeFireVoiceImpl { get; }
	public static GameVoiceImpl_Vodka VodkaVoiceImpl { get; }

	// Methods

	// RVA: 0x15A3860 Offset: 0x15A3860 VA: 0x15A3860
	public static GameVoiceImpl_FreeFireVoice get_FreeFireVoiceImpl() { }

	// RVA: 0x15A39D8 Offset: 0x15A39D8 VA: 0x15A39D8
	public static GameVoiceImpl_Vodka get_VodkaVoiceImpl() { }

	// RVA: 0x15A3B48 Offset: 0x15A3B48 VA: 0x15A3B48
	public static void SetImpl(IGameVoiceInterface impl) { }

	// RVA: 0x15A3D28 Offset: 0x15A3D28 VA: 0x15A3D28
	public static void SetGroupEnvironment(string environment) { }

	// RVA: 0x15A3E84 Offset: 0x15A3E84 VA: 0x15A3E84
	public static void AddSelfAudioVolumeCallback(Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x15A4030 Offset: 0x15A4030 VA: 0x15A4030
	public static void SetRegion(int region_id, string region_name, string noti_region_name) { }

	// RVA: 0x15A41B4 Offset: 0x15A41B4 VA: 0x15A41B4
	public static void SetAppkeySecret(string appKey, string appSecret, string magicVoiceToken, long voice_app_enc_timestamp) { }

	// RVA: 0x15A4354 Offset: 0x15A4354 VA: 0x15A4354
	public static void SetExtraConfig(object extra_config) { }

	// RVA: 0x15A44B0 Offset: 0x15A44B0 VA: 0x15A44B0
	public static int Init(string callBack_objectName) { }

	// RVA: 0x15A4610 Offset: 0x15A4610 VA: 0x15A4610
	public static int GetSDKTag() { }

	// RVA: 0x15A4730 Offset: 0x15A4730 VA: 0x15A4730
	public static void OnInited() { }

	// RVA: 0x15A4894 Offset: 0x15A4894 VA: 0x15A4894
	public static int JoinRoom(RoomInfo info) { }

	// RVA: 0x15A49F4 Offset: 0x15A49F4 VA: 0x15A49F4
	public static void OnJoined(string room_id) { }

	// RVA: 0x15A4B50 Offset: 0x15A4B50 VA: 0x15A4B50
	public static int LeaveRoom() { }

	// RVA: 0x15A4CB8 Offset: 0x15A4CB8 VA: 0x15A4CB8
	public static void PauseChannel(bool is_pause) { }

	// RVA: 0x15A4F0C Offset: 0x15A4F0C VA: 0x15A4F0C
	public static int UnInit() { }

	// RVA: 0x15A5074 Offset: 0x15A5074 VA: 0x15A5074
	public static bool HasError(int error_code) { }

	// RVA: 0x15A51D4 Offset: 0x15A51D4 VA: 0x15A51D4
	public static EGameVoiceEvent ParseEventType(int event_id, string param) { }

	// RVA: 0x15A5350 Offset: 0x15A5350 VA: 0x15A5350
	public static string ParseEventName(int event_id) { }

	// RVA: 0x15A54C4 Offset: 0x15A54C4 VA: 0x15A54C4
	public static string ParseErrorCodeName(int error_code) { }

	// RVA: 0x15A5638 Offset: 0x15A5638 VA: 0x15A5638
	public static void SetVolume(uint volume) { }

	// RVA: 0x15A5794 Offset: 0x15A5794 VA: 0x15A5794
	public static void SetMicAndSpeakerMute(bool micro_mute, bool speaker_mute) { }

	// RVA: 0x15A5B14 Offset: 0x15A5B14 VA: 0x15A5B14
	public static void OnUpdate() { }

	// RVA: 0x15A5C78 Offset: 0x15A5C78 VA: 0x15A5C78
	public static void EnableVoiceCaptureCallBack(bool enable) { }

	// RVA: 0x15A5DD4 Offset: 0x15A5DD4 VA: 0x15A5DD4
	public static int MuteTargetPlayer(string player_id, bool is_mute) { }

	// RVA: 0x15A60F0 Offset: 0x15A60F0 VA: 0x15A60F0
	public static int SetReportInfo(int nTimeSec, string language) { }

	// RVA: 0x15A626C Offset: 0x15A626C VA: 0x15A626C
	public static int ReportUserAudio(string reportUserID, string customData) { }

	// RVA: 0x15A6430 Offset: 0x15A6430 VA: 0x15A6430
	public static int StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x15A65D4 Offset: 0x15A65D4 VA: 0x15A65D4
	public static int StopUploadContinuousAudio() { }

	// RVA: 0x15A673C Offset: 0x15A673C VA: 0x15A673C
	public static void SetUserVolume(string userId, uint volume) { }

	// RVA: 0x15A69D8 Offset: 0x15A69D8 VA: 0x15A69D8
	public static int SetVoiceReciver(string roomId, string userList) { }

	// RVA: 0x15A6CDC Offset: 0x15A6CDC VA: 0x15A6CDC
	public static int UploadLog(string userID, int timeout, Action<int, FFVoiceErrorCode, string> cbProgress, int msCdProgress) { }

	// RVA: 0x15A6E80 Offset: 0x15A6E80 VA: 0x15A6E80
	public static int AbortUploadLog() { }

	// RVA: 0x15A6FE8 Offset: 0x15A6FE8 VA: 0x15A6FE8
	public static bool GetMagicVoiceEffectEnabled() { }

	// RVA: 0x15A7150 Offset: 0x15A7150 VA: 0x15A7150
	public static int ClearMagicVoiceInfo() { }

	// RVA: 0x15A72B8 Offset: 0x15A72B8 VA: 0x15A72B8
	public static int SetMagicVoiceInfo(int effectId) { }

	// RVA: 0x15A7418 Offset: 0x15A7418 VA: 0x15A7418
	public static int SetMagicVoiceEnable(bool enabled) { }

	// RVA: 0x15A7578 Offset: 0x15A7578 VA: 0x15A7578
	public static void InitMagicVoice() { }

	// RVA: 0x15A76DC Offset: 0x15A76DC VA: 0x15A76DC
	public static bool SetMagicVoiceConfig(string validDomain, string reportIP) { }

	// RVA: 0x15A7858 Offset: 0x15A7858 VA: 0x15A7858
	public static int GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x15A79B8 Offset: 0x15A79B8 VA: 0x15A79B8
	public static int StartPreviewMagicVoiceEffect() { }

	// RVA: 0x15A7B20 Offset: 0x15A7B20 VA: 0x15A7B20
	public static int StopPreviewMagicVoiceEffect() { }

	// RVA: 0x1594B90 Offset: 0x1594B90 VA: 0x1594B90
	public static int SetPreviewMagicVoiceInfo(int effectId) { }

	// RVA: 0x15A7C88 Offset: 0x15A7C88 VA: 0x15A7C88
	public static int GetUserMagicVoiceEffectId(ulong aid) { }

	// RVA: 0x15A7DE8 Offset: 0x15A7DE8 VA: 0x15A7DE8
	public static void SetSelfVolumeLevel(int localUserVoiceMaxLevel) { }

	// RVA: 0x15A7F44 Offset: 0x15A7F44 VA: 0x15A7F44
	public static void SetFarendVolumeLevel(int otherUserVoiceMaxLevel) { }

	// RVA: 0x15A80A0 Offset: 0x15A80A0 VA: 0x15A80A0
	public static void SetSelfLowVolumeLevel(int threshold) { }

	// RVA: 0x15A81FC Offset: 0x15A81FC VA: 0x15A81FC
	public static void SetFarendHighVolumeLevel(int threshold) { }

	// RVA: 0x15A8358 Offset: 0x15A8358 VA: 0x15A8358
	public static void SetVoiceStatusCallbacks(Action<string, string, int> cbVoiceStatus, int msCdVoiceStatus, Action<string, string, int> cbFarendHighVoice, int msCdFarendHighVoice, Action<string, int> cbSelfLowVoice, int msCdSelfLowVoice) { }

	// RVA: 0x15A8520 Offset: 0x15A8520 VA: 0x15A8520
	public static bool IsInvalidImpl() { }

	// RVA: 0x15A863C Offset: 0x15A863C VA: 0x15A863C
	public static void DeletePcmFiles() { }

	// RVA: 0x15A87A0 Offset: 0x15A87A0 VA: 0x15A87A0
	public static bool IsPcmFileExist() { }

	// RVA: 0x15A8908 Offset: 0x15A8908 VA: 0x15A8908
	public static void OnPcm16Frame(in Pcm16Frame frame) { }

	// RVA: 0x15A8A64 Offset: 0x15A8A64 VA: 0x15A8A64
	public static FFVoiceErrorCode SetServerPingCallback(Action<string> cbServerPing) { }

	// RVA: 0x15A8BC4 Offset: 0x15A8BC4 VA: 0x15A8BC4
	public static FFVoiceErrorCode GetServerPing(string strAreas) { }

	// RVA: 0x15A8D24 Offset: 0x15A8D24 VA: 0x15A8D24
	public static FFVoiceErrorCode AllowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x15A8FBC Offset: 0x15A8FBC VA: 0x15A8FBC
	public static void ClearImp() { }

	// RVA: 0x15A90F4 Offset: 0x15A90F4 VA: 0x15A90F4
	public static void VodkaRemoveSelfAudioVolumeCallback() { }

	// RVA: 0x15A929C Offset: 0x15A929C VA: 0x15A929C
	private static void .cctor() { }
}

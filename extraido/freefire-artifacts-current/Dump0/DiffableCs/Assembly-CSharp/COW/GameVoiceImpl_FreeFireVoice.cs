// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameVoiceImpl_FreeFireVoice : IGameVoiceInterface // TypeDefIndex: 14309
{

	// Fields
	public const int RTC_EXT_SERVER = 10000;
	public const int RTC_DEFAULT_SERVER = 10001;
	private static string AppKey; // 0x0
	private static string AppSecret; // 0x8
	private static string MagicVoiceToken; // 0x10
	private static long VoiceEncTimestamp; // 0x18
	private int RegionIDNum; // 0x10
	private string ExtServerRegionName; // 0x18
	private bool HaveEnabledPCM; // 0x20
	private GameVoiceImpl_FreeFireVoice.FFVoiceInitExtraConfig m_PendingExtraConfig; // 0x28

	// Properties
	public int RegionID { get; }
	public bool MicrophoneMute { get; set; }
	public bool SpeakerMute { get; set; }

	// Methods

	// RVA: 0x1597120 Offset: 0x1597120 VA: 0x1597120
	public int get_RegionID() { }

	// RVA: 0x1597178 Offset: 0x1597178 VA: 0x1597178 Slot: 4
	public bool get_MicrophoneMute() { }

	// RVA: 0x15971DC Offset: 0x15971DC VA: 0x15971DC Slot: 5
	public void set_MicrophoneMute(bool value) { }

	// RVA: 0x15974A4 Offset: 0x15974A4 VA: 0x15974A4 Slot: 6
	public bool get_SpeakerMute() { }

	// RVA: 0x1597508 Offset: 0x1597508 VA: 0x1597508 Slot: 7
	public void set_SpeakerMute(bool value) { }

	// RVA: 0x1597788 Offset: 0x1597788 VA: 0x1597788 Slot: 8
	public void SetRegion(int region_id, string region_name, string noti_region_name) { }

	// RVA: 0x1597810 Offset: 0x1597810 VA: 0x1597810 Slot: 9
	public void SetAppkeySecret(string appKey, string appSecret, string magicVoiceToken, long voice_app_enc_timestamp) { }

	// RVA: 0x15979CC Offset: 0x15979CC VA: 0x15979CC
	private void ApplyExtraConfig(GameVoiceImpl_FreeFireVoice.FFVoiceInitExtraConfig ffvoice_extra_config) { }

	// RVA: 0x1597C4C Offset: 0x1597C4C VA: 0x1597C4C Slot: 10
	public void SetExtraConfig(object extra_config) { }

	// RVA: 0x1597DB0 Offset: 0x1597DB0 VA: 0x1597DB0 Slot: 11
	public int Init(string callBack_objectName) { }

	// RVA: 0x1598280 Offset: 0x1598280 VA: 0x1598280 Slot: 12
	public int JoinRoom(RoomInfo info) { }

	// RVA: 0x159846C Offset: 0x159846C VA: 0x159846C Slot: 13
	public int LeaveRoom() { }

	// RVA: 0x15984D0 Offset: 0x15984D0 VA: 0x15984D0 Slot: 17
	public bool HasError(int error_code) { }

	// RVA: 0x1598534 Offset: 0x1598534 VA: 0x1598534 Slot: 18
	public void SetVolume(uint volume) { }

	// RVA: 0x15985A4 Offset: 0x15985A4 VA: 0x15985A4 Slot: 19
	public void PauseChannel(bool is_pause) { }

	// RVA: 0x1598628 Offset: 0x1598628 VA: 0x1598628 Slot: 20
	public int UnInit() { }

	// RVA: 0x159868C Offset: 0x159868C VA: 0x159868C Slot: 14
	public EGameVoiceEvent ParseEventType(int event_id, string param) { }

	// RVA: 0x1598968 Offset: 0x1598968 VA: 0x1598968 Slot: 21
	public void OnInited() { }

	// RVA: 0x1598BFC Offset: 0x1598BFC VA: 0x1598BFC Slot: 22
	public void OnJoined(string room_id) { }

	// RVA: 0x1598E8C Offset: 0x1598E8C VA: 0x1598E8C Slot: 25
	public void EnableVoiceCaptureCallBack(bool enable) { }

	// RVA: 0x1598FDC Offset: 0x1598FDC VA: 0x1598FDC
	private void OnPcmCallBack(FFVoiceAPI.FFVoicePcmCallbackData data) { }

	// RVA: 0x1599040 Offset: 0x1599040 VA: 0x1599040
	private void OnPcmCallBack_Empty(FFVoiceAPI.FFVoicePcmCallbackData data) { }

	// RVA: 0x15990A4 Offset: 0x15990A4 VA: 0x15990A4 Slot: 15
	public string ParseEventName(int event_id) { }

	// RVA: 0x159915C Offset: 0x159915C VA: 0x159915C Slot: 16
	public string ParseErrorCodeName(int error_code) { }

	// RVA: 0x1599214 Offset: 0x1599214 VA: 0x1599214 Slot: 24
	public void SetGroupEnvironment(string environment) { }

	// RVA: 0x1599270 Offset: 0x1599270 VA: 0x1599270 Slot: 23
	public void OnUpdate() { }

	// RVA: 0x15992C4 Offset: 0x15992C4 VA: 0x15992C4 Slot: 26
	public int MuteTargetPlayer(string player_id, bool is_mute) { }

	// RVA: 0x159934C Offset: 0x159934C VA: 0x159934C Slot: 27
	public int SetReportInfo(int nTimeSec, string language) { }

	// RVA: 0x15993D4 Offset: 0x15993D4 VA: 0x15993D4 Slot: 28
	public int ReportUserAudio(string reportUserID, string customData) { }

	// RVA: 0x159945C Offset: 0x159945C VA: 0x159945C Slot: 29
	public int StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x1599508 Offset: 0x1599508 VA: 0x1599508 Slot: 30
	public int StopUploadContinuousAudio() { }

	// RVA: 0x159956C Offset: 0x159956C VA: 0x159956C Slot: 31
	public void SetUserVolume(string userId, uint volume) { }

	// RVA: 0x159961C Offset: 0x159961C VA: 0x159961C Slot: 32
	public int SetReciver(string roomId, string reciver) { }

	// RVA: 0x15996A4 Offset: 0x15996A4 VA: 0x15996A4 Slot: 33
	public int UploadLog(string userID, int timeout, Action<int, FFVoiceErrorCode, string> cbProgress, int msCdProgress) { }

	// RVA: 0x1599840 Offset: 0x1599840 VA: 0x1599840 Slot: 34
	public int AbortUploadLog() { }

	// RVA: 0x15999A4 Offset: 0x15999A4 VA: 0x15999A4 Slot: 35
	public bool GetMagicVoiceEffectEnabled() { }

	// RVA: 0x1599B10 Offset: 0x1599B10 VA: 0x1599B10 Slot: 36
	public int ClearMagicVoiceInfo() { }

	// RVA: 0x1599C74 Offset: 0x1599C74 VA: 0x1599C74 Slot: 37
	public int SetMagicVoiceInfo(int effectId) { }

	// RVA: 0x1599E24 Offset: 0x1599E24 VA: 0x1599E24 Slot: 38
	public int SetMagicVoiceEnable(bool enabled) { }

	// RVA: 0x1599FF8 Offset: 0x1599FF8 VA: 0x1599FF8 Slot: 39
	public void InitMagicVoice() { }

	// RVA: 0x159A0B4 Offset: 0x159A0B4 VA: 0x159A0B4 Slot: 40
	public bool SetMagicVoiceConfig(string validDomain, string reportIP) { }

	// RVA: 0x159A230 Offset: 0x159A230 VA: 0x159A230 Slot: 41
	public int GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x159A3F4 Offset: 0x159A3F4 VA: 0x159A3F4
	private FFMagicVoiceErrorCode SetMagicVoiceUserInfo() { }

	// RVA: 0x159A690 Offset: 0x159A690 VA: 0x159A690 Slot: 42
	public int StartPreviewMagicVoiceEffect() { }

	// RVA: 0x159A7F4 Offset: 0x159A7F4 VA: 0x159A7F4 Slot: 43
	public int StopPreviewMagicVoiceEffect() { }

	// RVA: 0x159A958 Offset: 0x159A958 VA: 0x159A958 Slot: 44
	public int SetPreviewMagicVoiceInfo(int effectId) { }

	// RVA: 0x159AAD8 Offset: 0x159AAD8 VA: 0x159AAD8 Slot: 45
	public int GetUserMagicVoiceEffectId(ulong aid) { }

	// RVA: 0x159AB70 Offset: 0x159AB70 VA: 0x159AB70 Slot: 46
	public void SetSelfVolumeLevel(int maxVolLevel) { }

	// RVA: 0x159AD18 Offset: 0x159AD18 VA: 0x159AD18 Slot: 47
	public void SetFarendVolumeLevel(int maxVolLevel) { }

	// RVA: 0x159AEC4 Offset: 0x159AEC4 VA: 0x159AEC4 Slot: 48
	public void SetSelfLowVolumeLevel(int threshold) { }

	// RVA: 0x159B084 Offset: 0x159B084 VA: 0x159B084 Slot: 49
	public void SetFarendHighVolumeLevel(int threshold) { }

	// RVA: 0x159B244 Offset: 0x159B244 VA: 0x159B244 Slot: 50
	public void SetVoiceStatusCallbacks(Action<string, string, int> cbVoiceStatus, int msCdVoiceStatus, Action<string, string, int> cbFarendHighVoice, int msCdFarendHighVoice, Action<string, int> cbSelfLowVoice, int msCdSelfLowVoice) { }

	// RVA: 0x159B3F0 Offset: 0x159B3F0 VA: 0x159B3F0 Slot: 51
	public void DeletePcmFiles() { }

	// RVA: 0x159B7A8 Offset: 0x159B7A8 VA: 0x159B7A8 Slot: 52
	public bool IsPcmFileExist() { }

	// RVA: 0x159B8BC Offset: 0x159B8BC VA: 0x159B8BC
	public void OnPcm16Frame(in Pcm16Frame frame) { }

	// RVA: 0x159B918 Offset: 0x159B918 VA: 0x159B918 Slot: 54
	public FFVoiceErrorCode SetServerPingCallback(Action<string> cbServerPing) { }

	// RVA: 0x159B988 Offset: 0x159B988 VA: 0x159B988 Slot: 55
	public FFVoiceErrorCode GetServerPing(string strAreas) { }

	// RVA: 0x159B9F8 Offset: 0x159B9F8 VA: 0x159B9F8 Slot: 56
	public FFVoiceErrorCode AllowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x159BA68 Offset: 0x159BA68 VA: 0x159BA68 Slot: 57
	public void AddSelfAudioVolumeCallback(Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x159BAFC Offset: 0x159BAFC VA: 0x159BAFC
	public void .ctor() { }

	// RVA: 0x159BB68 Offset: 0x159BB68 VA: 0x159BB68
	private static void .cctor() { }

	// RVA: 0x159BC2C Offset: 0x159BC2C VA: 0x159BC2C Slot: 53
	private void COW.IGameVoiceInterface.OnPcm16Frame(in Pcm16Frame frame) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFVoiceInitExtraConfig // TypeDefIndex: 14308
{

	// Fields
	public string SdkValidDomain; // 0x10
	public string QoSReportDomain; // 0x18
	public string APIDomain; // 0x20
	public string BackupSDKValidIP; // 0x28
	public string MagicVoiceValidDomain; // 0x30
	public string MagicVoiceReportIP; // 0x38

	// Methods

	// RVA: 0x159BCA8 Offset: 0x159BCA8 VA: 0x159BCA8
	public void .ctor(string url_config) { }
}

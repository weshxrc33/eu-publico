// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameVoiceImplNone : IGameVoiceInterface // TypeDefIndex: 14307
{

	// Fields
	[CompilerGenerated]
	private bool <MicrophoneMute>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <SpeakerMute>k__BackingField; // 0x11

	// Properties
	public bool MicrophoneMute { get; set; }
	public bool SpeakerMute { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1595C64 Offset: 0x1595C64 VA: 0x1595C64 Slot: 4
	public bool get_MicrophoneMute() { }

	[CompilerGenerated]
	// RVA: 0x1595C6C Offset: 0x1595C6C VA: 0x1595C6C Slot: 5
	public void set_MicrophoneMute(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1595C74 Offset: 0x1595C74 VA: 0x1595C74 Slot: 6
	public bool get_SpeakerMute() { }

	[CompilerGenerated]
	// RVA: 0x1595C7C Offset: 0x1595C7C VA: 0x1595C7C Slot: 7
	public void set_SpeakerMute(bool value) { }

	// RVA: 0x1595C84 Offset: 0x1595C84 VA: 0x1595C84 Slot: 10
	public void SetExtraConfig(object extra_config) { }

	// RVA: 0x1595CE0 Offset: 0x1595CE0 VA: 0x1595CE0 Slot: 11
	public int Init(string callBack_object) { }

	// RVA: 0x1595DA4 Offset: 0x1595DA4 VA: 0x1595DA4 Slot: 12
	public int JoinRoom(RoomInfo info) { }

	// RVA: 0x1595E00 Offset: 0x1595E00 VA: 0x1595E00 Slot: 13
	public int LeaveRoom() { }

	// RVA: 0x1595E54 Offset: 0x1595E54 VA: 0x1595E54 Slot: 8
	public void SetRegion(int region_id, string region_name, string noti_region_name) { }

	// RVA: 0x1595ECC Offset: 0x1595ECC VA: 0x1595ECC Slot: 9
	public void SetAppkeySecret(string appKey, string appSecret, string magicVoiceToken, long voice_app_enc_timestamp) { }

	// RVA: 0x1595F58 Offset: 0x1595F58 VA: 0x1595F58 Slot: 17
	public bool HasError(int error_code) { }

	// RVA: 0x1595FB4 Offset: 0x1595FB4 VA: 0x1595FB4 Slot: 18
	public void SetVolume(uint volume) { }

	// RVA: 0x1596010 Offset: 0x1596010 VA: 0x1596010 Slot: 19
	public void PauseChannel(bool is_pause) { }

	// RVA: 0x159606C Offset: 0x159606C VA: 0x159606C Slot: 20
	public int UnInit() { }

	// RVA: 0x15960C0 Offset: 0x15960C0 VA: 0x15960C0 Slot: 14
	public EGameVoiceEvent ParseEventType(int event_id, string param) { }

	// RVA: 0x1596130 Offset: 0x1596130 VA: 0x1596130 Slot: 21
	public void OnInited() { }

	// RVA: 0x1596184 Offset: 0x1596184 VA: 0x1596184 Slot: 22
	public void OnJoined(string room_id) { }

	// RVA: 0x15961E0 Offset: 0x15961E0 VA: 0x15961E0 Slot: 15
	public string ParseEventName(int event_id) { }

	// RVA: 0x1596274 Offset: 0x1596274 VA: 0x1596274 Slot: 16
	public string ParseErrorCodeName(int error_code) { }

	// RVA: 0x1596308 Offset: 0x1596308 VA: 0x1596308 Slot: 23
	public void OnUpdate() { }

	// RVA: 0x159635C Offset: 0x159635C VA: 0x159635C Slot: 24
	public void SetGroupEnvironment(string environment) { }

	// RVA: 0x15963B8 Offset: 0x15963B8 VA: 0x15963B8 Slot: 25
	public void EnableVoiceCaptureCallBack(bool enable) { }

	// RVA: 0x1596414 Offset: 0x1596414 VA: 0x1596414 Slot: 26
	public int MuteTargetPlayer(string player_id, bool is_mute) { }

	// RVA: 0x1596484 Offset: 0x1596484 VA: 0x1596484 Slot: 27
	public int SetReportInfo(int nTimeSec, string language) { }

	// RVA: 0x15964F4 Offset: 0x15964F4 VA: 0x15964F4 Slot: 28
	public int ReportUserAudio(string reportUserID, string customData) { }

	// RVA: 0x1596564 Offset: 0x1596564 VA: 0x1596564 Slot: 31
	public void SetUserVolume(string userId, uint volume) { }

	// RVA: 0x15965D4 Offset: 0x15965D4 VA: 0x15965D4 Slot: 29
	public int StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x1596660 Offset: 0x1596660 VA: 0x1596660 Slot: 30
	public int StopUploadContinuousAudio() { }

	// RVA: 0x15966B4 Offset: 0x15966B4 VA: 0x15966B4 Slot: 32
	public int SetReciver(string roomId, string reciver) { }

	// RVA: 0x1596724 Offset: 0x1596724 VA: 0x1596724 Slot: 33
	public int UploadLog(string userID, int timeout, Action<int, FFVoiceErrorCode, string> cbProgress, int msCdProgress) { }

	// RVA: 0x15967B0 Offset: 0x15967B0 VA: 0x15967B0 Slot: 34
	public int AbortUploadLog() { }

	// RVA: 0x1596804 Offset: 0x1596804 VA: 0x1596804 Slot: 35
	public bool GetMagicVoiceEffectEnabled() { }

	// RVA: 0x1596858 Offset: 0x1596858 VA: 0x1596858 Slot: 36
	public int ClearMagicVoiceInfo() { }

	// RVA: 0x15968AC Offset: 0x15968AC VA: 0x15968AC Slot: 37
	public int SetMagicVoiceInfo(int effectId) { }

	// RVA: 0x1596908 Offset: 0x1596908 VA: 0x1596908 Slot: 38
	public int SetMagicVoiceEnable(bool enabled) { }

	// RVA: 0x1596964 Offset: 0x1596964 VA: 0x1596964 Slot: 39
	public void InitMagicVoice() { }

	// RVA: 0x15969B8 Offset: 0x15969B8 VA: 0x15969B8 Slot: 40
	public bool SetMagicVoiceConfig(string validDomain, string reportIP) { }

	// RVA: 0x1596A28 Offset: 0x1596A28 VA: 0x1596A28 Slot: 41
	private int COW.IGameVoiceInterface.GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x1596A84 Offset: 0x1596A84 VA: 0x1596A84 Slot: 42
	public int StartPreviewMagicVoiceEffect() { }

	// RVA: 0x1596AD8 Offset: 0x1596AD8 VA: 0x1596AD8 Slot: 43
	public int StopPreviewMagicVoiceEffect() { }

	// RVA: 0x1596B2C Offset: 0x1596B2C VA: 0x1596B2C Slot: 44
	public int SetPreviewMagicVoiceInfo(int effectId) { }

	// RVA: 0x1596B88 Offset: 0x1596B88 VA: 0x1596B88 Slot: 45
	public int GetUserMagicVoiceEffectId(ulong aid) { }

	// RVA: 0x1596BE4 Offset: 0x1596BE4 VA: 0x1596BE4 Slot: 46
	public void SetSelfVolumeLevel(int maxVolLevel) { }

	// RVA: 0x1596C40 Offset: 0x1596C40 VA: 0x1596C40 Slot: 47
	public void SetFarendVolumeLevel(int maxVolLevel) { }

	// RVA: 0x1596C9C Offset: 0x1596C9C VA: 0x1596C9C Slot: 48
	public void SetSelfLowVolumeLevel(int threshold) { }

	// RVA: 0x1596CF8 Offset: 0x1596CF8 VA: 0x1596CF8 Slot: 49
	public void SetFarendHighVolumeLevel(int threshold) { }

	// RVA: 0x1596D54 Offset: 0x1596D54 VA: 0x1596D54 Slot: 50
	public void SetVoiceStatusCallbacks(Action<string, string, int> cbVoiceStatus, int msCdVoiceStatus, Action<string, string, int> cbFarendHighVoice, int msCdFarendHighVoice, Action<string, int> cbSelfLowVoice, int msCdSelfLowVoice) { }

	// RVA: 0x1596DF0 Offset: 0x1596DF0 VA: 0x1596DF0 Slot: 51
	public void DeletePcmFiles() { }

	// RVA: 0x1596E44 Offset: 0x1596E44 VA: 0x1596E44 Slot: 52
	public bool IsPcmFileExist() { }

	// RVA: 0x1596E98 Offset: 0x1596E98 VA: 0x1596E98
	public void OnPcm16Frame(in Pcm16Frame frame) { }

	// RVA: 0x1596EF4 Offset: 0x1596EF4 VA: 0x1596EF4 Slot: 54
	public FFVoiceErrorCode SetServerPingCallback(Action<string> cbServerPing) { }

	// RVA: 0x1596F50 Offset: 0x1596F50 VA: 0x1596F50 Slot: 55
	public FFVoiceErrorCode GetServerPing(string strAreas) { }

	// RVA: 0x1596FAC Offset: 0x1596FAC VA: 0x1596FAC Slot: 56
	public FFVoiceErrorCode AllowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x1597008 Offset: 0x1597008 VA: 0x1597008 Slot: 57
	public void AddSelfAudioVolumeCallback(Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x159709C Offset: 0x159709C VA: 0x159709C
	public void .ctor() { }

	// RVA: 0x15970A4 Offset: 0x15970A4 VA: 0x15970A4 Slot: 53
	private void COW.IGameVoiceInterface.OnPcm16Frame(in Pcm16Frame frame) { }
}

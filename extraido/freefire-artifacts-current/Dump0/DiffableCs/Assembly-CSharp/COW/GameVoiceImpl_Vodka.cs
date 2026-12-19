// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameVoiceImpl_Vodka : IGameVoiceInterface, IChannelEventListener // TypeDefIndex: 14317
{

	// Fields
	private static string VodkaAppKey; // 0x0
	private static string VodkaAppSecret; // 0x8
	private static string VodkaServer; // 0x10
	private string ExtServerRegionName; // 0x10
	private int m_AccessTokenRequestSeq; // 0x18
	private bool m_IsMicrophoneMute; // 0x1C
	private bool m_IsSpeakerMute; // 0x1D
	private static readonly Action s_OwnVoiceOnAction; // 0x18
	private static readonly Action s_OwnVoiceOffAction; // 0x20

	// Properties
	public bool MicrophoneMute { get; set; }
	public bool SpeakerMute { get; set; }

	// Methods

	// RVA: 0x159BEDC Offset: 0x159BEDC VA: 0x159BEDC Slot: 66
	public void OnReportAudioSuccess(string reportedId) { }

	// RVA: 0x159C008 Offset: 0x159C008 VA: 0x159C008
	public static void SetServer(string url) { }

	// RVA: 0x159C164 Offset: 0x159C164 VA: 0x159C164 Slot: 4
	public bool get_MicrophoneMute() { }

	// RVA: 0x159C1BC Offset: 0x159C1BC VA: 0x159C1BC Slot: 5
	public void set_MicrophoneMute(bool value) { }

	// RVA: 0x159C4A0 Offset: 0x159C4A0 VA: 0x159C4A0 Slot: 6
	public bool get_SpeakerMute() { }

	// RVA: 0x159C4F8 Offset: 0x159C4F8 VA: 0x159C4F8 Slot: 7
	public void set_SpeakerMute(bool value) { }

	// RVA: 0x159C7DC Offset: 0x159C7DC VA: 0x159C7DC Slot: 11
	public int Init(string callBack_objectName) { }

	// RVA: 0x159D074 Offset: 0x159D074 VA: 0x159D074
	private VodkaConfig CreateVodkaConfig() { }

	// RVA: 0x159D290 Offset: 0x159D290 VA: 0x159D290
	private void OnGetAccessTokenFinished(int requestSeq, string accessToken) { }

	// RVA: 0x159D77C Offset: 0x159D77C VA: 0x159D77C
	private void OnVodkaConfigured(BaseResult result) { }

	// RVA: 0x159DA74 Offset: 0x159DA74 VA: 0x159DA74 Slot: 12
	public int JoinRoom(RoomInfo info) { }

	// RVA: 0x159DFB4 Offset: 0x159DFB4 VA: 0x159DFB4 Slot: 13
	public int LeaveRoom() { }

	// RVA: 0x159E238 Offset: 0x159E238 VA: 0x159E238 Slot: 17
	public bool HasError(int error_code) { }

	// RVA: 0x159E29C Offset: 0x159E29C VA: 0x159E29C Slot: 18
	public void SetVolume(uint volume) { }

	// RVA: 0x159E55C Offset: 0x159E55C VA: 0x159E55C Slot: 19
	public void PauseChannel(bool is_pause) { }

	// RVA: 0x159E8A4 Offset: 0x159E8A4 VA: 0x159E8A4 Slot: 20
	public int UnInit() { }

	// RVA: 0x159E9D4 Offset: 0x159E9D4 VA: 0x159E9D4 Slot: 14
	public EGameVoiceEvent ParseEventType(int event_id, string param) { }

	// RVA: 0x159EA48 Offset: 0x159EA48 VA: 0x159EA48 Slot: 21
	public void OnInited() { }

	// RVA: 0x159EA9C Offset: 0x159EA9C VA: 0x159EA9C Slot: 22
	public void OnJoined(string room_id) { }

	// RVA: 0x159EB78 Offset: 0x159EB78 VA: 0x159EB78 Slot: 25
	public void EnableVoiceCaptureCallBack(bool enable) { }

	// RVA: 0x159EBD4 Offset: 0x159EBD4 VA: 0x159EBD4
	private void OnPcmCallBack(FFVoiceAPI.FFVoicePcmCallbackData data) { }

	// RVA: 0x159EC38 Offset: 0x159EC38 VA: 0x159EC38
	private void OnPcmCallBack_Empty(FFVoiceAPI.FFVoicePcmCallbackData data) { }

	// RVA: 0x159EC9C Offset: 0x159EC9C VA: 0x159EC9C Slot: 15
	public string ParseEventName(int event_id) { }

	// RVA: 0x159ED54 Offset: 0x159ED54 VA: 0x159ED54 Slot: 16
	public string ParseErrorCodeName(int error_code) { }

	// RVA: 0x159EE0C Offset: 0x159EE0C VA: 0x159EE0C Slot: 24
	public void SetGroupEnvironment(string environment) { }

	// RVA: 0x159EE68 Offset: 0x159EE68 VA: 0x159EE68 Slot: 23
	public void OnUpdate() { }

	// RVA: 0x159EEBC Offset: 0x159EEBC VA: 0x159EEBC Slot: 26
	public int MuteTargetPlayer(string player_id, bool is_mute) { }

	// RVA: 0x159F224 Offset: 0x159F224 VA: 0x159F224 Slot: 27
	public int SetReportInfo(int nTimeSec, string language) { }

	// RVA: 0x159F40C Offset: 0x159F40C VA: 0x159F40C Slot: 28
	public int ReportUserAudio(string reportUserID, string customData) { }

	// RVA: 0x159F584 Offset: 0x159F584 VA: 0x159F584 Slot: 29
	public int StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x159F920 Offset: 0x159F920 VA: 0x159F920 Slot: 30
	public int StopUploadContinuousAudio() { }

	// RVA: 0x159FA64 Offset: 0x159FA64 VA: 0x159FA64 Slot: 31
	public void SetUserVolume(string userId, uint volume) { }

	// RVA: 0x159FC6C Offset: 0x159FC6C VA: 0x159FC6C Slot: 32
	public int SetReciver(string roomId, string reciver) { }

	// RVA: 0x159FEFC Offset: 0x159FEFC VA: 0x159FEFC Slot: 33
	public int UploadLog(string userID, int timeout, Action<int, FFVoiceErrorCode, string> cbProgress, int msCdProgress) { }

	// RVA: 0x15A0164 Offset: 0x15A0164 VA: 0x15A0164 Slot: 34
	public int AbortUploadLog() { }

	// RVA: 0x15A02B8 Offset: 0x15A02B8 VA: 0x15A02B8 Slot: 35
	public bool GetMagicVoiceEffectEnabled() { }

	// RVA: 0x15A030C Offset: 0x15A030C VA: 0x15A030C Slot: 36
	public int ClearMagicVoiceInfo() { }

	// RVA: 0x15A0364 Offset: 0x15A0364 VA: 0x15A0364 Slot: 37
	public int SetMagicVoiceInfo(int effectId) { }

	// RVA: 0x15A03C4 Offset: 0x15A03C4 VA: 0x15A03C4 Slot: 38
	public int SetMagicVoiceEnable(bool enabled) { }

	// RVA: 0x15A0424 Offset: 0x15A0424 VA: 0x15A0424 Slot: 39
	public void InitMagicVoice() { }

	// RVA: 0x15A0478 Offset: 0x15A0478 VA: 0x15A0478 Slot: 40
	public bool SetMagicVoiceConfig(string validDomain, string reportIP) { }

	// RVA: 0x15A04E8 Offset: 0x15A04E8 VA: 0x15A04E8 Slot: 41
	public int GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x15A0548 Offset: 0x15A0548 VA: 0x15A0548 Slot: 42
	public int StartPreviewMagicVoiceEffect() { }

	// RVA: 0x15A05A0 Offset: 0x15A05A0 VA: 0x15A05A0 Slot: 43
	public int StopPreviewMagicVoiceEffect() { }

	// RVA: 0x15A05F8 Offset: 0x15A05F8 VA: 0x15A05F8 Slot: 44
	public int SetPreviewMagicVoiceInfo(int effectId) { }

	// RVA: 0x15A0658 Offset: 0x15A0658 VA: 0x15A0658 Slot: 45
	public int GetUserMagicVoiceEffectId(ulong aid) { }

	// RVA: 0x15A06B8 Offset: 0x15A06B8 VA: 0x15A06B8 Slot: 46
	public void SetSelfVolumeLevel(int maxVolLevel) { }

	// RVA: 0x15A0714 Offset: 0x15A0714 VA: 0x15A0714 Slot: 47
	public void SetFarendVolumeLevel(int maxVolLevel) { }

	// RVA: 0x15A0770 Offset: 0x15A0770 VA: 0x15A0770 Slot: 48
	public void SetSelfLowVolumeLevel(int threshold) { }

	// RVA: 0x15A07CC Offset: 0x15A07CC VA: 0x15A07CC Slot: 49
	public void SetFarendHighVolumeLevel(int threshold) { }

	// RVA: 0x15A0828 Offset: 0x15A0828 VA: 0x15A0828 Slot: 50
	public void SetVoiceStatusCallbacks(Action<string, string, int> cbVoiceStatus, int msCdVoiceStatus, Action<string, string, int> cbFarendHighVoice, int msCdFarendHighVoice, Action<string, int> cbSelfLowVoice, int msCdSelfLowVoice) { }

	// RVA: 0x15A08C4 Offset: 0x15A08C4 VA: 0x15A08C4 Slot: 57
	public void AddSelfAudioVolumeCallback(Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x15A0D30 Offset: 0x15A0D30 VA: 0x15A0D30 Slot: 8
	public void SetRegion(int region_id, string region_name, string noti_region_name) { }

	// RVA: 0x15A0E8C Offset: 0x15A0E8C VA: 0x15A0E8C Slot: 9
	public void SetAppkeySecret(string appKey, string appSecret, string magicVoiceToken, long voice_app_enc_timestamp) { }

	// RVA: 0x15A10C0 Offset: 0x15A10C0 VA: 0x15A10C0 Slot: 10
	public void SetExtraConfig(object extra_config) { }

	// RVA: 0x15A111C Offset: 0x15A111C VA: 0x15A111C Slot: 58
	public void OnMemberEvent(MemberEvent memberEvent) { }

	// RVA: 0x15A1288 Offset: 0x15A1288 VA: 0x15A1288 Slot: 59
	public void OnKickOff(BaseResult error) { }

	// RVA: 0x15A12E4 Offset: 0x15A12E4 VA: 0x15A12E4 Slot: 60
	public void OnStartReconnect() { }

	// RVA: 0x15A1424 Offset: 0x15A1424 VA: 0x15A1424 Slot: 61
	public void OnReconnectResult(ReconnectResult result) { }

	// RVA: 0x15A15E4 Offset: 0x15A15E4 VA: 0x15A15E4 Slot: 62
	public void OnSpeakingStateChanged(bool isSpeaking) { }

	// RVA: 0x15A17E8 Offset: 0x15A17E8 VA: 0x15A17E8 Slot: 63
	public void OnChannelError(BaseResult error) { }

	// RVA: 0x15A194C Offset: 0x15A194C VA: 0x15A194C Slot: 64
	public void OnChannelPauseResult(BaseResult result) { }

	// RVA: 0x15A1B0C Offset: 0x15A1B0C VA: 0x15A1B0C Slot: 65
	public void OnChannelResumeResult(BaseResult result) { }

	// RVA: 0x15A1CCC Offset: 0x15A1CCC VA: 0x15A1CCC Slot: 51
	public void DeletePcmFiles() { }

	// RVA: 0x15A1E18 Offset: 0x15A1E18 VA: 0x15A1E18 Slot: 52
	public bool IsPcmFileExist() { }

	// RVA: 0x15A2058 Offset: 0x15A2058 VA: 0x15A2058
	public void OnPcm16Frame(in Pcm16Frame frame) { }

	// RVA: 0x15A2188 Offset: 0x15A2188 VA: 0x15A2188 Slot: 54
	public FFVoiceErrorCode SetServerPingCallback(Action<string> cbServerPing) { }

	// RVA: 0x15A21E4 Offset: 0x15A21E4 VA: 0x15A21E4 Slot: 55
	public FFVoiceErrorCode GetServerPing(string strAreas) { }

	// RVA: 0x15A2240 Offset: 0x15A2240 VA: 0x15A2240 Slot: 56
	public FFVoiceErrorCode AllowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x15A229C Offset: 0x15A229C VA: 0x15A229C
	public void .ctor() { }

	// RVA: 0x15A2300 Offset: 0x15A2300 VA: 0x15A2300
	private static void .cctor() { }

	// RVA: 0x15A24A4 Offset: 0x15A24A4 VA: 0x15A24A4 Slot: 53
	private void COW.IGameVoiceInterface.OnPcm16Frame(in Pcm16Frame frame) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14310
{

	// Fields
	public static readonly GameVoiceImpl_Vodka.<>c <>9; // 0x0
	public static Action <>9__20_0; // 0x8
	public static Action<JoinChannelResult> <>9__21_0; // 0x10
	public static Action<string> <>9__22_0; // 0x18
	public static Action<MuteUserResult> <>9__37_0; // 0x20
	public static Action<PcmDumpUploadStatus, string> <>9__44_0; // 0x28

	// Methods

	// RVA: 0x15A2508 Offset: 0x15A2508 VA: 0x15A2508
	private static void .cctor() { }

	// RVA: 0x15A256C Offset: 0x15A256C VA: 0x15A256C
	public void .ctor() { }

	// RVA: 0x15A2574 Offset: 0x15A2574 VA: 0x15A2574
	internal void <OnVodkaConfigured>b__20_0() { }

	// RVA: 0x15A2614 Offset: 0x15A2614 VA: 0x15A2614
	internal void <JoinRoom>b__21_0(JoinChannelResult result) { }

	// RVA: 0x15A2828 Offset: 0x15A2828 VA: 0x15A2828
	internal void <LeaveRoom>b__22_0(string channelId) { }

	// RVA: 0x15A2920 Offset: 0x15A2920 VA: 0x15A2920
	internal void <MuteTargetPlayer>b__37_0(MuteUserResult muteUserResult) { }

	// RVA: 0x15A2A18 Offset: 0x15A2A18 VA: 0x15A2A18
	internal void <UploadLog>b__44_0(PcmDumpUploadStatus status, string msg) { }

	// RVA: 0x15A2B2C Offset: 0x15A2B2C VA: 0x15A2B2C
	internal void <.cctor>b__81_0() { }

	// RVA: 0x15A2BCC Offset: 0x15A2BCC VA: 0x15A2BCC
	internal void <.cctor>b__81_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 14311
{

	// Fields
	public GameVoiceImpl_Vodka <>4__this; // 0x10
	public int requestSeq; // 0x18

	// Methods

	// RVA: 0x159D004 Offset: 0x159D004 VA: 0x159D004
	public void .ctor() { }

	// RVA: 0x15A2C6C Offset: 0x15A2C6C VA: 0x15A2C6C
	internal void <Init>b__0(string accessToken) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 14312
{

	// Fields
	public BaseResult result; // 0x10

	// Methods

	// RVA: 0x159DA6C Offset: 0x159DA6C VA: 0x159DA6C
	public void .ctor() { }

	// RVA: 0x15A2C90 Offset: 0x15A2C90 VA: 0x15A2C90
	internal void <OnVodkaConfigured>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 14313
{

	// Fields
	public JoinChannelResult result; // 0x10

	// Methods

	// RVA: 0x15A2820 Offset: 0x15A2820 VA: 0x15A2820
	public void .ctor() { }

	// RVA: 0x15A2D4C Offset: 0x15A2D4C VA: 0x15A2D4C
	internal void <JoinRoom>b__1() { }

	// RVA: 0x15A2E10 Offset: 0x15A2E10 VA: 0x15A2E10
	internal void <JoinRoom>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 14314
{

	// Fields
	public string channelId; // 0x10

	// Methods

	// RVA: 0x15A2918 Offset: 0x15A2918 VA: 0x15A2918
	public void .ctor() { }

	// RVA: 0x15A2ED4 Offset: 0x15A2ED4 VA: 0x15A2ED4
	internal void <LeaveRoom>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 14315
{

	// Fields
	public MuteUserResult muteUserResult; // 0x10

	// Methods

	// RVA: 0x15A2A10 Offset: 0x15A2A10 VA: 0x15A2A10
	public void .ctor() { }

	// RVA: 0x15A2F80 Offset: 0x15A2F80 VA: 0x15A2F80
	internal void <MuteTargetPlayer>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 14316
{

	// Fields
	public MemberEvent memberEvent; // 0x10

	// Methods

	// RVA: 0x15A1280 Offset: 0x15A1280 VA: 0x15A1280
	public void .ctor() { }

	// RVA: 0x15A332C Offset: 0x15A332C VA: 0x15A332C
	internal void <OnMemberEvent>b__0() { }
}

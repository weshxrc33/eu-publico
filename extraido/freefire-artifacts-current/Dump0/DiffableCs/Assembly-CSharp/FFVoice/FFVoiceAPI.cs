// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public class FFVoiceAPI // TypeDefIndex: 1384
{

	// Fields
	private const string LibName = "__Internal";
	private MutableString mutableString; // 0x10
	private Dictionary<string, string> dic; // 0x18
	private static FFVoiceAPI mInstance; // 0x0
	private static FFVoiceAPI.FFVoiceCallbackObject mCallbackScript; // 0x8
	private string mCallbackObjName; // 0x20
	private static Action<FFVoiceAPI.FFVoicePcmCallbackData> mPcmCallback; // 0x10
	private static Action<string, string, int> mVoiceStatusCallback; // 0x18
	private static Action<string, string, int> mFarendHighVoiceCallback; // 0x20
	private static Action<string, int> mSelfLowVoiceCallback; // 0x28
	private static Action<string, string> mHighVoiceComplainCallback; // 0x30
	private static Action<int, FFVoiceErrorCode, string> mUploadLogProgressCallback; // 0x38
	private static Action<FFVoiceErrorCode, FFVoiceMicrophoneMode, FFVoiceMicrophoneMode> mGetMicrophoneModeCallback; // 0x40
	private static Action<string> mServerPingCallback; // 0x48
	private IFFVoiceObserver VoiceObserver; // 0x28
	private bool _withInternalPermissionRequest; // 0x30

	// Methods

	// RVA: 0x1ECB3A0 Offset: 0x1ECB3A0 VA: 0x1ECB3A0
	private static extern int FFVoice_init(string strAPPKey, string strAPPSecret, int serverRegionId, string strExtServerRegionName, int iAreaOpt) { }

	// RVA: 0x1ECB430 Offset: 0x1ECB430 VA: 0x1ECB430
	private static extern int FFVoice_setConfig(string sdkValidDomain, string QoSReportDomain, string APIDomain, string backupSDKValidIP, int sdkValidatePreferredMethod) { }

	// RVA: 0x1ECB4D4 Offset: 0x1ECB4D4 VA: 0x1ECB4D4
	private static extern int FFVoice_setCbMessageProto(int proto) { }

	// RVA: 0x1ECB4D8 Offset: 0x1ECB4D8 VA: 0x1ECB4D8
	private static extern int FFVoice_unInit() { }

	// RVA: 0x1ECB4DC Offset: 0x1ECB4DC VA: 0x1ECB4DC
	private static extern int FFVoice_getCbMessage(out IntPtr pMsg, out int proto) { }

	// RVA: 0x1ECB4E0 Offset: 0x1ECB4E0 VA: 0x1ECB4E0
	private static extern void FFVoice_freeCbMessage(IntPtr pMsg) { }

	// RVA: 0x1ECB4E4 Offset: 0x1ECB4E4 VA: 0x1ECB4E4
	private static extern int FFVoice_setServerPingCallback(FFVoiceAPI.UnityServerPingCallbackDelegate cbServerPing) { }

	// RVA: 0x1ECB4F8 Offset: 0x1ECB4F8 VA: 0x1ECB4F8
	private static extern int FFVoice_getServerPing(string strAreas) { }

	// RVA: 0x1ECB52C Offset: 0x1ECB52C VA: 0x1ECB52C
	private static extern int FFVoice_allowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x1ECB530 Offset: 0x1ECB530 VA: 0x1ECB530
	private static extern void FFVoice_enableMtHotfix(bool flag) { }

	// RVA: 0x1ECB534 Offset: 0x1ECB534 VA: 0x1ECB534
	private static extern int FFVoice_getMicrophoneMode(FFVoiceAPI.UnityGetMicrophoneModeCallbackDelegate cb) { }

	// RVA: 0x1ECB548 Offset: 0x1ECB548 VA: 0x1ECB548
	private static extern int FFVoice_showMicrophoneModeSystemUI() { }

	// RVA: 0x1ECB54C Offset: 0x1ECB54C VA: 0x1ECB54C
	private static extern int FFVoice_setOutputToSpeaker(bool bOutputToSpeaker) { }

	// RVA: 0x1ECB550 Offset: 0x1ECB550 VA: 0x1ECB550
	private static extern int FFVoice_setSpeakerMute(bool bOn) { }

	// RVA: 0x1ECB554 Offset: 0x1ECB554 VA: 0x1ECB554
	private static extern bool FFVoice_getSpeakerMute() { }

	// RVA: 0x1ECB570 Offset: 0x1ECB570 VA: 0x1ECB570
	private static extern bool FFVoice_getMicrophoneMute() { }

	// RVA: 0x1ECB58C Offset: 0x1ECB58C VA: 0x1ECB58C
	private static extern int FFVoice_setMicrophoneMute(bool mute) { }

	// RVA: 0x1ECB590 Offset: 0x1ECB590 VA: 0x1ECB590
	private static extern void FFVoice_setAutoSendStatus(bool bAutoSend) { }

	// RVA: 0x1ECB594 Offset: 0x1ECB594 VA: 0x1ECB594
	private static extern int FFVoice_getVolume() { }

	// RVA: 0x1ECB598 Offset: 0x1ECB598 VA: 0x1ECB598
	private static extern void FFVoice_setVolume(uint uiVolume) { }

	// RVA: 0x1ECB59C Offset: 0x1ECB59C VA: 0x1ECB59C
	private static extern int FFVoice_getMicVolume() { }

	// RVA: 0x1ECB5A0 Offset: 0x1ECB5A0 VA: 0x1ECB5A0
	private static extern void FFVoice_setMicVolume(uint uiVolume) { }

	// RVA: 0x1ECB5A4 Offset: 0x1ECB5A4 VA: 0x1ECB5A4
	private static extern void FFVoice_setUserVolume(string strUserID, uint uiVolume) { }

	// RVA: 0x1ECB5D4 Offset: 0x1ECB5D4 VA: 0x1ECB5D4
	private static extern bool FFVoice_getUseMobileNetworkEnabled() { }

	// RVA: 0x1ECB5F0 Offset: 0x1ECB5F0 VA: 0x1ECB5F0
	private static extern void FFVoice_setUseMobileNetworkEnabled(bool bEnabled) { }

	// RVA: 0x1ECB5F4 Offset: 0x1ECB5F4 VA: 0x1ECB5F4
	private static extern int FFVoice_joinChannel(string strUserID, string strChannelID, int userRole, bool bSingleMode, bool bCheckRoomExist, string strArea) { }

	// RVA: 0x1ECB68C Offset: 0x1ECB68C VA: 0x1ECB68C
	private static extern int FFVoice_joinAIChannel(string strUserID, string strChannelID, string strAIName, string strAILanguage, int nAIEngineID, bool bSingleMode, string strArea) { }

	// RVA: 0x1ECB75C Offset: 0x1ECB75C VA: 0x1ECB75C
	private static extern int FFVoice_speakToChannel(string strChannelID) { }

	// RVA: 0x1ECB790 Offset: 0x1ECB790 VA: 0x1ECB790
	private static extern int FFVoice_setAIChatMicVolumeGain(uint uiGain) { }

	// RVA: 0x1ECB794 Offset: 0x1ECB794 VA: 0x1ECB794
	private static extern uint FFVoice_getAIChatMicVolumeGain() { }

	// RVA: 0x1ECB798 Offset: 0x1ECB798 VA: 0x1ECB798
	private static extern int FFVoice_leaveChannel(string strChannelID) { }

	// RVA: 0x1ECB7CC Offset: 0x1ECB7CC VA: 0x1ECB7CC
	private static extern int FFVoice_leaveChannelAll() { }

	// RVA: 0x1ECB7D0 Offset: 0x1ECB7D0 VA: 0x1ECB7D0
	private static extern int FFVoice_setPcmCallbackEnable(FFVoiceAPI.UnityPcmCallbackDelegate unityPcmCallback, int flag) { }

	// RVA: 0x1ECB7F4 Offset: 0x1ECB7F4 VA: 0x1ECB7F4
	private static extern int FFVoice_setOtherMicMute(string userID, bool mute) { }

	// RVA: 0x1ECB830 Offset: 0x1ECB830 VA: 0x1ECB830
	private static extern int FFVoice_setOtherSpeakerMute(string userID, bool mute) { }

	// RVA: 0x1ECB86C Offset: 0x1ECB86C VA: 0x1ECB86C
	private static extern int FFVoice_setListenOtherVoice(string userID, bool isOn) { }

	// RVA: 0x1ECB8A8 Offset: 0x1ECB8A8 VA: 0x1ECB8A8
	private static extern void FFVoice_setServerRegion(int regionId, string strExtRegionId, bool bAppend) { }

	// RVA: 0x1ECB8F0 Offset: 0x1ECB8F0 VA: 0x1ECB8F0
	private static extern int FFVoice_playBackgroundMusic(string pFilePath, bool bRepeat) { }

	// RVA: 0x1ECB92C Offset: 0x1ECB92C VA: 0x1ECB92C
	private static extern int FFVoice_pauseBackgroundMusic() { }

	// RVA: 0x1ECB930 Offset: 0x1ECB930 VA: 0x1ECB930
	private static extern int FFVoice_resumeBackgroundMusic() { }

	// RVA: 0x1ECB934 Offset: 0x1ECB934 VA: 0x1ECB934
	private static extern int FFVoice_stopBackgroundMusic() { }

	// RVA: 0x1ECB938 Offset: 0x1ECB938 VA: 0x1ECB938
	private static extern int FFVoice_setBackgroundMusicVolume(int volume) { }

	// RVA: 0x1ECB93C Offset: 0x1ECB93C VA: 0x1ECB93C
	private static extern int FFVoice_getBackgroundMusicVolume() { }

	// RVA: 0x1ECB940 Offset: 0x1ECB940 VA: 0x1ECB940
	private static extern int FFVoice_setHeadsetMonitorOn(bool micEnabled, bool bgmEnabled) { }

	// RVA: 0x1ECB944 Offset: 0x1ECB944 VA: 0x1ECB944
	private static extern int FFVoice_setReverbEnabled(bool enabled) { }

	// RVA: 0x1ECB948 Offset: 0x1ECB948 VA: 0x1ECB948
	private static extern int FFVoice_setVadCallbackEnabled(bool enabled) { }

	// RVA: 0x1ECB94C Offset: 0x1ECB94C VA: 0x1ECB94C
	private static extern int FFVoice_setSpeakerRecordOn(bool enabled) { }

	// RVA: 0x1ECB950 Offset: 0x1ECB950 VA: 0x1ECB950
	private static extern bool FFVoice_isSpeakerRecording() { }

	// RVA: 0x1ECB96C Offset: 0x1ECB96C VA: 0x1ECB96C
	private static extern bool FFVoice_isInAnyChannel() { }

	// RVA: 0x1ECB988 Offset: 0x1ECB988 VA: 0x1ECB988
	private static extern bool FFVoice_isInited() { }

	// RVA: 0x1ECB9A4 Offset: 0x1ECB9A4 VA: 0x1ECB9A4
	private static extern int FFVoice_cleanSpeakerRecordCache() { }

	// RVA: 0x1ECB9A8 Offset: 0x1ECB9A8 VA: 0x1ECB9A8
	private static extern int FFVoice_setSelfVolumeLevel(int maxLevel) { }

	// RVA: 0x1ECB9AC Offset: 0x1ECB9AC VA: 0x1ECB9AC
	private static extern int FFVoice_setSelfLowVolumeLevel(string channelID, int volLevel) { }

	// RVA: 0x1ECB9E8 Offset: 0x1ECB9E8 VA: 0x1ECB9E8
	private static extern int FFVoice_setFarendVolumeLevel(int maxLevel, int maxMixedVolLevel) { }

	// RVA: 0x1ECB9EC Offset: 0x1ECB9EC VA: 0x1ECB9EC
	private static extern int FFVoice_setFarendHighVolumeLevel(string channelID, int volLevel) { }

	// RVA: 0x1ECBA28 Offset: 0x1ECBA28 VA: 0x1ECBA28
	private static extern int FFVoice_complainHighVolume(string channelID, string userID) { }

	// RVA: 0x1ECBA84 Offset: 0x1ECBA84 VA: 0x1ECBA84
	private static extern int FFVoice_setVoiceStatusCallbacks(FFVoiceAPI.UnityVoiceStatusCallbackDelegate cbVoiceStatus, int msCdVoiceStatus, FFVoiceAPI.UnityFarendHighVoiceCallbackDelegate cbHighVoice, int msCdFarendHighVoice, FFVoiceAPI.UnitySelfLowVoiceCallbackDelegate cbLowVoice, int msCdSelfLowVoice, FFVoiceAPI.UnityHighVoiceComplainCallbackDelegate cbHighVoiceComplain) { }

	// RVA: 0x1ECBB10 Offset: 0x1ECBB10 VA: 0x1ECBB10
	private static extern int FFVoice_pauseChannel() { }

	// RVA: 0x1ECBB14 Offset: 0x1ECBB14 VA: 0x1ECBB14
	private static extern int FFVoice_resumeChannel() { }

	// RVA: 0x1ECBB18 Offset: 0x1ECBB18 VA: 0x1ECBB18
	private static extern void FFVoice_setRecordingTimeMs(uint timeMs) { }

	// RVA: 0x1ECBB1C Offset: 0x1ECBB1C VA: 0x1ECBB1C
	private static extern void FFVoice_setPlayingTimeMs(uint timeMs) { }

	// RVA: 0x1ECBB20 Offset: 0x1ECBB20 VA: 0x1ECBB20
	private static extern int FFVoice_getSDKVersion() { }

	// RVA: 0x1ECBB24 Offset: 0x1ECBB24 VA: 0x1ECBB24
	private static extern int FFVoice_requestRestApi(string strCommand, string strQueryBody, ref int requestID) { }

	// RVA: 0x1ECBB88 Offset: 0x1ECBB88 VA: 0x1ECBB88
	private static extern int FFVoice_getChannelUserList(string strChannelID, int maxCount, bool notifyMemChange) { }

	// RVA: 0x1ECBBD4 Offset: 0x1ECBBD4 VA: 0x1ECBBD4
	private static extern int FFVoice_setToken(string strToken) { }

	// RVA: 0x1ECBC08 Offset: 0x1ECBC08 VA: 0x1ECBC08
	private static extern int FFVoice_setReleaseMicWhenMute(bool enabled) { }

	// RVA: 0x1ECBC0C Offset: 0x1ECBC0C VA: 0x1ECBC0C
	private static extern int FFVoice_setExitCommModeWhenHeadsetPlugin(bool enabled) { }

	// RVA: 0x1ECBC10 Offset: 0x1ECBC10 VA: 0x1ECBC10
	private static extern int FFVoice_setGrabMicOption(string pChannelID, int mode, int maxAllowCount, int maxTalkTime, uint voteTime) { }

	// RVA: 0x1ECBC74 Offset: 0x1ECBC74 VA: 0x1ECBC74
	private static extern int FFVoice_startGrabMicAction(string pChannelID, string pContent) { }

	// RVA: 0x1ECBCD0 Offset: 0x1ECBCD0 VA: 0x1ECBCD0
	private static extern int FFVoice_stopGrabMicAction(string pChannelID, string pContent) { }

	// RVA: 0x1ECBD2C Offset: 0x1ECBD2C VA: 0x1ECBD2C
	private static extern int FFVoice_requestGrabMic(string pChannelID, int score, bool isAutoOpenMic, string pContent) { }

	// RVA: 0x1ECBD98 Offset: 0x1ECBD98 VA: 0x1ECBD98
	private static extern int FFVoice_releaseGrabMic(string pChannelID) { }

	// RVA: 0x1ECBDCC Offset: 0x1ECBDCC VA: 0x1ECBDCC
	private static extern int FFVoice_setInviteMicOption(string pChannelID, int waitTimeout, int maxTalkTime) { }

	// RVA: 0x1ECBE18 Offset: 0x1ECBE18 VA: 0x1ECBE18
	private static extern int FFVoice_requestInviteMic(string pChannelID, string pUserID, string pContent) { }

	// RVA: 0x1ECBE90 Offset: 0x1ECBE90 VA: 0x1ECBE90
	private static extern int FFVoice_responseInviteMic(string pUserID, bool isAccept, string pContent) { }

	// RVA: 0x1ECBEF4 Offset: 0x1ECBEF4 VA: 0x1ECBEF4
	private static extern int FFVoice_stopInviteMic() { }

	// RVA: 0x1ECBEF8 Offset: 0x1ECBEF8 VA: 0x1ECBEF8
	private static extern int FFVoice_sendMessage(string pChannelID, string pContent, ref int requestID) { }

	// RVA: 0x1ECBF5C Offset: 0x1ECBF5C VA: 0x1ECBF5C
	private static extern int FFVoice_setWhiteUserList(string pChannelID, string pWhiteUserList) { }

	// RVA: 0x1ECBFB8 Offset: 0x1ECBFB8 VA: 0x1ECBFB8
	private static extern int FFVoice_setUserRole(int userRole) { }

	// RVA: 0x1ECBFBC Offset: 0x1ECBFBC VA: 0x1ECBFBC
	private static extern int FFVoice_getUserRole() { }

	// RVA: 0x1ECBFC0 Offset: 0x1ECBFC0 VA: 0x1ECBFC0
	private static extern int FFVoice_kickOtherFromChannel(string pUserID, string pChannelID, int lastTime) { }

	// RVA: 0x1ECC024 Offset: 0x1ECC024 VA: 0x1ECC024
	private static extern bool FFVoice_releaseMicSync() { }

	// RVA: 0x1ECC040 Offset: 0x1ECC040 VA: 0x1ECC040
	private static extern bool FFVoice_resumeMicSync() { }

	// RVA: 0x1ECC05C Offset: 0x1ECC05C VA: 0x1ECC05C
	private static extern int FFVoice_setReportInfo(int nTimeSec, string language) { }

	// RVA: 0x1ECC0A0 Offset: 0x1ECC0A0 VA: 0x1ECC0A0
	private static extern int FFVoice_reportUserAudio(string reportUserID, string customData) { }

	// RVA: 0x1ECC0FC Offset: 0x1ECC0FC VA: 0x1ECC0FC
	private static extern int FFVoice_startUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x1ECC180 Offset: 0x1ECC180 VA: 0x1ECC180
	private static extern int FFVoice_stopUploadContinuousAudio() { }

	// RVA: 0x1ECC184 Offset: 0x1ECC184 VA: 0x1ECC184
	private static extern int FFVoice_uploadLog(string userID, int timeout, FFVoiceAPI.UnityUploadLogProgressCallbackDelegate cbProgress, int msCdProgress) { }

	// RVA: 0x1ECC1E4 Offset: 0x1ECC1E4 VA: 0x1ECC1E4
	private static extern int FFVoice_abortUploadLog() { }

	[MonoPInvokeCallback]
	[SafeOnAnyThread(message = , _Handlers = , CaptureScreenshotSuccessCallback = , CaptureScreenshotFailureCallback = , colliders = , _Handlers = , UserData = , _Handlers = , RootPath = , , Instrument = , m_ColInitialHeight = , )]
	// RVA: 0x1ECA858 Offset: 0x1ECA858 VA: 0x1ECA858
	private static void UnityGetMicrophoneModeCallbackFunc(FFVoiceErrorCode errcode, FFVoiceMicrophoneMode activeMode, FFVoiceMicrophoneMode preferredMode) { }

	// RVA: 0x1ECC1E8 Offset: 0x1ECC1E8 VA: 0x1ECC1E8
	private static extern int FFVoice_interruptAIAgent(string aiChannel, string aiName) { }

	// RVA: 0x1ECC244 Offset: 0x1ECC244 VA: 0x1ECC244
	private void procCallbackMessage(FFVoiceAPI.CallbackType cbType, FFVoiceCallbackMsgProto proto, string msg) { }

	// RVA: 0x1ECCD54 Offset: 0x1ECCD54 VA: 0x1ECCD54
	private void ParseJsonCallbackMessageV3(string strMessage, FFVoiceAPI.CallbackType callbackType) { }

	// RVA: 0x1ECD560 Offset: 0x1ECD560 VA: 0x1ECD560
	public int ConvertStrToInt(string s, int startIdx, int endIdx) { }

	// RVA: 0x1ECD6E0 Offset: 0x1ECD6E0 VA: 0x1ECD6E0
	private void ParseJsonCallbackMessageV2(string strMessage, FFVoiceAPI.CallbackType cbType) { }

	[MonoPInvokeCallback]
	[SafeOnAnyThread(message = , _Handlers = , CaptureScreenshotSuccessCallback = , CaptureScreenshotFailureCallback = , colliders = , _Handlers = , UserData = , _Handlers = , RootPath = , , Instrument = , m_ColInitialHeight = , )]
	// RVA: 0x1ECA940 Offset: 0x1ECA940 VA: 0x1ECA940
	private static void UnityPcmCallBackFunc(IntPtr param) { }

	[SafeOnAnyThread("developer explicitly guaranteed")]
	[MonoPInvokeCallback]
	// RVA: 0x1ECABD8 Offset: 0x1ECABD8 VA: 0x1ECABD8
	private static void UnityVoiceStatusCallBackFunc(string channelID, string userID, IntPtr param) { }

	[MonoPInvokeCallback]
	[SafeOnAnyThread(message = , _Handlers = , CaptureScreenshotSuccessCallback = , CaptureScreenshotFailureCallback = , colliders = , _Handlers = , UserData = , _Handlers = , RootPath = , , Instrument = , m_ColInitialHeight = , )]
	// RVA: 0x1ECAE14 Offset: 0x1ECAE14 VA: 0x1ECAE14
	private static void UnityFarendHighVoiceCallBackFunc(string channelID, string userID, int volLevel) { }

	[MonoPInvokeCallback]
	[SafeOnAnyThread(message = , _Handlers = , CaptureScreenshotSuccessCallback = , CaptureScreenshotFailureCallback = , colliders = , _Handlers = , UserData = , _Handlers = , RootPath = , , Instrument = , m_ColInitialHeight = , )]
	// RVA: 0x1ECAF7C Offset: 0x1ECAF7C VA: 0x1ECAF7C
	private static void UnityHighVoiceComplainCallBackFunc(string channelID, string userID) { }

	[SafeOnAnyThread("developer explicitly guaranteed")]
	[MonoPInvokeCallback]
	// RVA: 0x1ECB0B0 Offset: 0x1ECB0B0 VA: 0x1ECB0B0
	private static void UnitySelfLowVoiceCallBackFunc(string channelID, int volLevel) { }

	[SafeOnAnyThread("developer explicitly guaranteed")]
	[MonoPInvokeCallback]
	// RVA: 0x1ECB1EC Offset: 0x1ECB1EC VA: 0x1ECB1EC
	private static void UnityUploadLogProgressCallbackFunc(int progress, FFVoiceErrorCode errcode, string message) { }

	[SafeOnAnyThread("developer explicitly guaranteed")]
	[MonoPInvokeCallback]
	// RVA: 0x1ECB324 Offset: 0x1ECB324 VA: 0x1ECB324
	private static void UnityServerPingCallbackFunc(string result) { }

	// RVA: 0x1ECD640 Offset: 0x1ECD640 VA: 0x1ECD640
	public static FFVoiceAPI GetInstance() { }

	// RVA: 0x1ECDBD0 Offset: 0x1ECDBD0 VA: 0x1ECDBD0
	private void .ctor() { }

	// RVA: 0x1ECDCA8 Offset: 0x1ECDCA8 VA: 0x1ECDCA8
	public void SetCallback(string strObjName) { }

	// RVA: 0x1ECDCB0 Offset: 0x1ECDCB0 VA: 0x1ECDCB0
	public FFVoiceErrorCode Init(string strAppKey, string strAPPSecret, int serverRegionId, string strExtServerRegionName, IFFVoiceObserver voiceObserver, bool withInternalPermissionRequest = false, int iAreaOpt = 0) { }

	// RVA: 0x1ECDE88 Offset: 0x1ECDE88 VA: 0x1ECDE88
	public bool IsInited() { }

	// RVA: 0x1ECDEA4 Offset: 0x1ECDEA4 VA: 0x1ECDEA4
	public bool IsInAnyChannel() { }

	// RVA: 0x1ECDEC0 Offset: 0x1ECDEC0 VA: 0x1ECDEC0
	public FFVoiceErrorCode SetConfig(string sdkValidDomain, string QoSReportDomain, string APIDomain, string backupSDKValidIP, bool withInternalPermissionRequest = false, FFVoiceValidateMethod preferredMethod = 1) { }

	// RVA: 0x1ECDF6C Offset: 0x1ECDF6C VA: 0x1ECDF6C
	public FFVoiceErrorCode SetCbMessageProto(FFVoiceCallbackMsgProto proto) { }

	// RVA: 0x1ECDF74 Offset: 0x1ECDF74 VA: 0x1ECDF74
	public FFVoiceErrorCode UnInit() { }

	// RVA: 0x1ECE1A8 Offset: 0x1ECE1A8 VA: 0x1ECE1A8
	public void SetServerRegion(int regionId, string strExtRegionName) { }

	// RVA: 0x1ECE1E4 Offset: 0x1ECE1E4 VA: 0x1ECE1E4
	public FFVoiceErrorCode SetServerPingCallback(Action<string> cbServerPing) { }

	// RVA: 0x1ECE3CC Offset: 0x1ECE3CC VA: 0x1ECE3CC
	public FFVoiceErrorCode GetServerPing(string strAreas) { }

	// RVA: 0x1ECE404 Offset: 0x1ECE404 VA: 0x1ECE404
	public FFVoiceErrorCode AllowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x1ECE40C Offset: 0x1ECE40C VA: 0x1ECE40C
	public void EnableMtHotfix(bool flag) { }

	// RVA: 0x1ECE414 Offset: 0x1ECE414 VA: 0x1ECE414
	public FFVoiceErrorCode ShowMicrophoneModeSystemUI() { }

	// RVA: 0x1ECE418 Offset: 0x1ECE418 VA: 0x1ECE418
	public FFVoiceErrorCode GetMicrophoneMode(Action<FFVoiceErrorCode, FFVoiceMicrophoneMode, FFVoiceMicrophoneMode> cb) { }

	// RVA: 0x1ECE5D8 Offset: 0x1ECE5D8 VA: 0x1ECE5D8
	public FFVoiceErrorCode SetOutputToSpeaker(bool bOutputToSpeaker) { }

	// RVA: 0x1ECE5E0 Offset: 0x1ECE5E0 VA: 0x1ECE5E0
	public FFVoiceErrorCode SetSpeakerMute(bool bMute) { }

	// RVA: 0x1ECE5E8 Offset: 0x1ECE5E8 VA: 0x1ECE5E8
	public bool GetSpeakerMute() { }

	// RVA: 0x1ECE604 Offset: 0x1ECE604 VA: 0x1ECE604
	public FFVoiceErrorCode SetMicrophoneMute(bool mute) { }

	// RVA: 0x1ECE60C Offset: 0x1ECE60C VA: 0x1ECE60C
	public bool GetMicrophoneMute() { }

	// RVA: 0x1ECE628 Offset: 0x1ECE628 VA: 0x1ECE628
	public void SetAutoSendStatus(bool bAutoSend) { }

	// RVA: 0x1ECE630 Offset: 0x1ECE630 VA: 0x1ECE630
	public void SetVolume(uint uiVolume) { }

	// RVA: 0x1ECE638 Offset: 0x1ECE638 VA: 0x1ECE638
	public int GetVolume() { }

	// RVA: 0x1ECE63C Offset: 0x1ECE63C VA: 0x1ECE63C
	public void SetMicVolume(uint uiVolume) { }

	// RVA: 0x1ECE644 Offset: 0x1ECE644 VA: 0x1ECE644
	public void SetUserVolume(string strUserID, uint uiVolume) { }

	// RVA: 0x1ECE678 Offset: 0x1ECE678 VA: 0x1ECE678
	public int GetMicVolume() { }

	// RVA: 0x1ECE67C Offset: 0x1ECE67C VA: 0x1ECE67C
	public void SetUseMobileNetworkEnabled(bool bEnabled) { }

	// RVA: 0x1ECE684 Offset: 0x1ECE684 VA: 0x1ECE684
	public bool GetUseMobileNetworkEnabled() { }

	// RVA: 0x1ECE6A0 Offset: 0x1ECE6A0 VA: 0x1ECE6A0
	public FFVoiceErrorCode JoinChannel(string strUserID, string strChannelID, FFVoiceUserRole userRole, bool bSingleMode = false, bool bCheckRoomExist = false, string strArea = "") { }

	// RVA: 0x1ECE73C Offset: 0x1ECE73C VA: 0x1ECE73C
	public FFVoiceErrorCode JoinAIChannel(string strUserID, string strChannelID, string strAIName, string strAILanguage, int nAIEngineID, bool bSingleMode, string strArea) { }

	// RVA: 0x1ECE810 Offset: 0x1ECE810 VA: 0x1ECE810
	public FFVoiceErrorCode SpeakToChannel(string strChannelID) { }

	// RVA: 0x1ECE848 Offset: 0x1ECE848 VA: 0x1ECE848
	public FFVoiceErrorCode LeaveChannel(string strChannelID) { }

	// RVA: 0x1ECE880 Offset: 0x1ECE880 VA: 0x1ECE880
	public FFVoiceErrorCode LeaveChannelAll() { }

	// RVA: 0x1ECE884 Offset: 0x1ECE884 VA: 0x1ECE884
	public FFVoiceErrorCode SetPcmCallbackEnable(Action<FFVoiceAPI.FFVoicePcmCallbackData> callback, int flag) { }

	// RVA: 0x1ECEA4C Offset: 0x1ECEA4C VA: 0x1ECEA4C
	public FFVoiceErrorCode SetPcmCallback(Action<FFVoiceAPI.FFVoicePcmCallbackData> callback, bool bOutputToSpeaker = true) { }

	// RVA: 0x1ECEB6C Offset: 0x1ECEB6C VA: 0x1ECEB6C
	public FFVoiceErrorCode SetOtherMicMute(string userID, bool mute) { }

	// RVA: 0x1ECEBAC Offset: 0x1ECEBAC VA: 0x1ECEBAC
	public FFVoiceErrorCode SetOtherSpeakerMute(string userID, bool mute) { }

	// RVA: 0x1ECEBEC Offset: 0x1ECEBEC VA: 0x1ECEBEC
	public FFVoiceErrorCode SetListenOtherVoice(string userID, bool isOn) { }

	// RVA: 0x1ECEC2C Offset: 0x1ECEC2C VA: 0x1ECEC2C
	public FFVoiceErrorCode PlayBackgroundMusic(string strFilePath, bool bRepeat) { }

	// RVA: 0x1ECEC6C Offset: 0x1ECEC6C VA: 0x1ECEC6C
	public FFVoiceErrorCode PauseBackgroundMusic() { }

	// RVA: 0x1ECEC70 Offset: 0x1ECEC70 VA: 0x1ECEC70
	public FFVoiceErrorCode ResumeBackgroundMusic() { }

	// RVA: 0x1ECEC74 Offset: 0x1ECEC74 VA: 0x1ECEC74
	public FFVoiceErrorCode StopBackgroundMusic() { }

	// RVA: 0x1ECEC78 Offset: 0x1ECEC78 VA: 0x1ECEC78
	public FFVoiceErrorCode SetBackgroundMusicVolume(int volume) { }

	// RVA: 0x1ECEC80 Offset: 0x1ECEC80 VA: 0x1ECEC80
	public int GetBackgroundMusicVolume() { }

	// RVA: 0x1ECEC84 Offset: 0x1ECEC84 VA: 0x1ECEC84
	public FFVoiceErrorCode SetHeadsetMonitorOn(bool micEnabled, bool bgmEnabled = true) { }

	// RVA: 0x1ECEC90 Offset: 0x1ECEC90 VA: 0x1ECEC90
	public FFVoiceErrorCode SetReverbEnabled(bool enabled) { }

	// RVA: 0x1ECEC98 Offset: 0x1ECEC98 VA: 0x1ECEC98
	public FFVoiceErrorCode SetVadCallbackEnabled(bool enabled) { }

	// RVA: 0x1ECECA0 Offset: 0x1ECECA0 VA: 0x1ECECA0
	public FFVoiceErrorCode SetSpeakerRecordOn(bool enabled) { }

	// RVA: 0x1ECECA8 Offset: 0x1ECECA8 VA: 0x1ECECA8
	public bool IsSpeakerRecording() { }

	// RVA: 0x1ECECC4 Offset: 0x1ECECC4 VA: 0x1ECECC4
	public FFVoiceErrorCode CleanSpeakerRecordCache() { }

	// RVA: 0x1ECECC8 Offset: 0x1ECECC8 VA: 0x1ECECC8
	public FFVoiceErrorCode SetSelfVolumeLevel(int maxVolLevel) { }

	// RVA: 0x1ECECD0 Offset: 0x1ECECD0 VA: 0x1ECECD0
	public FFVoiceErrorCode SetFarendVolumeLevel(int maxVolLevel, int maxMixedVolLevel) { }

	// RVA: 0x1ECECDC Offset: 0x1ECECDC VA: 0x1ECECDC
	public FFVoiceErrorCode SetFarendHighVolumeLevel(string channelID, int volLevel) { }

	// RVA: 0x1ECED1C Offset: 0x1ECED1C VA: 0x1ECED1C
	public FFVoiceErrorCode SetSelfLowVolumeLevel(string channelID, int volLevel) { }

	// RVA: 0x1ECED5C Offset: 0x1ECED5C VA: 0x1ECED5C
	public FFVoiceErrorCode ComplainHighVolume(string channelID, string userID) { }

	// RVA: 0x1ECEDBC Offset: 0x1ECEDBC VA: 0x1ECEDBC
	public FFVoiceErrorCode SetVoiceStatusCallbacks(Action<string, string, int> cbVoiceStatus, int msCdVoiceStatus, Action<string, string, int> cbFarendHighVoice, int msCdFarendHighVoice, Action<string, int> cbSelfLowVoice, int msCdSelfLowVoice, Action<string, string> cbHighVoiceComplain) { }

	// RVA: 0x1ECF4A0 Offset: 0x1ECF4A0 VA: 0x1ECF4A0
	public FFVoiceErrorCode PauseChannel() { }

	// RVA: 0x1ECF4A4 Offset: 0x1ECF4A4 VA: 0x1ECF4A4
	public FFVoiceErrorCode ResumeChannel() { }

	// RVA: 0x1ECF4A8 Offset: 0x1ECF4A8 VA: 0x1ECF4A8
	public float GetSoundtouchPitchSemiTones() { }

	// RVA: 0x1ECF4B0 Offset: 0x1ECF4B0 VA: 0x1ECF4B0
	public FFVoiceErrorCode SetSoundtouchPitchSemiTones(float fPitchSemiTones) { }

	// RVA: 0x1ECF4B8 Offset: 0x1ECF4B8 VA: 0x1ECF4B8
	public void SetRecordingTimeMs(uint timeMs) { }

	// RVA: 0x1ECF4C0 Offset: 0x1ECF4C0 VA: 0x1ECF4C0
	public void SetPlayingTimeMs(uint timeMs) { }

	// RVA: 0x1ECF4C8 Offset: 0x1ECF4C8 VA: 0x1ECF4C8
	public int GetSDKVersion() { }

	// RVA: 0x1ECF4CC Offset: 0x1ECF4CC VA: 0x1ECF4CC
	public FFVoiceErrorCode RequestRestApi(string command, string queryBody, ref int requestID) { }

	// RVA: 0x1ECF534 Offset: 0x1ECF534 VA: 0x1ECF534
	public FFVoiceErrorCode GetChannelUserList(string channelID, int maxCount, bool notifyMemChange) { }

	// RVA: 0x1ECF584 Offset: 0x1ECF584 VA: 0x1ECF584
	public void SetToken(string strToken) { }

	// RVA: 0x1ECF5B0 Offset: 0x1ECF5B0 VA: 0x1ECF5B0
	public FFVoiceErrorCode SetReleaseMicWhenMute(bool enabled) { }

	// RVA: 0x1ECF5B8 Offset: 0x1ECF5B8 VA: 0x1ECF5B8
	public FFVoiceErrorCode SetExitCommModeWhenHeadsetPlugin(bool enabled) { }

	// RVA: 0x1ECF5C0 Offset: 0x1ECF5C0 VA: 0x1ECF5C0
	public FFVoiceErrorCode SetGrabMicOption(string pChannelID, int mode, int maxAllowCount, int maxTalkTime, uint voteTime) { }

	// RVA: 0x1ECF628 Offset: 0x1ECF628 VA: 0x1ECF628
	public FFVoiceErrorCode StartGrabMicAction(string pChannelID, string pContent) { }

	// RVA: 0x1ECF688 Offset: 0x1ECF688 VA: 0x1ECF688
	public FFVoiceErrorCode StopGrabMicAction(string pChannelID, string pContent) { }

	// RVA: 0x1ECF6E8 Offset: 0x1ECF6E8 VA: 0x1ECF6E8
	public FFVoiceErrorCode requestGrabMic(string pChannelID, int score, bool isAutoOpenMic, string pContent) { }

	// RVA: 0x1ECF758 Offset: 0x1ECF758 VA: 0x1ECF758
	public FFVoiceErrorCode releaseGrabMic(string pChannelID) { }

	// RVA: 0x1ECF790 Offset: 0x1ECF790 VA: 0x1ECF790
	public FFVoiceErrorCode setInviteMicOption(string pChannelID, int waitTimeout, int maxTalkTime) { }

	// RVA: 0x1ECF7E0 Offset: 0x1ECF7E0 VA: 0x1ECF7E0
	public FFVoiceErrorCode requestInviteMic(string pChannelID, string pUserID, string pContent) { }

	// RVA: 0x1ECF85C Offset: 0x1ECF85C VA: 0x1ECF85C
	public FFVoiceErrorCode responseInviteMic(string pUserID, bool isAccept, string pContent) { }

	// RVA: 0x1ECF8C4 Offset: 0x1ECF8C4 VA: 0x1ECF8C4
	public FFVoiceErrorCode stopInviteMic() { }

	// RVA: 0x1ECF8C8 Offset: 0x1ECF8C8 VA: 0x1ECF8C8
	public FFVoiceErrorCode SendMessage(string channelID, string content, ref int requestID) { }

	// RVA: 0x1ECF930 Offset: 0x1ECF930 VA: 0x1ECF930
	public FFVoiceErrorCode SetWhiteUserList(string channelID, string whiteUserList) { }

	// RVA: 0x1ECF990 Offset: 0x1ECF990 VA: 0x1ECF990
	public FFVoiceErrorCode SetUserRole(FFVoiceUserRole userRole) { }

	// RVA: 0x1ECF998 Offset: 0x1ECF998 VA: 0x1ECF998
	public FFVoiceUserRole GetUserRole() { }

	// RVA: 0x1ECF99C Offset: 0x1ECF99C VA: 0x1ECF99C
	public FFVoiceErrorCode KickOtherFromChannel(string userID, string channelID, int lastTime) { }

	// RVA: 0x1ECFA04 Offset: 0x1ECFA04 VA: 0x1ECFA04
	public bool ReleaseMicSync() { }

	// RVA: 0x1ECFA20 Offset: 0x1ECFA20 VA: 0x1ECFA20
	public bool ResumeMicSync() { }

	// RVA: 0x1ECFA3C Offset: 0x1ECFA3C VA: 0x1ECFA3C
	public FFVoiceErrorCode SetMagicVoiceEnable(bool enabled) { }

	// RVA: 0x1ECFA44 Offset: 0x1ECFA44 VA: 0x1ECFA44
	public int GetUserMagicVoiceEffectId(string userID) { }

	// RVA: 0x1ECFA4C Offset: 0x1ECFA4C VA: 0x1ECFA4C
	public FFVoiceErrorCode SetReportInfo(int nTimeSec, string language) { }

	// RVA: 0x1ECFA90 Offset: 0x1ECFA90 VA: 0x1ECFA90
	public FFVoiceErrorCode ReportUserAudio(string reportUserID, string customData) { }

	// RVA: 0x1ECFAF0 Offset: 0x1ECFAF0 VA: 0x1ECFAF0
	public FFVoiceErrorCode startUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x1ECFB74 Offset: 0x1ECFB74 VA: 0x1ECFB74
	public FFVoiceErrorCode stopUploadContinuousAudio() { }

	// RVA: 0x1ECFB78 Offset: 0x1ECFB78 VA: 0x1ECFB78
	public FFVoiceErrorCode UploadLog(string userID, int timeout, Action<int, FFVoiceErrorCode, string> cbProgress, int msCdProgress) { }

	// RVA: 0x1ECFD7C Offset: 0x1ECFD7C VA: 0x1ECFD7C
	public FFVoiceErrorCode AbortUploadLog() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityGetMicrophoneModeCallbackDelegate : MulticastDelegate // TypeDefIndex: 1370
{

	// Methods

	// RVA: 0x1ECE534 Offset: 0x1ECE534 VA: 0x1ECE534
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ECFE68 Offset: 0x1ECFE68 VA: 0x1ECFE68 Slot: 13
	public virtual void Invoke(FFVoiceErrorCode errcode, FFVoiceMicrophoneMode activeMode, FFVoiceMicrophoneMode preferredMode);

	// RVA: 0x1ECFE7C Offset: 0x1ECFE7C VA: 0x1ECFE7C Slot: 14
	public virtual IAsyncResult BeginInvoke(FFVoiceErrorCode errcode, FFVoiceMicrophoneMode activeMode, FFVoiceMicrophoneMode preferredMode, AsyncCallback callback, object object);

	// RVA: 0x1ECFF70 Offset: 0x1ECFF70 VA: 0x1ECFF70 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CallbackType // TypeDefIndex: 1371
{

	// Fields
	public int value__; // 0x0
	public const FFVoiceAPI.CallbackType CALLBACK_TYPE_EVENT = 0;
	public const FFVoiceAPI.CallbackType CALLBACK_TYPE_REST_API_RESPONSE = 1;
	public const FFVoiceAPI.CallbackType CALLBACK_TYPE_MEMBER_CHANGE = 2;
	public const FFVoiceAPI.CallbackType CALLBACK_TYPE_BROADCAST = 3;
	public const FFVoiceAPI.CallbackType CALLBACK_TYPE_NONE = 1000;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct UnityPcmCallbackData // TypeDefIndex: 1372
{

	// Fields
	public int channelNum; // 0x0
	public int samplingRateHz; // 0x4
	public int bytesPerSample; // 0x8
	public IntPtr data; // 0x10
	public int dataSizeInByte; // 0x18
	public int flag; // 0x1C
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct FFVoicePcmCallbackData // TypeDefIndex: 1373
{

	// Fields
	public int channelNum; // 0x0
	public int samplingRateHz; // 0x4
	public int bytesPerSample; // 0x8
	public byte[] data; // 0x10
	public FFVoicePcmCallBackFlag flag; // 0x18

	// Methods

	// RVA: 0x1ECDAF0 Offset: 0x1ECDAF0 VA: 0x1ECDAF0
	public void .ctor(int channelNum, int samplingRateHz, int bytesPerSample, IntPtr data, int dataSizeInByte, FFVoicePcmCallBackFlag flag) { }

	// RVA: 0x1ED0164 Offset: 0x1ED0164 VA: 0x1ED0164
	public void .ctor(int channelNum, int samplingRateHz, int bytesPerSample, byte[] data, FFVoicePcmCallBackFlag flag) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityPcmCallbackDelegate : MulticastDelegate // TypeDefIndex: 1374
{

	// Methods

	// RVA: 0x1ECE9A8 Offset: 0x1ECE9A8 VA: 0x1ECE9A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED0248 Offset: 0x1ED0248 VA: 0x1ED0248 Slot: 13
	public virtual void Invoke(IntPtr unityPcmCallbackData);

	// RVA: 0x1ED025C Offset: 0x1ED025C VA: 0x1ED025C Slot: 14
	public virtual IAsyncResult BeginInvoke(IntPtr unityPcmCallbackData, AsyncCallback callback, object object);

	// RVA: 0x1ED0318 Offset: 0x1ED0318 VA: 0x1ED0318 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct UnityVoiceStatus // TypeDefIndex: 1375
{

	// Fields
	public int volumeLevel; // 0x0
	public bool hasEcho; // 0x4
	public bool hasHowl; // 0x5
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct FFVoiceStatus // TypeDefIndex: 1376
{

	// Fields
	public int volumeLevel; // 0x0
	public bool hasEcho; // 0x4
	public bool hasHowl; // 0x5

	// Methods

	// RVA: 0x1ED03AC Offset: 0x1ED03AC VA: 0x1ED03AC
	public void .ctor(int volumeLevel, bool hasEcho, bool hasHowl) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FFVoiceCallbackObject : MonoBehaviour // TypeDefIndex: 1377
{

	// Methods

	// RVA: 0x1ECE068 Offset: 0x1ECE068 VA: 0x1ECE068
	public void Release() { }

	// RVA: 0x1ED03CC Offset: 0x1ED03CC VA: 0x1ED03CC
	private void Start() { }

	// RVA: 0x1ED0478 Offset: 0x1ED0478 VA: 0x1ED0478
	private void OnDestroy() { }

	// RVA: 0x1ED04FC Offset: 0x1ED04FC VA: 0x1ED04FC
	private void FFVoiceCallback() { }

	// RVA: 0x1ED0A20 Offset: 0x1ED0A20 VA: 0x1ED0A20
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityVoiceStatusCallbackDelegate : MulticastDelegate // TypeDefIndex: 1378
{

	// Methods

	// RVA: 0x1ECF1B0 Offset: 0x1ECF1B0 VA: 0x1ECF1B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED0B34 Offset: 0x1ED0B34 VA: 0x1ED0B34 Slot: 13
	public virtual void Invoke(string channelID, string userID, IntPtr unityVoiceStatus);

	// RVA: 0x1ED0B48 Offset: 0x1ED0B48 VA: 0x1ED0B48 Slot: 14
	public virtual IAsyncResult BeginInvoke(string channelID, string userID, IntPtr unityVoiceStatus, AsyncCallback callback, object object);

	// RVA: 0x1ED0C18 Offset: 0x1ED0C18 VA: 0x1ED0C18 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityFarendHighVoiceCallbackDelegate : MulticastDelegate // TypeDefIndex: 1379
{

	// Methods

	// RVA: 0x1ECF26C Offset: 0x1ECF26C VA: 0x1ECF26C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED0D30 Offset: 0x1ED0D30 VA: 0x1ED0D30 Slot: 13
	public virtual void Invoke(string channelID, string userID, int volLevel);

	// RVA: 0x1ED0D44 Offset: 0x1ED0D44 VA: 0x1ED0D44 Slot: 14
	public virtual IAsyncResult BeginInvoke(string channelID, string userID, int volLevel, AsyncCallback callback, object object);

	// RVA: 0x1ED0E14 Offset: 0x1ED0E14 VA: 0x1ED0E14 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityHighVoiceComplainCallbackDelegate : MulticastDelegate // TypeDefIndex: 1380
{

	// Methods

	// RVA: 0x1ECF3E4 Offset: 0x1ECF3E4 VA: 0x1ECF3E4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED0F0C Offset: 0x1ED0F0C VA: 0x1ED0F0C Slot: 13
	public virtual void Invoke(string channelID, string userID);

	// RVA: 0x1ED0F20 Offset: 0x1ED0F20 VA: 0x1ED0F20 Slot: 14
	public virtual IAsyncResult BeginInvoke(string channelID, string userID, AsyncCallback callback, object object);

	// RVA: 0x1ED0F7C Offset: 0x1ED0F7C VA: 0x1ED0F7C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnitySelfLowVoiceCallbackDelegate : MulticastDelegate // TypeDefIndex: 1381
{

	// Methods

	// RVA: 0x1ECF328 Offset: 0x1ECF328 VA: 0x1ECF328
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED105C Offset: 0x1ED105C VA: 0x1ED105C Slot: 13
	public virtual void Invoke(string channelID, int volLevel);

	// RVA: 0x1ED1070 Offset: 0x1ED1070 VA: 0x1ED1070 Slot: 14
	public virtual IAsyncResult BeginInvoke(string channelID, int volLevel, AsyncCallback callback, object object);

	// RVA: 0x1ED1134 Offset: 0x1ED1134 VA: 0x1ED1134 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityUploadLogProgressCallbackDelegate : MulticastDelegate // TypeDefIndex: 1382
{

	// Methods

	// RVA: 0x1ECFCD8 Offset: 0x1ECFCD8 VA: 0x1ECFCD8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED1210 Offset: 0x1ED1210 VA: 0x1ED1210 Slot: 13
	public virtual void Invoke(int progress, FFVoiceErrorCode errcode, string message);

	// RVA: 0x1ED1224 Offset: 0x1ED1224 VA: 0x1ED1224 Slot: 14
	public virtual IAsyncResult BeginInvoke(int progress, FFVoiceErrorCode errcode, string message, AsyncCallback callback, object object);

	// RVA: 0x1ED1310 Offset: 0x1ED1310 VA: 0x1ED1310 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UnityServerPingCallbackDelegate : MulticastDelegate // TypeDefIndex: 1383
{

	// Methods

	// RVA: 0x1ECE318 Offset: 0x1ECE318 VA: 0x1ECE318
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED13D0 Offset: 0x1ED13D0 VA: 0x1ED13D0 Slot: 13
	public virtual void Invoke(string result);

	// RVA: 0x1ED13E4 Offset: 0x1ED13E4 VA: 0x1ED13E4 Slot: 14
	public virtual IAsyncResult BeginInvoke(string result, AsyncCallback callback, object object);

	// RVA: 0x1ED1434 Offset: 0x1ED1434 VA: 0x1ED1434 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

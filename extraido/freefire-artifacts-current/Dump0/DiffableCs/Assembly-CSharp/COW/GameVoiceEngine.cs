// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameVoiceEngine : MonoBehaviour, IFFVoiceObserver, IFFMagicVoiceMgrCallback // TypeDefIndex: 14301
{

	// Fields
	public const int SnowSlideCustomParamMask = 3;
	private const int LobbySocialVoiceModeCustomParamShift = 2;
	private const int LobbySocialVoiceModeCustomParamMask = 12;
	private int InitMagicVoiceFailCnt; // 0x20
	private uint RetryInitMagicVoiceDelayCall; // 0x24
	private bool m_AlreadySetMagicVoiceConfig; // 0x28
	private bool m_IsMagicVoicePreview; // 0x29
	private bool m_IsMagicVoiceIsIniting; // 0x2A
	private bool m_IsMagicVoiceInited; // 0x2B
	private static readonly int[] _VoicePermissions; // 0x0
	private static readonly int[] _MicPermissions; // 0x8
	private static string MagicVoiceValidDomain; // 0x10
	private static string MagicVoiceReportIP; // 0x18
	private ChannelState m_CurrentState; // 0x2C
	private bool m_EngineInited; // 0x30
	public bool IsEngineInitOk; // 0x31
	private bool m_IsTeamVoiceEnable; // 0x32
	private List<string> m_TempOnTimePlayIdList; // 0x38
	private EGameVoiceListenMode m_MicrophoneMode; // 0x40
	private EGameVoiceListenMode m_SpeakerMode; // 0x44
	private bool m_IsUGCVoiceDisabled; // 0x48
	public bool IsUploadingVoiceLog; // 0x49
	public int UploadingProgress; // 0x4C
	public FFVoiceErrorCode UploadingErrorCode; // 0x50
	private int m_LocalMicrophoneVolumeLevel; // 0x54
	private string m_LocalPlayerUserID; // 0x58
	private HashSet<string> m_PreMatchTeammates; // 0x60
	private HashSet<string> m_OtherTeammates; // 0x68
	private int m_RoomMemberCount; // 0x70
	private GameVoiceEngine.OnLeavedRoom onLeavedRoom; // 0x78
	private GameVoiceEngine.OnJoinedRoom onJoinedRoom; // 0x80
	private GameVoicePlaybackCapture m_VoicePlaybackCapture; // 0x88
	private static readonly int MAX_JOIN_RETRY_COUNT; // 0x20
	private static readonly int MAX_INIT_RETRY_COUNT; // 0x24
	private static readonly int MAX_RESUME_RETRY_COUNT; // 0x28
	public static bool NeedShowMicPermissionDenialWnd; // 0x2C
	private float m_VolumeBalanceFactor; // 0x90
	private Nullable<bool> m_VolumeBalanceIsOpenCache; // 0x94
	private uint m_GameVoiceVolume; // 0x98
	private static GameVoiceEngine _instance; // 0x30
	private List<Action> _actions; // 0xA0
	private int m_JoinRetryCount; // 0xA8
	private int m_InitRetryCount; // 0xAC
	private int m_ResumeRetryCount; // 0xB0
	private RoomInfo m_CurrentRoomInfo; // 0xB8
	private RoomInfo m_LastJoinRequest; // 0xC0
	private uint m_CurrentRetryJoinDelayID; // 0xC8
	private uint m_CurrentRetryResumeDelayID; // 0xCC
	private bool m_ChannelResumed; // 0xD0
	private GameVoiceEngine.EChannelPauseReason m_ChannelPauseReason; // 0xD4
	private Dictionary<string, bool> m_PlayerVadDict; // 0xD8
	private Dictionary<string, bool> m_PlayerMuteDict; // 0xE0
	private Dictionary<string, uint> m_PlayerVolumeDict; // 0xE8
	private HashSet<string> m_DistanceVolumeUsers; // 0xF0
	private Dictionary<string, bool> m_PlayerMutePassiveDict; // 0xF8
	private List<string> m_TempReapplyMuteList; // 0x100
	private HashSet<string> m_PlayerVadSet; // 0x108
	private Dictionary<string, float> m_PlayerVoiceOnTimeDict; // 0x110
	private float m_OwnVoiceOnTime; // 0x118
	private bool m_OwnVoiceIsOn; // 0x11C
	private Dictionary<string, uint> m_BRRestrictedPlayers; // 0x120
	private ulong m_LastBRRestrictedTipsTime; // 0x128
	private const ulong BR_RESTRICTED_TIPS_COOLDOWN = 5;
	private bool isVoiceStatusRegisted; // 0x130
	private List<AccountIDCPingInfo> PingIDCs; // 0x138
	private AccountIDCPingInfo BestIDCInfo; // 0x140
	private bool m_IsTeammateHighVoice; // 0x148
	private string m_TeammateHighVoiceUserID; // 0x150
	private bool m_IsSelfLowVoice; // 0x158
	public bool EnableBackgroundService; // 0x159
	private float PressStartTime; // 0x15C
	private uint LongPressOpenMicDelayCall; // 0x160
	private bool m_IsPressTalking; // 0x164
	private bool m_PendingPressOpen; // 0x165
	private EGameVoiceListenMode m_PendingPressMode; // 0x168
	private bool m_IsMicBtnHolding; // 0x16C

	// Properties
	public bool IsMagicVoicePreview { get; }
	public bool IsMagicVoiceInited { get; }
	public ChannelState CurrentState { get; }
	public bool IsTeamVoiceEnable { get; }
	public int LocalMicrophoneVolumeLevel { get; }
	public string LocalPlayerUserID { get; }
	private EGameVoiceListenMode MicroPhoneModeWithLogRecord { set; }
	private EGameVoiceListenMode SpeakerModeWithLogRecord { set; }
	public bool Inited { get; }
	private static float RETRY_DEALY_SECOUND { get; }
	public bool IsMicroPhoneMute { get; }
	public bool IsUGCVoiceDisabled { get; }
	public float VolumeBalanceFactor { get; set; }
	public bool VolumeBalanceIsOpen { get; }
	public bool VolumeBalanceOn { get; }
	public bool IsSpeakerMute { get; set; }
	public uint GameVoiceVolume { get; set; }
	public bool OwnVoiceOn { get; }
	public static GameVoiceEngine Instance { get; }
	public static bool HasInitedInstance { get; }
	public RoomInfo CurrentRoomInfo { get; }
	public RoomInfo LastJoinRequest { get; }
	public bool ChannelResumed { get; set; }
	public bool IsVoiceStatusRegisted { get; }

	// Methods

	// RVA: 0x77EAC70 Offset: 0x77EAC70 VA: 0x77EAC70
	public static byte PackLobbySocialVoiceModeCustomParam(byte customParam, EGameVoiceListenMode mode) { }

	// RVA: 0x77EACD4 Offset: 0x77EACD4 VA: 0x77EACD4
	public bool get_IsMagicVoicePreview() { }

	// RVA: 0x77EAD2C Offset: 0x77EAD2C VA: 0x77EAD2C
	public bool get_IsMagicVoiceInited() { }

	// RVA: 0x77EAD84 Offset: 0x77EAD84 VA: 0x77EAD84
	public ChannelState get_CurrentState() { }

	// RVA: 0x77EADE4 Offset: 0x77EADE4 VA: 0x77EADE4
	public bool get_IsTeamVoiceEnable() { }

	// RVA: 0x77EAE3C Offset: 0x77EAE3C VA: 0x77EAE3C
	public int get_LocalMicrophoneVolumeLevel() { }

	// RVA: 0x77EAE9C Offset: 0x77EAE9C VA: 0x77EAE9C
	public string get_LocalPlayerUserID() { }

	// RVA: 0x77EAF78 Offset: 0x77EAF78 VA: 0x77EAF78
	private void set_MicroPhoneModeWithLogRecord(EGameVoiceListenMode value) { }

	// RVA: 0x77EB47C Offset: 0x77EB47C VA: 0x77EB47C
	private void set_SpeakerModeWithLogRecord(EGameVoiceListenMode value) { }

	// RVA: 0x77EB588 Offset: 0x77EB588 VA: 0x77EB588
	private static void NotifyInstantSurveyLocalSpeakerMode(EGameVoiceListenMode value) { }

	// RVA: 0x77EB648 Offset: 0x77EB648 VA: 0x77EB648
	public bool get_Inited() { }

	// RVA: 0x77EB6A8 Offset: 0x77EB6A8 VA: 0x77EB6A8
	private static float get_RETRY_DEALY_SECOUND() { }

	// RVA: 0x77EB25C Offset: 0x77EB25C VA: 0x77EB25C
	public bool get_IsMicroPhoneMute() { }

	// RVA: 0x77EB754 Offset: 0x77EB754 VA: 0x77EB754
	public bool get_IsUGCVoiceDisabled() { }

	// RVA: 0x77EB7AC Offset: 0x77EB7AC VA: 0x77EB7AC
	public float get_VolumeBalanceFactor() { }

	// RVA: 0x77EB804 Offset: 0x77EB804 VA: 0x77EB804
	public void set_VolumeBalanceFactor(float value) { }

	// RVA: 0x77EB9AC Offset: 0x77EB9AC VA: 0x77EB9AC
	public bool get_VolumeBalanceIsOpen() { }

	// RVA: 0x77EBAE4 Offset: 0x77EBAE4 VA: 0x77EBAE4
	public static void MarkVolumeBalanceIsOpenDirty() { }

	// RVA: 0x77EBC14 Offset: 0x77EBC14 VA: 0x77EBC14
	public bool get_VolumeBalanceOn() { }

	// RVA: 0x77EB1CC Offset: 0x77EB1CC VA: 0x77EB1CC
	public static bool CanUseCommsVoice() { }

	// RVA: 0x77EBD78 Offset: 0x77EBD78 VA: 0x77EBD78
	private static bool CanUseUSCommsVoice() { }

	// RVA: 0x77EBE20 Offset: 0x77EBE20 VA: 0x77EBE20
	public void ToggleMicrophoneMute(bool mute, bool request = true, bool needTips = true, EGameVoiceListenMode target_mode = 2, bool needShowBRWarningNorice = true) { }

	// RVA: 0x77EC9CC Offset: 0x77EC9CC VA: 0x77EC9CC
	public bool get_IsSpeakerMute() { }

	// RVA: 0x77ECA9C Offset: 0x77ECA9C VA: 0x77ECA9C
	public void set_IsSpeakerMute(bool value) { }

	// RVA: 0x77ECB64 Offset: 0x77ECB64 VA: 0x77ECB64
	public void SetUGCVoiceDisabled(bool disabled) { }

	// RVA: 0x77ECF64 Offset: 0x77ECF64 VA: 0x77ECF64
	public void SetSpeakerModeAndRefresh(EGameVoiceListenMode newMode) { }

	// RVA: 0x77ED118 Offset: 0x77ED118 VA: 0x77ED118
	public bool SyncMicToSpeakerChannel(EGameVoiceListenMode channel) { }

	// RVA: 0x77ED300 Offset: 0x77ED300 VA: 0x77ED300
	public bool DriveSpeakerByMicChannel(EGameVoiceListenMode channel) { }

	// RVA: 0x77E95B4 Offset: 0x77E95B4 VA: 0x77E95B4
	public uint get_GameVoiceVolume() { }

	// RVA: 0x77ED36C Offset: 0x77ED36C VA: 0x77ED36C
	public void set_GameVoiceVolume(uint value) { }

	// RVA: 0x77EBD20 Offset: 0x77EBD20 VA: 0x77EBD20
	public bool get_OwnVoiceOn() { }

	// RVA: 0x77E7294 Offset: 0x77E7294 VA: 0x77E7294
	public static GameVoiceEngine get_Instance() { }

	// RVA: 0x77E711C Offset: 0x77E711C VA: 0x77E711C
	public static bool get_HasInitedInstance() { }

	// RVA: 0x77E9504 Offset: 0x77E9504 VA: 0x77E9504
	public RoomInfo get_CurrentRoomInfo() { }

	// RVA: 0x77ED538 Offset: 0x77ED538 VA: 0x77ED538
	public RoomInfo get_LastJoinRequest() { }

	// RVA: 0x77E955C Offset: 0x77E955C VA: 0x77E955C
	public bool get_ChannelResumed() { }

	// RVA: 0x77ED590 Offset: 0x77ED590 VA: 0x77ED590
	public void set_ChannelResumed(bool value) { }

	// RVA: 0x77ED5F0 Offset: 0x77ED5F0 VA: 0x77ED5F0
	public void InitEngine() { }

	[IDTag(1)]
	// RVA: 0x77EDC7C Offset: 0x77EDC7C VA: 0x77EDC7C
	public void JoinRoom(string roomID, string playerID, string tag = "", bool is_for_loading = false, RoomInfo.EVoiceJoinScene join_scene = 0, RoomInfo.ERoomType roomType = 0) { }

	// RVA: 0x77E8468 Offset: 0x77E8468 VA: 0x77E8468
	public bool IsInRoom() { }

	[IDTag(0)]
	// RVA: 0x77EE8D8 Offset: 0x77EE8D8 VA: 0x77EE8D8
	private void JoinRoom(RoomInfo joinRequest, bool isRetry = false) { }

	// RVA: 0x77EEB28 Offset: 0x77EEB28 VA: 0x77EEB28
	private void _JoinRoom(RoomInfo joinRequest, bool isRetry = false) { }

	// RVA: 0x77EF4B4 Offset: 0x77EF4B4 VA: 0x77EF4B4
	public bool get_IsVoiceStatusRegisted() { }

	// RVA: 0x77EF50C Offset: 0x77EF50C VA: 0x77EF50C
	public void RegisterVoiceStatus() { }

	// RVA: 0x77EF8AC Offset: 0x77EF8AC VA: 0x77EF8AC
	public void UnRegisterVoiceStatus() { }

	// RVA: 0x77EF75C Offset: 0x77EF75C VA: 0x77EF75C
	private void RegisterVodkaMicrophoneVolumeCallback() { }

	// RVA: 0x77EFAE8 Offset: 0x77EFAE8 VA: 0x77EFAE8
	private void ResetVodkaVoiceStatusRegistration() { }

	// RVA: 0x77EFB9C Offset: 0x77EFB9C VA: 0x77EFB9C
	private void OnVodkaMicrophoneVolume(AudioVolumeInfo info) { }

	// RVA: 0x77EE420 Offset: 0x77EE420 VA: 0x77EE420
	public void LeaveRoom(bool no_clear_lastJoin = false, string tag = "") { }

	// RVA: 0x77EFF20 Offset: 0x77EFF20 VA: 0x77EFF20
	private void JoinLastRequest() { }

	// RVA: 0x77EF0B4 Offset: 0x77EF0B4 VA: 0x77EF0B4
	private void RetryJoinRoomLater(string roomID) { }

	// RVA: 0x77ED954 Offset: 0x77ED954 VA: 0x77ED954
	private void RetryInitLater() { }

	// RVA: 0x77F0058 Offset: 0x77F0058 VA: 0x77F0058
	private void RetryResumeLater() { }

	[IDTag(1)]
	// RVA: 0x77F0388 Offset: 0x77F0388 VA: 0x77F0388
	private void OnEvent(string strParam) { }

	[IDTag(1)]
	// RVA: 0x77F2040 Offset: 0x77F2040 VA: 0x77F2040 Slot: 5
	public void OnMemberChange(string strParam) { }

	[IDTag(0)]
	// RVA: 0x77F2204 Offset: 0x77F2204 VA: 0x77F2204
	public void OnMemberChange(IEnumerable<GameVoiceEngine.Json_MemberInfo> memberInfoList) { }

	// RVA: 0x77F2D30 Offset: 0x77F2D30 VA: 0x77F2D30
	public void GetPingIDCs(ref List<AccountIDCPingInfo> target) { }

	// RVA: 0x77F3078 Offset: 0x77F3078 VA: 0x77F3078
	private void PingIDC(string idcs) { }

	// RVA: 0x77F33E4 Offset: 0x77F33E4 VA: 0x77F33E4
	private void PingIDC_CB(string result) { }

	// RVA: 0x77F39A0 Offset: 0x77F39A0 VA: 0x77F39A0
	public void SetBestIDCInfo(AccountIDCPingInfo info) { }

	// RVA: 0x77F3B90 Offset: 0x77F3B90 VA: 0x77F3B90
	public string GetBestIDC() { }

	// RVA: 0x77F3C28 Offset: 0x77F3C28 VA: 0x77F3C28
	private void OnVoiceStatusChange(string channelId, string userId, int volumeLevel) { }

	[IDTag(0)]
	// RVA: 0x77F04C0 Offset: 0x77F04C0 VA: 0x77F04C0 Slot: 4
	public void OnEvent(int event_id, int errorCode, string channelID, string param) { }

	// RVA: 0x77F61FC Offset: 0x77F61FC VA: 0x77F61FC
	private void OnTeammateHighVoice(string channelId, string userid, int volume) { }

	[IDTag(0)]
	// RVA: 0x77F6430 Offset: 0x77F6430 VA: 0x77F6430
	private void OnSelfLowVoice(string channelId, int volume) { }

	[IDTag(1)]
	// RVA: 0x77F66A8 Offset: 0x77F66A8 VA: 0x77F66A8
	private void OnSelfLowVoice(string channelId, float volume) { }

	// RVA: 0x77F3EA8 Offset: 0x77F3EA8 VA: 0x77F3EA8
	private void OnJoinOk(string channelID, string param) { }

	// RVA: 0x77F7BC8 Offset: 0x77F7BC8 VA: 0x77F7BC8
	private bool IsCustomRoomPrivilegeVoiceChannel(string channelID) { }

	// RVA: 0x77F4E78 Offset: 0x77F4E78 VA: 0x77F4E78
	private void ClearVoiceOnOffData() { }

	// RVA: 0x77EFD74 Offset: 0x77EFD74 VA: 0x77EFD74
	private void OwnVoiceOffCallBack() { }

	// RVA: 0x77F5258 Offset: 0x77F5258 VA: 0x77F5258
	private void OtherVoiceOffCallBack(string player_id) { }

	// RVA: 0x77F7F78 Offset: 0x77F7F78 VA: 0x77F7F78
	private void CacheMinorVoiceReportIfNeeded(string player_id) { }

	// RVA: 0x77F5314 Offset: 0x77F5314 VA: 0x77F5314
	private void DispatchUGCPlayerSpeakEventForLocal(bool isStart) { }

	// RVA: 0x77F26EC Offset: 0x77F26EC VA: 0x77F26EC
	public void SetPlayerVadFlag(string player_id, bool flag) { }

	// RVA: 0x77F81C8 Offset: 0x77F81C8 VA: 0x77F81C8
	public bool GetPlayerVadFlag(string player_id) { }

	// RVA: 0x77F8284 Offset: 0x77F8284 VA: 0x77F8284
	public bool GetPlayerVadSet(string player_id) { }

	// RVA: 0x77F8324 Offset: 0x77F8324 VA: 0x77F8324
	public void MuteTargetPlayer(string player_id, bool is_mute, bool needBRWarningTweenTipsNotice = false) { }

	// RVA: 0x77F8A38 Offset: 0x77F8A38 VA: 0x77F8A38
	public void MuteTargetPlayerPassive(string player_id, bool is_mute) { }

	// RVA: 0x77F8C1C Offset: 0x77F8C1C VA: 0x77F8C1C
	public bool GetPlayerMutePassives(string player_id) { }

	// RVA: 0x77F5498 Offset: 0x77F5498 VA: 0x77F5498
	public void SetPlayerMuteFlag(string player_id, bool is_mute, bool actionCall = false, bool needBRWarningTweenTipsNotice = false) { }

	// RVA: 0x77F8D20 Offset: 0x77F8D20 VA: 0x77F8D20
	public bool GetPlayerMuteFlag(string player_id) { }

	// RVA: 0x77F5764 Offset: 0x77F5764 VA: 0x77F5764
	public void ReportAudioAck(string param) { }

	// RVA: 0x77F8E3C Offset: 0x77F8E3C VA: 0x77F8E3C
	private void Update() { }

	// RVA: 0x77F997C Offset: 0x77F997C VA: 0x77F997C
	public List<string> GetPlayerExpectSomeIDs(HashSet<string> expectIds) { }

	// RVA: 0x77F96D0 Offset: 0x77F96D0 VA: 0x77F96D0
	private void UpdateUploadingLog() { }

	// RVA: 0x77F5190 Offset: 0x77F5190 VA: 0x77F5190
	private void OnChannelResumed() { }

	// RVA: 0x77F9D18 Offset: 0x77F9D18 VA: 0x77F9D18
	private void SetMicAndSpeakerMute() { }

	// RVA: 0x77EC778 Offset: 0x77EC778 VA: 0x77EC778
	private void CheckMicAndSpeakerState() { }

	// RVA: 0x77F9F20 Offset: 0x77F9F20 VA: 0x77F9F20
	public bool TryPauseChannel(bool isPause) { }

	// RVA: 0x77FA160 Offset: 0x77FA160 VA: 0x77FA160
	public uint GetUserVolume(string userId) { }

	// RVA: 0x77FA228 Offset: 0x77FA228 VA: 0x77FA228
	public void SetUserVolume(string userId, uint volume) { }

	// RVA: 0x77FA330 Offset: 0x77FA330 VA: 0x77FA330
	public void SetUserVolumeByDistance(string userId, uint volume) { }

	// RVA: 0x77FA438 Offset: 0x77FA438 VA: 0x77FA438
	public void OnLeaveGroup(bool isByDisconnected = false) { }

	// RVA: 0x77FA550 Offset: 0x77FA550 VA: 0x77FA550
	public void OnUpdateGroup(GroupInfo group) { }

	// RVA: 0x77FA834 Offset: 0x77FA834 VA: 0x77FA834
	private void OnApplicationPause(bool pause) { }

	// RVA: 0x77FA9D4 Offset: 0x77FA9D4 VA: 0x77FA9D4
	public void DestroyGameVoiceEngine() { }

	// RVA: 0x77FAAD8 Offset: 0x77FAAD8 VA: 0x77FAAD8
	private void OnDestroy() { }

	// RVA: 0x77F7708 Offset: 0x77F7708 VA: 0x77F7708
	private void AttachVoiceListenerCompanion() { }

	// RVA: 0x77F4D78 Offset: 0x77F4D78 VA: 0x77F4D78
	private void RemoveVoiceListenerCompanion() { }

	// RVA: 0x77FAB30 Offset: 0x77FAB30 VA: 0x77FAB30
	private void OnApplicationQuit() { }

	// RVA: 0x77FAC5C Offset: 0x77FAC5C VA: 0x77FAC5C
	public EGameVoiceListenMode GetCurrentMicrophoneMode() { }

	// RVA: 0x77FAD08 Offset: 0x77FAD08 VA: 0x77FAD08
	public EGameVoiceListenMode GetCurrentSpeakerMode() { }

	// RVA: 0x77FADB4 Offset: 0x77FADB4 VA: 0x77FADB4
	public void SetMicrophoneSpeakerListenMode(EGameVoiceListenMode microphoneMode, EGameVoiceListenMode speakerMode) { }

	// RVA: 0x77FAE7C Offset: 0x77FAE7C VA: 0x77FAE7C
	public bool SetCurrentMicrophoneMode(EGameVoiceListenMode newMode, bool force = false) { }

	// RVA: 0x77ECFE8 Offset: 0x77ECFE8 VA: 0x77ECFE8
	public bool SetCurrentSpeakerListenMode(EGameVoiceListenMode newMode, bool isNeedCallSDKMute = false, bool needBRWarningTweenTipsNotice = false) { }

	// RVA: 0x77FAFCC Offset: 0x77FAFCC VA: 0x77FAFCC
	public void RefreshByMicrophoneListenMode(bool needCheckVoiceRestrictionTips = true) { }

	// RVA: 0x77FBE18 Offset: 0x77FBE18 VA: 0x77FBE18
	public void RefreshPressedMicStateOnJoinMatch() { }

	// RVA: 0x77FB3B4 Offset: 0x77FB3B4 VA: 0x77FB3B4
	private void RefreshBySpeakerListenMode(bool isNeedCallSDKMute = false, bool needBRWarningTweenTipsNotice = false) { }

	// RVA: 0x77FBEF4 Offset: 0x77FBEF4 VA: 0x77FBEF4
	public void OnMatchEnd() { }

	// RVA: 0x77FC12C Offset: 0x77FC12C VA: 0x77FC12C
	public void OnGroupEnd(bool isByDisconnected = false) { }

	// RVA: 0x77FC5FC Offset: 0x77FC5FC VA: 0x77FC5FC
	public void OnAddMatchTeammate(ulong playerId) { }

	// RVA: 0x77FC8CC Offset: 0x77FC8CC VA: 0x77FC8CC
	public void OnAddGroupTeammate(ulong playerId) { }

	// RVA: 0x77FCB80 Offset: 0x77FCB80 VA: 0x77FCB80
	public void UpdateGroupTeammate(List<GroupMemberInfo> members) { }

	// RVA: 0x77FD264 Offset: 0x77FD264 VA: 0x77FD264
	public bool IsPreMatchTeammate(string playerId) { }

	// RVA: 0x77FD3FC Offset: 0x77FD3FC VA: 0x77FD3FC
	public int PreMatchTeammateCount() { }

	// RVA: 0x77FD47C Offset: 0x77FD47C VA: 0x77FD47C
	public bool IsFullPreMatchTeam() { }

	// RVA: 0x77FD528 Offset: 0x77FD528 VA: 0x77FD528
	public bool IsShowSingleMode() { }

	// RVA: 0x77FD5D0 Offset: 0x77FD5D0 VA: 0x77FD5D0
	public int SetRoomPrivilegeVoiceReciver(List<string> reciverIDs) { }

	// RVA: 0x77F71D0 Offset: 0x77F71D0 VA: 0x77F71D0
	public int SetReciver(bool isAll) { }

	// RVA: 0x77FD730 Offset: 0x77FD730 VA: 0x77FD730
	public void UpdateAreaReciver(string req) { }

	// RVA: 0x77FD810 Offset: 0x77FD810 VA: 0x77FD810
	public List<string> GetCurMutePlayer() { }

	// RVA: 0x77FDAE4 Offset: 0x77FDAE4 VA: 0x77FDAE4
	public void SetCurMutePlayer(List<string> list) { }

	// RVA: 0x77FDCA4 Offset: 0x77FDCA4 VA: 0x77FDCA4
	public void ClearMutePlayers() { }

	// RVA: 0x77F691C Offset: 0x77F691C VA: 0x77F691C
	private void ReapplyPlayerMuteStateOnJoin() { }

	// RVA: 0x77F6E50 Offset: 0x77F6E50 VA: 0x77F6E50
	private void ReapplyPlayerVolumeOnJoin() { }

	// RVA: 0x77F2BF8 Offset: 0x77F2BF8 VA: 0x77F2BF8
	private void ReapplyUserVolume(string userId) { }

	// RVA: 0x77FDD3C Offset: 0x77FDD3C VA: 0x77FDD3C
	public int GetRoomMemberCount() { }

	// RVA: 0x77FDD94 Offset: 0x77FDD94 VA: 0x77FDD94
	public void RecordMicVoiceTime() { }

	// RVA: 0x77FDE44 Offset: 0x77FDE44 VA: 0x77FDE44
	public bool TryAdaptMicToSpeaker() { }

	// RVA: 0x77FE008 Offset: 0x77FE008 VA: 0x77FE008
	public bool TryAdaptSpeakerToMic() { }

	// RVA: 0x77FE1D0 Offset: 0x77FE1D0 VA: 0x77FE1D0
	public void ShowMicPermissionDenialTip(bool needInGameTips = true) { }

	// RVA: 0x77FE3A8 Offset: 0x77FE3A8 VA: 0x77FE3A8
	public void StartUploadVoiceLog() { }

	// RVA: 0x77FE7D4 Offset: 0x77FE7D4 VA: 0x77FE7D4
	public void UploadLogCB(int progress, FFVoiceErrorCode errCode, string desc) { }

	// RVA: 0x77FE850 Offset: 0x77FE850 VA: 0x77FE850
	public void AbortUploadVoiceLog() { }

	// RVA: 0x77FE90C Offset: 0x77FE90C VA: 0x77FE90C Slot: 6
	public bool GetEnableGameVoiceEngineCallbackMessageV2() { }

	// RVA: 0x77F7E74 Offset: 0x77F7E74 VA: 0x77F7E74
	private void SetCurrentMagicVoiceInfo() { }

	// RVA: 0x77FEBBC Offset: 0x77FEBBC VA: 0x77FEBBC
	public void OnMagicVoiceEvent(FFMagicVoiceEvent evt, FFMagicVoiceErrorCode errorCode, string param) { }

	// RVA: 0x77FEE70 Offset: 0x77FEE70 VA: 0x77FEE70
	public int GetCurrentMagicEffectId() { }

	// RVA: 0x77EB32C Offset: 0x77EB32C VA: 0x77EB32C
	public void TryInitMagicVoice() { }

	// RVA: 0x77FEF10 Offset: 0x77FEF10 VA: 0x77FEF10
	private void InitMagicVoice() { }

	// RVA: 0x77FE9C0 Offset: 0x77FE9C0 VA: 0x77FE9C0
	private int SetMagicVoiceInfo(int effectId) { }

	// RVA: 0x77F7C68 Offset: 0x77F7C68 VA: 0x77F7C68
	private int SetMagicVoiceEnable(bool enabled, bool needTip = false) { }

	// RVA: 0x77FEF64 Offset: 0x77FEF64 VA: 0x77FEF64
	public int GetMagicVoiceEffectInfoList(List<FFMagicVoiceEffectInfo> effectList) { }

	// RVA: 0x77FF024 Offset: 0x77FF024 VA: 0x77FF024
	private int StartPreviewMagicVoiceEffect() { }

	// RVA: 0x77EEFA4 Offset: 0x77EEFA4 VA: 0x77EEFA4
	public int StopPreviewMagicVoiceEffect() { }

	// RVA: 0x77FF0C4 Offset: 0x77FF0C4 VA: 0x77FF0C4
	public void TryPreviewMagicVoice(Action<EMagicVoicePreviewResult> callback) { }

	// RVA: 0x77FF48C Offset: 0x77FF48C VA: 0x77FF48C
	private void _TryPreviewMagicVoice(Action<EMagicVoicePreviewResult> callback) { }

	// RVA: 0x77FF5C4 Offset: 0x77FF5C4 VA: 0x77FF5C4
	private void PreviewMagicVoiceInteral() { }

	// RVA: 0x77FF694 Offset: 0x77FF694 VA: 0x77FF694
	public bool GetUserIsEnableMagicVoice(ulong aid) { }

	// RVA: 0x77FF748 Offset: 0x77FF748 VA: 0x77FF748
	public void SetIsSpeakingSprite(UISprite sprite, ulong aid) { }

	// RVA: 0x77FF8A8 Offset: 0x77FF8A8 VA: 0x77FF8A8
	public static void SetMagicVoiceIP(string magicVoiceValidDomain, string magicVoiceReportIP) { }

	// RVA: 0x77FF96C Offset: 0x77FF96C VA: 0x77FF96C Slot: 7
	public void onEvent(FFMagicVoiceEvent evt, FFMagicVoiceErrorCode errorCode, string param) { }

	// RVA: 0x77FF9F4 Offset: 0x77FF9F4 VA: 0x77FF9F4 Slot: 8
	public void onGetVipInfo(FFMagicVoiceErrorCode errorCode, FFMagicVoiceVipInfo vipInfo) { }

	// RVA: 0x77FD1E4 Offset: 0x77FD1E4 VA: 0x77FD1E4
	public bool IsInitedAndInRoom() { }

	// RVA: 0x77FFB98 Offset: 0x77FFB98 VA: 0x77FFB98
	public void OnMagicVoiceSettingChange() { }

	// RVA: 0x77F3CC4 Offset: 0x77F3CC4 VA: 0x77F3CC4
	public void SetAllowHapticsDuringRecording(bool enabled) { }

	// RVA: 0x77FFBF8 Offset: 0x77FFBF8 VA: 0x77FFBF8
	public void TryJoinLobbyPreMatchRoom() { }

	// RVA: 0x77ECE20 Offset: 0x77ECE20 VA: 0x77ECE20
	public void ClearPendingPressState() { }

	// RVA: 0x7800184 Offset: 0x7800184 VA: 0x7800184
	public void OnMicBtnPressed(GameObject go, bool pressed) { }

	// RVA: 0x780082C Offset: 0x780082C VA: 0x780082C
	public void OnPressedVoiceSettingChange() { }

	// RVA: 0x77F85F0 Offset: 0x77F85F0 VA: 0x77F85F0
	public bool IsBRRestrictedPlayer(string playerId) { }

	// RVA: 0x7800B74 Offset: 0x7800B74 VA: 0x7800B74
	public ChatRestrictionReason GetBRRestrictionReason(string playerId) { }

	// RVA: 0x77F8690 Offset: 0x77F8690 VA: 0x77F8690
	private string GetBRVoiceRestrictionTips(string playerId) { }

	// RVA: 0x7800C38 Offset: 0x7800C38 VA: 0x7800C38
	public bool IsPlayerInVoiceChannel(string playerId) { }

	// RVA: 0x77F73AC Offset: 0x77F73AC VA: 0x77F73AC
	public void ApplyAntiAddictionVoiceRestrictionsOnJoin() { }

	// RVA: 0x7801358 Offset: 0x7801358 VA: 0x7801358
	public void RefreshAntiAddictionVoiceRestrictions() { }

	// RVA: 0x77F29AC Offset: 0x77F29AC VA: 0x77F29AC
	public void ApplyAntiAddictionVoiceRestrictionsForJoiningPlayer(string joiningPlayerId) { }

	// RVA: 0x7800F80 Offset: 0x7800F80 VA: 0x7800F80
	private void CheckAndApplyBRVoiceRestriction(string targetPlayerId, UIModelAntiAddiction antiAddictionModel) { }

	// RVA: 0x78013B0 Offset: 0x78013B0 VA: 0x78013B0
	private bool GetPlayerBRAuthInfoFromCache(ulong targetAccountId, out AntiAddictionAgeAuthInfo authInfo, out GuardianVoiceChatSetting voiceSetting) { }

	// RVA: 0x7800CD8 Offset: 0x7800CD8 VA: 0x7800CD8
	private List<string> GetAllPlayersInVoiceChannel() { }

	// RVA: 0x77F50D0 Offset: 0x77F50D0 VA: 0x77F50D0
	public void ClearBRVoiceRestrictions() { }

	// RVA: 0x77F290C Offset: 0x77F290C VA: 0x77F290C
	public void RemoveBRVoiceRestriction(string playerId) { }

	// RVA: 0x78014DC Offset: 0x78014DC VA: 0x78014DC
	public void AddBRVoiceRestriction(string playerId, ChatRestrictionReason reason) { }

	// RVA: 0x77EC418 Offset: 0x77EC418 VA: 0x77EC418
	private void CheckAndShowBRVoiceRestrictionTips() { }

	// RVA: 0x77F87C8 Offset: 0x77F87C8 VA: 0x77F87C8
	private void ShowVoiceRestrictionTips(string tips) { }

	// RVA: 0x78015C8 Offset: 0x78015C8 VA: 0x78015C8
	public void .ctor() { }

	// RVA: 0x78019DC Offset: 0x78019DC VA: 0x78019DC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x7801ADC Offset: 0x7801ADC VA: 0x7801ADC
	private void <RetryJoinRoomLater>b__147_0() { }

	[CompilerGenerated]
	// RVA: 0x7801B68 Offset: 0x7801B68 VA: 0x7801B68
	private void <RetryInitLater>b__148_0() { }

	[CompilerGenerated]
	// RVA: 0x7801BE8 Offset: 0x7801BE8 VA: 0x7801BE8
	private void <RetryResumeLater>b__149_0() { }

	[CompilerGenerated]
	// RVA: 0x7801CC4 Offset: 0x7801CC4 VA: 0x7801CC4
	private void <OnMicBtnPressed>b__269_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EChannelPauseReason // TypeDefIndex: 14282
{

	// Fields
	public int value__; // 0x0
	public const GameVoiceEngine.EChannelPauseReason eNone = 0;
	public const GameVoiceEngine.EChannelPauseReason eAppPause = 1;
	public const GameVoiceEngine.EChannelPauseReason eMute = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class OnLeavedRoom : MulticastDelegate // TypeDefIndex: 14283
{

	// Methods

	// RVA: 0x1593AA4 Offset: 0x1593AA4 VA: 0x1593AA4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1593B44 Offset: 0x1593B44 VA: 0x1593B44 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1593B58 Offset: 0x1593B58 VA: 0x1593B58 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1593BB0 Offset: 0x1593BB0 VA: 0x1593BB0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class OnJoinedRoom : MulticastDelegate // TypeDefIndex: 14284
{

	// Methods

	// RVA: 0x1593C14 Offset: 0x1593C14 VA: 0x1593C14
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1593CB4 Offset: 0x1593CB4 VA: 0x1593CB4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1593CC8 Offset: 0x1593CC8 VA: 0x1593CC8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1593D20 Offset: 0x1593D20 VA: 0x1593D20 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Json_MemberChangeInfo // TypeDefIndex: 14285
{

	// Fields
	public string channelid; // 0x10
	public GameVoiceEngine.Json_MemberInfo[] memchange; // 0x18
	public int type; // 0x20

	// Methods

	// RVA: 0x1593D2C Offset: 0x1593D2C VA: 0x1593D2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Json_MemberInfo // TypeDefIndex: 14286
{

	// Fields
	public bool isJoin; // 0x10
	public string userid; // 0x18

	// Methods

	// RVA: 0x1593D98 Offset: 0x1593D98 VA: 0x1593D98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Json_ReportAudio // TypeDefIndex: 14287
{

	// Fields
	public string report_id; // 0x10
	public string user_id; // 0x18
	public string report_user_id; // 0x20
	public string room_id; // 0x28
	public uint mask_time; // 0x30
	public int mask_timestamp; // 0x34
	public int report_timestamp; // 0x38
	public string business_param; // 0x40
	public string custom_data; // 0x48

	// Methods

	// RVA: 0x1593E04 Offset: 0x1593E04 VA: 0x1593E04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Json_Business_Param // TypeDefIndex: 14288
{

	// Fields
	public int behavior_ruleid; // 0x10

	// Methods

	// RVA: 0x1593EB8 Offset: 0x1593EB8 VA: 0x1593EB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Json_Custom_Data // TypeDefIndex: 14289
{

	// Fields
	public string match_id; // 0x10
	public string match_create_time; // 0x18

	// Methods

	// RVA: 0x1593EC0 Offset: 0x1593EC0 VA: 0x1593EC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Json_Mute_Data // TypeDefIndex: 14290
{

	// Fields
	public uint mask_timestamp; // 0x10

	// Methods

	// RVA: 0x1593F44 Offset: 0x1593F44 VA: 0x1593F44
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFVoicePingInfos // TypeDefIndex: 14291
{

	// Fields
	public List<GameVoiceEngine.FFVoicePingInfo> result; // 0x10

	// Methods

	// RVA: 0x1593F4C Offset: 0x1593F4C VA: 0x1593F4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFVoicePingInfo // TypeDefIndex: 14292
{

	// Fields
	public string area; // 0x10
	public int avgRtt; // 0x18
	public float lossPer; // 0x1C

	// Methods

	// RVA: 0x1593FD8 Offset: 0x1593FD8 VA: 0x1593FD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14293
{

	// Fields
	public static readonly GameVoiceEngine.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__185_0; // 0x8

	// Methods

	// RVA: 0x159403C Offset: 0x159403C VA: 0x159403C
	private static void .cctor() { }

	// RVA: 0x15940A0 Offset: 0x15940A0 VA: 0x15940A0
	public void .ctor() { }

	// RVA: 0x15940A8 Offset: 0x15940A8 VA: 0x15940A8
	internal void <ReportAudioAck>b__185_0(HttpErrorCode errCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass135_0 // TypeDefIndex: 14294
{

	// Fields
	public GameVoiceEngine <>4__this; // 0x10
	public RoomInfo joinRequest; // 0x18
	public bool isRetry; // 0x20
	public PermissionUtility.OnPermissionsResult <>9__1; // 0x28

	// Methods

	// RVA: 0x15940AC Offset: 0x15940AC VA: 0x15940AC
	public void .ctor() { }

	// RVA: 0x15940B4 Offset: 0x15940B4 VA: 0x15940B4
	internal void <JoinRoom>b__0(bool result) { }

	// RVA: 0x15941F8 Offset: 0x15941F8 VA: 0x15941F8
	internal void <JoinRoom>b__1(Dictionary<int, bool> results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass151_0 // TypeDefIndex: 14295
{

	// Fields
	public string strParam; // 0x10
	public GameVoiceEngine <>4__this; // 0x18

	// Methods

	// RVA: 0x1594304 Offset: 0x1594304 VA: 0x1594304
	public void .ctor() { }

	// RVA: 0x159430C Offset: 0x159430C VA: 0x159430C
	internal void <OnMemberChange>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass170_0 // TypeDefIndex: 14296
{

	// Fields
	public GameVoiceEngine <>4__this; // 0x10
	public string channelID; // 0x18

	// Methods

	// RVA: 0x15943D4 Offset: 0x15943D4 VA: 0x15943D4
	public void .ctor() { }

	// RVA: 0x15943DC Offset: 0x15943DC VA: 0x15943DC
	internal void <OnJoinOk>b__0(AudioVolumeInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 14297
{

	// Fields
	public FFMagicVoiceEvent evt; // 0x10
	public FFMagicVoiceErrorCode errorCode; // 0x14
	public string param; // 0x18
	public GameVoiceEngine <>4__this; // 0x20
	public Action <>9__3; // 0x28

	// Methods

	// RVA: 0x159440C Offset: 0x159440C VA: 0x159440C
	public void .ctor() { }

	// RVA: 0x1594414 Offset: 0x1594414 VA: 0x1594414
	internal void <OnMagicVoiceEvent>b__0() { }

	// RVA: 0x159468C Offset: 0x159468C VA: 0x159468C
	internal void <OnMagicVoiceEvent>b__1() { }

	// RVA: 0x1594AD8 Offset: 0x1594AD8 VA: 0x1594AD8
	internal void <OnMagicVoiceEvent>b__3() { }

	// RVA: 0x1594AF4 Offset: 0x1594AF4 VA: 0x1594AF4
	internal void <OnMagicVoiceEvent>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 14298
{

	// Fields
	public GameVoiceEngine <>4__this; // 0x10
	public Action<EMagicVoicePreviewResult> callback; // 0x18
	public PermissionUtility.OnPermissionsResult <>9__1; // 0x20

	// Methods

	// RVA: 0x1594CF0 Offset: 0x1594CF0 VA: 0x1594CF0
	public void .ctor() { }

	// RVA: 0x1594CF8 Offset: 0x1594CF8 VA: 0x1594CF8
	internal void <TryPreviewMagicVoice>b__0(bool result) { }

	// RVA: 0x1594E38 Offset: 0x1594E38 VA: 0x1594E38
	internal void <TryPreviewMagicVoice>b__1(Dictionary<int, bool> results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass257_0 // TypeDefIndex: 14299
{

	// Fields
	public FFMagicVoiceErrorCode errorCode; // 0x10
	public FFMagicVoiceVipInfo vipInfo; // 0x14

	// Methods

	// RVA: 0x1595048 Offset: 0x1595048 VA: 0x1595048
	public void .ctor() { }

	// RVA: 0x1595050 Offset: 0x1595050 VA: 0x1595050
	internal void <onGetVipInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 14300
{

	// Fields
	public GameVoiceEngine <>4__this; // 0x10
	public bool backEndMute; // 0x18
	public EGameVoiceListenMode target_mode; // 0x1C

	// Methods

	// RVA: 0x15951CC Offset: 0x15951CC VA: 0x15951CC
	public void .ctor() { }

	// RVA: 0x15951D4 Offset: 0x15951D4 VA: 0x15951D4
	internal void <ToggleMicrophoneMute>b__0(Dictionary<int, bool> results) { }

	// RVA: 0x1595594 Offset: 0x1595594 VA: 0x1595594
	internal void <ToggleMicrophoneMute>b__1(bool hasMicPermissions) { }
}

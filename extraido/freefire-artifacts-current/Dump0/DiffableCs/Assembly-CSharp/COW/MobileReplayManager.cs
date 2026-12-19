// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class MobileReplayManager : SingletonModule<MobileReplayManager> // TypeDefIndex: 13754
{

	// Fields
	private List<MobileReplayManager.MessageConversionConfig> m_MessageConversionConfigs; // 0x18
	private MemoryStream m_MemoryStream; // 0x20
	private FastBinaryWriter m_BinaryWriter; // 0x28
	private bool m_SkipUsingOptimized1PForSpecialTime; // 0x30
	public const string REPLAY_SAVE_RESULT = "ResultSaveBtn";
	public const string REPLAY_EVENT_ICON = "EventIconBtn";
	public const string REPLAY_PLAY = "PlayBtn";
	public const string REPLAY_PAUSE = "PauseBtn";
	public const string REPLAY_RESET = "ResetBtn";
	public const string REPLAY_JUMP = "JumpBtn";
	public const string REPLAY_HIGHLIGHT = "HighlightBtn";
	public const string REPLAY_NORMAL = "NormalReplayBtn";
	public const string REPLAY_OVERLOOK = "OverlookBtn";
	public const string REPLAY_FOLLOW = "FollowLockBtn";
	public const string REPLAY_FILTER = "AchievementFilter";
	private static readonly string DATA_PATH; // 0x0
	private const string REPLAY_DIRECTORY_NAME = "MReplays";
	private const int MS_TO_TICK = 10000;
	private const float S_TO_MS = 1000;
	private const int JMUP_GAP_TIME_MS = 1000;
	private BinaryWriter m_ReplayBinaryWriter; // 0x38
	private ReplayData m_ReplayData; // 0x40
	private List<ReplayData> m_ReplayDataList; // 0x48
	public List<ReplayData> m_RecycleReplayDataList; // 0x50
	private MobileReplayInfo m_CurReplayInfo; // 0x58
	private long m_GameTotalTimeMS; // 0x60
	private EReplayState m_CurState; // 0x68
	[CompilerGenerated]
	private EnterReplayMode <CurEnterReplayMode>k__BackingField; // 0x6C
	private long m_StartTimeMS; // 0x70
	private string m_MatchInfo; // 0x78
	private Action m_ReplayJumpCallBack; // 0x80
	private long m_ReplayTimeMS; // 0x88
	private bool m_Started; // 0x90
	private bool m_MatchEnded; // 0x91
	private bool m_TriggerCheckSkipRejoinPackets; // 0x92
	private bool m_TriggerCalSkipRealWorldTime; // 0x93
	private bool m_DisableRecordPackets; // 0x94
	private MobileReplayEndMode m_ReplayEndMode; // 0x98
	private Queue<ReplayData> m_ReplayDataQueue; // 0xA8
	private List<MobileReplayInfo> m_ReplayInfos; // 0xB0
	private List<EventLogger.HightlightEventPlayInfoData> m_highlightEventPlayInfos; // 0xB8
	private bool m_IsHighlight; // 0xC0
	private bool m_IsingleHighlight; // 0xC1
	private bool m_IsRestartSingleHighlight; // 0xC2
	private bool m_NeedStartSkip; // 0xC3
	private bool m_HasSendAnimEvent; // 0xC4
	private const float DELAY_HIGHLIGHT_START = 1.5;
	private EHighLightPlayType m_HighLightPlayType; // 0xC8
	private Dictionary<uint, uint> m_HighLightPlayTypePlayCnt; // 0xD0
	private Dictionary<uint, uint> m_HighLightPlayTypecompleteCnt; // 0xD8
	public EventLogger.EventTypeReplayPlayInfo PlayInfoLog; // 0xE0
	public HashSet<uint> PlayHighlights; // 0xE8
	public string EXIT_AUTO_SAVE_RECORD; // 0xF0
	private string KEY_FIRSTSHOW_SINGLEHIGHLIGHT; // 0xF8
	public ReplaySaveMatchData replaySaveMatchData; // 0x100
	private CSVAsyncDataMap<uint, HighlightEventPriorityData> m_HighlightEventPriorityDatas; // 0x108
	private AlbumPhotoInfo m_MultiKillHighlightPhoto; // 0x110
	private AlbumPhotoInfo m_HeadShotHighlightPhoto; // 0x118
	private RenderTexture m_MultiKillHighlightRT; // 0x120
	private RenderTexture m_HeadShotHighlightRT; // 0x128
	private uint m_HeadShotHighlightCount; // 0x130
	private Dictionary<uint, Dictionary<uint, AlbumPhotoInfo>> m_RoundHighlightPhotos; // 0x138
	private Dictionary<uint, Dictionary<uint, RenderTexture>> m_RoundHighlightRTs; // 0x140
	public bool IsDuringSavingHighlightPhotos; // 0x148
	private int m_SavingHighlightPhotosCount; // 0x14C
	private bool m_IsFinalHighlightSaving; // 0x150
	private GameObject m_HighlightPhotoCamera; // 0x158
	private Camera m_HudCameraElitePassAdded; // 0x160
	private Queue<MobileReplayManager.PhotoRequest> m_PendingPhotoRequests; // 0x168
	private bool m_IsTakingPhoto; // 0x170
	private Camera[] m_HighlightPhotoRenderCameras; // 0x178
	[CompilerGenerated]
	private bool <IsMenoryRecord>k__BackingField; // 0x180
	private bool[] mCurCancelHighLightEvent; // 0x188
	private bool m_HasMatchEnd; // 0x190
	private GameObject m_GameStartup; // 0x198
	private MobileReplayAgain m_Script; // 0x1A0
	private int m_ReplayCount; // 0x1A8
	private const int FRAME_RATE_MS = 33;
	private bool m_HaveKillCamTriggered; // 0x1AC
	private List<string> m_PreLoadCDNUrlList; // 0x1B0
	private bool m_ReplayPaused; // 0x1B8
	private int m_CurSpeed; // 0x1BC
	private bool m_IsJumping; // 0x1C0
	private long m_DestTimeMS; // 0x1C8
	private Dictionary<int, float> m_LevelSpeedDic; // 0x1D0
	private int m_HighlightEventIndex; // 0x1D8
	private long m_LastHighlightTimeMS; // 0x1E0
	private bool m_HasSaved; // 0x1E8
	private bool m_HasEventLogSend; // 0x1E9
	private List<uint> m_SmokeGrenadeVFXUniqueIDList; // 0x1F0
	private static readonly List<Type> m_HighlightShowUIControllerTypes; // 0x8
	private Dictionary<string, GameObject> m_CachedHideableControllers; // 0x1F8
	private Dictionary<string, bool> m_ControllerLayerChanged; // 0x200
	private Dictionary<string, bool> m_DynamicallyAddedPanels; // 0x208
	private static readonly List<Type> m_PanelDepthOrder; // 0x10
	private const string KEY_HIGHLIGHT_UNREAD_TRIGGERED = "HIGHLIGHT_UNREAD_TRIGGERED_{0}";
	private const string KEY_HIGHLIGHT_UNREAD_DISMISSED = "HIGHLIGHT_UNREAD_DISMISSED_{0}";
	private const int HIGHLIGHT_DAILY_RESET_HOUR = 4;
	private bool m_HighlightUnreadTriggered; // 0x210
	private bool m_HighlightUnreadDismissed; // 0x211
	private ulong m_PendingSelectReplayMatchID; // 0x218
	private const int MAX_HIGHLIGHT_ASSIST_COUNT = 10;
	private const int HIGHLIGHT_ASSIST_REPEAT_COUNT_FOR_TEST = 3;
	private const string PACKET_FRAME_INDEX_SUFFIX = "_rep_pkt_frame.json";
	private const string REPLAY_METADATA_JSON_SUFFIX = "_rep.json";
	private int m_LastRecordedPingValue; // 0x220
	private Queue<MobileReplayPingSample> m_ReplayPingQueue; // 0x228
	private int m_CurrentReplayPingValue; // 0x230
	private bool m_ReplayHasPingData; // 0x234
	private Dictionary<int, ABCHLAEHAJN> mdicMobileReplaySpeeds; // 0x238
	private int replaySpeedKey; // 0x240
	private float mfReplaySpeed; // 0x244

	// Properties
	public EnterReplayMode CurEnterReplayMode { get; set; }
	public bool IsMenoryRecord { get; set; }
	public bool IsJumping { get; }
	public ulong PendingSelectReplayMatchID { get; set; }

	// Methods

	// RVA: 0x66E6538 Offset: 0x66E6538 VA: 0x66E6538
	private void InitializeMessageConversions() { }

	// RVA: 0x66E6908 Offset: 0x66E6908 VA: 0x66E6908
	private void RegisterMessageConversion(uint sourceID, uint targetID, Type sourceType, Type targetType, MobileReplayManager.MessageConversionDelegate conversionFunc) { }

	// RVA: 0x66E6A8C Offset: 0x66E6A8C VA: 0x66E6A8C
	private MobileReplayManager.MessageConversionConfig FindConversionConfig(uint messageID, UDPClientMessageBase msg) { }

	// RVA: 0x66E6CBC Offset: 0x66E6CBC VA: 0x66E6CBC
	private void ConvertPlayerStateRequestToResponse(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg) { }

	// RVA: 0x66E70E4 Offset: 0x66E70E4 VA: 0x66E70E4
	private void ConvertStartFireRequestToResponse(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg) { }

	// RVA: 0x66E7214 Offset: 0x66E7214 VA: 0x66E7214
	private void ConvertStopFireRequestToResponse(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg) { }

	// RVA: 0x66E7348 Offset: 0x66E7348 VA: 0x66E7348
	private void ConvertStartSniperRequestToResponse(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg) { }

	// RVA: 0x66E746C Offset: 0x66E746C VA: 0x66E746C
	private void ConvertStopSniperRequestToResponse(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg) { }

	// RVA: 0x66E74DC Offset: 0x66E74DC VA: 0x66E74DC
	private void EnsureResources() { }

	// RVA: 0x66E75E0 Offset: 0x66E75E0 VA: 0x66E75E0
	public void ConvertClientMsgToGsMsg(uint messageID, UDPClientMessageBase msg, byte sendOption) { }

	// RVA: 0x66E787C Offset: 0x66E787C VA: 0x66E787C
	private UDPMsgPacket ConvertResponseToUDPPacket(UDPClientMessageBase response, uint messageID, byte sendOption) { }

	// RVA: 0x66E77E0 Offset: 0x66E77E0 VA: 0x66E77E0
	private bool NeedConvert(uint message) { }

	// RVA: 0x66E7EE8 Offset: 0x66E7EE8 VA: 0x66E7EE8
	public bool ReplayUsingOptimized1P() { }

	// RVA: 0x66E8074 Offset: 0x66E8074 VA: 0x66E8074
	public void SetSkipUsingOptimized1PForSpecialTime(bool value) { }

	// RVA: 0x66E80D4 Offset: 0x66E80D4 VA: 0x66E80D4
	public static string GetReplayDirectoryPath() { }

	[CompilerGenerated]
	// RVA: 0x66E81B4 Offset: 0x66E81B4 VA: 0x66E81B4
	public EnterReplayMode get_CurEnterReplayMode() { }

	[CompilerGenerated]
	// RVA: 0x66E81BC Offset: 0x66E81BC VA: 0x66E81BC
	private void set_CurEnterReplayMode(EnterReplayMode value) { }

	// RVA: 0x66E81C4 Offset: 0x66E81C4 VA: 0x66E81C4
	public void ResetEnterMode() { }

	[CompilerGenerated]
	// RVA: 0x66E821C Offset: 0x66E821C VA: 0x66E821C
	private void set_IsMenoryRecord(bool value) { }

	[CompilerGenerated]
	// RVA: 0x66E8224 Offset: 0x66E8224 VA: 0x66E8224
	public bool get_IsMenoryRecord() { }

	// RVA: 0x66E822C Offset: 0x66E822C VA: 0x66E822C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x66E8C6C Offset: 0x66E8C6C VA: 0x66E8C6C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x66E8FDC Offset: 0x66E8FDC VA: 0x66E8FDC
	public ulong ReplayAuthorID() { }

	// RVA: 0x66E904C Offset: 0x66E904C VA: 0x66E904C
	public void OnStarted() { }

	// RVA: 0x66E9DE0 Offset: 0x66E9DE0 VA: 0x66E9DE0
	public void OnEnded() { }

	[IDTag(1)]
	// RVA: 0x66EAB08 Offset: 0x66EAB08 VA: 0x66EAB08
	private string GetFilePath(string suffix) { }

	[IDTag(0)]
	// RVA: 0x66EABCC Offset: 0x66EABCC VA: 0x66EABCC
	public static string GetFilePath(string strMatchDateTime, string suffix) { }

	// RVA: 0x66E95E4 Offset: 0x66E95E4 VA: 0x66E95E4
	private bool EnableMemoryRecord() { }

	// RVA: 0x66EAF10 Offset: 0x66EAF10 VA: 0x66EAF10
	private void SetReplayInfo() { }

	// RVA: 0x66E96D4 Offset: 0x66E96D4 VA: 0x66E96D4
	private void OnRecordStarted() { }

	// RVA: 0x66EB44C Offset: 0x66EB44C VA: 0x66EB44C
	public void OnMatchEnd() { }

	// RVA: 0x66E9FF4 Offset: 0x66E9FF4 VA: 0x66E9FF4
	public void OnRecordEnded() { }

	// RVA: 0x66EB694 Offset: 0x66EB694 VA: 0x66EB694
	private void AutoSaveReplayToFile() { }

	// RVA: 0x66EBC04 Offset: 0x66EBC04 VA: 0x66EBC04
	private void TryCleanReplayInfoAndReplayWriter(bool cleanReplayInfo) { }

	// RVA: 0x66ECA40 Offset: 0x66ECA40 VA: 0x66ECA40
	public void ForceSaveReplayToFileOnApplicationQuit() { }

	// RVA: 0x66E7ADC Offset: 0x66E7ADC VA: 0x66E7ADC
	public void RecordPacket(UDPMsgPacket p) { }

	// RVA: 0x66EC7B8 Offset: 0x66EC7B8 VA: 0x66EC7B8
	private void SerializeRecordDatas() { }

	// RVA: 0x66ECAD4 Offset: 0x66ECAD4 VA: 0x66ECAD4
	public float CurTimeSec() { }

	// RVA: 0x66EB2E4 Offset: 0x66EB2E4 VA: 0x66EB2E4
	private long GetNowTimeMS() { }

	// RVA: 0x66ECB88 Offset: 0x66ECB88 VA: 0x66ECB88
	public void OnLocalShowMatchEnd() { }

	// RVA: 0x66ECDB8 Offset: 0x66ECDB8 VA: 0x66ECDB8
	private EMobileReplayErrorCode CheckCanSaveReplay() { }

	// RVA: 0x66EBD80 Offset: 0x66EBD80 VA: 0x66EBD80
	private void SaveReplay() { }

	// RVA: 0x66EDAE8 Offset: 0x66EDAE8 VA: 0x66EDAE8
	public EMobileReplayErrorCode ManualSaveReplay() { }

	// RVA: 0x66EE2D0 Offset: 0x66EE2D0 VA: 0x66EE2D0
	public void ChangeToSaved(MobileReplayInfo info, EChangeToSaveChannel channel) { }

	// RVA: 0x66EE68C Offset: 0x66EE68C VA: 0x66EE68C
	public void SaveReplayInfos(List<MobileReplayInfo> infos) { }

	// RVA: 0x66ED820 Offset: 0x66ED820 VA: 0x66ED820
	private void GetTempReplaySpace() { }

	// RVA: 0x66ECE6C Offset: 0x66ECE6C VA: 0x66ECE6C
	private void CheckAndSendEventLog(bool success) { }

	// RVA: 0x66ED980 Offset: 0x66ED980 VA: 0x66ED980
	private void CheckAndSendHighlightEventLog() { }

	// RVA: 0x66EDCD8 Offset: 0x66EDCD8 VA: 0x66EDCD8
	private void SendChangeToSaveEventLog(MobileReplayInfo info, EChangeToSaveChannel channel) { }

	// RVA: 0x66EA1E4 Offset: 0x66EA1E4 VA: 0x66EA1E4
	private void SendReplayEndEventLog() { }

	// RVA: 0x66EF0B8 Offset: 0x66EF0B8 VA: 0x66EF0B8
	public void SetHighlightType(EHighLightPlayType type) { }

	// RVA: 0x66ED6EC Offset: 0x66ED6EC VA: 0x66ED6EC
	private void ApplyHighlightTypeFromReplayInfo(MobileReplayInfo replayInfo) { }

	// RVA: 0x66EF118 Offset: 0x66EF118 VA: 0x66EF118
	public EHighLightPlayType GetCurHighlightType() { }

	// RVA: 0x66EF170 Offset: 0x66EF170 VA: 0x66EF170
	public void UpdatePlayHighlights() { }

	// RVA: 0x66EEE40 Offset: 0x66EEE40 VA: 0x66EEE40
	private float GetEventsTotalTime(List<ReplayHighlightEvent> events) { }

	// RVA: 0x66E9CA0 Offset: 0x66E9CA0 VA: 0x66E9CA0
	private void OnReplayStarted() { }

	// RVA: 0x66EA8D0 Offset: 0x66EA8D0 VA: 0x66EA8D0
	private void OnReplayEnded() { }

	// RVA: 0x66EF598 Offset: 0x66EF598 VA: 0x66EF598
	public void OnReplayMatchEnd() { }

	// RVA: 0x66EF5F4 Offset: 0x66EF5F4 VA: 0x66EF5F4
	public void GetReplayPackets(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x66EF97C Offset: 0x66EF97C VA: 0x66EF97C
	private void OnGetReplayPackets(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x66F08B8 Offset: 0x66F08B8 VA: 0x66F08B8
	private bool ShouldKeepReplayData(ReplayData replayData) { }

	// RVA: 0x66EF734 Offset: 0x66EF734 VA: 0x66EF734
	private void OnReplayEnd() { }

	// RVA: 0x66F0C2C Offset: 0x66F0C2C VA: 0x66F0C2C
	public ulong GetReplayMatchID() { }

	// RVA: 0x66F0C9C Offset: 0x66F0C9C VA: 0x66F0C9C
	public bool GetReplayIsEmulatorPool() { }

	// RVA: 0x66F0D00 Offset: 0x66F0D00 VA: 0x66F0D00
	public long GetReplayMemory() { }

	// RVA: 0x66E8730 Offset: 0x66E8730 VA: 0x66E8730
	private void ReadReplayList() { }

	// RVA: 0x66F1270 Offset: 0x66F1270 VA: 0x66F1270
	public List<MobileReplayInfo> GetAllReplayList() { }

	// RVA: 0x66F14E4 Offset: 0x66F14E4 VA: 0x66F14E4
	public List<MobileReplayInfo> GetSavedReplayList() { }

	// RVA: 0x66EACB8 Offset: 0x66EACB8 VA: 0x66EACB8
	public List<MobileReplayInfo> GetTempReplayList() { }

	// RVA: 0x66F163C Offset: 0x66F163C VA: 0x66F163C
	public MobileReplayInfo GetReplayInfoByMatchID(ulong matchID) { }

	// RVA: 0x66EEAEC Offset: 0x66EEAEC VA: 0x66EEAEC
	public void DelReplay(MobileReplayInfo info, bool needRefresh = true) { }

	// RVA: 0x66F13F0 Offset: 0x66F13F0 VA: 0x66F13F0
	private void CleanupTemporaryReplay() { }

	// RVA: 0x66F0E48 Offset: 0x66F0E48 VA: 0x66F0E48
	public void CheckAndDeleteOutOfDateReplays() { }

	[IDTag(1)]
	// RVA: 0x66F175C Offset: 0x66F175C VA: 0x66F175C
	public void StartReplay() { }

	// RVA: 0x66F1D68 Offset: 0x66F1D68 VA: 0x66F1D68
	public void ResetReplay() { }

	[IDTag(0)]
	// RVA: 0x66F1DC0 Offset: 0x66F1DC0 VA: 0x66F1DC0
	public bool StartReplay(MobileReplayInfo info, EnterReplayMode enterMode = 0, bool isHighlight = false, bool needReset = true, bool resetHighLightSelect = true, bool isSingleHighlight = false, bool isRestartSingleHighlight = false, EReplayPlayChannel playChannel = 0) { }

	// RVA: 0x66F2AEC Offset: 0x66F2AEC VA: 0x66F2AEC
	public void PreLoadHighlightCDNAd() { }

	// RVA: 0x66F2DC0 Offset: 0x66F2DC0 VA: 0x66F2DC0
	public bool get_IsJumping() { }

	// RVA: 0x66F09B4 Offset: 0x66F09B4 VA: 0x66F09B4
	public void PauseReplay(bool pause) { }

	// RVA: 0x66F2E18 Offset: 0x66F2E18 VA: 0x66F2E18
	public void SetPlaySpeed(bool fast) { }

	// RVA: 0x66F30A4 Offset: 0x66F30A4 VA: 0x66F30A4
	public void StartHighlight() { }

	// RVA: 0x66F33A8 Offset: 0x66F33A8 VA: 0x66F33A8
	public void PlaySingleHighlight(ulong matchid = 0, EReplayPlayChannel channel = 0, EnterReplayMode enterMode = 1) { }

	// RVA: 0x66F3A8C Offset: 0x66F3A8C VA: 0x66F3A8C
	public void MatchEndPlaySingleHighlight() { }

	// RVA: 0x66F3F70 Offset: 0x66F3F70 VA: 0x66F3F70
	public void ReStartSingleHighlight() { }

	// RVA: 0x66F04F4 Offset: 0x66F04F4 VA: 0x66F04F4
	public void GoToTimePoint(float value, Action callback, bool isHighlight = false, bool isSingleHighlight = false, bool isRestartSingleHighlight = false, EReplayPlayChannel playChannel = 0) { }

	// RVA: 0x66F40CC Offset: 0x66F40CC VA: 0x66F40CC
	public int GetHighlightEventIndex() { }

	// RVA: 0x66F007C Offset: 0x66F007C VA: 0x66F007C
	public void NextHighlight() { }

	// RVA: 0x66EF3E8 Offset: 0x66EF3E8 VA: 0x66EF3E8
	private void GetHighLightIndex(ref int index) { }

	// RVA: 0x66F4124 Offset: 0x66F4124 VA: 0x66F4124
	public bool isLastHighLight(int index) { }

	// RVA: 0x66F42BC Offset: 0x66F42BC VA: 0x66F42BC
	public long CurrentGameTimeMS() { }

	// RVA: 0x66EEFE0 Offset: 0x66EEFE0 VA: 0x66EEFE0
	public float CurrentGameTimeS() { }

	// RVA: 0x66F4314 Offset: 0x66F4314 VA: 0x66F4314
	public long GetTotalGameTime() { }

	// RVA: 0x66F1BC0 Offset: 0x66F1BC0 VA: 0x66F1BC0
	public float CurrentProgress() { }

	// RVA: 0x66F4040 Offset: 0x66F4040 VA: 0x66F4040
	public long GetGameTimeMS(float value) { }

	// RVA: 0x66F0474 Offset: 0x66F0474 VA: 0x66F0474
	public float GetTimeRatio(float time) { }

	// RVA: 0x66F436C Offset: 0x66F436C VA: 0x66F436C
	public MobileReplayInfo GetCurReplayInfo() { }

	// RVA: 0x66F43C4 Offset: 0x66F43C4 VA: 0x66F43C4
	public bool IsHighlight() { }

	// RVA: 0x66F441C Offset: 0x66F441C VA: 0x66F441C
	public bool IsSingleHighlight() { }

	// RVA: 0x66F4474 Offset: 0x66F4474 VA: 0x66F4474
	public bool IsRestartSingleHighlight() { }

	// RVA: 0x66F44CC Offset: 0x66F44CC VA: 0x66F44CC
	public int GetCurReplayOrHighlightTotalTime() { }

	// RVA: 0x66F45D8 Offset: 0x66F45D8 VA: 0x66F45D8
	public void SetState(EReplayState state) { }

	// RVA: 0x66F4638 Offset: 0x66F4638 VA: 0x66F4638
	public bool IsRecordState() { }

	// RVA: 0x66E8014 Offset: 0x66E8014 VA: 0x66E8014
	public bool IsReplayState() { }

	// RVA: 0x66F4698 Offset: 0x66F4698 VA: 0x66F4698
	public void LogReplayEvent(uint iEventID, uint serial, uint group, uint time, int weaponDataID, List<string> args, List<uint> del_serial, List<HIHAIMCOJBO> correctionInfos, uint curRound, Vector3 beKilledPlayerPos) { }

	// RVA: 0x66F0AC8 Offset: 0x66F0AC8 VA: 0x66F0AC8
	private void LogHighLightPlayCnt(bool isComplete, uint highLightType) { }

	// RVA: 0x66F5188 Offset: 0x66F5188 VA: 0x66F5188
	private void LogNormalReplayEvent(MobileReplayInfo replayInfo, uint iEventID, uint group, float point) { }

	// RVA: 0x66F5404 Offset: 0x66F5404 VA: 0x66F5404
	private float CheckDeadHappenInEvent(float startTime, float endTime, uint curRound, float eventTriggerPoint) { }

	// RVA: 0x66F5644 Offset: 0x66F5644 VA: 0x66F5644
	public void LogMatchResultData(MatchStats stats, MatchIncome income) { }

	// RVA: 0x66F5754 Offset: 0x66F5754 VA: 0x66F5754
	public void LogKillData(uint kills) { }

	// RVA: 0x66F5830 Offset: 0x66F5830 VA: 0x66F5830
	public void MarkGameAdminRecord() { }

	// RVA: 0x66F58DC Offset: 0x66F58DC VA: 0x66F58DC
	public void LogRankData(int rank) { }

	// RVA: 0x66F59CC Offset: 0x66F59CC VA: 0x66F59CC
	public void LogTeamCountData(int teamCount) { }

	// RVA: 0x66F5ABC Offset: 0x66F5ABC VA: 0x66F5ABC
	public void LogMatchResultByBriefData(MatchStatsBrief briefData) { }

	// RVA: 0x66F1B60 Offset: 0x66F1B60 VA: 0x66F1B60
	public List<MobileReplayEvent> GetReplayEventList() { }

	// RVA: 0x66F5BC0 Offset: 0x66F5BC0 VA: 0x66F5BC0
	public void LogReplaySafeZoneEvent(byte StageID, uint StartTime) { }

	// RVA: 0x66F5D40 Offset: 0x66F5D40 VA: 0x66F5D40
	public void LogReplayFeedback(HMGPJFPFGNN playerID, byte id) { }

	// RVA: 0x66F5EFC Offset: 0x66F5EFC VA: 0x66F5EFC
	public void LogReplayRoundEvent() { }

	// RVA: 0x66F60BC Offset: 0x66F60BC VA: 0x66F60BC
	public void LogReplayCabinWaitingEnd() { }

	// RVA: 0x66ECF6C Offset: 0x66ECF6C VA: 0x66ECF6C
	public void GenerateReplayEvent(MobileReplayInfo replayInfo) { }

	// RVA: 0x66EFEE0 Offset: 0x66EFEE0 VA: 0x66EFEE0
	public bool IsReplayShowBooyah() { }

	// RVA: 0x66F61D0 Offset: 0x66F61D0 VA: 0x66F61D0
	private static int SortReplayEvent(MobileReplayEvent left, MobileReplayEvent right) { }

	// RVA: 0x66F6240 Offset: 0x66F6240 VA: 0x66F6240
	private static int SortReplayKillEvent(ReplayKillEvent left, ReplayKillEvent right) { }

	// RVA: 0x66EB19C Offset: 0x66EB19C VA: 0x66EB19C
	public bool IsReplaySaveAfterPlay() { }

	// RVA: 0x66F62CC Offset: 0x66F62CC VA: 0x66F62CC
	public bool IsMobileReplayDeviceEnabled() { }

	// RVA: 0x66F640C Offset: 0x66F640C VA: 0x66F640C
	private bool IsMobileReplayInGameEnabled() { }

	// RVA: 0x66E9488 Offset: 0x66E9488 VA: 0x66E9488
	public bool IsRealMobileReplayEnabled() { }

	// RVA: 0x66EAE10 Offset: 0x66EAE10 VA: 0x66EAE10
	private bool HaveEnoughStorage() { }

	// RVA: 0x66E84FC Offset: 0x66E84FC VA: 0x66E84FC
	private bool CheckAndCreateDirectory() { }

	[IDTag(0)]
	// RVA: 0x66EECE0 Offset: 0x66EECE0 VA: 0x66EECE0
	public bool HasReplayHighLight(MobileReplayInfo mobileReplayInfo) { }

	[IDTag(1)]
	// RVA: 0x66F1C28 Offset: 0x66F1C28 VA: 0x66F1C28
	public bool HasReplayHighLight() { }

	// RVA: 0x66F65D0 Offset: 0x66F65D0 VA: 0x66F65D0
	public MobileReplayInfo GetHighlightTipsReplayInfo(ulong historyRecordMatchId = 0) { }

	// RVA: 0x66F670C Offset: 0x66F670C VA: 0x66F670C
	public bool CanShowHighLightTipsInResult(ulong historyRecordMatchId = 0) { }

	// RVA: 0x66F6A88 Offset: 0x66F6A88 VA: 0x66F6A88
	public string GetHighlightShowAchievementIcon(EHighLightPlayType highlightType) { }

	// RVA: 0x66F6BB4 Offset: 0x66F6BB4 VA: 0x66F6BB4
	public void SaveAnotherMatchDataWhenStartReplay(uint ret, MatchmakingSussNtf resData, string outAddr, int outPort) { }

	// RVA: 0x66F6CC4 Offset: 0x66F6CC4 VA: 0x66F6CC4
	public bool IsOverLookMode() { }

	// RVA: 0x66F6DC8 Offset: 0x66F6DC8 VA: 0x66F6DC8
	public EHighlightMemoryLevel GetHightLightMemoryLevel() { }

	// RVA: 0x66F6E20 Offset: 0x66F6E20 VA: 0x66F6E20
	public bool IsHightlightStartDelayLong() { }

	// RVA: 0x66F3980 Offset: 0x66F3980 VA: 0x66F3980
	public float GetHightlightStartDelayTime() { }

	// RVA: 0x66F6E74 Offset: 0x66F6E74 VA: 0x66F6E74
	public bool SettingHighLightEventState(ReplayHighlightEvent highlightEvent) { }

	// RVA: 0x66F6FF8 Offset: 0x66F6FF8 VA: 0x66F6FF8
	public bool GetHighLightEventSelectedState(ReplayHighlightEvent highlightEvent) { }

	// RVA: 0x66F7178 Offset: 0x66F7178 VA: 0x66F7178
	public void AddSmokeGrenadeVFXUniqueID(uint uniqueID) { }

	// RVA: 0x66EF510 Offset: 0x66EF510 VA: 0x66EF510
	public void ClearSmokeGrenadeVFX() { }

	// RVA: 0x66F72A8 Offset: 0x66F72A8 VA: 0x66F72A8
	private void OnReplayJumpFinished() { }

	// RVA: 0x66F774C Offset: 0x66F774C VA: 0x66F774C
	public void TriggerCheckSkipRejoinPackets(bool enable) { }

	// RVA: 0x66F7868 Offset: 0x66F7868 VA: 0x66F7868
	public bool IsNormalSpeed() { }

	[IteratorStateMachine]
	// RVA: 0x66F78C8 Offset: 0x66F78C8 VA: 0x66F78C8
	private IEnumerator TakeHighlightPhotoCor(uint matchEventID, uint curRound) { }

	// RVA: 0x66F7998 Offset: 0x66F7998 VA: 0x66F7998
	public void TakeHighlightPhoto(uint matchEventID, uint curRound) { }

	// RVA: 0x66F7CE4 Offset: 0x66F7CE4 VA: 0x66F7CE4
	private void TryProcessNextPhotoRequest() { }

	// RVA: 0x66F7F3C Offset: 0x66F7F3C VA: 0x66F7F3C
	public void SaveHighlightPhoto(uint GameServerGameMode) { }

	// RVA: 0x66F806C Offset: 0x66F806C VA: 0x66F806C
	private int SaveBRHighlightPhotos() { }

	// RVA: 0x66F82CC Offset: 0x66F82CC VA: 0x66F82CC
	private int SaveCSHighlightPhotos() { }

	// RVA: 0x66F8C04 Offset: 0x66F8C04 VA: 0x66F8C04
	public void SaveCSRoundHighlightPhotos(uint round) { }

	// RVA: 0x66F93EC Offset: 0x66F93EC VA: 0x66F93EC
	public void OnHighlightPhotoSaved() { }

	// RVA: 0x66F8A90 Offset: 0x66F8A90 VA: 0x66F8A90
	private void FinalizeHighlightPhotoSaving() { }

	// RVA: 0x66E86B4 Offset: 0x66E86B4 VA: 0x66E86B4
	public void ResetHighlightPhotoSavingFlag() { }

	// RVA: 0x66F9748 Offset: 0x66F9748 VA: 0x66F9748
	public HighlightInfo CreatePhotoHighlightInfo(ReplayMatchEventData replayEventData, uint curRound) { }

	// RVA: 0x66F9974 Offset: 0x66F9974 VA: 0x66F9974
	public void AddRoundHighlightPhoto(uint round, uint highlightType, AlbumPhotoInfo photoInfo) { }

	// RVA: 0x66E8DDC Offset: 0x66E8DDC VA: 0x66E8DDC
	public void ClearAllRoundHighlightPhotos() { }

	// RVA: 0x66E8EF0 Offset: 0x66E8EF0 VA: 0x66E8EF0
	private void ClearAllRenderTextures() { }

	// RVA: 0x66F9B5C Offset: 0x66F9B5C VA: 0x66F9B5C
	public void SetCurrentMultiKillPhoto(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x66F9BC4 Offset: 0x66F9BC4 VA: 0x66F9BC4
	public void SetCurrentHeadShotPhoto(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x66F9C2C Offset: 0x66F9C2C VA: 0x66F9C2C
	private int GetPanelDepthForType(Type controllerType) { }

	// RVA: 0x66F9E94 Offset: 0x66F9E94 VA: 0x66F9E94
	public void ShowHighlightPhotoUI() { }

	// RVA: 0x66FA3F0 Offset: 0x66FA3F0 VA: 0x66FA3F0
	private void CleanInvalidControllerReferences() { }

	// RVA: 0x66FA8FC Offset: 0x66FA8FC VA: 0x66FA8FC
	private void AddAndChangeShowUILayer(Type controllerType) { }

	// RVA: 0x66FB050 Offset: 0x66FB050 VA: 0x66FB050
	private void SetLayerChanged(GameObject go) { }

	// RVA: 0x66FB1A8 Offset: 0x66FB1A8 VA: 0x66FB1A8
	public void SetChildLayerToSpecial(Transform t) { }

	// RVA: 0x66FB3B8 Offset: 0x66FB3B8 VA: 0x66FB3B8
	public void RestoreLayerToUI() { }

	// RVA: 0x66FB81C Offset: 0x66FB81C VA: 0x66FB81C
	private void RestoreLayerChanged(GameObject go) { }

	// RVA: 0x66FB970 Offset: 0x66FB970 VA: 0x66FB970
	public void RestoreChildLayerToUI(Transform t) { }

	// RVA: 0x66FA1DC Offset: 0x66FA1DC VA: 0x66FA1DC
	public void ActiveHighlightPhotoCamera() { }

	// RVA: 0x66FBB80 Offset: 0x66FBB80 VA: 0x66FBB80
	private void SetHighlightPhotoCameraEnabled(bool enabled) { }

	// RVA: 0x66FAD38 Offset: 0x66FAD38 VA: 0x66FAD38
	private void AddElitePassToHudCamera() { }

	// RVA: 0x66F9574 Offset: 0x66F9574 VA: 0x66F9574
	private void RemoveElitePassFromHudCamera() { }

	// RVA: 0x66F9474 Offset: 0x66F9474 VA: 0x66F9474
	public void DestroyHighlightPhotoCamera() { }

	// RVA: 0x66FBCD0 Offset: 0x66FBCD0 VA: 0x66FBCD0
	public void OnRenderPhotoDoneAction() { }

	[IteratorStateMachine]
	// RVA: 0x66FBE10 Offset: 0x66FBE10 VA: 0x66FBE10
	private IEnumerator OnRenderPhotoDoneActionCor() { }

	// RVA: 0x66FBEBC Offset: 0x66FBEBC VA: 0x66FBEBC
	public bool SetSavedHighLight(ulong matchId, bool saved = true) { }

	// RVA: 0x66FC2E8 Offset: 0x66FC2E8 VA: 0x66FC2E8
	public bool IsSavedHighLight(ulong matchId) { }

	// RVA: 0x66F3838 Offset: 0x66F3838 VA: 0x66F3838
	public bool SetAssistHighlightRead(ulong matchId, bool isRead, bool needRefreshAssistView = true) { }

	// RVA: 0x66FC000 Offset: 0x66FC000 VA: 0x66FC000
	private void SaveReplayInfoToLocal(MobileReplayInfo info) { }

	// RVA: 0x66FC370 Offset: 0x66FC370 VA: 0x66FC370
	public ulong get_PendingSelectReplayMatchID() { }

	// RVA: 0x66FC3C8 Offset: 0x66FC3C8 VA: 0x66FC3C8
	public void set_PendingSelectReplayMatchID(ulong value) { }

	// RVA: 0x66FC428 Offset: 0x66FC428 VA: 0x66FC428
	public void OnHighlightUnreadTriggered() { }

	// RVA: 0x66FC7A4 Offset: 0x66FC7A4 VA: 0x66FC7A4
	public void OnHighlightUnreadDismissed() { }

	// RVA: 0x66FC96C Offset: 0x66FC96C VA: 0x66FC96C
	public ulong FindLatestHighlightMatchId() { }

	// RVA: 0x66FC6E8 Offset: 0x66FC6E8 VA: 0x66FC6E8
	private void AddHighlightMomentToAssist() { }

	// RVA: 0x66FC5A0 Offset: 0x66FC5A0 VA: 0x66FC5A0
	private string GetHighlightPeriodKey() { }

	// RVA: 0x66E8F84 Offset: 0x66E8F84 VA: 0x66E8F84
	private void ClearHighlightUnreadState() { }

	// RVA: 0x66F0698 Offset: 0x66F0698 VA: 0x66F0698
	private void CompleteReplayJump() { }

	// RVA: 0x66EB3F0 Offset: 0x66EB3F0 VA: 0x66EB3F0
	public void ResetPingRecordCursor() { }

	// RVA: 0x66EF2D0 Offset: 0x66EF2D0 VA: 0x66EF2D0
	public void ResetReplayPingCursor() { }

	// RVA: 0x66FCA78 Offset: 0x66FCA78 VA: 0x66FCA78
	public void RecordPingSample(int value) { }

	// RVA: 0x66FCC38 Offset: 0x66FCC38 VA: 0x66FCC38
	public bool HasReplayPingData() { }

	// RVA: 0x66FCC90 Offset: 0x66FCC90 VA: 0x66FCC90
	public int GetCurrentReplayPingValue() { }

	// RVA: 0x66F28C0 Offset: 0x66F28C0 VA: 0x66F28C0
	private void SetReplaySpeed(float speed) { }

	// RVA: 0x66FCE04 Offset: 0x66FCE04 VA: 0x66FCE04
	public void AddReplaySpeed(ABCHLAEHAJN replaySpeed) { }

	// RVA: 0x66FD0B8 Offset: 0x66FD0B8 VA: 0x66FD0B8
	public void RemoveReplaySpeed(ABCHLAEHAJN replaySpeed) { }

	// RVA: 0x66FD1E4 Offset: 0x66FD1E4 VA: 0x66FD1E4
	public void .ctor() { }

	// RVA: 0x66FD7A8 Offset: 0x66FD7A8 VA: 0x66FD7A8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class MessageConversionDelegate : MulticastDelegate // TypeDefIndex: 13744
{

	// Methods

	// RVA: 0x68F6FD0 Offset: 0x68F6FD0 VA: 0x68F6FD0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x68F70E4 Offset: 0x68F70E4 VA: 0x68F70E4 Slot: 13
	public virtual void Invoke(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg);

	// RVA: 0x68F70F8 Offset: 0x68F70F8 VA: 0x68F70F8 Slot: 14
	public virtual IAsyncResult BeginInvoke(UDPClientMessageBase sourceMsg, UDPClientMessageBase targetMsg, AsyncCallback callback, object object);

	// RVA: 0x68F7154 Offset: 0x68F7154 VA: 0x68F7154 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MessageConversionConfig // TypeDefIndex: 13745
{

	// Fields
	public uint SourceMessageID; // 0x10
	public uint TargetMessageID; // 0x14
	public Type SourceMessageType; // 0x18
	public Type TargetMessageType; // 0x20
	public MobileReplayManager.MessageConversionDelegate ConversionFunction; // 0x28

	// Methods

	// RVA: 0x68F7160 Offset: 0x68F7160 VA: 0x68F7160
	public void .ctor(uint sourceID, uint targetID, Type sourceType, Type targetType, MobileReplayManager.MessageConversionDelegate conversionFunc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PhotoRequest // TypeDefIndex: 13746
{

	// Fields
	public uint matchEventID; // 0x10
	public uint curRound; // 0x14

	// Methods

	// RVA: 0x68F71D8 Offset: 0x68F71D8 VA: 0x68F71D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13747
{

	// Fields
	public static readonly MobileReplayManager.<>c <>9; // 0x0
	public static Comparison<MobileReplayInfo> <>9__149_0; // 0x8
	public static Predicate<MobileReplayInfo> <>9__150_0; // 0x10
	public static Predicate<MobileReplayInfo> <>9__151_0; // 0x18
	public static Predicate<MobileReplayInfo> <>9__152_0; // 0x20

	// Methods

	// RVA: 0x68F71E0 Offset: 0x68F71E0 VA: 0x68F71E0
	private static void .cctor() { }

	// RVA: 0x68F7244 Offset: 0x68F7244 VA: 0x68F7244
	public void .ctor() { }

	// RVA: 0x68F724C Offset: 0x68F724C VA: 0x68F724C
	internal int <ReadReplayList>b__149_0(MobileReplayInfo x, MobileReplayInfo y) { }

	// RVA: 0x68F7278 Offset: 0x68F7278 VA: 0x68F7278
	internal bool <GetAllReplayList>b__150_0(MobileReplayInfo v) { }

	// RVA: 0x68F7374 Offset: 0x68F7374 VA: 0x68F7374
	internal bool <GetSavedReplayList>b__151_0(MobileReplayInfo v) { }

	// RVA: 0x68F738C Offset: 0x68F738C VA: 0x68F738C
	internal bool <GetTempReplayList>b__152_0(MobileReplayInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass153_0 // TypeDefIndex: 13748
{

	// Fields
	public ulong matchID; // 0x10

	// Methods

	// RVA: 0x68F73AC Offset: 0x68F73AC VA: 0x68F73AC
	public void .ctor() { }

	// RVA: 0x68F73B4 Offset: 0x68F73B4 VA: 0x68F73B4
	internal bool <GetReplayInfoByMatchID>b__0(MobileReplayInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass200_0 // TypeDefIndex: 13749
{

	// Fields
	public uint group; // 0x10
	public float point; // 0x14

	// Methods

	// RVA: 0x68F73D8 Offset: 0x68F73D8 VA: 0x68F73D8
	public void .ctor() { }

	// RVA: 0x68F73E0 Offset: 0x68F73E0 VA: 0x68F73E0
	internal bool <LogNormalReplayEvent>b__0(MobileReplayEvent e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_0 // TypeDefIndex: 13750
{

	// Fields
	public ReplayHighlightEvent highlightEvent; // 0x10

	// Methods

	// RVA: 0x68F7534 Offset: 0x68F7534 VA: 0x68F7534
	public void .ctor() { }

	// RVA: 0x68F753C Offset: 0x68F753C VA: 0x68F753C
	internal bool <SettingHighLightEventState>b__0(ReplayHighlightEvent e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass234_0 // TypeDefIndex: 13751
{

	// Fields
	public ReplayHighlightEvent highlightEvent; // 0x10

	// Methods

	// RVA: 0x68F754C Offset: 0x68F754C VA: 0x68F754C
	public void .ctor() { }

	// RVA: 0x68F7554 Offset: 0x68F7554 VA: 0x68F7554
	internal bool <GetHighLightEventSelectedState>b__0(ReplayHighlightEvent e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnRenderPhotoDoneActionCor>d__277 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13752
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MobileReplayManager <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x68F7564 Offset: 0x68F7564 VA: 0x68F7564
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x68F7590 Offset: 0x68F7590 VA: 0x68F7590 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x68F7594 Offset: 0x68F7594 VA: 0x68F7594 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x68F76C0 Offset: 0x68F76C0 VA: 0x68F76C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x68F76C8 Offset: 0x68F76C8 VA: 0x68F76C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x68F7708 Offset: 0x68F7708 VA: 0x68F7708 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TakeHighlightPhotoCor>d__241 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13753
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint matchEventID; // 0x20
	public MobileReplayManager <>4__this; // 0x28
	public uint curRound; // 0x30
	private HighlightInfo <highlightInfo>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x68F7710 Offset: 0x68F7710 VA: 0x68F7710
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x68F773C Offset: 0x68F773C VA: 0x68F773C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x68F7740 Offset: 0x68F7740 VA: 0x68F7740 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x68F8348 Offset: 0x68F8348 VA: 0x68F8348 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x68F8350 Offset: 0x68F8350 VA: 0x68F8350 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x68F8390 Offset: 0x68F8390 VA: 0x68F8390 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

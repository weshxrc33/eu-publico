// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelAdminAbuse : UIBaseModel // TypeDefIndex: 24667
{

	// Fields
	public const uint PropID_BuffResult = 1;
	public const uint PropID_Notice = 2;
	public const uint PropID_Chat = 8;
	public const uint PropID_ChatSendResult = 16;
	public const uint PropID_ChatState = 32;
	public const uint PropID_CompactChat = 64;
	private const float NoticeDurationSeconds = 5;
	private const float FirstAdminBarrageDurationWhenChatOff = 15;
	private List<UIModelAdminAbuse.DisplayEntry> m_ChatQueue; // 0x20
	private List<UIModelAdminAbuse.CompactEntry> m_CompactQueue; // 0x28
	private UIModelAdminAbuse.DisplayEntry m_FirstSafetyMessage; // 0x30
	private UIModelAdminAbuse.BuffResult m_LastBuffResult; // 0x38
	private UIModelAdminAbuse.ChatSendResult m_LastChatSendResult; // 0x40
	private ulong m_NextEntryID; // 0x48
	private uint m_NoticeVersion; // 0x50
	private HashSet<ulong> m_BlockedSenderUIDs; // 0x58
	private HashSet<ulong> m_CommandEventIDs; // 0x60
	private bool m_AdminSessionActive; // 0x68
	private bool m_PlayerChatEnabled; // 0x69
	private ulong m_PendingClientMessageID; // 0x70
	private float m_PendingChatExpireTime; // 0x78
	private float m_NextChatSendAvailableTime; // 0x7C
	private float m_ChatCooldownLabelEndTime; // 0x80
	private bool m_ChatCooldownActive; // 0x84
	private bool m_PlayerChatSwitchPending; // 0x85
	private AFMJOOKBADD m_LastPlayerChatSwitchResult; // 0x88
	private FOCCMLCGCKL m_LastPlayerChatSwitchErrorCode; // 0x8C
	[CompilerGenerated]
	private string <LastPrepareRejectReason>k__BackingField; // 0x90
	private int m_ChatQueueTickFrame; // 0x98
	private bool m_ChatQueueTickChanged; // 0x9C
	private float m_CachedNextChatExpireTime; // 0xA0
	public const uint PropID_HudBarrage = 128;
	private readonly Queue<ONOCBPMHABM> m_HudBarrageQueue; // 0xA8
	private readonly Dictionary<string, UIModelAdminAbuse.HudBarrageGroup> m_HudBarrageGroups; // 0xB0
	private readonly Dictionary<ONOCBPMHABM, UIModelAdminAbuse.HudBarrageGroup> m_HudBarrageRecords; // 0xB8
	private WeakReference m_PanelInputMatch; // 0xC0
	private readonly Dictionary<int, UIModelAdminAbuse.GameplayPanelInput> m_PanelInputs; // 0xC8
	public const uint PropID_GetAdminAbuseInfo = 2;
	public const uint PropID_AdminAbuseHistory = 4;
	public const uint PropID_SavedPreset = 256;
	public const uint PropID_ChatPreset = 512;
	public const uint PropID_GMMatchmakingPending = 1024;
	public const uint PropID_AdminAbuseConfig = 2048;
	public const uint PropID_TargetSelectionBuffs = 4096;
	private uint m_TargetSelectionBuffRequestID; // 0xD0
	private float m_TargetSelectionBuffRequestDeadline; // 0xD4
	private readonly Dictionary<HMGPJFPFGNN, List<UIModelAdminAbuse.PlayerStateBuff>> m_TargetSelectionBuffs; // 0xD8
	private Dictionary<byte, List<PlayerData>> m_TeamPlayerDic; // 0xE0
	private Dictionary<HMGPJFPFGNN, PlayerData> m_PlayerDic; // 0xE8
	private List<TeamData> m_TeamDataList; // 0xF0
	private List<UIModelAdminAbuse.AdminAbuseHistoryLocalEntry> m_HistoryEntries; // 0xF8
	private Nullable<EMatch.GMEntryType> m_CurrentEntryType; // 0x100
	private Nullable<EMatch.GMEntryType> m_PendingEntryType; // 0x108
	private ulong m_PendingTargetAccountId; // 0x110
	private ulong m_PendingMatchId; // 0x118
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x120
	private GameMasterInfo m_GameMasterInfo; // 0x128
	private List<NJNJIKMMBGK> m_SavedPresets; // 0x130
	[CompilerGenerated]
	private float <PlayerListRefreshCoolDownEndTime>k__BackingField; // 0x138
	[CompilerGenerated]
	private float <TargetSelectionRefreshCoolDownEndTime>k__BackingField; // 0x13C
	[CompilerGenerated]
	private Nullable<Vector3> <LobbyEntryDragPosition>k__BackingField; // 0x140
	private const string GMMatchIdPrefsKey = "AdminAbuseGMMatchId";
	private const string SaveFailedTipKey = "T_56_D_ADMINABUSE_TIP29";
	private const string SaveInProgressTipKey = "T_56_D_ADMINABUSE_TIP32";
	private const string PresetAlreadySavedTipKey = "T_56_D_ADMINABUSE_TIP33";
	private const string PresetSaveLimitKey = "AdminAbusePresetSaveLimit";
	private const string PresetSaveLimitTipKey = "T_56_D_ADMINABUSE_TIP28";
	private const int DefaultPresetSaveLimit = 12;
	private const ulong MatchIdMinValue = 1000000000000000000;
	private const string AdminAbuseShareDisplaySettingsResourceName = "ADMINABUSESHAREDISPLAYSETTINGS";
	private AdminAbuseShareDisplaySettings m_AdminAbuseShareDisplaySettings; // 0x150
	private MatchStats m_MatchResultStats; // 0x158
	private AdminAbuseMatchResultData m_MatchResultData; // 0x160

	// Properties
	internal static int MaxChatCount { get; }
	internal static int MaxCompactChatCount { get; }
	public uint NoticeVersion { get; }
	public List<UIModelAdminAbuse.DisplayEntry> ChatQueue { get; }
	public List<UIModelAdminAbuse.CompactEntry> CompactQueue { get; }
	public bool AdminSessionActive { get; }
	public bool PlayerChatEnabled { get; }
	public bool CanLocalUserComposeChat { get; }
	public ulong PendingClientMessageID { get; }
	public bool CanSendChat { get; }
	public int ChatSendCooldownLabelRemainingSeconds { get; }
	public bool PlayerChatSwitchPending { get; }
	public AFMJOOKBADD LastPlayerChatSwitchResult { get; }
	public FOCCMLCGCKL LastPlayerChatSwitchErrorCode { get; }
	public string LastPrepareRejectReason { get; set; }
	public UIModelAdminAbuse.BuffResult LastBuffResult { get; set; }
	public UIModelAdminAbuse.ChatSendResult LastChatSendResult { get; set; }
	private static int MaxHudBarrageQueueCount { get; }
	public int HudBarrageQueueCount { get; }
	public float PlayerListRefreshCoolDownEndTime { get; set; }
	public float TargetSelectionRefreshCoolDownEndTime { get; set; }
	public Nullable<Vector3> LobbyEntryDragPosition { get; set; }
	public bool IsAdminAbuseMaster { get; }
	public Dictionary<HMGPJFPFGNN, PlayerData> PlayerDic { get; }
	public List<TeamData> TeamDataList { get; }
	public bool IsAdminAbuseMatchMaking { get; }
	public bool CanCancelAdminAbuseMatchMaking { get; }
	public Nullable<EMatch.GMEntryType> PendingGMEntryType { get; }
	public ulong GMMatchId { get; set; }
	public List<UIModelAdminAbuse.AdminAbuseHistoryLocalEntry> HistoryEntries { get; }
	public List<NJNJIKMMBGK> SavedPresets { get; }
	public string AdminAbuseHeadIconUrl { get; }
	public string AdminAbuseBannerIconUrl { get; }
	public AdminAbuseShareDisplaySettings ShareDisplaySettings { get; }

	// Methods

	// RVA: 0x448FEC0 Offset: 0x448FEC0 VA: 0x448FEC0
	internal static int get_MaxChatCount() { }

	// RVA: 0x448FF58 Offset: 0x448FF58 VA: 0x448FF58
	internal static int get_MaxCompactChatCount() { }

	// RVA: 0x448FFF0 Offset: 0x448FFF0 VA: 0x448FFF0
	public uint get_NoticeVersion() { }

	// RVA: 0x4490050 Offset: 0x4490050 VA: 0x4490050
	public List<UIModelAdminAbuse.DisplayEntry> get_ChatQueue() { }

	// RVA: 0x44900A8 Offset: 0x44900A8 VA: 0x44900A8
	public List<UIModelAdminAbuse.CompactEntry> get_CompactQueue() { }

	// RVA: 0x4490100 Offset: 0x4490100 VA: 0x4490100
	public bool get_AdminSessionActive() { }

	// RVA: 0x4490158 Offset: 0x4490158 VA: 0x4490158
	public bool get_PlayerChatEnabled() { }

	// RVA: 0x44901B0 Offset: 0x44901B0 VA: 0x44901B0
	public bool get_CanLocalUserComposeChat() { }

	// RVA: 0x44902BC Offset: 0x44902BC VA: 0x44902BC
	public ulong get_PendingClientMessageID() { }

	// RVA: 0x4490314 Offset: 0x4490314 VA: 0x4490314
	public bool get_CanSendChat() { }

	// RVA: 0x44903A0 Offset: 0x44903A0 VA: 0x44903A0
	public int get_ChatSendCooldownLabelRemainingSeconds() { }

	// RVA: 0x4490480 Offset: 0x4490480 VA: 0x4490480
	public bool get_PlayerChatSwitchPending() { }

	// RVA: 0x44904D8 Offset: 0x44904D8 VA: 0x44904D8
	public AFMJOOKBADD get_LastPlayerChatSwitchResult() { }

	// RVA: 0x4490538 Offset: 0x4490538 VA: 0x4490538
	public FOCCMLCGCKL get_LastPlayerChatSwitchErrorCode() { }

	[CompilerGenerated]
	// RVA: 0x4490598 Offset: 0x4490598 VA: 0x4490598
	public string get_LastPrepareRejectReason() { }

	[CompilerGenerated]
	// RVA: 0x44905A0 Offset: 0x44905A0 VA: 0x44905A0
	private void set_LastPrepareRejectReason(string value) { }

	// RVA: 0x44905A8 Offset: 0x44905A8 VA: 0x44905A8
	public UIModelAdminAbuse.BuffResult get_LastBuffResult() { }

	// RVA: 0x4490608 Offset: 0x4490608 VA: 0x4490608
	private void set_LastBuffResult(UIModelAdminAbuse.BuffResult value) { }

	// RVA: 0x4490670 Offset: 0x4490670 VA: 0x4490670
	public UIModelAdminAbuse.ChatSendResult get_LastChatSendResult() { }

	// RVA: 0x44906C8 Offset: 0x44906C8 VA: 0x44906C8
	private void set_LastChatSendResult(UIModelAdminAbuse.ChatSendResult value) { }

	// RVA: 0x4490730 Offset: 0x4490730 VA: 0x4490730
	public bool IsAdminAbuseUIEnabled() { }

	// RVA: 0x4490824 Offset: 0x4490824 VA: 0x4490824
	public void ApplyBuffResult(DBOKCKCOLPA evt) { }

	// RVA: 0x4490B8C Offset: 0x4490B8C VA: 0x4490B8C
	public UIModelAdminAbuse.DisplayEntry ApplyNotice(GJODNDGMNCK evt) { }

	// RVA: 0x44910D4 Offset: 0x44910D4 VA: 0x44910D4
	public void ApplyTriggerNoticeChatEntry(ulong entryID, string text) { }

	// RVA: 0x44917D8 Offset: 0x44917D8 VA: 0x44917D8
	public bool TryPrepareBarrageChat(ONOCBPMHABM record, out UIModelAdminAbuse.PreparedChatEntry prepared) { }

	// RVA: 0x4491DE4 Offset: 0x4491DE4 VA: 0x4491DE4
	public void CommitPreparedBarrageChat(UIModelAdminAbuse.PreparedChatEntry prepared, ONOCBPMHABM record) { }

	// RVA: 0x44925CC Offset: 0x44925CC VA: 0x44925CC
	public void ApplyBarrageChat(ONOCBPMHABM record) { }

	// RVA: 0x44921BC Offset: 0x44921BC VA: 0x44921BC
	private void MergeFirstSafetyMessage(ONOCBPMHABM record) { }

	// RVA: 0x449288C Offset: 0x449288C VA: 0x449288C
	public void OnPlayerChatSwitchChanged(bool enabled) { }

	// RVA: 0x4492A2C Offset: 0x4492A2C VA: 0x4492A2C
	public void BeginPlayerChatSwitchRequest() { }

	// RVA: 0x4492AD8 Offset: 0x4492AD8 VA: 0x4492AD8
	public void OnPlayerChatSwitchSync(AFMJOOKBADD result, FOCCMLCGCKL errorCode) { }

	// RVA: 0x4492BA0 Offset: 0x4492BA0 VA: 0x4492BA0
	public void SetAdminSessionActive(bool active) { }

	// RVA: 0x4492C78 Offset: 0x4492C78 VA: 0x4492C78
	public void BeginChatSend(ulong clientMessageID) { }

	// RVA: 0x4492D48 Offset: 0x4492D48 VA: 0x4492D48
	public bool TickPendingChatSend() { }

	// RVA: 0x4492E28 Offset: 0x4492E28 VA: 0x4492E28
	public void ApplyBarrageChatResult(NHIOIBJELCC evt) { }

	// RVA: 0x449301C Offset: 0x449301C VA: 0x449301C
	public bool TickChatSendCooldown() { }

	// RVA: 0x4493100 Offset: 0x4493100 VA: 0x4493100
	public void BlockChatSender(ulong senderUID) { }

	// RVA: 0x4493484 Offset: 0x4493484 VA: 0x4493484
	public bool IsChatSenderBlocked(ulong senderUID) { }

	// RVA: 0x4491774 Offset: 0x4491774 VA: 0x4491774
	private void InvalidateChatExpiry() { }

	// RVA: 0x449353C Offset: 0x449353C VA: 0x449353C
	public bool TickChatQueue() { }

	// RVA: 0x4493920 Offset: 0x4493920 VA: 0x4493920
	public float GetNextChatExpireTime() { }

	// RVA: 0x44937AC Offset: 0x44937AC VA: 0x44937AC
	private float ComputeNextChatExpireTime() { }

	// RVA: 0x4493980 Offset: 0x4493980 VA: 0x4493980
	public bool TickCompactQueue() { }

	// RVA: 0x4493B30 Offset: 0x4493B30 VA: 0x4493B30
	public void ResetDisplayEntries() { }

	[IDTag(1)]
	// RVA: 0x4490D80 Offset: 0x4490D80 VA: 0x4490D80
	private string ResolveText(GJODNDGMNCK evt) { }

	[IDTag(0)]
	// RVA: 0x449409C Offset: 0x449409C VA: 0x449409C
	private string ResolveText(JGBBIKBONFK textType, string textKey, List<string> textParams) { }

	// RVA: 0x4490E54 Offset: 0x4490E54 VA: 0x4490E54
	private UIModelAdminAbuse.DisplayEntry CreateDisplayEntry(string text, float duration, UIModelAdminAbuse.AdminAbuseSpeakerType speakerType, UIModelAdminAbuse.AdminAbuseNoticeType noticeType, uint sourcePlayerID, string sourcePlayerName, uint iconType, int priority, ulong entryID, ulong senderUID, bool isAdminSender, string textKey, List<string> textParams, bool sanitizeText = true) { }

	// RVA: 0x4491320 Offset: 0x4491320 VA: 0x4491320
	private void BeginDisplay(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x44946BC Offset: 0x44946BC VA: 0x44946BC
	private void ApplyDisplayArgs(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x44942B0 Offset: 0x44942B0 VA: 0x44942B0
	private List<string> ResolveTextParams(List<string> textParams) { }

	// RVA: 0x4494588 Offset: 0x4494588 VA: 0x4494588
	private string SanitizeLabelText(string text) { }

	// RVA: 0x4490DEC Offset: 0x4490DEC VA: 0x4490DEC
	private UIModelAdminAbuse.AdminAbuseNoticeType ResolveNoticeType(FJAFMLBNMHC noticeType) { }

	// RVA: 0x4491C90 Offset: 0x4491C90 VA: 0x4491C90
	private UIModelAdminAbuse.AdminAbuseSpeakerType ResolveSpeakerType(ONOCBPMHABM record) { }

	// RVA: 0x4490A90 Offset: 0x4490A90 VA: 0x4490A90
	private List<uint> CloneList(List<uint> source) { }

	// RVA: 0x449484C Offset: 0x449484C VA: 0x449484C
	private List<string> CloneStringList(List<string> source) { }

	// RVA: 0x4491394 Offset: 0x4491394 VA: 0x4491394
	private void PushLimited(List<UIModelAdminAbuse.DisplayEntry> queue, UIModelAdminAbuse.DisplayEntry entry, int limit) { }

	// RVA: 0x4491580 Offset: 0x4491580 VA: 0x4491580
	private void AddCompactEntry(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x4492360 Offset: 0x4492360 VA: 0x4492360
	private void RestoreFirstSafetyMessageToQueue() { }

	// RVA: 0x449265C Offset: 0x449265C VA: 0x449265C
	private void RemoveFirstSafetyMessageFromQueue() { }

	// RVA: 0x4494950 Offset: 0x4494950 VA: 0x4494950
	private static int get_MaxHudBarrageQueueCount() { }

	// RVA: 0x4494A3C Offset: 0x4494A3C VA: 0x4494A3C
	public UIModelAdminAbuse.HudBarrageGroup GetHudBarrageGroup(ONOCBPMHABM record) { }

	// RVA: 0x4494B00 Offset: 0x4494B00 VA: 0x4494B00
	public void ReleaseHudBarrageGroup(UIModelAdminAbuse.HudBarrageGroup group) { }

	// RVA: 0x4494C24 Offset: 0x4494C24 VA: 0x4494C24
	public int get_HudBarrageQueueCount() { }

	// RVA: 0x4494CAC Offset: 0x4494CAC VA: 0x4494CAC
	public bool TryEnqueueHudBarrage(ONOCBPMHABM record) { }

	// RVA: 0x4494F48 Offset: 0x4494F48 VA: 0x4494F48
	public bool TryPeekHudBarrage(out ONOCBPMHABM record) { }

	// RVA: 0x4495034 Offset: 0x4495034 VA: 0x4495034
	public bool TryDequeueHudBarrage(out ONOCBPMHABM record) { }

	// RVA: 0x4493EA0 Offset: 0x4493EA0 VA: 0x4493EA0
	public void ClearHudBarrageQueue() { }

	// RVA: 0x4495160 Offset: 0x4495160 VA: 0x4495160
	public void ClearGameplayPanelInputs() { }

	// RVA: 0x4495200 Offset: 0x4495200 VA: 0x4495200
	public UIModelAdminAbuse.GameplayPanelInput GetGameplayPanelInput(int panel, bool create) { }

	[CompilerGenerated]
	// RVA: 0x4495408 Offset: 0x4495408 VA: 0x4495408
	public float get_PlayerListRefreshCoolDownEndTime() { }

	[CompilerGenerated]
	// RVA: 0x4495410 Offset: 0x4495410 VA: 0x4495410
	public void set_PlayerListRefreshCoolDownEndTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x4495418 Offset: 0x4495418 VA: 0x4495418
	public float get_TargetSelectionRefreshCoolDownEndTime() { }

	[CompilerGenerated]
	// RVA: 0x4495420 Offset: 0x4495420 VA: 0x4495420
	public void set_TargetSelectionRefreshCoolDownEndTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x4495428 Offset: 0x4495428 VA: 0x4495428
	public Nullable<Vector3> get_LobbyEntryDragPosition() { }

	[CompilerGenerated]
	// RVA: 0x4495434 Offset: 0x4495434 VA: 0x4495434
	public void set_LobbyEntryDragPosition(Nullable<Vector3> value) { }

	// RVA: 0x449543C Offset: 0x449543C VA: 0x449543C
	public bool get_IsAdminAbuseMaster() { }

	// RVA: 0x44954A0 Offset: 0x44954A0 VA: 0x44954A0
	public Dictionary<HMGPJFPFGNN, PlayerData> get_PlayerDic() { }

	// RVA: 0x4495500 Offset: 0x4495500 VA: 0x4495500
	public List<TeamData> get_TeamDataList() { }

	// RVA: 0x4495560 Offset: 0x4495560 VA: 0x4495560
	public bool get_IsAdminAbuseMatchMaking() { }

	// RVA: 0x44955D8 Offset: 0x44955D8 VA: 0x44955D8
	public bool get_CanCancelAdminAbuseMatchMaking() { }

	// RVA: 0x449566C Offset: 0x449566C VA: 0x449566C
	public Nullable<EMatch.GMEntryType> get_PendingGMEntryType() { }

	// RVA: 0x44956C4 Offset: 0x44956C4 VA: 0x44956C4
	public ulong get_GMMatchId() { }

	// RVA: 0x44957C0 Offset: 0x44957C0 VA: 0x44957C0
	public void set_GMMatchId(ulong value) { }

	// RVA: 0x44958A8 Offset: 0x44958A8 VA: 0x44958A8
	public List<UIModelAdminAbuse.AdminAbuseHistoryLocalEntry> get_HistoryEntries() { }

	// RVA: 0x4495900 Offset: 0x4495900 VA: 0x4495900
	public List<NJNJIKMMBGK> get_SavedPresets() { }

	// RVA: 0x4495958 Offset: 0x4495958 VA: 0x4495958 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44959B8 Offset: 0x44959B8 VA: 0x44959B8 Slot: 4
	public override void Init() { }

	// RVA: 0x4495A2C Offset: 0x4495A2C VA: 0x4495A2C Slot: 12
	protected override void OnSceneChange(object[] data) { }

	// RVA: 0x4495AA4 Offset: 0x4495AA4 VA: 0x4495AA4 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4495B10 Offset: 0x4495B10 VA: 0x4495B10 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4495D2C Offset: 0x4495D2C VA: 0x4495D2C Slot: 13
	public override void ClearCache() { }

	// RVA: 0x4495F0C Offset: 0x4495F0C VA: 0x4495F0C
	public static string GetAdminAbuseCDNUrlBySubType(AdminAbuseCDNSubType subType) { }

	// RVA: 0x4495FC0 Offset: 0x4495FC0 VA: 0x4495FC0
	public string get_AdminAbuseHeadIconUrl() { }

	// RVA: 0x4496018 Offset: 0x4496018 VA: 0x4496018
	public string get_AdminAbuseBannerIconUrl() { }

	// RVA: 0x4496070 Offset: 0x4496070 VA: 0x4496070
	public void PreloadShareImages() { }

	// RVA: 0x4496220 Offset: 0x4496220 VA: 0x4496220
	public bool CanShowLobbyEntry() { }

	// RVA: 0x4495CD4 Offset: 0x4495CD4 VA: 0x4495CD4
	public void ClearAdminAbuseMatchMaking() { }

	// RVA: 0x4496300 Offset: 0x4496300 VA: 0x4496300
	public void OnSyncHistory(IJNFEMONJOH msg) { }

	// RVA: 0x44969F0 Offset: 0x44969F0 VA: 0x44969F0
	private static int CompareAdminAbuseHistoryEntry(UIModelAdminAbuse.AdminAbuseHistoryLocalEntry left, UIModelAdminAbuse.AdminAbuseHistoryLocalEntry right) { }

	// RVA: 0x4496A98 Offset: 0x4496A98 VA: 0x4496A98
	public void InitAdminLabelShowState(UILabel label) { }

	// RVA: 0x4496B58 Offset: 0x4496B58 VA: 0x4496B58
	public void ResetAdminLabelShowState(UILabel label) { }

	// RVA: 0x4496BEC Offset: 0x4496BEC VA: 0x4496BEC
	public bool SaveAdminAbusePreset(IGODHBIMNNH skillType, KCJACPDJNPE targetSelect, int duration, NLFBGKKJJOD paramData, int replaceIndex = -1, Action onSaved) { }

	// RVA: 0x449790C Offset: 0x449790C VA: 0x449790C
	public bool DeleteAdminAbusePreset(int index) { }

	// RVA: 0x4497A38 Offset: 0x4497A38 VA: 0x4497A38
	public void ApplySavedPresetData() { }

	// RVA: 0x4497AE4 Offset: 0x4497AE4 VA: 0x4497AE4
	private void ParseSavedPresetData() { }

	// RVA: 0x449813C Offset: 0x449813C VA: 0x449813C
	private byte[] BuildSavedPresetData(List<NJNJIKMMBGK> savedPresets) { }

	// RVA: 0x4498418 Offset: 0x4498418 VA: 0x4498418
	private MatchGameMasterInfo BuildMatchGameMasterInfo(EMatch.GMEntryType entryType, ulong targetAccountId) { }

	// RVA: 0x4498560 Offset: 0x4498560 VA: 0x4498560
	private uint[] GetBRAvailableMapIds() { }

	// RVA: 0x44988C4 Offset: 0x44988C4 VA: 0x44988C4
	private bool SendGMStartMatchmakingReq(EMatch.GMEntryType entryType, ulong targetAccountId, ulong matchId) { }

	// RVA: 0x4498B68 Offset: 0x4498B68 VA: 0x4498B68
	private bool StartGMMatchmaking(EMatch.GMEntryType entryType, ulong targetAccountId, ulong matchId) { }

	// RVA: 0x4499060 Offset: 0x4499060 VA: 0x4499060
	public void OnLocalPlayerLeftGroup(EGroup.LeaveReason reason) { }

	// RVA: 0x44993E8 Offset: 0x44993E8 VA: 0x44993E8
	public void OnLeaveGroupFailed(uint errCode) { }

	// RVA: 0x4495C7C Offset: 0x4495C7C VA: 0x4495C7C
	public void ClearPendingGMMatchmaking() { }

	// RVA: 0x4499620 Offset: 0x4499620 VA: 0x4499620
	private static bool IsMatchRequestInFlightOrActive(UIModelMatch modelMatch) { }

	// RVA: 0x44996B0 Offset: 0x44996B0 VA: 0x44996B0
	private static void ResolveTargetEntryType(ulong targetId, out EMatch.GMEntryType entryType, out ulong accountId, out ulong matchId) { }

	// RVA: 0x449976C Offset: 0x449976C VA: 0x449976C
	public bool RequestEnterTargetMatch(ulong targetId) { }

	// RVA: 0x4499BA8 Offset: 0x4499BA8 VA: 0x4499BA8
	public bool RequestAdminAbuseMatch() { }

	// RVA: 0x4499F70 Offset: 0x4499F70 VA: 0x4499F70
	public void RequestCancelAdminAbuseMatch() { }

	// RVA: 0x449A240 Offset: 0x449A240 VA: 0x449A240
	public bool RequestQuickEnterMatch() { }

	// RVA: 0x449A608 Offset: 0x449A608 VA: 0x449A608
	public void RequestGMTargetMatchPreviewByTargetId(ulong targetId, Action<UIModelAdminAbuse.GMTargetMatchPreviewResult> callback) { }

	// RVA: 0x449A71C Offset: 0x449A71C VA: 0x449A71C
	public void RequestGMTargetMatchPreview(EMatch.GMEntryType entryType, ulong targetAccountId, ulong matchId, Action<UIModelAdminAbuse.GMTargetMatchPreviewResult> callback) { }

	// RVA: 0x449A964 Offset: 0x449A964 VA: 0x449A964
	public void RequestMapVersionDesc() { }

	// RVA: 0x449AA04 Offset: 0x449AA04 VA: 0x449AA04
	public bool IsGMMatchmakingErrCode(uint errCode) { }

	// RVA: 0x449AA78 Offset: 0x449AA78 VA: 0x449AA78
	public string DescribeGMMatchmakingErrCode(uint errCode) { }

	// RVA: 0x449AF14 Offset: 0x449AF14 VA: 0x449AF14
	public void RequestAdminAbuseInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x44972F4 Offset: 0x44972F4 VA: 0x44972F4
	private bool UploadSavedPresetData(List<NJNJIKMMBGK> newPresets, bool showSaveResultTips = false, Action onSaved) { }

	// RVA: 0x449B178 Offset: 0x449B178 VA: 0x449B178
	public void OnAddPlayer(Player player) { }

	// RVA: 0x449BB28 Offset: 0x449BB28 VA: 0x449BB28
	public void OnDelPlayer(Player player) { }

	// RVA: 0x449BA48 Offset: 0x449BA48 VA: 0x449BA48
	public PlayerData GetPlayerData(HMGPJFPFGNN id) { }

	// RVA: 0x449BDA4 Offset: 0x449BDA4 VA: 0x449BDA4
	public void OnUpdatePlayerKillCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x449C07C Offset: 0x449C07C VA: 0x449C07C
	public void OnUpdatePlayerDeadCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x449C354 Offset: 0x449C354 VA: 0x449C354
	public void OnUpdatePlayerAssistCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x449C62C Offset: 0x449C62C VA: 0x449C62C
	public void OnUpdatePlayerRevivalCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x449C904 Offset: 0x449C904 VA: 0x449C904
	private static bool IsAdminPlayer(PlayerData data) { }

	// RVA: 0x449CA6C Offset: 0x449CA6C VA: 0x449CA6C
	public HMGPJFPFGNN GetRandomPlayerID(bool excludeKnockDown = false) { }

	// RVA: 0x449D11C Offset: 0x449D11C VA: 0x449D11C
	public void CollectRollingPlayerNames(List<string> result) { }

	// RVA: 0x449D3D0 Offset: 0x449D3D0 VA: 0x449D3D0
	public uint RequestTargetSelectionBuffs() { }

	// RVA: 0x449D53C Offset: 0x449D53C VA: 0x449D53C
	public void OnTargetSelectionBuffs(LOFPHKIEMKB msg) { }

	// RVA: 0x449D9FC Offset: 0x449D9FC VA: 0x449D9FC
	public float GetPlayerStateBuffRemainingSeconds(HMGPJFPFGNN playerID, uint buffID) { }

	// RVA: 0x449DB9C Offset: 0x449DB9C VA: 0x449DB9C
	public void BuildTargetSelectionLists(List<TargetSelectionPlayerData> players, List<TargetSelectionTeamData> teams, bool excludeAdmin = false) { }

	// RVA: 0x449E9A8 Offset: 0x449E9A8 VA: 0x449E9A8
	public void GetPlayerStateBuffs(HMGPJFPFGNN playerID, List<uint> buffIDs) { }

	// RVA: 0x449EB7C Offset: 0x449EB7C VA: 0x449EB7C
	public void FillPlayerStateBuffs(HMGPJFPFGNN playerID, int slots, List<uint> buffIDs) { }

	// RVA: 0x449EFB8 Offset: 0x449EFB8 VA: 0x449EFB8
	public void BuildPlayerListData(List<PlayerListPlayerData> players, List<PlayerListTeamData> teams, bool excludeAdmin = false) { }

	// RVA: 0x449E504 Offset: 0x449E504 VA: 0x449E504
	private List<IACLGAEILIF> GetCurrentMapPlaceNameDatas() { }

	// RVA: 0x449E664 Offset: 0x449E664 VA: 0x449E664
	private string ResolveNearestPoiName(Vector3 position, List<IACLGAEILIF> placeNameDatas) { }

	// RVA: 0x449F924 Offset: 0x449F924 VA: 0x449F924
	public HMGPJFPFGNN GetLivePlayerID(HMGPJFPFGNN playerId, bool next) { }

	// RVA: 0x449FE68 Offset: 0x449FE68 VA: 0x449FE68
	public AdminAbuseShareDisplaySettings get_ShareDisplaySettings() { }

	// RVA: 0x44A00C4 Offset: 0x44A00C4 VA: 0x44A00C4
	private void CacheMatchResultData(MatchStats stats, AdminAbuseMatchResultData data) { }

	// RVA: 0x44A0198 Offset: 0x44A0198 VA: 0x44A0198
	private List<AdminAbuseSharePlayerData> CaptureAdminAbuseSharePlayers(MatchStats stats) { }

	// RVA: 0x44A053C Offset: 0x44A053C VA: 0x44A053C
	private AdminAbuseSharePlayerData CaptureAdminAbuseSharePlayer(ulong accountId, string nickname, uint avatarId, uint[] clothes, uint weaponId, uint weaponSkinId, uint bodyShape) { }

	// RVA: 0x44A090C Offset: 0x44A090C VA: 0x44A090C
	public AdminAbuseShareAvatarSize GetAdminAbuseShareAvatarSize(uint bodyShape) { }

	// RVA: 0x44A0A98 Offset: 0x44A0A98 VA: 0x44A0A98
	public static bool IsAdminAbuseMatch(MatchStats stats) { }

	// RVA: 0x44A0B14 Offset: 0x44A0B14 VA: 0x44A0B14
	public bool IsGameMasterOwnStats(MatchStats stats) { }

	// RVA: 0x44A0BE0 Offset: 0x44A0BE0 VA: 0x44A0BE0
	public bool CanShowResultShare(MatchStats stats) { }

	// RVA: 0x44A0CD0 Offset: 0x44A0CD0 VA: 0x44A0CD0
	public AdminAbuseMatchResultData GetMatchResultData(MatchStats stats, MatchIncome income) { }

	// RVA: 0x44A0EE0 Offset: 0x44A0EE0 VA: 0x44A0EE0
	private void FillBonusRankPoints(AdminAbuseMatchResultData data, MatchIncome income) { }

	// RVA: 0x44A11DC Offset: 0x44A11DC VA: 0x44A11DC
	public List<BaseItemInfo> GetMatchRewards(MatchStats stats, ulong accountId) { }

	// RVA: 0x44A1278 Offset: 0x44A1278 VA: 0x44A1278
	public bool HasMatchRewards(MatchStats stats, ulong accountId) { }

	// RVA: 0x44A131C Offset: 0x44A131C VA: 0x44A131C
	private DateTime GetMatchEndTime(MatchStats stats) { }

	// RVA: 0x44A1484 Offset: 0x44A1484 VA: 0x44A1484
	public List<ulong> GetSharePlayersWithoutClothes(AdminAbuseMatchResultData data) { }

	// RVA: 0x44A1694 Offset: 0x44A1694 VA: 0x44A1694
	public void FillSharePlayersClothes(AdminAbuseMatchResultData data, bool useProfile) { }

	// RVA: 0x44A0F68 Offset: 0x44A0F68 VA: 0x44A0F68
	private AdminAbuseMatchResultData CreateMatchResultDataFromProtocol(MatchStats stats) { }

	// RVA: 0x44A19BC Offset: 0x44A19BC VA: 0x44A19BC
	private void FillHunterResult(AdminAbuseMatchResultData data, MatchStats stats, GameMasterHunterStatsInfo hunterInfo) { }

	// RVA: 0x44A1A74 Offset: 0x44A1A74 VA: 0x44A1A74
	private bool IsHuntCompletedByTeam(MatchStats stats, GameMasterHunterStatsInfo hunterInfo) { }

	// RVA: 0x44A1EB0 Offset: 0x44A1EB0 VA: 0x44A1EB0
	private bool IsSelfOrTeammate(MatchStats stats, ulong accountId) { }

	// RVA: 0x44A1B20 Offset: 0x44A1B20 VA: 0x44A1B20
	private void FillBountyRewards(AdminAbuseMatchResultData data, IList<uint> rewardIds) { }

	// RVA: 0x44A1FEC Offset: 0x44A1FEC VA: 0x44A1FEC
	public void .ctor() { }

	// RVA: 0x44A2514 Offset: 0x44A2514 VA: 0x44A2514
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x44A251C Offset: 0x44A251C VA: 0x44A251C
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }

	// RVA: 0x44A2524 Offset: 0x44A2524 VA: 0x44A2524
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x44A252C Offset: 0x44A252C VA: 0x44A252C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x44A2534 Offset: 0x44A2534 VA: 0x44A2534
	public void <>iFixBaseProxy_ClearCache() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AdminAbuseChatVisualType // TypeDefIndex: 24647
{

	// Fields
	public int value__; // 0x0
	public const UIModelAdminAbuse.AdminAbuseChatVisualType Player = 0;
	public const UIModelAdminAbuse.AdminAbuseChatVisualType AdminChat = 1;
	public const UIModelAdminAbuse.AdminAbuseChatVisualType AdminCommand = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AdminAbuseCommandChatAdmissionResult // TypeDefIndex: 24648
{

	// Fields
	public int value__; // 0x0
	public const UIModelAdminAbuse.AdminAbuseCommandChatAdmissionResult Success = 0;
	public const UIModelAdminAbuse.AdminAbuseCommandChatAdmissionResult FeatureDisabled = 1;
	public const UIModelAdminAbuse.AdminAbuseCommandChatAdmissionResult SessionInactive = 2;
	public const UIModelAdminAbuse.AdminAbuseCommandChatAdmissionResult InvalidLocalization = 3;
	public const UIModelAdminAbuse.AdminAbuseCommandChatAdmissionResult DuplicateEvent = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PreparedChatEntry // TypeDefIndex: 24649
{

	// Fields
	internal UIModelAdminAbuse.DisplayEntry Entry; // 0x10
	internal bool IsFirstSafetyMerge; // 0x18

	// Methods

	// RVA: 0x44A253C Offset: 0x44A253C VA: 0x44A253C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CompactEntry // TypeDefIndex: 24650
{

	// Fields
	public UIModelAdminAbuse.DisplayEntry Entry; // 0x10
	public float ExpireTime; // 0x18

	// Methods

	// RVA: 0x44A2544 Offset: 0x44A2544 VA: 0x44A2544
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AdminAbuseSpeakerType // TypeDefIndex: 24651
{

	// Fields
	public int value__; // 0x0
	public const UIModelAdminAbuse.AdminAbuseSpeakerType System = 0;
	public const UIModelAdminAbuse.AdminAbuseSpeakerType Admin = 1;
	public const UIModelAdminAbuse.AdminAbuseSpeakerType Self = 2;
	public const UIModelAdminAbuse.AdminAbuseSpeakerType Other = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AdminAbuseNoticeType // TypeDefIndex: 24652
{

	// Fields
	public int value__; // 0x0
	public const UIModelAdminAbuse.AdminAbuseNoticeType Generic = 0;
	public const UIModelAdminAbuse.AdminAbuseNoticeType Buff = 1;
	public const UIModelAdminAbuse.AdminAbuseNoticeType Vote = 2;
	public const UIModelAdminAbuse.AdminAbuseNoticeType AdminJoin = 3;
	public const UIModelAdminAbuse.AdminAbuseNoticeType AdminChat = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DisplayEntry // TypeDefIndex: 24653
{

	// Fields
	public ulong EntryID; // 0x10
	public ulong MessageID; // 0x18
	public JBELJMFDOOO MessageType; // 0x20
	public JGBBIKBONFK TextType; // 0x24
	public string PlainText; // 0x28
	public string Text; // 0x30
	public string TextKey; // 0x38
	public List<string> TextParams; // 0x40
	public string TargetPlayerName; // 0x48
	public string GameName; // 0x50
	public string RewardName; // 0x58
	public string BuffName; // 0x60
	public float CreateTime; // 0x68
	public float DisplayStartTime; // 0x6C
	public float ExpireTime; // 0x70
	public float DurationSeconds; // 0x74
	public int Priority; // 0x78
	public UIModelAdminAbuse.AdminAbuseSpeakerType SpeakerType; // 0x7C
	public UIModelAdminAbuse.AdminAbuseNoticeType NoticeType; // 0x80
	public uint SourcePlayerID; // 0x84
	public string SourcePlayerName; // 0x88
	public ulong SenderUID; // 0x90
	public MessageInfo ReportMessageInfo; // 0x98
	public uint ContentID; // 0xA0
	public bool IsAdminSender; // 0xA4
	public uint IconType; // 0xA8
	public bool IsPinned; // 0xAC
	public bool IsFirstAdminBarrage; // 0xAD
	public UIModelAdminAbuse.AdminAbuseChatVisualType VisualType; // 0xB0

	// Methods

	// RVA: 0x44A254C Offset: 0x44A254C VA: 0x44A254C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BuffResult // TypeDefIndex: 24654
{

	// Fields
	public string BuffSystem; // 0x10
	public uint BuffID; // 0x18
	public AFMJOOKBADD Result; // 0x1C
	public FOCCMLCGCKL ErrorCode; // 0x20
	public List<uint> TargetPlayerIDs; // 0x28
	public List<uint> TargetResults; // 0x30
	public List<uint> TargetErrorCodes; // 0x38

	// Methods

	// RVA: 0x44A2554 Offset: 0x44A2554 VA: 0x44A2554
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ChatSendResult // TypeDefIndex: 24655
{

	// Fields
	public ulong ClientMessageID; // 0x10
	public ulong MessageID; // 0x18
	public AFMJOOKBADD Result; // 0x20
	public FOCCMLCGCKL ErrorCode; // 0x24
	public uint RetryAfterMs; // 0x28

	// Methods

	// RVA: 0x44A255C Offset: 0x44A255C VA: 0x44A255C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class HudBarrageGroup // TypeDefIndex: 24656
{

	// Fields
	public ONOCBPMHABM Record; // 0x10
	public int Count; // 0x18
	public bool IsValid; // 0x1C
	public string Key; // 0x20

	// Methods

	// RVA: 0x44A2564 Offset: 0x44A2564 VA: 0x44A2564
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class GameplayPanelInput // TypeDefIndex: 24657
{

	// Fields
	public KCJACPDJNPE Target; // 0x10
	public HMGPJFPFGNN Player; // 0x18
	public uint BuffID; // 0x30
	public int Degree; // 0x34
	public int Duration; // 0x38
	public readonly List<uint> PickupIDs; // 0x40
	public NJNJIKMMBGK EditingPreset; // 0x48

	// Methods

	// RVA: 0x44A2578 Offset: 0x44A2578 VA: 0x44A2578
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GMTargetMatchPreviewResult // TypeDefIndex: 24658
{

	// Fields
	public bool Success; // 0x10
	public string ErrorMsg; // 0x18
	public EMatch.GMEntryType EntryType; // 0x20
	public bool InMatch; // 0x24
	public bool Joinable; // 0x25
	public uint RejectReason; // 0x28
	public string Nickname; // 0x30
	public ulong TargetAccountId; // 0x38
	public ulong MatchId; // 0x40
	public uint GameMode; // 0x48
	public uint MatchMode; // 0x4C
	public uint GroupMode; // 0x50
	public uint MapId; // 0x54
	public long RoomCreateTime; // 0x58
	public uint CfgMinTime; // 0x60
	public uint CfgMaxTime; // 0x64

	// Methods

	// RVA: 0x44A2640 Offset: 0x44A2640 VA: 0x44A2640
	public bool IsStillWithinJoinableTimeWindow() { }

	// RVA: 0x44A270C Offset: 0x44A270C VA: 0x44A270C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdminAbuseHistoryLocalEntry // TypeDefIndex: 24659
{

	// Fields
	public ulong HistoryID; // 0x10
	public NFEDIAJPMEF Type; // 0x18
	public ODACGPEKGOI State; // 0x1C
	public List<string> Params; // 0x20

	// Methods

	// RVA: 0x44A2714 Offset: 0x44A2714 VA: 0x44A2714
	public void .ctor(ICOCAJFJBFP entry) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct PlayerStateBuff // TypeDefIndex: 24660
{

	// Fields
	public uint BuffID; // 0x0
	public float EndTime; // 0x4
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24661
{

	// Fields
	public static readonly UIModelAdminAbuse.<>c <>9; // 0x0
	public static Comparison<PlayerData> <>9__242_0; // 0x8

	// Methods

	// RVA: 0x44A27C4 Offset: 0x44A27C4 VA: 0x44A27C4
	private static void .cctor() { }

	// RVA: 0x44A2828 Offset: 0x44A2828 VA: 0x44A2828
	public void .ctor() { }

	// RVA: 0x44A2830 Offset: 0x44A2830 VA: 0x44A2830
	internal int <OnAddPlayer>b__242_0(PlayerData a, PlayerData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass236_0 // TypeDefIndex: 24662
{

	// Fields
	public EMatch.GMEntryType entryType; // 0x10
	public Action<UIModelAdminAbuse.GMTargetMatchPreviewResult> callback; // 0x18

	// Methods

	// RVA: 0x44A285C Offset: 0x44A285C VA: 0x44A285C
	public void .ctor() { }

	// RVA: 0x44A2864 Offset: 0x44A2864 VA: 0x44A2864
	internal void <RequestGMTargetMatchPreview>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass240_0 // TypeDefIndex: 24663
{

	// Fields
	public UIModelAdminAbuse <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x44A2A04 Offset: 0x44A2A04 VA: 0x44A2A04
	public void .ctor() { }

	// RVA: 0x44A2A0C Offset: 0x44A2A0C VA: 0x44A2A0C
	internal void <RequestAdminAbuseInfo>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 24664
{

	// Fields
	public UIModelAdminAbuse <>4__this; // 0x10
	public string cmd; // 0x18
	public bool showSaveResultTips; // 0x20
	public List<NJNJIKMMBGK> newPresets; // 0x28
	public byte[] presetData; // 0x30
	public Action onSaved; // 0x38

	// Methods

	// RVA: 0x44A2B30 Offset: 0x44A2B30 VA: 0x44A2B30
	public void .ctor() { }

	// RVA: 0x44A2B38 Offset: 0x44A2B38 VA: 0x44A2B38
	internal void <UploadSavedPresetData>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 24665
{

	// Fields
	public PlayerData player; // 0x10

	// Methods

	// RVA: 0x44A2EF0 Offset: 0x44A2EF0 VA: 0x44A2EF0
	public void .ctor() { }

	// RVA: 0x44A2EF8 Offset: 0x44A2EF8 VA: 0x44A2EF8
	internal bool <GetLivePlayerID>b__0(TeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass269_0 // TypeDefIndex: 24666
{

	// Fields
	public TeammateStats teammate; // 0x10

	// Methods

	// RVA: 0x44A2F28 Offset: 0x44A2F28 VA: 0x44A2F28
	public void .ctor() { }

	// RVA: 0x44A2F30 Offset: 0x44A2F30 VA: 0x44A2F30
	internal bool <CaptureAdminAbuseSharePlayers>b__0(AdminAbuseSharePlayerData player) { }
}

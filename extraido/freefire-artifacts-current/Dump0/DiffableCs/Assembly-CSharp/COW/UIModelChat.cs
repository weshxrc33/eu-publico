// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelChat : UIBaseModel // TypeDefIndex: 25531
{

	// Fields
	private Dictionary<ChatChannelInfo, List<MessageInfo>> m_ChatDictionary; // 0x20
	private Dictionary<ChatChannelInfo, List<MessageInfo>> m_OldChatDictionary; // 0x28
	private Dictionary<ChatChannelInfo, uint> m_RecvMessageNumCache; // 0x30
	public List<ChatChannelInfo> m_ChannelInfoList; // 0x38
	private List<MessageInfo> m_SendingMessages; // 0x40
	private Dictionary<ulong, int> m_UnreadWhisperID; // 0x48
	private Dictionary<ulong, int> m_UnreadSquadID; // 0x50
	private EventLogger.EventChat m_ChatEvent; // 0x58
	private EventLogger.EventTypeWhisperChat m_WhisperChatEvent; // 0x60
	private MessageInfo m_LatestMessage; // 0x68
	private Dictionary<string, MessageInfo> m_LastMessage; // 0x70
	private Dictionary<string, float> m_NextShowProfileTime; // 0x78
	public const float SHOW_MESSAGE_UI_CD = 60;
	private ulong m_LastSendTimestamp; // 0x80
	private ulong m_LastWorldSendTs; // 0x88
	private bool m_HasSentMessageThisConnection; // 0x90
	private ulong m_LastInGameMessageSendTs; // 0x98
	public bool IsNewBiePlayer; // 0xA0
	private ulong m_LastNewbieSendTs; // 0xA8
	private ulong m_LastInGameTextChatSendTs; // 0xB0
	private ulong m_LastInGameUGCTextChatSendTs; // 0xB8
	private Dictionary<uint, LeaveChannelNtf> m_OldChannelDic; // 0xC0
	private int m_ChatRecruitGameMode; // 0xC8
	private int m_ChatRecruiMatchMode; // 0xCC
	private int m_ChatRecruitMapMode; // 0xD0
	private int m_ChatRecruitGroupMode; // 0xD4
	private const string EventPushInfoCachedTokenKey = "EventPushInfoCachedToken_{0}";
	private List<uint> m_DefaultMessageTips; // 0xD8
	private List<uint> m_RoomMessageTips; // 0xE0
	private List<uint> m_GroupMessageTips; // 0xE8
	private List<uint> m_OtherMessageTips; // 0xF0
	private LikeWorldChannelInfo m_WorldInfo; // 0xF8
	private LikeWorldChannelInfo m_NewbieInfo; // 0x100
	[CompilerGenerated]
	private ulong <MutedTimeStamp>k__BackingField; // 0x108
	private const string ChatReportTimesKey = "ChatReportTimesKey";
	public bool m_HasRequestClanMemberList; // 0x110
	private List<int> m_GroupInviteTimeOutMessages; // 0x118
	private List<uint> m_GroupInviteCallIDs; // 0x120
	public string QuickAddFriendNickName; // 0x128
	public ulong QuickAddFriendId; // 0x130
	private Dictionary<uint, uint> m_NumberOfContinuousChats; // 0x138
	private Dictionary<uint, ulong> m_IdOfContinuousChats; // 0x140
	private Dictionary<uint, bool> m_HasLocalPlayerTalked; // 0x148
	private List<ulong> m_QuickAddFriendTipId; // 0x150
	private List<ulong> m_ChatBlockList; // 0x158
	private List<AccountInfoBasic> m_ChatBlackAccountInfoList; // 0x160
	private Dictionary<uint, int> m_ChannelSortOrder; // 0x168
	private MessageInfo m_LatestClanMessage; // 0x170
	private const int MAX_HISTORY_RECRUIT_MESSAGE_LENGTH = 50;
	private const int STABLE_CHANNEL_COUNT = 3;
	public const int SEND_MESSAGE_CDTIME = 2;
	public const uint PropID_UpdateMessageList = 1;
	public const uint PropID_UpdateProfileInfo = 2;
	public const uint PropID_JoinOrLeaveRoom = 4;
	public const uint PropID_RefreshWhisperList = 8;
	public const uint PropID_UpdateStickerList = 16;
	public const uint PropID_CheckMuteState = 32;
	public const uint PropId_UpdateSlogan = 64;
	public const uint PropId_RecvChatOfflineMsgNtf = 128;
	public const uint PropId_RecvChatHistoryMsgNtf = 256;
	public const uint PropID_BatchGetChatBlackPlayerInfo = 512;
	public const uint PropId_RecvClanHistoryMsgNtf = 1024;
	public const uint PropId_RecvLaunchTagMsgNtf = 2048;
	public const uint PropID_ClaimRookieAnswerReward = 4096;
	public const uint SPEAKER_ITEM_ID = 277940655;
	public const string FAST_MSG_CLAN_TYPENAME = "clan";
	public const string FAST_MSG_CLANGROUP_TYPENAME = "clanGroup";
	public const string FAST_MSG_GROUP_TYPENAME = "group";
	public const string FAST_MSG_BIGEVENT_TYPENAME = "BigEventMsg";
	public const string FAST_MSG_CHAMPIONSHIPTEAM_TYPENAME = "championshipTeam";
	public const string FAST_MSG_CUPMATCHTEAM_TYPENAEM = "CupMatchTeam";
	public const string FAST_MSG_LUKCY_BUFF_TYPENAEM = "LuckyBuff";
	public const string FAST_MSG_EVO_GUN_SHARE_TYPENAEM = "EVOGunShare";
	public const string FAST_MSG_SQUAD_TREASURE_TEAM_SHARE_TYPENAEM = "SquadTreasureTeamShare";
	public const string FAST_MSG_ROOM_RECRUIT_TYPENAEM = "RoomRecruit";
	public const string FAST_MSG_PRIME_SETSHARE = "PrimeSetShare";
	public const string FAST_MSG_SPECIAL_COLOR = "SpecialColor";
	public const string FAST_MSG_UGC_MAP_SHARE_TYPENAME = "UGCMapShare";
	public const string FAST_MSG_HUD_SHARE_TYPENAME = "HUDShare";
	public const string FAST_MSG_RELAY_MART_DISCOUNT_CODE_SHARE_TYPENAME = "RelayMartDiscountCodeShare";
	public const string FAST_MSG_NEWBIE_DAILY_QUIZ_TYPENAME = "NewbieDailyQuiz";
	public const string FAST_MSG_NEWBIE_TOP_RANK_TYPENAME = "NewbieTopRank";
	public const string FAST_MSG_ROOM_WIN_RATE_TYPENAME = "RoomWinRate";
	private static readonly Dictionary<string, EFastSubMsgType> s_FastSubMsgTypes; // 0x0
	private static readonly Dictionary<uint, string> s_FastSubMsgTypeNames; // 0x8
	public const string PRE_RELEASE_ROOM_TIPS_LOC_KEY = "T_54_M_WS_PRE_ROOMTIPS";
	public const string SPECIAL_MSG_TITLE = "Title";
	public const string SPECIAL_MSG_BUF = "Buf";
	public const string SPECIAL_MSG_STICKER = "Sticker";
	public const string SPECIAL_MSG_LAUNCH_TAG = "LaunchTag";
	private CSVAsyncDataMap<string, WeaponShareSwtich> m_WeaponShareSwitchData; // 0x178
	private const string LOBBY_MESSAGE_PREFIX_CLAN = "TXT_LOBBY_MESSAGE_PREFIX_CLAN";
	private const string LOBBY_MESSAGE_PREFIX_GROUP = "TXT_LOBBY_MESSAGE_PREFIX_GROUP";
	private const string LOBBY_MESSAGE_PREFIX_WHISPER = "TXT_OB10_ZC_CHANNEL_WHISPER";
	private const string LOBBY_MESSAGE_PREFIX_ROOM = "T_12_Z_MESSAGE_PREFIX_ROOM";
	private const string LOBBY_MESSAGE_PREFIX_WORLD = "T_20_P_CHANNEL_W_E";
	private const string LOBBY_EMOJI_MESSAGE = "T_12_A_CHAT_LOBBY_EMOJI";
	private const string LOBBY_FAST_GROUP = "T_20_P_CHANNEL_ENTRANCE_I";
	private const string LOBBY_FAST_CLAN = "T_20_P_CHANNEL_ENTRANCE_R";
	private const string LOBBY_FAST_CLAN_GROUP = "T_20_P_PARTNER_REC";
	private const string LOBYY_TITLE_MESSAGE = "T_40_ZZ_TITLELOBBY";
	private const string LOBBY_MESSAGE_PREFIX_NEWBIE = "T_54_L_TXT_LOBBY_MESSAGE";
	private const ulong NEWBIE_DAILY_QUIZ_SENDER_ID = 0;
	private const uint NEWBIE_DAILY_QUIZ_HEADPIC_ID = 277310915;
	private FastNewbieTopRankMessage m_NewbieTopRankBRMessage; // 0x180
	private FastNewbieTopRankMessage m_NewbieTopRankCSMessage; // 0x188
	private bool m_HasRequestedNewbieTopRankBR; // 0x190
	private bool m_HasRequestedNewbieTopRankCS; // 0x191
	public const string NEWBIE_DAILY_QUIZ_LAST_ANSWER_TS_KEY = "NewbieDailyQuizLastAnswerTs";
	private const string LATEST_MESSAGE_FORMAT = "{0} {1}: {2}";
	private const string STICKY_MESSAGE_COLOR_FORMAT = "[ffd451]{0}[-]";
	private const string LATEST_MESSAGE_FORMAT_NOTITLE = "{0}{1}";
	public const string SENDERNAME_WITHCOLOR = "[FFBA00]{0}:[-]";
	public const string DEFAULT_MESSAGE_WITH_KEY = "DefaultMessageWithKey";
	private HashSet<string> m_SloganSet; // 0x198
	private bool m_IsShowSlogan; // 0x1A0
	private string m_BigEventBannerName; // 0x1A8
	private uint m_WorldChanActivityId; // 0x1B0
	private List<string> m_BufContent; // 0x1B8
	private List<TextMsgReq> m_WaitForSendMsgReq; // 0x1C0
	private UIModelChat.RmtNtfObserver _RmtNtfObserver; // 0x1C8
	private Dictionary<string, MessageInfo> m_OldLastMessage; // 0x1D0
	private Dictionary<string, ulong> m_OldNextShowProfileTime; // 0x1D8
	private bool m_RequestWhisperOfflineMsg; // 0x1E0
	private Dictionary<ulong, bool> m_RequestHistoryMsgDict; // 0x1E8
	private Dictionary<ulong, bool> m_RequestClanHistoryMsgDict; // 0x1F0
	private const string m_OldChatKey = "OldChatKey";
	private const string m_OldChatKeyNotFriend = "OldChatKeyNotFriend";
	private Dictionary<ulong, ulong> m_RequestHistoryMsgIdDict; // 0x1F8
	private Dictionary<ulong, ulong> m_RequestClanHistoryMsgIdDict; // 0x200
	private List<ulong> m_FriendIdList; // 0x208
	private bool m_NeedShowLobbyChatRedTips; // 0x210
	private Dictionary<ulong, MessageInfo> m_LatestMessageDictNoLimit; // 0x218
	private string m_OfflineWhisperChatKey; // 0x220
	private byte m_RequestWhisperOfflineMsgIsValid; // 0x228
	private const byte Flag_ConnectToChatService = 1;
	private const byte Flag_GetFirendList = 2;
	private UIModelChat.IntentRecruitInfo intentRecruitInfo; // 0x230

	// Properties
	public ulong LastNewbieSendTs { get; }
	public List<uint> DefaultMessageTips { get; }
	public List<uint> RoomMessageTips { get; }
	public List<uint> GroupMessageTips { get; }
	public List<uint> OtherMessageTips { get; }
	public int chatGameMode { get; set; }
	public int chatMatchMode { get; set; }
	public int chatMapMode { get; set; }
	public int chatGroupMode { get; set; }
	public ulong LastWorldSendTs { get; }
	public LikeWorldChannelInfo WorldInfo { get; set; }
	public LikeWorldChannelInfo NewbieInfo { get; set; }
	public string EventPushInfoCachedToken { get; set; }
	public ulong MutedTimeStamp { get; set; }
	public uint ChatReportTimes { get; set; }
	public List<ulong> ChatBlockList { get; }
	public List<AccountInfoBasic> ChatBlackAccountInfoList { get; }
	public MessageInfo LatestMessage { get; }
	public MessageInfo LatestClanMessage { get; }
	public List<ChatChannelInfo> ChannelInfoList { get; }
	public HashSet<string> SloganSet { get; }
	public bool IsShowSlogan { get; }
	public string BigEventBannerName { get; }
	public uint WorldChanActivityId { get; }
	public bool NeedShowLobbyChatRedTips { get; }

	// Methods

	// RVA: 0x46FC9D4 Offset: 0x46FC9D4 VA: 0x46FC9D4
	public ulong get_LastNewbieSendTs() { }

	// RVA: 0x46FCA34 Offset: 0x46FCA34 VA: 0x46FCA34
	public List<uint> get_DefaultMessageTips() { }

	// RVA: 0x46FCA94 Offset: 0x46FCA94 VA: 0x46FCA94
	public List<uint> get_RoomMessageTips() { }

	// RVA: 0x46FCAF4 Offset: 0x46FCAF4 VA: 0x46FCAF4
	public List<uint> get_GroupMessageTips() { }

	// RVA: 0x46FCB54 Offset: 0x46FCB54 VA: 0x46FCB54
	public List<uint> get_OtherMessageTips() { }

	// RVA: 0x46FCBB4 Offset: 0x46FCBB4 VA: 0x46FCBB4
	public void set_chatGameMode(int value) { }

	// RVA: 0x46FCC1C Offset: 0x46FCC1C VA: 0x46FCC1C
	public int get_chatGameMode() { }

	// RVA: 0x46FCC7C Offset: 0x46FCC7C VA: 0x46FCC7C
	public void set_chatMatchMode(int value) { }

	// RVA: 0x46FCCE4 Offset: 0x46FCCE4 VA: 0x46FCCE4
	public int get_chatMatchMode() { }

	// RVA: 0x46FCD44 Offset: 0x46FCD44 VA: 0x46FCD44
	public void set_chatMapMode(int value) { }

	// RVA: 0x46FCDAC Offset: 0x46FCDAC VA: 0x46FCDAC
	public int get_chatMapMode() { }

	// RVA: 0x46FCE0C Offset: 0x46FCE0C VA: 0x46FCE0C
	public void set_chatGroupMode(int value) { }

	// RVA: 0x46FCE74 Offset: 0x46FCE74 VA: 0x46FCE74
	public int get_chatGroupMode() { }

	// RVA: 0x46FCED4 Offset: 0x46FCED4 VA: 0x46FCED4
	public ulong get_LastWorldSendTs() { }

	// RVA: 0x46FCF2C Offset: 0x46FCF2C VA: 0x46FCF2C
	public LikeWorldChannelInfo get_WorldInfo() { }

	// RVA: 0x46FCF84 Offset: 0x46FCF84 VA: 0x46FCF84
	public void set_WorldInfo(LikeWorldChannelInfo value) { }

	// RVA: 0x46FCFEC Offset: 0x46FCFEC VA: 0x46FCFEC
	public LikeWorldChannelInfo get_NewbieInfo() { }

	// RVA: 0x46FD044 Offset: 0x46FD044 VA: 0x46FD044
	public void set_NewbieInfo(LikeWorldChannelInfo value) { }

	// RVA: 0x46FD0AC Offset: 0x46FD0AC VA: 0x46FD0AC
	private LikeWorldChannelInfo GetLikeWorldChatInfo(EChannel.ChannelType type) { }

	// RVA: 0x46FD13C Offset: 0x46FD13C VA: 0x46FD13C
	private bool IsUnboundAccount() { }

	// RVA: 0x46FD1E8 Offset: 0x46FD1E8 VA: 0x46FD1E8
	public bool IsWorldChatLevelLocked() { }

	// RVA: 0x46FD2D4 Offset: 0x46FD2D4 VA: 0x46FD2D4
	private static bool IsChatGinReportRegion() { }

	// RVA: 0x46FD4B0 Offset: 0x46FD4B0 VA: 0x46FD4B0
	private void TryAttachChatGinReport(TextMsgReq req) { }

	// RVA: 0x46FD5D8 Offset: 0x46FD5D8 VA: 0x46FD5D8
	public bool IsLikeWorldNormalChatLimited(EChannel.ChannelType type) { }

	// RVA: 0x46FD73C Offset: 0x46FD73C VA: 0x46FD73C
	private bool IsLikeWorldCustomTalkDisabled(EChannel.ChannelType type) { }

	// RVA: 0x46FD818 Offset: 0x46FD818 VA: 0x46FD818
	public bool IsLikeWorldNormalInputForbidden(EChannel.ChannelType type) { }

	// RVA: 0x46FD8A4 Offset: 0x46FD8A4 VA: 0x46FD8A4
	public string get_EventPushInfoCachedToken() { }

	// RVA: 0x46FDA0C Offset: 0x46FDA0C VA: 0x46FDA0C
	protected void set_EventPushInfoCachedToken(string value) { }

	[CompilerGenerated]
	// RVA: 0x46FDB68 Offset: 0x46FDB68 VA: 0x46FDB68
	public ulong get_MutedTimeStamp() { }

	[CompilerGenerated]
	// RVA: 0x46FDB70 Offset: 0x46FDB70 VA: 0x46FDB70
	private void set_MutedTimeStamp(ulong value) { }

	// RVA: 0x46FDB78 Offset: 0x46FDB78 VA: 0x46FDB78
	public uint get_ChatReportTimes() { }

	// RVA: 0x46FDE98 Offset: 0x46FDE98 VA: 0x46FDE98
	private void set_ChatReportTimes(uint value) { }

	// RVA: 0x46FE01C Offset: 0x46FE01C VA: 0x46FE01C
	public List<ulong> get_ChatBlockList() { }

	// RVA: 0x46FE07C Offset: 0x46FE07C VA: 0x46FE07C
	public List<AccountInfoBasic> get_ChatBlackAccountInfoList() { }

	// RVA: 0x46FE0DC Offset: 0x46FE0DC VA: 0x46FE0DC
	public MessageInfo get_LatestMessage() { }

	// RVA: 0x46FE234 Offset: 0x46FE234 VA: 0x46FE234
	public MessageInfo get_LatestClanMessage() { }

	// RVA: 0x46FE2B4 Offset: 0x46FE2B4 VA: 0x46FE2B4
	public bool CanUseCommsChat() { }

	// RVA: 0x46FE30C Offset: 0x46FE30C VA: 0x46FE30C
	private bool CanUseUSCommsChat() { }

	// RVA: 0x46FE3BC Offset: 0x46FE3BC VA: 0x46FE3BC
	private bool CanChatWithWhisperTarget(ulong targetAccountId) { }

	// RVA: 0x46FE420 Offset: 0x46FE420 VA: 0x46FE420
	private bool CanChatWithWhisperTargetByUSAgeCtrl(ulong targetAccountId) { }

	// RVA: 0x46FE164 Offset: 0x46FE164 VA: 0x46FE164
	public bool IsCommsChatChannelRestricted(EChannel.ChannelType channelType) { }

	// RVA: 0x46FE4E4 Offset: 0x46FE4E4 VA: 0x46FE4E4
	public void ClearLastClanMessage() { }

	// RVA: 0x46FE54C Offset: 0x46FE54C VA: 0x46FE54C
	public List<ChatChannelInfo> get_ChannelInfoList() { }

	// RVA: 0x46FE63C Offset: 0x46FE63C VA: 0x46FE63C
	private static Dictionary<uint, string> BuildFastSubMsgTypeNames() { }

	// RVA: 0x46FE8F4 Offset: 0x46FE8F4 VA: 0x46FE8F4
	public static uint GetFastMsgSubType(string typeName) { }

	// RVA: 0x46FE9FC Offset: 0x46FE9FC VA: 0x46FE9FC
	public static string GetFastMsgTypeName(uint subMsgType) { }

	// RVA: 0x46FEAE0 Offset: 0x46FEAE0 VA: 0x46FEAE0
	public bool IsEVOGunShareEnabled() { }

	// RVA: 0x46FEDA8 Offset: 0x46FEDA8 VA: 0x46FEDA8
	public HashSet<string> get_SloganSet() { }

	// RVA: 0x46FEE08 Offset: 0x46FEE08 VA: 0x46FEE08
	public bool get_IsShowSlogan() { }

	// RVA: 0x46FEE68 Offset: 0x46FEE68 VA: 0x46FEE68
	public string get_BigEventBannerName() { }

	// RVA: 0x46FEEC8 Offset: 0x46FEEC8 VA: 0x46FEEC8
	public uint get_WorldChanActivityId() { }

	// RVA: 0x46FEF28 Offset: 0x46FEF28 VA: 0x46FEF28 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46FEF88 Offset: 0x46FEF88 VA: 0x46FEF88 Slot: 4
	public override void Init() { }

	// RVA: 0x46FF5C8 Offset: 0x46FF5C8 VA: 0x46FF5C8 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46FF7D0 Offset: 0x46FF7D0 VA: 0x46FF7D0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4700490 Offset: 0x4700490 VA: 0x4700490
	public void RequestChatBlockPlayersInfo() { }

	// RVA: 0x46FF184 Offset: 0x46FF184 VA: 0x46FF184
	private void ResetContinousChats() { }

	// RVA: 0x46FF394 Offset: 0x46FF394 VA: 0x46FF394
	private void ReadBlockList() { }

	// RVA: 0x4700634 Offset: 0x4700634 VA: 0x4700634
	public void JoinRoom(EChannel.ChannelType type, ulong roomid) { }

	// RVA: 0x4700F88 Offset: 0x4700F88 VA: 0x4700F88
	public void AddRecruit() { }

	// RVA: 0x47010A8 Offset: 0x47010A8 VA: 0x47010A8
	public void AddWhisper(ulong id) { }

	// RVA: 0x4700CF8 Offset: 0x4700CF8 VA: 0x4700CF8
	public ChatChannelInfo GetChannelInfo(EChannel.ChannelType type, ulong id = 0) { }

	// RVA: 0x47012B8 Offset: 0x47012B8 VA: 0x47012B8
	private int SortChannelList(ChatChannelInfo x, ChatChannelInfo y) { }

	// RVA: 0x47018F4 Offset: 0x47018F4 VA: 0x47018F4
	public void AddChannelToOldChannelDic(EChannel.ChannelType type, ulong oldChannelID, ulong newChannelID) { }

	// RVA: 0x4701A04 Offset: 0x4701A04 VA: 0x4701A04
	public void LeaveChannelToJoinNewChannel(LeaveChannelNtf leaveChannelNtf) { }

	// RVA: 0x4701CD8 Offset: 0x4701CD8 VA: 0x4701CD8
	private void UpdateMesGroupId(uint type, ulong oldChannelID) { }

	// RVA: 0x4701FC4 Offset: 0x4701FC4 VA: 0x4701FC4
	public bool LeaveRoom(EChannel.ChannelType type, ulong roomid, bool saveMes = false) { }

	// RVA: 0x4702B50 Offset: 0x4702B50 VA: 0x4702B50
	public void SetLikeWorldChannelID(ulong id, EChannel.ChannelType type) { }

	// RVA: 0x4703394 Offset: 0x4703394 VA: 0x4703394
	public ulong GetWorldChannelID() { }

	// RVA: 0x4703400 Offset: 0x4703400 VA: 0x4703400
	public ulong GetNewbieChannelID() { }

	// RVA: 0x470346C Offset: 0x470346C VA: 0x470346C
	public bool IsNewbieChannelOpen() { }

	// RVA: 0x4703584 Offset: 0x4703584 VA: 0x4703584
	public void ProcessJoinNewbieChannel() { }

	// RVA: 0x470364C Offset: 0x470364C VA: 0x470364C
	public bool HasAnsweredNewbieDailyQuizToday() { }

	// RVA: 0x4703888 Offset: 0x4703888 VA: 0x4703888
	public void MarkNewbieDailyQuizAnsweredToday() { }

	// RVA: 0x470399C Offset: 0x470399C VA: 0x470399C
	public bool CanLoadNewbieDailyQuizMessage() { }

	// RVA: 0x47037C8 Offset: 0x47037C8 VA: 0x47037C8
	private ulong GetNewbieDailyQuizRefreshTimeStamp(ulong timeStamp) { }

	// RVA: 0x4703CDC Offset: 0x4703CDC VA: 0x4703CDC
	public int GetCurrentNewbieDailyQuizDay() { }

	// RVA: 0x4703A28 Offset: 0x4703A28 VA: 0x4703A28
	public RookieAnswer GetCurrentRookieAnswer() { }

	// RVA: 0x4703D7C Offset: 0x4703D7C VA: 0x4703D7C
	public bool RequestClaimRookieAnswerReward(RookieAnswer quizData) { }

	// RVA: 0x4703FC0 Offset: 0x4703FC0 VA: 0x4703FC0
	private MessageInfo BuildNewbieDailyQuizMessage(EChannel.ChannelType type, ulong id) { }

	// RVA: 0x47042F0 Offset: 0x47042F0 VA: 0x47042F0
	private void TryInsertNewbieDailyQuizMessage(EChannel.ChannelType type, ulong id, List<MessageInfo> list) { }

	// RVA: 0x47041F0 Offset: 0x47041F0 VA: 0x47041F0
	private BaseProfileInfo BuildNewbieDailyQuizSenderProfile() { }

	// RVA: 0x4704480 Offset: 0x4704480 VA: 0x4704480
	private MessageInfo BuildNewbieTopRankMessage(EChannel.ChannelType type, ulong id) { }

	// RVA: 0x4704A24 Offset: 0x4704A24 VA: 0x4704A24
	private void TryInsertNewbieTopRankMessage(EChannel.ChannelType type, ulong id, List<MessageInfo> list) { }

	// RVA: 0x47003B0 Offset: 0x47003B0 VA: 0x47003B0
	public void ResetNewbieTopRankCache() { }

	// RVA: 0x470469C Offset: 0x470469C VA: 0x470469C
	public bool CanLoadNewbieTopRankMessage() { }

	// RVA: 0x4704728 Offset: 0x4704728 VA: 0x4704728
	private ERankingPointsDeltaType GetCurrentNewbieTopRankRequestType() { }

	// RVA: 0x4704858 Offset: 0x4704858 VA: 0x4704858
	private FastNewbieTopRankMessage GetCachedNewbieTopRankMessage(ERankingPointsDeltaType requestType) { }

	// RVA: 0x47048E8 Offset: 0x47048E8 VA: 0x47048E8
	private void RequestTopNewbieRankingPointsDelta(ERankingPointsDeltaType requestType) { }

	// RVA: 0x4704BB4 Offset: 0x4704BB4 VA: 0x4704BB4
	public void OnRecvTopNewbieRankingPointsDeltaNtf(TopNewbieRankingPointsDeltaNtf ntf) { }

	// RVA: 0x4704EC0 Offset: 0x4704EC0 VA: 0x4704EC0
	private void TryRefreshNewbieTopRankMessage() { }

	// RVA: 0x4704C60 Offset: 0x4704C60 VA: 0x4704C60
	private FastNewbieTopRankMessage ConvertTopNewbieRankingPointsDeltaMessage(TopNewbieRankingPointsDeltaNtf ntf) { }

	// RVA: 0x4705138 Offset: 0x4705138 VA: 0x4705138
	public bool IsWorldChannelOpen() { }

	// RVA: 0x47051EC Offset: 0x47051EC VA: 0x47051EC
	public bool IsSocialChannelOpen() { }

	// RVA: 0x4705260 Offset: 0x4705260 VA: 0x4705260
	public void ProcessJoinWorldChannel() { }

	// RVA: 0x470531C Offset: 0x470531C VA: 0x470531C
	public bool CorrectMessageContent(string msg, out string result) { }

	[IDTag(3)]
	// RVA: 0x4705530 Offset: 0x4705530 VA: 0x4705530
	public bool SendMessage(EChannel.ChannelType type, string content, EChannel.MsgType msgType = 0, ulong accountID = 0, float deltaCD = 0, EFastSubMsgType subMsgType = 0) { }

	// RVA: 0x4702FB4 Offset: 0x4702FB4 VA: 0x4702FB4
	public void CheckCanSendLuckyBuffChat() { }

	// RVA: 0x4705998 Offset: 0x4705998 VA: 0x4705998
	public bool DebugAutoSendLuckyBuffChat() { }

	// RVA: 0x470579C Offset: 0x470579C VA: 0x470579C
	private bool AutoSendLuckyBuffChat() { }

	// RVA: 0x4705BF4 Offset: 0x4705BF4 VA: 0x4705BF4
	public bool SendEVOGunShareChat(EChannel.ChannelType channelType, uint shareWeaponSkinId) { }

	// RVA: 0x4706120 Offset: 0x4706120 VA: 0x4706120
	public bool SendSquadTreasureTeamShareChat(EChannel.ChannelType channelType, ulong accountId, ulong shareGroupId) { }

	// RVA: 0x4706644 Offset: 0x4706644 VA: 0x4706644
	public bool SendRelayMartDiscountCodeShareChat(EChannel.ChannelType channelType, ulong accountId, string shareDiscountCode, float deltaCD = 0) { }

	// RVA: 0x4706874 Offset: 0x4706874 VA: 0x4706874
	public void SendRoomRecruitChat() { }

	// RVA: 0x4706BE8 Offset: 0x4706BE8 VA: 0x4706BE8
	public bool SendUGCMapShareChat(ulong accountID, string workshopCode, bool ignoreSendCD) { }

	// RVA: 0x4706EFC Offset: 0x4706EFC VA: 0x4706EFC
	public bool SendHUDShareChat(EChannel.ChannelType channelType, ulong accountId, string shareCode, bool ignoreSendCD = false) { }

	// RVA: 0x4707468 Offset: 0x4707468 VA: 0x4707468
	public bool SendGroupTitleMessage() { }

	// RVA: 0x47076EC Offset: 0x47076EC VA: 0x47076EC
	public bool SendGroupLaunchTagMessage() { }

	// RVA: 0x47078A4 Offset: 0x47078A4 VA: 0x47078A4
	public bool SendFastGroupInvite(EChannel.ChannelType channel) { }

	// RVA: 0x4707C54 Offset: 0x4707C54 VA: 0x4707C54
	public bool SendFastClanInvite(ClanInfo clanInfo) { }

	// RVA: 0x47081EC Offset: 0x47081EC VA: 0x47081EC
	public bool DebugSendFastClanInvite(ClanInfo clanInfo) { }

	// RVA: 0x47085DC Offset: 0x47085DC VA: 0x47085DC
	public bool SendFastChampionshipTeamInvite(EChannel.ChannelType channel, uint championshipType, uint championshipID) { }

	// RVA: 0x470875C Offset: 0x470875C VA: 0x470875C
	public bool SendFastCupMatchTeamInvite(EChannel.ChannelType channel, uint type, uint id) { }

	// RVA: 0x47088FC Offset: 0x47088FC VA: 0x47088FC
	public bool SendBigEventMsg(string msg, EChannel.ChannelType channel, ulong accountID = 0) { }

	[IDTag(4)]
	// RVA: 0x4708A4C Offset: 0x4708A4C VA: 0x4708A4C
	public bool SendMessage(EChannel.ChannelType type, string content, EChannel.MsgType msgType = 0) { }

	[IDTag(2)]
	// RVA: 0x4706ADC Offset: 0x4706ADC VA: 0x4706ADC
	public bool SendMessage(EChannel.ChannelType type, string content, EChannel.MsgType msgType, EFastSubMsgType subMsgType) { }

	// RVA: 0x4708AE0 Offset: 0x4708AE0 VA: 0x4708AE0
	public bool SendStickerMessage(EChannel.ChannelType type, ulong channelID, string stickerString, bool checkBuy = true) { }

	[IDTag(1)]
	// RVA: 0x470566C Offset: 0x470566C VA: 0x470566C
	public bool SendMessage(EChannel.ChannelType type, ulong channelID, string content, EChannel.MsgType msgType = 0, bool checkFriend = true, float deltaCD = 0, bool showWhisperFailTips = true, bool ignoreCDTips = false, bool ignoreWorldLimit = false, bool ignoreSendCD = false, string extraInfo = "", ESpecialChatModeForm chatForm = 0, EFastSubMsgType subMsgType = 0) { }

	[IDTag(0)]
	// RVA: 0x4708DF4 Offset: 0x4708DF4 VA: 0x4708DF4
	public bool SendMessage(EChannel.ChannelType type, ulong channelID, string content, ref bool isSentInGameMsg, EChannel.MsgType msgType = 0, bool checkFriend = true, float deltaCD = 0, bool showWhisperFailTips = true, bool ignoreCDTips = false, bool ignoreWorldLimit = false, bool ignoreSendCD = false, string extraInfo = "", ESpecialChatModeForm chatForm = 0, EFastSubMsgType subMsgType = 0) { }

	// RVA: 0x470A254 Offset: 0x470A254 VA: 0x470A254
	private bool SendMessageToChannel(EChannel.ChannelType type, bool isSticker, TextMsgReq req) { }

	// RVA: 0x470AA00 Offset: 0x470AA00 VA: 0x470AA00
	public bool SendPendingTitleMsgReq() { }

	// RVA: 0x470AB40 Offset: 0x470AB40 VA: 0x470AB40
	public void ClearBufContent() { }

	// RVA: 0x4701570 Offset: 0x4701570 VA: 0x4701570
	public List<MessageInfo> GetChannelMessageListContainOldChat(EChannel.ChannelType type, ulong id) { }

	// RVA: 0x4702E1C Offset: 0x4702E1C VA: 0x4702E1C
	public List<MessageInfo> GetChannelMessageList(EChannel.ChannelType type, ulong id) { }

	// RVA: 0x470AC00 Offset: 0x470AC00 VA: 0x470AC00
	public MessageInfo GetLatestMessage(EChannel.ChannelType type, ulong id) { }

	// RVA: 0x470AD18 Offset: 0x470AD18 VA: 0x470AD18
	public void RecvNewMessageList(TextMsgReq info) { }

	// RVA: 0x470B4E8 Offset: 0x470B4E8 VA: 0x470B4E8
	public static bool IsPreReleaseRoomTipsMessage(MessageInfo messageInfo) { }

	// RVA: 0x470B598 Offset: 0x470B598 VA: 0x470B598
	public void InjectLocalPreReleaseRoomTips(RoomInfo roomInfo) { }

	// RVA: 0x470BA10 Offset: 0x470BA10 VA: 0x470BA10
	public void InjectLocalRoomWinRateMessage(RoomInfo roomInfo, RoomWinRateModeData data) { }

	// RVA: 0x470B814 Offset: 0x470B814 VA: 0x470B814
	private BaseProfileInfo BuildRoomWinRateSenderProfile(ulong ownerId, string ownerName, RoomPlayerInfo ownerInfo) { }

	// RVA: 0x470BCA8 Offset: 0x470BCA8 VA: 0x470BCA8
	private BadgeInfo BuildProtoBadgeInfo(BadgeInfo badgeInfo) { }

	// RVA: 0x470BD7C Offset: 0x470BD7C VA: 0x470BD7C
	private PrimePrivilegeDetail BuildProtoPrimePrivilegeDetail(PrimePrivilegeDetail primeInfo) { }

	// RVA: 0x470BF30 Offset: 0x470BF30 VA: 0x470BF30
	private bool CheckMsgNeedBlocked(MessageInfo info) { }

	// RVA: 0x470C098 Offset: 0x470C098 VA: 0x470C098
	private void ProcessMessageShowTips(MessageInfo info) { }

	// RVA: 0x470C4A8 Offset: 0x470C4A8 VA: 0x470C4A8
	private ulong ProcessRecveId(MessageInfo info) { }

	// RVA: 0x470C5BC Offset: 0x470C5BC VA: 0x470C5BC
	private bool TryGetMixGroupReceipt(string extraInfo, out int reason, out ulong groupId) { }

	// RVA: 0x470C840 Offset: 0x470C840 VA: 0x470C840
	private bool ProcessWhisperInfoSuccess(MessageInfo info, ulong recvId = 0) { }

	// RVA: 0x470AF48 Offset: 0x470AF48 VA: 0x470AF48
	private void ProcessMessage(MessageInfo info) { }

	// RVA: 0x470DA3C Offset: 0x470DA3C VA: 0x470DA3C
	private void ProcessMessageIsNeedHide(MessageInfo info) { }

	// RVA: 0x470F054 Offset: 0x470F054 VA: 0x470F054
	private void ProcessBRAntiAddictionFilter(MessageInfo info) { }

	// RVA: 0x470F220 Offset: 0x470F220 VA: 0x470F220
	private void ProcessBRFilterWhisper(MessageInfo info, UIModelAntiAddiction antiAddictionModel) { }

	// RVA: 0x470F41C Offset: 0x470F41C VA: 0x470F41C
	private void ProcessBRFilterGroup(MessageInfo info, UIModelAntiAddiction antiAddictionModel) { }

	// RVA: 0x470F618 Offset: 0x470F618 VA: 0x470F618
	private void ProcessBRFilterPublic(MessageInfo info, UIModelAntiAddiction antiAddictionModel) { }

	// RVA: 0x470E1C4 Offset: 0x470E1C4 VA: 0x470E1C4
	private bool AddNewMessageToList(ulong id, MessageInfo info) { }

	// RVA: 0x470D6EC Offset: 0x470D6EC VA: 0x470D6EC
	public void SetWhisperUnread(ulong whisperID, bool hasUnreadTip) { }

	// RVA: 0x470FC38 Offset: 0x470FC38 VA: 0x470FC38
	public int GetWhisperUnread(ulong whisperID) { }

	// RVA: 0x470C280 Offset: 0x470C280 VA: 0x470C280
	public void SetSquadUnread(ulong channelID, EChannel.ChannelType channelType, bool hasUnreadTip) { }

	// RVA: 0x470FD24 Offset: 0x470FD24 VA: 0x470FD24
	public int GetSquadUnRead(ulong channelID, EChannel.ChannelType channelType) { }

	// RVA: 0x470FE24 Offset: 0x470FE24 VA: 0x470FE24
	public void ResendMessage(MessageInfo resendInfo) { }

	// RVA: 0x470F8DC Offset: 0x470F8DC VA: 0x470F8DC
	private void SetMessageProfileState(MessageInfo info, ChatChannelInfo channelInfo, bool addPrivateWarning) { }

	// RVA: 0x470FEEC Offset: 0x470FEEC VA: 0x470FEEC
	public void UpdateLastMesGroupId(ulong oldChannelID, ulong newChannelID) { }

	// RVA: 0x470299C Offset: 0x470299C VA: 0x470299C
	public void RemoveLastMessage(ulong channelID, EChannel.ChannelType channelType) { }

	// RVA: 0x470DFD4 Offset: 0x470DFD4 VA: 0x470DFD4
	public void AddNewGroupRecuitMessage(MessageInfo info) { }

	// RVA: 0x4710148 Offset: 0x4710148 VA: 0x4710148
	private bool BlockGroupRecruitMsg(MessageInfo info) { }

	// RVA: 0x4710510 Offset: 0x4710510 VA: 0x4710510
	public void JoinRecruit(MessageInfo recruitData, bool fromWorldChannel) { }

	// RVA: 0x4711CB8 Offset: 0x4711CB8 VA: 0x4711CB8
	private EGroup.InviteChannelType GetInviteChannel(EChannel.ChannelType type) { }

	// RVA: 0x4711D40 Offset: 0x4711D40 VA: 0x4711D40
	public void RemoveQuickAddFriendMessageInfo(EChannel.ChannelType type, ulong id, ulong senderId) { }

	// RVA: 0x47120D4 Offset: 0x47120D4 VA: 0x47120D4
	public void SendEventLog() { }

	// RVA: 0x47122AC Offset: 0x47122AC VA: 0x47122AC
	public void SendWhisperEventLog() { }

	// RVA: 0x47123CC Offset: 0x47123CC VA: 0x47123CC
	public string RemoveColorAttribute(string content) { }

	// RVA: 0x4712620 Offset: 0x4712620 VA: 0x4712620
	public void AddToBlockList(ulong userid, string name) { }

	// RVA: 0x4712AC4 Offset: 0x4712AC4 VA: 0x4712AC4
	public void DeleteFromBlockList(ulong userid) { }

	// RVA: 0x47128D4 Offset: 0x47128D4 VA: 0x47128D4
	private void SaveBlockList() { }

	// RVA: 0x470BFB8 Offset: 0x470BFB8 VA: 0x470BFB8
	public bool IsBlocked(ulong userid) { }

	// RVA: 0x4712D6C Offset: 0x4712D6C VA: 0x4712D6C
	public void BuySticker(uint itemID) { }

	// RVA: 0x47102B8 Offset: 0x47102B8 VA: 0x47102B8
	public bool IsRecruitOverSelfRank(uint gameMode, uint reqMinRank, uint reqMaxRank, uint matchMode) { }

	// RVA: 0x4712FA4 Offset: 0x4712FA4 VA: 0x4712FA4
	public bool EnableReportChat() { }

	// RVA: 0x470A1B4 Offset: 0x470A1B4 VA: 0x470A1B4
	public bool IsMuted() { }

	// RVA: 0x4713058 Offset: 0x4713058 VA: 0x4713058
	public void SetMutedTime(long timeToLive) { }

	// RVA: 0x471314C Offset: 0x471314C VA: 0x471314C
	public void ReportChat(MessageInfo reportedMsg, List<string> reportedMsgList, uint reason) { }

	// RVA: 0x47134D0 Offset: 0x47134D0 VA: 0x47134D0
	public void ReportEventPushInfo(bool force = false) { }

	// RVA: 0x4713FEC Offset: 0x4713FEC VA: 0x4713FEC Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x471408C Offset: 0x471408C VA: 0x471408C
	private void OnRmtNtfTokenRecved(string token) { }

	// RVA: 0x4713644 Offset: 0x4713644 VA: 0x4713644
	private void _ReportEventPushInfo(string token) { }

	// RVA: 0x4714218 Offset: 0x4714218 VA: 0x4714218
	public void ReportOTPChangeEventPushInfo(EEventPush.EventPushType pushType) { }

	// RVA: 0x4713CA0 Offset: 0x4713CA0 VA: 0x4713CA0
	public void ReportRevokeEventPushToken() { }

	// RVA: 0x4702AD8 Offset: 0x4702AD8 VA: 0x4702AD8
	public static ETipsType ChannelType2TipsType(EChannel.ChannelType cType) { }

	// RVA: 0x4714630 Offset: 0x4714630 VA: 0x4714630
	public static EChannel.ChannelType TipsType2ChannelType(ETipsType eType) { }

	// RVA: 0x47146B4 Offset: 0x47146B4 VA: 0x47146B4
	public void RequestSloganAndBanner() { }

	// RVA: 0x47148B0 Offset: 0x47148B0 VA: 0x47148B0
	public bool get_NeedShowLobbyChatRedTips() { }

	// RVA: 0x4714930 Offset: 0x4714930 VA: 0x4714930
	private void SetOldMessageProfileState(MessageInfo info, ChatChannelInfo channelInfo) { }

	// RVA: 0x4714C74 Offset: 0x4714C74 VA: 0x4714C74
	private void ClearOldMessageProfileState(ChatChannelInfo channelInfo) { }

	// RVA: 0x4714E44 Offset: 0x4714E44 VA: 0x4714E44
	public void ConnectToChatService() { }

	// RVA: 0x4714EA8 Offset: 0x4714EA8 VA: 0x4714EA8
	public void GetGetFirendList() { }

	// RVA: 0x4714F08 Offset: 0x4714F08 VA: 0x4714F08
	public void TryRequestWhisperOfflineMsg() { }

	// RVA: 0x47154AC Offset: 0x47154AC VA: 0x47154AC
	public void OnRecvChatOfflineMsgNtf(OfflineMessageNtf offlineMsgNtf) { }

	// RVA: 0x47167C4 Offset: 0x47167C4 VA: 0x47167C4
	public void OnWhisperItemClickToRequestWhisperHistoryMsg(EChannel.ChannelType channelType, ulong id) { }

	// RVA: 0x4716B94 Offset: 0x4716B94 VA: 0x4716B94
	public void RequestClanHistoryMsg(ulong clanId) { }

	// RVA: 0x47172B4 Offset: 0x47172B4 VA: 0x47172B4
	public bool CanRequestClanHistoryMsg(ulong clanId = 0) { }

	// RVA: 0x4717518 Offset: 0x4717518 VA: 0x4717518
	public void TryRequestCurrentClanHistoryMsg() { }

	// RVA: 0x4717868 Offset: 0x4717868 VA: 0x4717868
	public void OnRecvChatHistoryMsgNtf(HistoryMessageNtf historyMsgNtf) { }

	// RVA: 0x4716B2C Offset: 0x4716B2C VA: 0x4716B2C
	private bool IsContainHistoryMessageType(EChannel.ChannelType channelType) { }

	// RVA: 0x471669C Offset: 0x471669C VA: 0x471669C
	private bool IsContainOfflineMessageType(EChannel.ChannelType channelType) { }

	// RVA: 0x4700E50 Offset: 0x4700E50 VA: 0x4700E50
	private ulong GetClanMsgId(ulong clanId) { }

	// RVA: 0x470D8C4 Offset: 0x470D8C4 VA: 0x470D8C4
	private void UpdateLatestMessageDictNoLimit(MessageInfo info) { }

	// RVA: 0x4718358 Offset: 0x4718358 VA: 0x4718358
	public void UpdateFriendIdList() { }

	// RVA: 0x46FFDCC Offset: 0x46FFDCC VA: 0x46FFDCC
	private void UpdateMessageId() { }

	// RVA: 0x47185F4 Offset: 0x47185F4 VA: 0x47185F4
	public void OnPlayerPrefsUtilSave() { }

	// RVA: 0x470A708 Offset: 0x470A708 VA: 0x470A708
	private void LogEventTypeWhisperChat(TextMsgReq req) { }

	// RVA: 0x470EE4C Offset: 0x470EE4C VA: 0x470EE4C
	private void CachedMinorChatReport(MessageInfo info) { }

	// RVA: 0x4718654 Offset: 0x4718654 VA: 0x4718654
	public void SetIntenRecruitInfo(bool world, bool clan, uint rankLimit, string groupTag, uint rankMaxLimit, bool hasMapBonus = false, bool newbie = false) { }

	// RVA: 0x4700430 Offset: 0x4700430 VA: 0x4700430
	public void ClearIntenRecruitInfo() { }

	// RVA: 0x471878C Offset: 0x471878C VA: 0x471878C
	public bool SendIntentRecruit() { }

	// RVA: 0x4700C88 Offset: 0x4700C88 VA: 0x4700C88
	public bool IsSquadChannel(EChannel.ChannelType type) { }

	// RVA: 0x4718E54 Offset: 0x4718E54 VA: 0x4718E54
	public string GetMessageText(MessageInfo showInfo, bool noTitle = false, bool maskSenderName = false) { }

	// RVA: 0x4719544 Offset: 0x4719544 VA: 0x4719544
	public uint GetCurrentPageByMessageTips(List<uint> tips, EChannel.ChannelType defaultChannel) { }

	// RVA: 0x470A658 Offset: 0x470A658 VA: 0x470A658
	public void RecordInGameMessageTS() { }

	// RVA: 0x4719744 Offset: 0x4719744 VA: 0x4719744
	public void RecordInGameTextChatTS(JKAFGAMPHLB chatType = 3) { }

	// RVA: 0x471983C Offset: 0x471983C VA: 0x471983C
	public void ClearInGameMessageTS() { }

	// RVA: 0x4719894 Offset: 0x4719894 VA: 0x4719894
	public void ClearInGameTextChatTS() { }

	// RVA: 0x4709E08 Offset: 0x4709E08 VA: 0x4709E08
	public bool IsInGameMsgInCD() { }

	// RVA: 0x47198EC Offset: 0x47198EC VA: 0x47198EC
	public bool IsInGameTextChatInCD(JKAFGAMPHLB chatType = 3) { }

	// RVA: 0x4719A38 Offset: 0x4719A38 VA: 0x4719A38
	public long GetInGameTextChatCD(JKAFGAMPHLB chatType = 3) { }

	// RVA: 0x4719B8C Offset: 0x4719B8C VA: 0x4719B8C
	public bool SendInGameSticker(ChatStickerData stickerData) { }

	// RVA: 0x4719F98 Offset: 0x4719F98 VA: 0x4719F98
	private bool IsGiveMeFiveSticker(ChatStickerData stickerData) { }

	// RVA: 0x4709F08 Offset: 0x4709F08 VA: 0x4709F08
	public bool SendInGameMsgTrainingMode(string msg) { }

	// RVA: 0x471A068 Offset: 0x471A068 VA: 0x471A068
	public void SendInGameTextChat(string msg, JKAFGAMPHLB chatType = 3, MBMGNEHNEAG msgType = 0) { }

	// RVA: 0x471A4A4 Offset: 0x471A4A4 VA: 0x471A4A4
	public void .ctor() { }

	// RVA: 0x471B69C Offset: 0x471B69C VA: 0x471B69C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x471BA9C Offset: 0x471BA9C VA: 0x471BA9C
	private void <RequestChatBlockPlayersInfo>b__197_0(List<AccountInfoBasic> accountInfos) { }

	[CompilerGenerated]
	// RVA: 0x471BB24 Offset: 0x471BB24 VA: 0x471BB24
	private void <RequestClaimRookieAnswerReward>b__220_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x471BD80 Offset: 0x471BD80 VA: 0x471BD80
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x471BD88 Offset: 0x471BD88 VA: 0x471BD88
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x471BD90 Offset: 0x471BD90 VA: 0x471BD90
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x471BD98 Offset: 0x471BD98 VA: 0x471BD98
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RmtNtfObserver : RemoteNotificationManager.IRmtNtfObserver // TypeDefIndex: 25520
{

	// Fields
	private UIModelChat _Chat; // 0x10

	// Methods

	// RVA: 0x473F74C Offset: 0x473F74C VA: 0x473F74C
	public void .ctor(UIModelChat chat) { }

	// RVA: 0x473F780 Offset: 0x473F780 VA: 0x473F780 Slot: 4
	public void OnTokenReceived(string token) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IntentRecruitInfo // TypeDefIndex: 25521
{

	// Fields
	public bool m_ToWorld; // 0x10
	public bool m_ToClan; // 0x11
	public bool m_ToNewbie; // 0x12
	public uint m_RankLimit; // 0x14
	public string m_GroupTag; // 0x18
	public uint m_RankMaxLimit; // 0x20
	public bool m_HasMapBonus; // 0x24

	// Methods

	// RVA: 0x473F7F4 Offset: 0x473F7F4 VA: 0x473F7F4
	public void .ctor(bool world, bool clan, uint rankLimit, string groupTag, uint rankMaxLimit, bool hasMapBonus = false, bool newbie = false) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25522
{

	// Fields
	public static readonly UIModelChat.<>c <>9; // 0x0
	public static Func<WeaponShareSwtich, string> <>9__157_0; // 0x8
	public static Action<HttpErrorCode, object> <>9__321_0; // 0x10
	public static Comparison<TextMsgReq> <>9__348_0; // 0x18
	public static Comparison<TextMsgReq> <>9__353_0; // 0x20
	public static Comparison<MessageInfo> <>9__353_1; // 0x28

	// Methods

	// RVA: 0x473F874 Offset: 0x473F874 VA: 0x473F874
	private static void .cctor() { }

	// RVA: 0x473F8D8 Offset: 0x473F8D8 VA: 0x473F8D8
	public void .ctor() { }

	// RVA: 0x473F8E0 Offset: 0x473F8E0 VA: 0x473F8E0
	internal string <IsEVOGunShareEnabled>b__157_0(WeaponShareSwtich value) { }

	// RVA: 0x473F918 Offset: 0x473F918 VA: 0x473F918
	internal void <ReportRevokeEventPushToken>b__321_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x473F9EC Offset: 0x473F9EC VA: 0x473F9EC
	internal int <OnRecvChatOfflineMsgNtf>b__348_0(TextMsgReq a, TextMsgReq b) { }

	// RVA: 0x473FA18 Offset: 0x473FA18 VA: 0x473FA18
	internal int <OnRecvChatHistoryMsgNtf>b__353_0(TextMsgReq a, TextMsgReq b) { }

	// RVA: 0x473FA44 Offset: 0x473FA44 VA: 0x473FA44
	internal int <OnRecvChatHistoryMsgNtf>b__353_1(MessageInfo a, MessageInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass203_0 // TypeDefIndex: 25523
{

	// Fields
	public EChannel.ChannelType type; // 0x10
	public ulong id; // 0x18

	// Methods

	// RVA: 0x473FA70 Offset: 0x473FA70 VA: 0x473FA70
	public void .ctor() { }

	// RVA: 0x473FA78 Offset: 0x473FA78 VA: 0x473FA78
	internal bool <GetChannelInfo>b__0(ChatChannelInfo x) { }

	// RVA: 0x473FA9C Offset: 0x473FA9C VA: 0x473FA9C
	internal bool <GetChannelInfo>b__1(ChatChannelInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass268_0 // TypeDefIndex: 25524
{

	// Fields
	public MessageInfo recvInfo; // 0x10

	// Methods

	// RVA: 0x473FAD8 Offset: 0x473FAD8 VA: 0x473FAD8
	public void .ctor() { }

	// RVA: 0x473FAE0 Offset: 0x473FAE0 VA: 0x473FAE0
	internal bool <RecvNewMessageList>b__0(MessageInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass298_0 // TypeDefIndex: 25525
{

	// Fields
	public FastClanInvite clan; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x473FB10 Offset: 0x473FB10 VA: 0x473FB10
	public void .ctor() { }

	// RVA: 0x473FB18 Offset: 0x473FB18 VA: 0x473FB18
	internal void <JoinRecruit>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass300_0 // TypeDefIndex: 25526
{

	// Fields
	public ulong senderId; // 0x10
	public ulong id; // 0x18
	public EChannel.ChannelType type; // 0x20

	// Methods

	// RVA: 0x473FBB4 Offset: 0x473FBB4 VA: 0x473FBB4
	public void .ctor() { }

	// RVA: 0x473FBBC Offset: 0x473FBBC VA: 0x473FBBC
	internal bool <RemoveQuickAddFriendMessageInfo>b__0(MessageInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass308_0 // TypeDefIndex: 25527
{

	// Fields
	public UIModelChat <>4__this; // 0x10
	public uint itemID; // 0x18

	// Methods

	// RVA: 0x473FC14 Offset: 0x473FC14 VA: 0x473FC14
	public void .ctor() { }

	// RVA: 0x473FC1C Offset: 0x473FC1C VA: 0x473FC1C
	internal void <BuySticker>b__0(HttpErrorCode errorcode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass319_0 // TypeDefIndex: 25528
{

	// Fields
	public UIModelChat <>4__this; // 0x10
	public string token; // 0x18

	// Methods

	// RVA: 0x473FD38 Offset: 0x473FD38 VA: 0x473FD38
	public void .ctor() { }

	// RVA: 0x473FD40 Offset: 0x473FD40 VA: 0x473FD40
	internal void <_ReportEventPushInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass320_0 // TypeDefIndex: 25529
{

	// Fields
	public EEventPush.EventPushType pushType; // 0x10

	// Methods

	// RVA: 0x473FE54 Offset: 0x473FE54 VA: 0x473FE54
	public void .ctor() { }

	// RVA: 0x473FE5C Offset: 0x473FE5C VA: 0x473FE5C
	internal void <ReportOTPChangeEventPushInfo>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass361_0 // TypeDefIndex: 25530
{

	// Fields
	public TextMsgReq req; // 0x10

	// Methods

	// RVA: 0x473FF9C Offset: 0x473FF9C VA: 0x473FF9C
	public void .ctor() { }

	// RVA: 0x473FFA4 Offset: 0x473FFA4 VA: 0x473FFA4
	internal bool <LogEventTypeWhisperChat>b__0(EventLogger.EventTypeWhisperChatItem x) { }
}

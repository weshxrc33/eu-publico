// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelClanTrend : UIBaseModel // TypeDefIndex: 25626
{

	// Fields
	private List<ClanHighLightInfo> m_ClanHighLightInfo; // 0x20
	private List<ClanTrendMsgInfo> m_ClanTrendMsgInfo; // 0x28
	private List<MessageInfo> m_ClanMessageInfoList; // 0x30
	private const uint REQUESTTRENDINFOTIMEDETAL = 180;
	private ulong m_LastRequestTrendInfoTimeStamp; // 0x38
	private uint m_ReplyErrorReqTrendTimes; // 0x40
	private const uint MAX_REQTRENDINFOBYREPLYERRORTIMES = 10;
	private const uint REPLYMSGPROTODETALTIME = 5;
	private const uint MODIFYANNOUNCEMENTDETAL = 60;
	private ulong m_LastReplyInfoReqTimeStamp; // 0x48
	private ulong m_LastLikeHLMemberTimeStamp; // 0x50
	public const string LASTOPENCLANPAGESHOWTIMESTAMP = "LASTOPENCLANPAGESHOWTIMESTAMP_";
	public const string LOBBY_CLAN_NOTICE_REFRESH = "LOBBY_CLAN_NOTICE_REFRESH_{0}";
	public const uint CS_RANK_MODE_TYPE = 6;
	private ulong m_LastModifyAnnounceDateTime; // 0x58
	private Dictionary<ulong, ClanTrendMsgInfo> m_ClanMsgReplyDict; // 0x60
	public const uint PropID_ClanTendInfoRefresh = 2;
	public const uint PropID_ClanTrendMemberTrendReplyRefresh = 4;
	public const uint PropID_ClanTrendHLMemberLikeRefresh = 8;

	// Methods

	// RVA: 0x474C0E8 Offset: 0x474C0E8 VA: 0x474C0E8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x474C148 Offset: 0x474C148 VA: 0x474C148
	public List<ClanHighLightInfo> GetClanHLMemberInfos() { }

	// RVA: 0x474C1A0 Offset: 0x474C1A0 VA: 0x474C1A0
	public uint GetEffectiveHLMemberNum() { }

	// RVA: 0x474C414 Offset: 0x474C414 VA: 0x474C414
	public uint GetEffectiveTrendMemberTrendNum() { }

	// RVA: 0x474C6AC Offset: 0x474C6AC VA: 0x474C6AC
	public List<ClanTrendMsgInfo> GetClanTrendMemberInfos() { }

	// RVA: 0x474C70C Offset: 0x474C70C VA: 0x474C70C
	public List<MessageInfo> GetTrendMessageInfo() { }

	// RVA: 0x474C880 Offset: 0x474C880 VA: 0x474C880
	public List<MessageInfo> GetMainPageTrendMessageInfo(uint limitNumber) { }

	// RVA: 0x474CB1C Offset: 0x474CB1C VA: 0x474CB1C
	public void AddMessageInfo(MessageInfo mess) { }

	// RVA: 0x474CD90 Offset: 0x474CD90 VA: 0x474CD90
	public void RemoveQuickAddFriendMessageInfo(EChannel.ChannelType type, ulong id, ulong senderId) { }

	// RVA: 0x474CF18 Offset: 0x474CF18 VA: 0x474CF18
	public void RefreshMessageList() { }

	// RVA: 0x474D5B0 Offset: 0x474D5B0 VA: 0x474D5B0
	private void SetMessageProfileState() { }

	// RVA: 0x474CCB8 Offset: 0x474CCB8 VA: 0x474CCB8
	private void SetMessageProfileStateInternal(MessageInfo lastMessage, MessageInfo curMessage) { }

	// RVA: 0x474D6A0 Offset: 0x474D6A0 VA: 0x474D6A0
	public void RefreshTrendInfoMsgShowState() { }

	// RVA: 0x474D83C Offset: 0x474D83C VA: 0x474D83C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x474D8B4 Offset: 0x474D8B4 VA: 0x474D8B4
	public void InitClanTrendInfo() { }

	// RVA: 0x474D9F4 Offset: 0x474D9F4 VA: 0x474D9F4
	public void RequestAddNewReactToTrendMessgae(uint emojiId, ulong clanMsgId) { }

	// RVA: 0x474569C Offset: 0x474569C VA: 0x474569C
	public void RequestClanTrendInfo(bool forceRefresh = false) { }

	// RVA: 0x474DD8C Offset: 0x474DD8C VA: 0x474DD8C
	private List<ClanHighLightInfo> ModifyClanHighLightInfo(List<ClanHighLightInfo> originHLInfo) { }

	// RVA: 0x474E108 Offset: 0x474E108 VA: 0x474E108
	private void InitClanMsgReplyInfoShowState(List<ClanMsgInfo> ClanTrendInfo) { }

	// RVA: 0x474E548 Offset: 0x474E548 VA: 0x474E548
	public void RefreshClanMsgInfoNewReplyInfo(ulong msgId, uint emojiId) { }

	// RVA: 0x474E64C Offset: 0x474E64C VA: 0x474E64C
	public ClanTrendMsgInfo GetTendMsgInfosByTrendMsgId(ulong msgId) { }

	// RVA: 0x474E710 Offset: 0x474E710 VA: 0x474E710
	public ClanHighLightInfo GetClanHighLightInfoBeforeLastOpenTime() { }

	// RVA: 0x474EA00 Offset: 0x474EA00 VA: 0x474EA00
	public ClanTrendMsgInfo GetClanTrendMsgInfoBeforeLastOpenTime() { }

	// RVA: 0x474ED0C Offset: 0x474ED0C VA: 0x474ED0C
	public ulong GetLastModifyAnnouncementDateStampTime() { }

	// RVA: 0x474EDD8 Offset: 0x474EDD8 VA: 0x474EDD8
	public void SetLastOpenClanTime() { }

	// RVA: 0x474EF1C Offset: 0x474EF1C VA: 0x474EF1C
	public void ModifyAnnounce(string announcement) { }

	// RVA: 0x474F260 Offset: 0x474F260 VA: 0x474F260
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x474F394 Offset: 0x474F394 VA: 0x474F394
	private void <RequestClanTrendInfo>b__35_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x474F490 Offset: 0x474F490 VA: 0x474F490
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25623
{

	// Fields
	public static readonly UIModelClanTrend.<>c <>9; // 0x0
	public static Comparison<MessageInfo> <>9__28_0; // 0x8
	public static Comparison<ClanTrendMsgInfo> <>9__37_0; // 0x10

	// Methods

	// RVA: 0x47635BC Offset: 0x47635BC VA: 0x47635BC
	private static void .cctor() { }

	// RVA: 0x4763620 Offset: 0x4763620 VA: 0x4763620
	public void .ctor() { }

	// RVA: 0x4763628 Offset: 0x4763628 VA: 0x4763628
	internal int <RefreshMessageList>b__28_0(MessageInfo a, MessageInfo b) { }

	// RVA: 0x4763654 Offset: 0x4763654 VA: 0x4763654
	internal int <InitClanMsgReplyInfoShowState>b__37_0(ClanTrendMsgInfo a, ClanTrendMsgInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 25624
{

	// Fields
	public ulong senderId; // 0x10
	public ulong id; // 0x18
	public EChannel.ChannelType type; // 0x20

	// Methods

	// RVA: 0x476367C Offset: 0x476367C VA: 0x476367C
	public void .ctor() { }

	// RVA: 0x4763684 Offset: 0x4763684 VA: 0x4763684
	internal bool <RemoveQuickAddFriendMessageInfo>b__0(MessageInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 25625
{

	// Fields
	public UIModelClanTrend <>4__this; // 0x10
	public ulong clanMsgId; // 0x18
	public uint emojiId; // 0x20

	// Methods

	// RVA: 0x47636DC Offset: 0x47636DC VA: 0x47636DC
	public void .ctor() { }

	// RVA: 0x47636E4 Offset: 0x47636E4 VA: 0x47636E4
	internal void <RequestAddNewReactToTrendMessgae>b__0(HttpErrorCode errorCode, object res) { }
}

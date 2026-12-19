// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MessageInfo // TypeDefIndex: 25557
{

	// Fields
	public EChannel.ChannelType RecvType; // 0x10
	public ulong RecvID; // 0x18
	public ulong SenderID; // 0x20
	public BaseProfileInfo SenderInfo; // 0x28
	public bool KeepLocalSenderInfo; // 0x30
	public EChannel.MsgType MessageType; // 0x34
	public string MessageContent; // 0x38
	public string OriginalContent; // 0x40
	public string ExtraInfo; // 0x48
	public ulong SendTimeStamp; // 0x50
	public EChatMessageSendState SendState; // 0x58
	public ulong GroupId; // 0x60
	public EChatTipsType ChatTipsType; // 0x68
	public EInteractionType InteractionType; // 0x6C
	public bool Reported; // 0x70
	public bool IsShowProfile; // 0x71
	public bool IsNeedHide; // 0x72
	public uint Identities; // 0x74
	public LeaderboardTitleInfo LeaderboardTitle; // 0x78
	public bool IsAutoSendLuckyBuffMessage; // 0x80
	public bool IsKey; // 0x81
	public bool IsInteractionClick; // 0x82
	public ClanTrendMsgInfo ClanTrendMsg; // 0x88
	public ulong MessageId; // 0x90
	public bool NeedShowProfileInClanTrend; // 0x98
	public uint TitleID; // 0x9C
	private bool m_InitJsonData; // 0xA0
	public bool SenderMembershipState; // 0xA1
	public bool IsSenderGuest; // 0xA2
	public AntiAddictionAgeAuthInfo BRAuthInfo; // 0xA8
	public GuardianTextChatSetting BRTextChatSetting; // 0xB0
	private JsonData m_ExtraInfoJsonData; // 0xB8
	private string m_OuterExtraInfoType; // 0xC0
	internal FastRoomRuleChangeMessage.CSSettingChange CSSettingChange; // 0xC8

	// Properties
	public ESpecialChatModeForm ChatForm { get; }
	public JsonData ExtraInfoJsonData { get; }

	// Methods

	// RVA: 0x4740864 Offset: 0x4740864 VA: 0x4740864
	public ESpecialChatModeForm get_ChatForm() { }

	// RVA: 0x4740B80 Offset: 0x4740B80 VA: 0x4740B80
	public JsonData get_ExtraInfoJsonData() { }

	// RVA: 0x4740E30 Offset: 0x4740E30 VA: 0x4740E30
	public bool HasInvalidExtraInfo() { }

	// RVA: 0x4740EAC Offset: 0x4740EAC VA: 0x4740EAC
	public static string ParseExtraInfoType(string extraInfo) { }

	// RVA: 0x4740D34 Offset: 0x4740D34 VA: 0x4740D34
	private static string GetJsonType(JsonData data) { }

	// RVA: 0x4741040 Offset: 0x4741040 VA: 0x4741040
	private static bool IsLocalPlayerGuest() { }

	// RVA: 0x47410E8 Offset: 0x47410E8 VA: 0x47410E8
	public void .ctor() { }

	// RVA: 0x4741100 Offset: 0x4741100 VA: 0x4741100
	public void .ctor(TextMsgReq req) { }

	// RVA: 0x4741648 Offset: 0x4741648 VA: 0x4741648
	public void UpdateProfileInfo() { }

	// RVA: 0x47417B0 Offset: 0x47417B0 VA: 0x47417B0
	public string GetSenderName() { }

	// RVA: 0x4741964 Offset: 0x4741964 VA: 0x4741964
	public bool IsFastClanRecruit() { }

	// RVA: 0x4741AEC Offset: 0x4741AEC VA: 0x4741AEC
	public bool IsFastGroupRecruit() { }

	// RVA: 0x4741C74 Offset: 0x4741C74 VA: 0x4741C74
	public bool IsFastClanGroupRecruit() { }

	// RVA: 0x4741DFC Offset: 0x4741DFC VA: 0x4741DFC
	public bool IsFastChampionshipTeamRecruit() { }

	// RVA: 0x4741F8C Offset: 0x4741F8C VA: 0x4741F8C
	public bool IsFastCupMatchTeamRecruit() { }

	// RVA: 0x474211C Offset: 0x474211C VA: 0x474211C
	public bool IsFastBigEventMsg() { }

	// RVA: 0x47422A4 Offset: 0x47422A4 VA: 0x47422A4
	public bool IsFastRoomWinRate() { }

	// RVA: 0x4742434 Offset: 0x4742434 VA: 0x4742434
	public string GetFastBigEventContent() { }

	// RVA: 0x47425C0 Offset: 0x47425C0 VA: 0x47425C0
	public bool CheckContentHasFlag(string key) { }
}

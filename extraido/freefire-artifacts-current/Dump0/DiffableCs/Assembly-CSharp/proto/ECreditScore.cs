// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ECreditScore // TypeDefIndex: 7185
{

	// Methods

	// RVA: 0x3A8DB6C Offset: 0x3A8DB6C VA: 0x3A8DB6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CreditCdtType // TypeDefIndex: 7177
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.CreditCdtType CreditCdtType_NONE = 0;
	public const ECreditScore.CreditCdtType CreditCdtType_RANK_NO_SCORE = 1;
	public const ECreditScore.CreditCdtType CreditCdtType_BAN_GAME = 2;
	public const ECreditScore.CreditCdtType CreditCdtType_BAN_ROOM = 3;
	public const ECreditScore.CreditCdtType CreditCdtType_BAN_CUP_CHAMPIONSHIP = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ReportType // TypeDefIndex: 7178
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.ReportType ReportType_NONE = 0;
	public const ECreditScore.ReportType ReportType_HANG_UP = 1;
	public const ECreditScore.ReportType ReportType_LEAVING = 2;
	public const ECreditScore.ReportType ReportType_POISON_SUICIDE = 3;
	public const ECreditScore.ReportType ReportType_UNCOOPERATIVE = 4;
	public const ECreditScore.ReportType ReportType_TEAMING = 5;
	public const ECreditScore.ReportType ReportType_IMPROPER_NAME = 6;
	public const ECreditScore.ReportType ReportType_IMPROPER_SPEECH = 7;
	public const ECreditScore.ReportType ReportType_HACKER = 8;
	public const ECreditScore.ReportType ReportType_ILLEGAL_EXTERNAL_ICON = 9;
	public const ECreditScore.ReportType ReportType_ILLEGAL_SIGNATURE = 10;
	public const ECreditScore.ReportType ReportType_BRUSH_LEADERBOARD = 11;
	public const ECreditScore.ReportType ReportType_DISTURBED_INVITE = 12;
	public const ECreditScore.ReportType ReportType_IMPROPER_ICE_WALL = 13;
	public const ECreditScore.ReportType ReportType_PHOTO_WALL = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MainReason // TypeDefIndex: 7179
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.MainReason MainReason_NONE = 0;
	public const ECreditScore.MainReason MainReason_CHEAT = 1;
	public const ECreditScore.MainReason MainReason_BAD_BEAHVIOR = 2;
	public const ECreditScore.MainReason MainReason_TEAMING = 3;
	public const ECreditScore.MainReason MainReason_DIRTY_NAME = 4;
	public const ECreditScore.MainReason MainReason_IMPROPER_SPEECH = 5;
	public const ECreditScore.MainReason MainReason_ILLEGAL_EXTERNAL_ICON = 6;
	public const ECreditScore.MainReason MainReason_ILLEGAL_SIGNATURE = 7;
	public const ECreditScore.MainReason MainReason_RANKING_MANIPULATION = 8;
	public const ECreditScore.MainReason MainReason_SPAM_INVITING = 9;
	public const ECreditScore.MainReason MainReason_IMPROPER_CLANNAME = 10;
	public const ECreditScore.MainReason MainReason_IMPROPER_CLANSLOGAN = 11;
	public const ECreditScore.MainReason MainReason_PHOTO_WALL = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SubReason // TypeDefIndex: 7180
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.SubReason SubReason_NONE = 0;
	public const ECreditScore.SubReason SubReason_HANGUP = 1;
	public const ECreditScore.SubReason SubReason_LEAVING = 2;
	public const ECreditScore.SubReason SubReason_POISON_SUICIDE = 3;
	public const ECreditScore.SubReason SubReason_UNCOOPERATIVE = 4;
	public const ECreditScore.SubReason SubReason_TEAMING = 5;
	public const ECreditScore.SubReason SubReason_IMPROPER_NAME = 6;
	public const ECreditScore.SubReason SubReason_IMPROPER_SPEECH = 7;
	public const ECreditScore.SubReason SubReason_AIMBOT = 101;
	public const ECreditScore.SubReason SubReason_MEDKITRUN = 102;
	public const ECreditScore.SubReason SubReason_WALL_HACK = 103;
	public const ECreditScore.SubReason SubReason_OTHER = 104;
	public const ECreditScore.SubReason SubReason_WORKSHOP_TAMPERING = 105;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AwardType // TypeDefIndex: 7181
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.AwardType AwardType_NONE = 0;
	public const ECreditScore.AwardType AwardType_WEEKLY = 1;
	public const ECreditScore.AwardType AwardType_DAILY = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RewardState // TypeDefIndex: 7182
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.RewardState RewardState_INVALID = 0;
	public const ECreditScore.RewardState RewardState_UNCLAIMED = 1;
	public const ECreditScore.RewardState RewardState_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SummaryLevel // TypeDefIndex: 7183
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.SummaryLevel SummaryLevel_NOT_INIT = 0;
	public const ECreditScore.SummaryLevel SummaryLevel_A = 1;
	public const ECreditScore.SummaryLevel SummaryLevel_B = 2;
	public const ECreditScore.SummaryLevel SummaryLevel_C = 3;
	public const ECreditScore.SummaryLevel SummaryLevel_D = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PunishOtherType // TypeDefIndex: 7184
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.PunishOtherType PunishOtherType_NONE = 0;
	public const ECreditScore.PunishOtherType PunishOtherType_MATCH_BEHAVIOR = 1;
	public const ECreditScore.PunishOtherType PunishOtherType_CHAT_MSG_REPORT = 2;
	public const ECreditScore.PunishOtherType PunishOtherType_VOICE_DETECTING = 3;
}

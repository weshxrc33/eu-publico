// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClanConfigData : CSVBaseData // TypeDefIndex: 13
{

	// Fields
	public const string PRIMARYKEY = "KEY";
	public int ClanMaxPendingApplications; // 0x10
	public int RequestTimeout; // 0x14
	public int PlayerMaxRequestsPerDay; // 0x18
	public int MaxInviteNum; // 0x1C
	public int MaxInviteNumMember; // 0x20
	public int ClanLogTimeMax; // 0x24
	public int ClanLogCntMax; // 0x28
	public uint[] ClanPresetLevels; // 0x30
	public uint[] ClanPresetRanks; // 0x38
	public uint[] ClanPresetRankSortID; // 0x40
	public uint[] ClanPresetCSRanks; // 0x48
	public uint[] ClanPresetCSRankSortID; // 0x50
	public int CaptainOfflineDays; // 0x58
	public int JoinDaysBeforeApplyForDeputy; // 0x5C
	public int DeputyOfflineDays; // 0x60
	public int HonorFilter; // 0x64
	public int ActiveMinNum; // 0x68
	public int ActiveTime; // 0x6C
	public int ActiveJoinTime; // 0x70
	public int ActivePopupTime; // 0x74
	public int EmojiLimit; // 0x78
	public int PlayGuildWarTime; // 0x7C
	public int ActiveDecreaseTimes; // 0x80
	public int RecruitPromotionFirstTimeCost; // 0x84
	public int RecruitPromotionCost; // 0x88
	public int HomePageActiveShowMin; // 0x8C
	public int FriendClanRecommendNumber; // 0x90
	public float ActiveMemberRatio; // 0x94
	public uint NewNoticeHomepageDuration; // 0x98
	public uint ExitCd; // 0x9C
	public uint MaxGuildMember; // 0xA0
	public uint TeamClanRecommendCd; // 0xA4

	// Methods

	// RVA: 0x1538F5C Offset: 0x1538F5C VA: 0x1538F5C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x1538FA0 Offset: 0x1538FA0 VA: 0x1538FA0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x1539674 Offset: 0x1539674 VA: 0x1539674
	public void .ctor() { }
}

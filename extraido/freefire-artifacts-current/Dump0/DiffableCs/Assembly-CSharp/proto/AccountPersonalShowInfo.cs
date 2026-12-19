// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountPersonalShowInfo : IMessage // TypeDefIndex: 6656
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic basic_info; // 0x10
	[ProtoMember(2)]
	public AvatarProfile profile_info; // 0x18
	[ProtoMember(3)]
	public int ranking_leaderboard_pos; // 0x20
	[ProtoMember(4)]
	public List<AccountNews> news; // 0x28
	[ProtoMember(5)]
	public List<BasicEPInfo> history_ep_info; // 0x30
	[ProtoMember(6)]
	public ClanInfoBasic clan_basic_info; // 0x38
	[ProtoMember(7)]
	public AccountInfoBasic captain_basic_info; // 0x40
	[ProtoMember(8)]
	public PetInfo pet_info; // 0x48
	[ProtoMember(9)]
	public SocialBasicInfo social_info; // 0x50
	[ProtoMember(10)]
	public DiamondCostRes diamond_cost_res; // 0x58
	[ProtoMember(11)]
	public CreditScoreInfoBasic credit_score_info; // 0x60
	[ProtoMember(12)]
	public EAttendance.PreVeteranActionType pre_veteran_type; // 0x68
	[ProtoMember(14)]
	public List<AccountMMRInfo> mmr_list; // 0x70
	[ProtoMember(15)]
	public ModeStatsSummaryInfo mode_stats_summary_info; // 0x78
	[ProtoMember(16)]
	public SparkInfo user_spark_info; // 0x80
	[ProtoMember(17)]
	public SparkInfo collab_spark_info; // 0x88
	[ProtoMember(18)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x90

	// Methods

	// RVA: 0x3A83BEC Offset: 0x3A83BEC VA: 0x3A83BEC
	public void .ctor() { }

	// RVA: 0x3A83D74 Offset: 0x3A83D74 VA: 0x3A83D74 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingSeasonFriendStats // TypeDefIndex: 7254
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public uint total_games; // 0x18
	[ProtoMember(3)]
	public EFriend.SeasonReplayFriendTag tag; // 0x1C
	[ProtoMember(4)]
	public uint tag_value; // 0x20
	[ProtoMember(10)]
	public AccountInfoBasic account_info; // 0x28
	[ProtoMember(11)]
	public uint star; // 0x30
	[ProtoMember(12)]
	public uint rank_master_level; // 0x34
	[ProtoMember(13)]
	public uint peak_rank_pos; // 0x38
	[ProtoMember(14)]
	public uint ranking_points; // 0x3C
	[DefaultValue("")]
	[ProtoMember(15)]
	public string alias; // 0x40

	// Methods

	// RVA: 0x3A8ED90 Offset: 0x3A8ED90 VA: 0x3A8ED90
	public void .ctor() { }
}

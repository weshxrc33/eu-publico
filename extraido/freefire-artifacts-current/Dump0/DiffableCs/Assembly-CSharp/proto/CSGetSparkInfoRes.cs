// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSparkInfoRes // TypeDefIndex: 9840
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public bool claimed; // 0x18
	[ProtoMember(3)]
	public bool show_spark_in_lobby; // 0x19
	[ProtoMember(4)]
	public bool show_collab_spark; // 0x1A
	[ProtoMember(5)]
	public SparkInfo user_spark_info; // 0x20
	[ProtoMember(6)]
	public SparkInfo collab_spark_info; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public uint[] claimed_level_awards; // 0x30
	[ProtoMember(8)]
	public bool level_upgraded; // 0x38
	[ProtoMember(9)]
	public bool is_daily_first_login; // 0x39
	[ProtoMember(10)]
	public EFriend.SparkStateTransitionType spark_state_transition; // 0x3C
	[ProtoMember(11, IsPacked = true)]
	public uint[] unlocked_color_ids; // 0x40
	[ProtoMember(12)]
	public SparkGachaPoolInfo spark_gacha_pool_info; // 0x48
	[ProtoMember(13)]
	public bool is_daily_rank_revive_done; // 0x50
	[ProtoMember(14)]
	public ulong collab_account_id; // 0x58
	[ProtoMember(15)]
	public EFriend.SparkCollabDisplayMode collab_display_mode; // 0x60

	// Methods

	// RVA: 0x3DB43B4 Offset: 0x3DB43B4 VA: 0x3DB43B4
	public void .ctor() { }
}

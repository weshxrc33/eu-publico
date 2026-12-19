// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupGetNewbieRecruitTeamReq // TypeDefIndex: 1862
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	public EMatch.GameMode game_mode; // 0x20
	[ProtoMember(4)]
	public EMatch.MatchMode match_mode; // 0x24
	[ProtoMember(5)]
	public EMatch.GroupMode group_mode; // 0x28
	[ProtoMember(6)]
	public uint br_rank; // 0x2C
	[ProtoMember(7)]
	public uint cs_rank; // 0x30
	[ProtoMember(8)]
	public uint special_mode_event_id; // 0x34
	[ProtoMember(9)]
	public uint hippo_rank; // 0x38
	[ProtoMember(10)]
	public uint cs_peak_points; // 0x3C
	[ProtoMember(11)]
	public bool map_pool_bonus; // 0x40
	[ProtoMember(12)]
	public uint max_rank; // 0x44

	// Methods

	// RVA: 0x2208FC0 Offset: 0x2208FC0 VA: 0x2208FC0
	public void .ctor() { }
}

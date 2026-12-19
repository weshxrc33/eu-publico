// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitTeamInfo // TypeDefIndex: 1866
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public bool map_pool_bonus; // 0x18
	[ProtoMember(3)]
	public EMatch.GameMode game_mode; // 0x1C
	[ProtoMember(4)]
	public EMatch.MatchMode match_mode; // 0x20
	[ProtoMember(5)]
	public EMatch.GroupMode group_mode; // 0x24
	[ProtoMember(6, IsPacked = true)]
	public uint[] tags; // 0x28
	[ProtoMember(7)]
	public uint special_mode_event_id; // 0x30
	[ProtoMember(8)]
	public List<GroupRecruitTeamMemberInfo> members; // 0x38
	[ProtoMember(9)]
	public long last_update_time; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string recruit_code; // 0x48
	[ProtoMember(11)]
	public uint min_rank; // 0x50
	[ProtoMember(12)]
	public uint max_rank; // 0x54
	[ProtoMember(13, IsPacked = true)]
	public uint[] limit_occupations; // 0x58

	// Methods

	// RVA: 0x220903C Offset: 0x220903C VA: 0x220903C
	public void .ctor() { }
}

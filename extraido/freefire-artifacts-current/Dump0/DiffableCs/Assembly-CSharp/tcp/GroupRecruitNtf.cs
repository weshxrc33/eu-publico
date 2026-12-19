// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitNtf // TypeDefIndex: 1869
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public EMatch.GameMode game_mode; // 0x18
	[ProtoMember(3)]
	public EMatch.MatchMode match_mode; // 0x1C
	[ProtoMember(4)]
	public EMatch.GroupMode group_mode; // 0x20
	[ProtoMember(5)]
	public uint min_rank; // 0x24
	[ProtoMember(6)]
	public uint max_rank; // 0x28
	[ProtoMember(7)]
	public bool map_pool_bonus; // 0x2C
	[ProtoMember(8, IsPacked = true)]
	public uint[] tags; // 0x30
	[ProtoMember(9)]
	public uint special_mode_event_id; // 0x38
	[ProtoMember(10)]
	public bool send_world; // 0x3C
	[ProtoMember(11)]
	public bool send_guild; // 0x3D
	[ProtoMember(12)]
	[DefaultValue("")]
	public string recruit_code; // 0x40
	[ProtoMember(13)]
	public GroupRecruitTeamInfo team_info; // 0x48

	// Methods

	// RVA: 0x2209270 Offset: 0x2209270 VA: 0x2209270
	public void .ctor() { }
}

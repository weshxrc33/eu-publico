// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ChampionshipInfo // TypeDefIndex: 2328
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string country_or_area; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] member_ids; // 0x20
	[ProtoMember(4)]
	public uint limited_level; // 0x28
	[ProtoMember(5)]
	public uint limited_ranking_point; // 0x2C
	[ProtoMember(6)]
	public bool is_qualified; // 0x30
	[ProtoMember(7)]
	public uint upper_limited_level; // 0x34
	[ProtoMember(8)]
	public uint upper_limited_ranking_point; // 0x38
	[ProtoMember(9)]
	public uint player_num_min; // 0x3C

	// Methods

	// RVA: 0x22107D0 Offset: 0x22107D0 VA: 0x22107D0
	public void .ctor() { }
}

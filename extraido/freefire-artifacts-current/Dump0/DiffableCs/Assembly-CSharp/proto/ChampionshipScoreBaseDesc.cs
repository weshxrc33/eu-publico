// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipScoreBaseDesc : IMessage // TypeDefIndex: 10479
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint first_ranking_point; // 0x14
	[ProtoMember(3)]
	public uint knock_down_points; // 0x18
	[ProtoMember(4)]
	public uint revive_points; // 0x1C
	[ProtoMember(6)]
	public uint damage_per_get; // 0x20
	[ProtoMember(7)]
	public uint damage_score; // 0x24
	[ProtoMember(8)]
	public uint alive_per_get; // 0x28
	[ProtoMember(9)]
	public uint alive_score; // 0x2C
	[ProtoMember(10)]
	public float ranking_extra_coins; // 0x30
	[ProtoMember(11)]
	public float ranking_extra_exps; // 0x34
	[ProtoMember(12)]
	public int birth_island_quit_deduct; // 0x38
	[ProtoMember(13)]
	public uint kill_points; // 0x3C
	[ProtoMember(14)]
	public uint game_mode; // 0x40

	// Methods

	// RVA: 0x3EC7BF0 Offset: 0x3EC7BF0 VA: 0x3EC7BF0
	public void .ctor() { }

	// RVA: 0x3EC7BF8 Offset: 0x3EC7BF8 VA: 0x3EC7BF8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

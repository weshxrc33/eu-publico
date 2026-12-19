// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BRStatsInfo // TypeDefIndex: 2342
{

	// Fields
	[ProtoMember(1)]
	public uint wins; // 0x10
	[ProtoMember(2)]
	public uint kills; // 0x14
	[ProtoMember(3)]
	public uint games_played; // 0x18
	[ProtoMember(4)]
	public uint damage; // 0x1C
	[ProtoMember(5)]
	public uint top_10_percent_times; // 0x20
	[ProtoMember(6)]
	public uint survival_time; // 0x24
	[ProtoMember(7)]
	public uint one_game_most_kills; // 0x28
	[ProtoMember(8)]
	public uint one_game_most_damage; // 0x2C
	[ProtoMember(9)]
	public uint head_shot_kills; // 0x30
	[ProtoMember(10)]
	public uint deaths; // 0x34

	// Methods

	// RVA: 0x2210EE8 Offset: 0x2210EE8 VA: 0x2210EE8
	public void .ctor() { }
}

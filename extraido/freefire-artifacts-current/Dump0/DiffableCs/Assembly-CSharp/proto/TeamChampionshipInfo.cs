// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamChampionshipInfo // TypeDefIndex: 8465
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint championship_id; // 0x1C
	[ProtoMember(4)]
	public uint tickets_num; // 0x20
	[ProtoMember(5)]
	public uint trial_games_played; // 0x24
	[ProtoMember(6)]
	public uint trial_kills; // 0x28
	[ProtoMember(7)]
	public uint trial_valid_score; // 0x2C
	[ProtoMember(8)]
	public uint trial_total_score; // 0x30
	[ProtoMember(9)]
	public uint trial_pos; // 0x34
	[ProtoMember(10)]
	public bool is_enter_final; // 0x38
	[ProtoMember(11)]
	public uint final_games_played; // 0x3C
	[ProtoMember(12)]
	public uint final_kills; // 0x40
	[ProtoMember(13)]
	public uint final_valid_score; // 0x44
	[ProtoMember(14)]
	public uint final_total_score; // 0x48
	[ProtoMember(15)]
	public uint final_pos; // 0x4C

	// Methods

	// RVA: 0x3C998A8 Offset: 0x3C998A8 VA: 0x3C998A8
	public void .ctor() { }
}

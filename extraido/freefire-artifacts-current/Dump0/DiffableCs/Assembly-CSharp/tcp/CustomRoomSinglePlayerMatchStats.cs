// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CustomRoomSinglePlayerMatchStats // TypeDefIndex: 2327
{

	// Fields
	[ProtoMember(1)]
	public uint group_score; // 0x10
	[ProtoMember(2)]
	public uint group_rank; // 0x14
	[ProtoMember(3)]
	public uint player_kills; // 0x18
	[ProtoMember(4)]
	public uint player_headshot; // 0x1C
	[ProtoMember(5)]
	public uint player_damage; // 0x20
	[ProtoMember(6)]
	public uint player_grenade_use_count; // 0x24
	[ProtoMember(7)]
	public uint player_ice_wall_use_count; // 0x28
	[ProtoMember(8)]
	public uint player_survival_time; // 0x2C
	[ProtoMember(9)]
	public uint player_help_teammates_count; // 0x30
	[ProtoMember(11)]
	public uint player_match_count; // 0x34

	// Methods

	// RVA: 0x22107C8 Offset: 0x22107C8 VA: 0x22107C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventMatchNPCSettingDesc // TypeDefIndex: 10509
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint token_item_id; // 0x14
	[ProtoMember(3)]
	public uint player_process_per_token; // 0x18
	[ProtoMember(4)]
	public uint npc_process_gain_speed; // 0x1C
	[ProtoMember(5)]
	public uint player_win_bonus_process; // 0x20
	[ProtoMember(6)]
	public uint player_process_max; // 0x24
	[ProtoMember(7)]
	public uint npc_process_max; // 0x28
	[ProtoMember(8)]
	public uint repeat_award_process; // 0x2C
	[ProtoMember(9)]
	public AwardDesc award; // 0x30

	// Methods

	// RVA: 0x3FB7070 Offset: 0x3FB7070 VA: 0x3FB7070
	public void .ctor() { }
}

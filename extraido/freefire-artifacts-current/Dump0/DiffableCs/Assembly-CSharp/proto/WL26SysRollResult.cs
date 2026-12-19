// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WL26SysRollResult // TypeDefIndex: 10202
{

	// Fields
	[ProtoMember(1)]
	public uint roll_point; // 0x10
	[ProtoMember(2)]
	public uint final_board_id; // 0x14
	[ProtoMember(3)]
	public ELimitedEvent.WL26SysTileType tile_type; // 0x18
	[ProtoMember(4)]
	public ELimitedEvent.WL26SysEventType event_id; // 0x1C
	[ProtoMember(5)]
	public uint event_result; // 0x20
	[ProtoMember(6)]
	public uint completed_lap; // 0x24
	[ProtoMember(7)]
	public uint move_steps; // 0x28
	[ProtoMember(8)]
	public List<WL26SysBoardDice> board_dices; // 0x30
	[ProtoMember(9)]
	public uint golden_dice; // 0x38
	[ProtoMember(10)]
	public uint free_roll_num; // 0x3C
	[ProtoMember(11)]
	public bool is_lucky_combo_dice; // 0x40
	[ProtoMember(12)]
	public bool is_roll_end; // 0x41
	[ProtoMember(13)]
	public bool is_trigger_pity; // 0x42

	// Methods

	// RVA: 0x3DBBE60 Offset: 0x3DBBE60 VA: 0x3DBBE60
	public void .ctor() { }
}

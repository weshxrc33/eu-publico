// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeWL26SysTokenRes // TypeDefIndex: 10208
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public List<WL26SysRollResult> rolls; // 0x18
	[ProtoMember(3)]
	public uint current_board_id; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] claimed_reward_board_ids; // 0x28
	[ProtoMember(5)]
	public List<WL26SysBoardDice> board_dices; // 0x30
	[ProtoMember(6)]
	public uint golden_dice; // 0x38
	[ProtoMember(7)]
	public uint cur_free_roll_num; // 0x3C
	[ProtoMember(8)]
	public ExchangeChangeData rewards; // 0x40
	[ProtoMember(9)]
	public uint roll_num; // 0x48
	[ProtoMember(10)]
	public uint free_roll_num; // 0x4C
	[ProtoMember(11)]
	public bool is_allin; // 0x50
	[ProtoMember(12)]
	public List<WL26SysBoardDice> pre_board_dices; // 0x58

	// Methods

	// RVA: 0x3DBC040 Offset: 0x3DBC040 VA: 0x3DBC040
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WL26SysAccountInfo // TypeDefIndex: 10198
{

	// Fields
	[ProtoMember(1)]
	public uint current_board_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_reward_board_ids; // 0x18
	[ProtoMember(3)]
	public List<WL26SysBoardDice> board_dices; // 0x20
	[ProtoMember(4)]
	public List<WL26SysReceivedDice> received_dices; // 0x28
	[ProtoMember(5)]
	public uint golden_dice; // 0x30
	[ProtoMember(6)]
	public uint aurora_pity; // 0x34
	[ProtoMember(7)]
	public uint friend_pity; // 0x38
	[ProtoMember(8)]
	public uint reward_pity; // 0x3C
	[ProtoMember(9)]
	public List<WL26SysGiftRecord> gift_records; // 0x40
	[ProtoMember(10)]
	public uint free_roll_num; // 0x48

	// Methods

	// RVA: 0x3DBBD14 Offset: 0x3DBBD14 VA: 0x3DBBD14
	public void .ctor() { }
}

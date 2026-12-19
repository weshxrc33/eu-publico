// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerMonopolyInfo // TypeDefIndex: 8679
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint dice_number; // 0x18
	[ProtoMember(3)]
	public EMiniGame.MonopolyPlayerStatus player_status; // 0x1C
	[ProtoMember(4)]
	public uint current_index; // 0x20
	[ProtoMember(5)]
	public uint total_cycles; // 0x24
	[ProtoMember(6)]
	public MonopolyBoard monopoly_board; // 0x28
	[ProtoMember(7)]
	public List<TriggeredEvent> events; // 0x30
	[ProtoMember(8)]
	public uint current_event; // 0x38
	[ProtoMember(9)]
	public uint current_activity; // 0x3C
	[ProtoMember(10)]
	public uint buff_remain_time; // 0x40

	// Methods

	// RVA: 0x3C9F928 Offset: 0x3C9F928 VA: 0x3C9F928
	public void .ctor() { }
}

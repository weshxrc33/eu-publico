// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerBooyahgoInfo // TypeDefIndex: 8687
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint dice_number; // 0x18
	[ProtoMember(3)]
	public uint current_index; // 0x1C
	[ProtoMember(4)]
	public uint total_cycles; // 0x20
	[ProtoMember(5)]
	public BooyahgoBoard booyahgo_board; // 0x28
	[ProtoMember(6)]
	public List<BooyahgoTriggeredEvent> events; // 0x30
	[ProtoMember(7)]
	public uint current_activity; // 0x38
	[ProtoMember(8)]
	public uint buff_remain_time; // 0x3C
	[ProtoMember(9)]
	public bool under_trap; // 0x40
	[ProtoMember(10)]
	public uint points; // 0x44
	[ProtoMember(11)]
	public uint dice_count; // 0x48

	// Methods

	// RVA: 0x3C9FC5C Offset: 0x3C9FC5C VA: 0x3C9FC5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MonopolySettingDesc // TypeDefIndex: 10603
{

	// Fields
	[ProtoMember(1)]
	public uint max_node; // 0x10
	[ProtoMember(2)]
	public uint ticket_id; // 0x14
	[ProtoMember(3)]
	public uint token_id; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(5)]
	public uint forward_step; // 0x28
	[ProtoMember(6)]
	public uint backward_step; // 0x2C
	[ProtoMember(7)]
	public uint buff_multiple; // 0x30
	[ProtoMember(8)]
	public uint buff_time; // 0x34
	[ProtoMember(9)]
	public uint token_num; // 0x38
	[ProtoMember(10)]
	public uint start_token_num; // 0x3C
	[ProtoMember(11)]
	public uint phase1_num; // 0x40
	[ProtoMember(12)]
	public uint phase2_num; // 0x44
	[ProtoMember(13)]
	public uint phase3_num; // 0x48

	// Methods

	// RVA: 0x3FBA4C8 Offset: 0x3FBA4C8 VA: 0x3FBA4C8
	public void .ctor() { }
}

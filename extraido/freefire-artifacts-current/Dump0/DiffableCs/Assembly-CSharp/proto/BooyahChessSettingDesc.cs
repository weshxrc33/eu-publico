// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahChessSettingDesc // TypeDefIndex: 10600
{

	// Fields
	[ProtoMember(1)]
	public uint ticket_id; // 0x10
	[ProtoMember(2)]
	public uint ticket; // 0x14
	[ProtoMember(3)]
	public uint max_step; // 0x18
	[ProtoMember(4)]
	public uint reward_id; // 0x1C
	[ProtoMember(5)]
	public uint enemy_reward_lower; // 0x20
	[ProtoMember(6)]
	public uint enemy_reward_upper; // 0x24
	[ProtoMember(7)]
	public uint enemy_cnt; // 0x28
	[ProtoMember(8)]
	public uint chest_reward; // 0x2C
	[ProtoMember(9)]
	public uint chest_cnt; // 0x30
	[ProtoMember(10)]
	public uint booyah_reward; // 0x34
	[ProtoMember(11)]
	public uint ticket_increment; // 0x38
	[ProtoMember(12)]
	public uint ticket_max; // 0x3C

	// Methods

	// RVA: 0x3FBA434 Offset: 0x3FBA434 VA: 0x3FBA434
	public void .ctor() { }
}

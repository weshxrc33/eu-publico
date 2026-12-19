// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MultiRelationTypeInfoDesc // TypeDefIndex: 10745
{

	// Fields
	[ProtoMember(1)]
	public EChummy.MultiRelationType multi_relation_type; // 0x10
	[ProtoMember(2)]
	public uint multi_relation_num; // 0x14
	[ProtoMember(3)]
	public bool if_avatar_open; // 0x18
	[ProtoMember(4)]
	public uint apply_max; // 0x1C
	[ProtoMember(5)]
	public uint reject_count_down; // 0x20
	[ProtoMember(6)]
	public uint relation_breakup_count_down; // 0x24
	[ProtoMember(7)]
	public uint relation_disable_time; // 0x28
	[ProtoMember(8)]
	public float item_intimacy_diamond_rate; // 0x2C
	[ProtoMember(9)]
	public float item_intimacy_coin_rate; // 0x30
	[ProtoMember(10)]
	public float br_rank_point_rate; // 0x34
	[ProtoMember(11)]
	public float cs_rank_point_rate; // 0x38
	[ProtoMember(12)]
	public uint intimacy_week_max; // 0x3C

	// Methods

	// RVA: 0x3FC0648 Offset: 0x3FC0648 VA: 0x3FC0648
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingTaskCdtDesc : IMessage // TypeDefIndex: 10855
{

	// Fields
	[ProtoMember(1)]
	public uint task_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string key; // 0x18
	[ProtoMember(3)]
	public uint match_mode; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x24
	[ProtoMember(5)]
	public ERankingTask.PreConditionType pre_cdt_type1; // 0x28
	[ProtoMember(6)]
	public uint pre_cdt_value1; // 0x2C
	[ProtoMember(7)]
	public ERankingTask.PreConditionType pre_cdt_type2; // 0x30
	[ProtoMember(8)]
	public uint pre_cdt_value2; // 0x34
	[ProtoMember(9)]
	public ERankingTask.PreConditionType pre_cdt_type3; // 0x38
	[ProtoMember(10)]
	public uint pre_cdt_value3; // 0x3C
	[ProtoMember(11)]
	public ERankingTask.ConditionType cdt_type; // 0x40
	[ProtoMember(12)]
	public uint cdt_value; // 0x44
	[ProtoMember(13)]
	public AwardDesc award; // 0x48
	[ProtoMember(14)]
	public uint award_cs_protection_num; // 0x50
	[ProtoMember(15)]
	public bool no_rp_drop; // 0x54
	[ProtoMember(16)]
	public ERankingTask.Type task_type; // 0x58
	[DefaultValue("")]
	[ProtoMember(17)]
	public string notify_key; // 0x60
	[ProtoMember(18)]
	public List<AwardDesc> awards; // 0x68
	[ProtoMember(19)]
	public List<AwardDesc> show_awards; // 0x70

	// Methods

	// RVA: 0x40A7C1C Offset: 0x40A7C1C VA: 0x40A7C1C
	public void .ctor() { }

	// RVA: 0x40A7D08 Offset: 0x40A7D08 VA: 0x40A7D08 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

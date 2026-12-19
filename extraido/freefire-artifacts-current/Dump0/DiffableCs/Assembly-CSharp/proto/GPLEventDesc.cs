// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GPLEventDesc // TypeDefIndex: 11039
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string gp_event_id; // 0x18
	[ProtoMember(3)]
	public long event_start_time; // 0x20
	[ProtoMember(4)]
	public long event_end_time; // 0x28
	[ProtoMember(5)]
	public EActivity.ConditionType cdt_type; // 0x30
	[ProtoMember(6)]
	public uint cdt_value; // 0x34
	[ProtoMember(7)]
	public EActivity.PreConditionType pre_cdt_type1; // 0x38
	[ProtoMember(8)]
	public uint pre_cdt_value1; // 0x3C
	[ProtoMember(9, IsPacked = true)]
	public uint[] pre_cdt_values1; // 0x40
	[ProtoMember(10)]
	public EActivity.PreConditionType pre_cdt_type2; // 0x48
	[ProtoMember(11)]
	public uint pre_cdt_value2; // 0x4C
	[ProtoMember(12, IsPacked = true)]
	public uint[] pre_cdt_values2; // 0x50

	// Methods

	// RVA: 0x40B0B04 Offset: 0x40B0B04 VA: 0x40B0B04
	public void .ctor() { }
}

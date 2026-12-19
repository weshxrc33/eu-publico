// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HoodedkillerBMissionDesc // TypeDefIndex: 10578
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint target_type; // 0x14
	[ProtoMember(3)]
	public uint pre_target; // 0x18
	[ProtoMember(4)]
	public uint related_activity_id; // 0x1C
	[ProtoMember(5)]
	public uint basic_probability; // 0x20
	[ProtoMember(6)]
	public uint sword_bonus_probability; // 0x24
	[ProtoMember(7)]
	public uint lower_floating_probability; // 0x28
	[ProtoMember(8)]
	public uint upper_floating_probability; // 0x2C
	[ProtoMember(9)]
	public uint sleeve_arrow_token; // 0x30
	[ProtoMember(10)]
	public uint sword_token; // 0x34
	[ProtoMember(11)]
	public uint failure_probability; // 0x38
	[ProtoMember(12)]
	public uint mission_probability; // 0x3C

	// Methods

	// RVA: 0x3FB9AA8 Offset: 0x3FB9AA8 VA: 0x3FB9AA8
	public void .ctor() { }
}

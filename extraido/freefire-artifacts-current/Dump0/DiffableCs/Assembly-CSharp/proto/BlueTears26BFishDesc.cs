// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BlueTears26BFishDesc // TypeDefIndex: 11094
{

	// Fields
	[ProtoMember(1)]
	public uint fish_id; // 0x10
	[ProtoMember(2)]
	public uint color; // 0x14
	[ProtoMember(3)]
	public uint figure; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string name; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string icon; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string desc; // 0x30
	[ProtoMember(7)]
	public uint daily_award_num; // 0x38
	[ProtoMember(8)]
	public uint show_max; // 0x3C
	[ProtoMember(9)]
	public uint base_show_weight; // 0x40
	[ProtoMember(10)]
	public uint book_show_weight; // 0x44
	[ProtoMember(11)]
	public uint lottery_base_weight; // 0x48
	[ProtoMember(12)]
	public uint lottery_max; // 0x4C

	// Methods

	// RVA: 0x41B0C8C Offset: 0x41B0C8C VA: 0x41B0C8C
	public void .ctor() { }
}

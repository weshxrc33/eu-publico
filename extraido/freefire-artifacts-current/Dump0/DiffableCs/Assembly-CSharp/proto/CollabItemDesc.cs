// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollabItemDesc // TypeDefIndex: 10442
{

	// Fields
	[ProtoMember(1)]
	public uint ip_id; // 0x10
	[ProtoMember(2)]
	public uint detailed_type; // 0x14
	[ProtoMember(3)]
	public uint item_tab; // 0x18
	[ProtoMember(4)]
	public uint priority; // 0x1C
	[ProtoMember(5)]
	public uint item_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string item_show_string; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string item_pose; // 0x30
	[ProtoMember(8)]
	public uint gopos; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string sub_gopos; // 0x40
	[ProtoMember(10)]
	public CollabVector bundle_position; // 0x48
	[ProtoMember(11)]
	public CollabVector flash_position; // 0x50
	[ProtoMember(12)]
	public CollabVector fe_ratio; // 0x58
	[ProtoMember(13)]
	public uint fe_choose; // 0x60
	[ProtoMember(14)]
	public uint gender_show_on; // 0x64
	[ProtoMember(15)]
	public uint belong_id; // 0x68
	[ProtoMember(16)]
	public uint belong_order; // 0x6C
	[ProtoMember(17)]
	[DefaultValue("")]
	public string sell_start_time; // 0x70

	// Methods

	// RVA: 0x3EC583C Offset: 0x3EC583C VA: 0x3EC583C
	public void .ctor() { }
}

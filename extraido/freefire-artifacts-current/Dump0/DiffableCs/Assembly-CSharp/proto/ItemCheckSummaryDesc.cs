// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ItemCheckSummaryDesc // TypeDefIndex: 10885
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint channel; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string start_time; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string end_time; // 0x20
	[ProtoMember(5)]
	public long start_timestamp; // 0x28
	[ProtoMember(6)]
	public long end_timestamp; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string back_fields; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string back_fields2; // 0x40
	[ProtoMember(9)]
	public uint belong_item_id; // 0x48
	[ProtoMember(10)]
	public uint time; // 0x4C

	// Methods

	// RVA: 0x40A98CC Offset: 0x40A98CC VA: 0x40A98CC
	public void .ctor() { }
}

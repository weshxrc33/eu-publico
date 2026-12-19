// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ItemConsumeSummaryDesc // TypeDefIndex: 10915
{

	// Fields
	[ProtoMember(1)]
	public uint channel; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string end_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string back_fields; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string back_fields2; // 0x30
	[ProtoMember(7)]
	public long start_timestamp; // 0x38
	[ProtoMember(8)]
	public long end_timestamp; // 0x40

	// Methods

	// RVA: 0x40AB97C Offset: 0x40AB97C VA: 0x40AB97C
	public void .ctor() { }
}

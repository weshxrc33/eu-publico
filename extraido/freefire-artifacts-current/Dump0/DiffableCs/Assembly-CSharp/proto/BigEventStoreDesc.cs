// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventStoreDesc // TypeDefIndex: 10531
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.EventID event_id; // 0x14
	[ProtoMember(3)]
	public ELimitedEvent.StoreType store_type; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string start_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string end_time; // 0x28
	[ProtoMember(6)]
	public uint start_timestamp; // 0x30
	[ProtoMember(7)]
	public uint end_timestamp; // 0x34
	[ProtoMember(8)]
	public uint condition; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string cdn_url; // 0x40

	// Methods

	// RVA: 0x3FB7CBC Offset: 0x3FB7CBC VA: 0x3FB7CBC
	public void .ctor() { }
}

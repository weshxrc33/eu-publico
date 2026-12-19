// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventTokenTipsDesc : IMessage // TypeDefIndex: 10559
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint token_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string way; // 0x18
	[ProtoMember(4)]
	public uint go_pos; // 0x20
	[ProtoMember(6)]
	public ELimitedEvent.EventID event_id; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string sub_go_pos; // 0x28
	[ProtoMember(8)]
	public uint way_type; // 0x30
	[ProtoMember(9)]
	public uint data_source; // 0x34

	// Methods

	// RVA: 0x3FB9338 Offset: 0x3FB9338 VA: 0x3FB9338
	public void .ctor() { }

	// RVA: 0x3FB93AC Offset: 0x3FB93AC VA: 0x3FB93AC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

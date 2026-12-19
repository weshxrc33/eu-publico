// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventLocalMailDesc : IMessage // TypeDefIndex: 10883
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public uint mail_id; // 0x14
	[ProtoMember(3)]
	public long start_time; // 0x18
	[ProtoMember(4)]
	public long end_time; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string title; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string content; // 0x30
	[ProtoMember(7)]
	public uint cdnid; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string icon_cdn; // 0x40
	[ProtoMember(9)]
	public uint go_pos; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x50

	// Methods

	// RVA: 0x40A9698 Offset: 0x40A9698 VA: 0x40A9698
	public void .ctor() { }

	// RVA: 0x40A972C Offset: 0x40A972C VA: 0x40A972C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

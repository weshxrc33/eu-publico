// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventEntryDesc : IMessage // TypeDefIndex: 10535
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public uint entry_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string end_time; // 0x20
	[ProtoMember(5)]
	public uint start_timestamp; // 0x28
	[ProtoMember(6)]
	public uint end_timestamp; // 0x2C
	[DefaultValue("")]
	[ProtoMember(7)]
	public string entry_icon; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string title; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string go_pos; // 0x40
	[DefaultValue("")]
	[ProtoMember(10)]
	public string web_url; // 0x48
	[DefaultValue("")]
	[ProtoMember(11)]
	public string is_main_activity; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string cdn_image; // 0x58
	[DefaultValue("")]
	[ProtoMember(13)]
	public string award_icon; // 0x60
	[DefaultValue("")]
	[ProtoMember(14)]
	public string title_cdn; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string award_bg_cdn; // 0x70
	[DefaultValue("")]
	[ProtoMember(16)]
	public string title_language; // 0x78
	[ProtoMember(17)]
	public bool is_push_show; // 0x80
	[DefaultValue("")]
	[ProtoMember(18)]
	public string sub_go_pos; // 0x88

	// Methods

	// RVA: 0x3FB7F50 Offset: 0x3FB7F50 VA: 0x3FB7F50
	public void .ctor() { }

	// RVA: 0x3FB8074 Offset: 0x3FB8074 VA: 0x3FB8074 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

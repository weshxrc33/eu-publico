// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeStoreDesc : IMessage // TypeDefIndex: 10417
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string store_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string open_time; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string close_time; // 0x28
	[ProtoMember(5)]
	public uint open_time_stamp; // 0x30
	[ProtoMember(6)]
	public uint close_time_stamp; // 0x34
	[ProtoMember(7)]
	public bool is_show_time; // 0x38
	[ProtoMember(8)]
	public bool check_bundle_switch; // 0x39
	[ProtoMember(9)]
	public bool need_clan; // 0x3A
	[ProtoMember(10)]
	[DefaultValue("")]
	public string token_box; // 0x40
	[ProtoMember(11)]
	public uint style_type; // 0x48
	[DefaultValue("")]
	[ProtoMember(12)]
	public string store_cdn_url; // 0x50

	// Methods

	// RVA: 0x3EC362C Offset: 0x3EC362C VA: 0x3EC362C
	public void .ctor() { }

	// RVA: 0x3EC36D0 Offset: 0x3EC36D0 VA: 0x3EC36D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

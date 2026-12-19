// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventEntranceDesc : IMessage // TypeDefIndex: 10503
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint priority; // 0x14
	[ProtoMember(3)]
	public uint entrance_type; // 0x18
	[ProtoMember(4)]
	public uint start_timestamp; // 0x1C
	[ProtoMember(5)]
	public uint end_timestamp; // 0x20
	[ProtoMember(6)]
	public bool display; // 0x24
	[ProtoMember(7)]
	public bool is_open; // 0x25
	[ProtoMember(8)]
	public uint cdn_id; // 0x28
	[ProtoMember(9)]
	public uint disable_cdn_id; // 0x2C
	[ProtoMember(10)]
	public uint go_pos; // 0x30
	[ProtoMember(11)]
	[DefaultValue("")]
	public string param; // 0x38
	[ProtoMember(12)]
	public uint entrance_name_loc_id; // 0x40
	[ProtoMember(13)]
	[DefaultValue("")]
	public string effect_res_id; // 0x48
	[DefaultValue("")]
	[ProtoMember(14)]
	public string language; // 0x50

	// Methods

	// RVA: 0x3FB6970 Offset: 0x3FB6970 VA: 0x3FB6970
	public void .ctor() { }

	// RVA: 0x3FB69F4 Offset: 0x3FB69F4 VA: 0x3FB69F4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

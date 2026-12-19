// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PhotoFrameConfigDesc : IMessage // TypeDefIndex: 10805
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint is_vertical; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	public long show_time; // 0x20
	[ProtoMember(5)]
	public long stop_show_time; // 0x28
	[ProtoMember(6)]
	public uint tag; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string preview_icon; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string logo_res; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string logo_des_res; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string preview_small_cdn_icon; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string preview_big_cdn_icon; // 0x58
	[ProtoMember(12)]
	public uint tip_group; // 0x60
	[ProtoMember(13)]
	public uint production_channel; // 0x64
	[ProtoMember(14)]
	public uint go_pos; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x70

	// Methods

	// RVA: 0x3FC474C Offset: 0x3FC474C VA: 0x3FC474C
	public void .ctor() { }

	// RVA: 0x3FC4800 Offset: 0x3FC4800 VA: 0x3FC4800 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

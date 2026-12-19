// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StickerConfigDesc : IMessage // TypeDefIndex: 10806
{

	// Fields
	[ProtoMember(1)]
	public uint sticker_id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string text; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] is_default_show; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public float[] default_show_pos; // 0x38
	[ProtoMember(9)]
	public uint limited_number; // 0x40
	[ProtoMember(10)]
	public uint group_id; // 0x44
	[DefaultValue("")]
	[ProtoMember(11)]
	public string preview_icon; // 0x48
	[ProtoMember(12)]
	public uint production_channel; // 0x50
	[ProtoMember(13)]
	public uint production_source_id; // 0x54
	[ProtoMember(14)]
	public uint go_pos; // 0x58
	[DefaultValue("")]
	[ProtoMember(15)]
	public string sub_go_pos; // 0x60
	[ProtoMember(16)]
	public long show_time; // 0x68
	[ProtoMember(17)]
	public long stop_show_time; // 0x70
	[ProtoMember(18, IsPacked = true)]
	public uint[] is_ban_operation_array; // 0x78
	[ProtoMember(19)]
	[DefaultValue("")]
	public string time_color; // 0x80

	// Methods

	// RVA: 0x3FC49CC Offset: 0x3FC49CC VA: 0x3FC49CC
	public void .ctor() { }

	// RVA: 0x3FC4A80 Offset: 0x3FC4A80 VA: 0x3FC4A80 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

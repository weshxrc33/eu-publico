// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TenthActivitySysConfigDesc : IMessage // TypeDefIndex: 11130
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint sort; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string open_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string end_time; // 0x20
	[ProtoMember(5)]
	public long open_timestamp; // 0x28
	[ProtoMember(6)]
	public long end_timestamp; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string vague_title_key; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string title_key; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string image_cdn; // 0x48
	[ProtoMember(10, IsPacked = true)]
	public uint[] tag_list; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string new_tag_start_time; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string new_tag_end_time; // 0x60
	[ProtoMember(13)]
	public long new_tag_start_timestamp; // 0x68
	[ProtoMember(14)]
	public long new_tag_end_timestamp; // 0x70
	[ProtoMember(15)]
	public uint gopos; // 0x78
	[ProtoMember(16)]
	[DefaultValue("")]
	public string sub_gos_pos; // 0x80
	[ProtoMember(17)]
	public uint pre_cdt_gos_pos; // 0x88
	[ProtoMember(18)]
	[DefaultValue("")]
	public string vague_status_key; // 0x90
	[DefaultValue("")]
	[ProtoMember(19)]
	public string detail_status_key; // 0x98
	[DefaultValue("")]
	[ProtoMember(20)]
	public string vague_media_path; // 0xA0
	[ProtoMember(21)]
	public uint vague_media_gopos; // 0xA8
	[ProtoMember(22)]
	[DefaultValue("")]
	public string detail_media_path; // 0xB0
	[ProtoMember(23)]
	public uint media_gopos; // 0xB8
	[ProtoMember(24)]
	public bool is_open_detail; // 0xBC

	// Methods

	// RVA: 0x41B24D8 Offset: 0x41B24D8 VA: 0x41B24D8
	public void .ctor() { }

	// RVA: 0x41B25EC Offset: 0x41B25EC VA: 0x41B25EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

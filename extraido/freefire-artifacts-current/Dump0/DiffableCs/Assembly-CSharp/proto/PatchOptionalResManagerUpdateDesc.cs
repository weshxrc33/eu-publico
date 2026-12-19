// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PatchOptionalResManagerUpdateDesc : IMessage // TypeDefIndex: 10400
{

	// Fields
	[ProtoMember(1)]
	public uint optional_re_def_id; // 0x10
	[ProtoMember(2)]
	public bool is_download; // 0x14
	[ProtoMember(3)]
	public bool is_show; // 0x15
	[ProtoMember(4)]
	public long show_time; // 0x18
	[ProtoMember(5)]
	public long end_time; // 0x20
	[ProtoMember(6)]
	public bool hide_after_download; // 0x28
	[ProtoMember(7)]
	public bool is_delete; // 0x29
	[ProtoMember(8)]
	public bool hide_in_login; // 0x2A
	[ProtoMember(9)]
	public uint download_hardware; // 0x2C
	[ProtoMember(10)]
	public uint auto_download_hardware; // 0x30
	[ProtoMember(11)]
	public uint download_sort_id; // 0x34
	[ProtoMember(12)]
	public uint gopos; // 0x38
	[ProtoMember(13)]
	[DefaultValue("")]
	public string sub_gopos; // 0x40
	[ProtoMember(14)]
	public bool force_download; // 0x48
	[ProtoMember(15)]
	public bool not_auto_download_old_resource; // 0x49
	[ProtoMember(16)]
	public uint hot_sort; // 0x4C
	[ProtoMember(17)]
	public bool map_download; // 0x50

	// Methods

	// RVA: 0x3EC149C Offset: 0x3EC149C VA: 0x3EC149C
	public void .ctor() { }

	// RVA: 0x3EC1500 Offset: 0x3EC1500 VA: 0x3EC1500 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterLand25BSettingDesc // TypeDefIndex: 11016
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint once_consume; // 0x14
	[ProtoMember(3)]
	public uint high_dream_num; // 0x18
	[ProtoMember(4)]
	public uint mid_dream_num; // 0x1C
	[ProtoMember(5)]
	public uint low_dream_num; // 0x20
	[ProtoMember(6)]
	[DefaultValue("")]
	public string dream_cdn_url; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string small_dream_cdn_url; // 0x30
	[ProtoMember(8)]
	public uint go_pos; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string sub_go_pos; // 0x40
	[ProtoMember(10)]
	public bool is_open_screen_saver; // 0x48
	[ProtoMember(11)]
	public uint dream_file_cache_num; // 0x4C
	[DefaultValue("")]
	[ProtoMember(12)]
	public string night_bg_cdn_url; // 0x50
	[DefaultValue("")]
	[ProtoMember(13)]
	public string light_bg_cdn_url; // 0x58

	// Methods

	// RVA: 0x40AFEAC Offset: 0x40AFEAC VA: 0x40AFEAC
	public void .ctor() { }
}

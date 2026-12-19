// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDay24BGlobalProgressDesc // TypeDefIndex: 10913
{

	// Fields
	[ProtoMember(1)]
	public uint progress_id; // 0x10
	[ProtoMember(2)]
	public ulong start_val; // 0x18
	[ProtoMember(3)]
	public ulong target_val; // 0x20
	[ProtoMember(4)]
	public uint time_span; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string simple_title; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string simple_desc; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string tab_name; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string detail_title; // 0x48
	[DefaultValue("")]
	[ProtoMember(9)]
	public string detail_desc; // 0x50
	[ProtoMember(10)]
	public uint detail_cdn_id; // 0x58
	[ProtoMember(11)]
	public uint go_pos; // 0x5C
	[ProtoMember(12)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x60
	[DefaultValue("")]
	[ProtoMember(13)]
	public string backup_sub_go_pos; // 0x68
	[ProtoMember(14)]
	public BooyahDay24BMode mode; // 0x70
	[ProtoMember(15)]
	public long start_time_stamp; // 0x78
	[ProtoMember(16)]
	public long end_time_stamp; // 0x80

	// Methods

	// RVA: 0x40AB800 Offset: 0x40AB800 VA: 0x40AB800
	public void .ctor() { }
}

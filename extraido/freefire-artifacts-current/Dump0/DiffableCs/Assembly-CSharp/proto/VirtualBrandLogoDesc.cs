// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandLogoDesc : IMessage // TypeDefIndex: 10250
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string brand_logo_id; // 0x18
	[ProtoMember(4)]
	public bool new_brand; // 0x20
	[ProtoMember(5)]
	public bool warm_up_brand; // 0x21
	[DefaultValue("")]
	[ProtoMember(6)]
	public string combine_desc; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string combine_vfx; // 0x30
	[ProtoMember(8)]
	public long pre_start_time_stamp; // 0x38
	[ProtoMember(9)]
	public long pre_end_time_stamp; // 0x40
	[ProtoMember(10)]
	public long start_time_stamp; // 0x48
	[ProtoMember(11)]
	public bool is_open; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string brand_name; // 0x58
	[DefaultValue("")]
	[ProtoMember(13)]
	public string brand_word_id; // 0x60

	// Methods

	// RVA: 0x3DBD5FC Offset: 0x3DBD5FC VA: 0x3DBD5FC
	public void .ctor() { }

	// RVA: 0x3DBD6A0 Offset: 0x3DBD6A0 VA: 0x3DBD6A0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

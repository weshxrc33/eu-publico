// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AdvertDesc : IMessage // TypeDefIndex: 10397
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string language; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string advertisment_url; // 0x28
	[ProtoMember(6)]
	public uint ad_start_time; // 0x30
	[ProtoMember(7)]
	public uint ad_end_time; // 0x34
	[ProtoMember(8)]
	public uint go_pos; // 0x38
	[ProtoMember(9)]
	public uint sub_type; // 0x3C
	[DefaultValue("")]
	[ProtoMember(10)]
	public string sub_go_pos; // 0x40
	[ProtoMember(11)]
	public bool external_for_official_website; // 0x48
	[ProtoMember(12)]
	public bool go_to_switch; // 0x49
	[ProtoMember(13)]
	public uint small_start_time; // 0x4C
	[ProtoMember(14)]
	public uint show_end_time; // 0x50
	[ProtoMember(15)]
	public uint group_id; // 0x54
	[ProtoMember(16)]
	public bool is_effect; // 0x58
	[ProtoMember(17)]
	public uint banner_tag_id; // 0x5C
	[ProtoMember(18)]
	public uint value; // 0x60
	[ProtoMember(19)]
	public bool is_prime; // 0x64

	// Methods

	// RVA: 0x3EC0F64 Offset: 0x3EC0F64 VA: 0x3EC0F64
	public void .ctor() { }

	// RVA: 0x3EC0FE8 Offset: 0x3EC0FE8 VA: 0x3EC0FE8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

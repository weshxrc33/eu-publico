// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GroupPhotoTemplateDesc : IMessage // TypeDefIndex: 10801
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string desc; // 0x20
	[ProtoMember(7)]
	public uint member_count; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string camera; // 0x30
	[ProtoMember(9)]
	public List<GroupPhotoTemplatePosition> group_photo_template_position; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string preview_icon; // 0x40
	[ProtoMember(11)]
	public bool is_vertical; // 0x48
	[ProtoMember(14)]
	public uint output_channel; // 0x4C
	[DefaultValue("")]
	[ProtoMember(15)]
	public string grand_prize_preview_cdn; // 0x50
	[ProtoMember(16, IsPacked = true)]
	public uint[] same_avatar_ids; // 0x58
	[ProtoMember(17)]
	public uint is_no_show; // 0x60
	[ProtoMember(18)]
	[DefaultValue("")]
	public string rank_name_bar_position1; // 0x68
	[DefaultValue("")]
	[ProtoMember(19)]
	public string rank_name_bar_position2; // 0x70
	[ProtoMember(20)]
	[DefaultValue("")]
	public string exclusive_background; // 0x78

	// Methods

	// RVA: 0x3FC3AF8 Offset: 0x3FC3AF8 VA: 0x3FC3AF8
	public void .ctor() { }

	// RVA: 0x3FC3C20 Offset: 0x3FC3C20 VA: 0x3FC3C20 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

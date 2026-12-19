// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollabDesc // TypeDefIndex: 10441
{

	// Fields
	[ProtoMember(1)]
	public uint ip_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string ip_string; // 0x18
	[ProtoMember(3)]
	public uint priority; // 0x20
	[ProtoMember(4)]
	public uint sub_type; // 0x24
	[DefaultValue("")]
	[ProtoMember(5)]
	public string sub_type_string; // 0x28
	[ProtoMember(6)]
	public uint detailed_type; // 0x30
	[ProtoMember(7)]
	public uint credit_num; // 0x34
	[ProtoMember(8)]
	public uint credit_item; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string item_type_figure; // 0x40
	[DefaultValue("")]
	[ProtoMember(10)]
	public string item_type_figure_prime; // 0x48
	[DefaultValue("")]
	[ProtoMember(11)]
	public string item_type_icon_prime; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string background; // 0x58
	[ProtoMember(13)]
	public bool is_new; // 0x60
	[DefaultValue("")]
	[ProtoMember(15)]
	public string joint_photo_time; // 0x68
	[ProtoMember(16)]
	[DefaultValue("")]
	public string material_num; // 0x70
	[DefaultValue("")]
	[ProtoMember(17)]
	public string linkage_icon; // 0x78
	[DefaultValue("")]
	[ProtoMember(19)]
	public string button_anime; // 0x80
	[DefaultValue("")]
	[ProtoMember(20)]
	public string collected_anime; // 0x88
	[DefaultValue("")]
	[ProtoMember(21)]
	public string fe_sonic; // 0x90
	[ProtoMember(22)]
	[DefaultValue("")]
	public string color_string; // 0x98
	[DefaultValue("")]
	[ProtoMember(23)]
	public string color_line; // 0xA0
	[DefaultValue("")]
	[ProtoMember(24)]
	public string background_sp; // 0xA8
	[ProtoMember(25, IsPacked = true)]
	public uint[] bg_sp_used; // 0xB0
	[DefaultValue("")]
	[ProtoMember(26)]
	public string flash_effect_1; // 0xB8
	[DefaultValue("")]
	[ProtoMember(27)]
	public string flash_effect_2; // 0xC0
	[ProtoMember(28)]
	public List<string> joint_photo_list; // 0xC8

	// Methods

	// RVA: 0x3EC5684 Offset: 0x3EC5684 VA: 0x3EC5684
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FullscreenCgDesc : IMessage // TypeDefIndex: 10401
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint anim_id; // 0x14
	[ProtoMember(3)]
	public uint anim_type; // 0x18
	[ProtoMember(4)]
	public uint system_pos; // 0x1C
	[ProtoMember(5)]
	public uint go_pos; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string fullscreen_resource_id; // 0x28
	[ProtoMember(7)]
	public uint first_model_id; // 0x30
	[ProtoMember(8)]
	public uint first_model_cloth1; // 0x34
	[ProtoMember(9)]
	public uint first_model_cloth2; // 0x38
	[ProtoMember(10)]
	public uint first_model_cloth3; // 0x3C
	[ProtoMember(11)]
	public uint first_model_cloth4; // 0x40
	[ProtoMember(12)]
	public uint first_model_cloth5; // 0x44
	[ProtoMember(13)]
	public uint second_model_id; // 0x48
	[ProtoMember(14)]
	public uint second_model_cloth1; // 0x4C
	[ProtoMember(15)]
	public uint second_model_cloth2; // 0x50
	[ProtoMember(16)]
	public uint second_model_cloth3; // 0x54
	[ProtoMember(17)]
	public uint second_model_cloth4; // 0x58
	[ProtoMember(18)]
	public uint second_model_cloth5; // 0x5C
	[DefaultValue("")]
	[ProtoMember(19)]
	public string first_model_female_idle; // 0x60
	[DefaultValue("")]
	[ProtoMember(20)]
	public string first_model_female_special; // 0x68
	[ProtoMember(21)]
	[DefaultValue("")]
	public string first_model_male_idle; // 0x70
	[DefaultValue("")]
	[ProtoMember(22)]
	public string first_model_male_special; // 0x78
	[DefaultValue("")]
	[ProtoMember(23)]
	public string second_model_female_idle; // 0x80
	[ProtoMember(24)]
	[DefaultValue("")]
	public string second_model_female_special; // 0x88
	[ProtoMember(25)]
	[DefaultValue("")]
	public string second_model_male_idle; // 0x90
	[DefaultValue("")]
	[ProtoMember(26)]
	public string second_model_male_special; // 0x98
	[ProtoMember(27)]
	public List<string> skin_resource_list; // 0xA0
	[ProtoMember(28)]
	public bool not_auto_play; // 0xA8
	[ProtoMember(29)]
	[DefaultValue("")]
	public string show_pose_anim_id; // 0xB0
	[ProtoMember(30)]
	[DefaultValue("")]
	public string show_pose_anim_id_idle; // 0xB8

	// Methods

	// RVA: 0x3EC16CC Offset: 0x3EC16CC VA: 0x3EC16CC
	public void .ctor() { }

	// RVA: 0x3EC1824 Offset: 0x3EC1824 VA: 0x3EC1824 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

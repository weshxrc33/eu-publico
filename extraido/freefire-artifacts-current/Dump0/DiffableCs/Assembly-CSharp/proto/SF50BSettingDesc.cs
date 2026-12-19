// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SF50BSettingDesc // TypeDefIndex: 11001
{

	// Fields
	[ProtoMember(1)]
	public uint fixed_career_ratio; // 0x10
	[ProtoMember(2)]
	public uint emote_time; // 0x14
	[ProtoMember(3)]
	public uint gameplay_tutorial_go_pos; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string gameplay_tutorial_sub_go_pos; // 0x20
	[ProtoMember(5)]
	public uint gameplay_br_go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string gameplay_br_sub_go_pos; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string gameplay_br_backup_sub_go_pos; // 0x38
	[ProtoMember(8)]
	public uint gameplay_cs_go_pos; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string gameplay_cs_sub_go_pos; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string gameplay_cs_backup_sub_go_pos; // 0x50
	[ProtoMember(11)]
	public uint data_switch; // 0x58

	// Methods

	// RVA: 0x40AF21C Offset: 0x40AF21C VA: 0x40AF21C
	public void .ctor() { }
}

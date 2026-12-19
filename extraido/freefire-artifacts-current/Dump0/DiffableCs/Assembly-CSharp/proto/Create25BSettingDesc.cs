// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Create25BSettingDesc // TypeDefIndex: 10943
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint vote_all_in; // 0x14
	[ProtoMember(3)]
	public uint go_pos; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string br_sub_go_pos; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string br_backup_sub_go_pos; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string cs_sub_go_pos; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string cs_backup_sub_go_pos; // 0x38
	[ProtoMember(8)]
	public uint claimed_build_count; // 0x40
	[ProtoMember(9)]
	public List<AwardDesc> award; // 0x48
	[ProtoMember(10)]
	public uint mail_receive_day; // 0x50

	// Methods

	// RVA: 0x40ACD30 Offset: 0x40ACD30 VA: 0x40ACD30
	public void .ctor() { }
}

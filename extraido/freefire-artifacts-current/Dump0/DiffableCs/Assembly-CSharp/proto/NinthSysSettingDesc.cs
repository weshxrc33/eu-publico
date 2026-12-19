// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NinthSysSettingDesc // TypeDefIndex: 11114
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint token_consume; // 0x14
	[ProtoMember(3)]
	public uint cycle_token_consume; // 0x18
	[ProtoMember(4)]
	public uint draw_num_max; // 0x1C
	[ProtoMember(5)]
	public uint guarantee_count; // 0x20
	[ProtoMember(6)]
	public uint br_gopos; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string br_sub_gopos; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string br_backup_sub_gopos; // 0x30
	[ProtoMember(9)]
	public uint cs_gopos; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string cs_sub_gopos; // 0x40
	[ProtoMember(11)]
	[DefaultValue("")]
	public string cs_backup_sub_gopos; // 0x48
	[ProtoMember(12)]
	public uint tutorial_gopos; // 0x50
	[DefaultValue("")]
	[ProtoMember(13)]
	public string br_tutorial_sub_gopos; // 0x58
	[DefaultValue("")]
	[ProtoMember(14)]
	public string cs_tutorial_sub_gopos; // 0x60
	[ProtoMember(15)]
	public uint default_performance; // 0x68
	[ProtoMember(16)]
	[DefaultValue("")]
	public string default_player_id_num; // 0x70

	// Methods

	// RVA: 0x41B1C94 Offset: 0x41B1C94 VA: 0x41B1C94
	public void .ctor() { }
}

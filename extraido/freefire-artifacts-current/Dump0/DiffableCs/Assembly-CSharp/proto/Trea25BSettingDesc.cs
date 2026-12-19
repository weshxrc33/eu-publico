// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Trea25BSettingDesc // TypeDefIndex: 11058
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint once_consume; // 0x14
	[ProtoMember(3)]
	public uint daily_be_helped_count; // 0x18
	[ProtoMember(4)]
	public uint friend_lock_time; // 0x1C
	[ProtoMember(5)]
	public uint consume_goldenshovel; // 0x20
	[ProtoMember(6)]
	public List<string> even_mocha_user_tags; // 0x28
	[ProtoMember(7)]
	public uint br_gopos; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string br_sub_gopos; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string br_backup_sub_gopos; // 0x40
	[ProtoMember(10)]
	public uint cs_gopos; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string cs_sub_gopos; // 0x50
	[ProtoMember(12)]
	[DefaultValue("")]
	public string cs_backup_sub_gopos; // 0x58
	[ProtoMember(13)]
	public uint tutorial_gopos; // 0x60
	[ProtoMember(14)]
	[DefaultValue("")]
	public string tutorial_sub_gopos; // 0x68
	[DefaultValue("")]
	[ProtoMember(15)]
	public string event_push_deeplink; // 0x70

	// Methods

	// RVA: 0x40B18BC Offset: 0x40B18BC VA: 0x40B18BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HurricaneBTeamSettingDesc // TypeDefIndex: 10645
{

	// Fields
	[ProtoMember(1)]
	public uint max_member_num; // 0x10
	[ProtoMember(2)]
	public uint process_per_level; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string invite_bg; // 0x18
	[ProtoMember(4)]
	public uint process_per_loop_reward; // 0x20
	[ProtoMember(5)]
	public EInventory.AwardType award_type; // 0x24
	[ProtoMember(6)]
	public uint award_id; // 0x28
	[ProtoMember(7)]
	public uint award_num; // 0x2C
	[ProtoMember(8)]
	public uint award_expire_time; // 0x30

	// Methods

	// RVA: 0x3FBBED4 Offset: 0x3FBBED4 VA: 0x3FBBED4
	public void .ctor() { }
}

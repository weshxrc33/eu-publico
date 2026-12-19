// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetProfileAllDescRes // TypeDefIndex: 8048
{

	// Fields
	[ProtoMember(2)]
	public CSGetHideAvatarRes hide; // 0x10
	[ProtoMember(3)]
	public CSGetAvatarAwakenRes avatar_awaken; // 0x18
	[ProtoMember(4)]
	public CSGetGoPosRes go_pos; // 0x20
	[ProtoMember(5)]
	public BuddySkillSettingDesc buddy_skill_setting; // 0x28
	[ProtoMember(6)]
	public List<AvatarProficiencyRewardDesc> proficiency_reward_descs; // 0x30
	[ProtoMember(7)]
	public List<AvatarProficiencyLevelDesc> proficiency_level_descs; // 0x38
	[ProtoMember(8)]
	public List<AvatarJumpDesc> avatar_jump_descs; // 0x40
	[ProtoMember(10)]
	public List<LoadoutModePresetCorrelationDesc> mode_preset_correlation_list; // 0x48
	[ProtoMember(11)]
	public List<AvatarNewDesc> avatar_new_descs; // 0x50

	// Methods

	// RVA: 0x3BA4DC4 Offset: 0x3BA4DC4 VA: 0x3BA4DC4
	public void .ctor() { }
}

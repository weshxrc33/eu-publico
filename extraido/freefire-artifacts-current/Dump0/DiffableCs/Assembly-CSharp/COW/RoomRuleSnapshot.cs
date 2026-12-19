// Dll : Assembly-CSharp.dll
// Namespace: COW
[ProtoContract]
public class RoomRuleSnapshot // TypeDefIndex: 25038
{

	// Fields
	[ProtoMember(1)]
	public uint SchemaVersion; // 0x10
	[ProtoMember(2)]
	public uint MapId; // 0x14
	[ProtoMember(3)]
	public uint GameMode; // 0x18
	[ProtoMember(4)]
	public uint GroupMode; // 0x1C
	[ProtoMember(5)]
	public uint MaxMemberNum; // 0x20
	[ProtoMember(6)]
	public uint MaxSpectatorNum; // 0x24
	[ProtoMember(7)]
	public uint MinPlayerLevel; // 0x28
	[ProtoMember(8)]
	public bool EnableDeathSpectate; // 0x2C
	[ProtoMember(9)]
	public ERoom.Type RoomType; // 0x30
	[ProtoMember(10)]
	public uint LevelVisualStyle; // 0x34
	[ProtoMember(11)]
	public uint RoomSetting; // 0x38
	[ProtoMember(12)]
	public uint RoomSetting2; // 0x3C
	[ProtoMember(13)]
	public uint RoomSetting3; // 0x40
	[ProtoMember(14)]
	public bool EnableEmulatorCheck; // 0x44
	[ProtoMember(15)]
	public bool ContestantRoleCheck; // 0x45
	[ProtoMember(16)]
	public bool EnableLimitedEventGameplay; // 0x46
	[ProtoMember(17)]
	public bool IsRoomAfkOpen; // 0x47
	[ProtoMember(18)]
	public bool IsSoleActiveSkill; // 0x48
	[ProtoMember(19)]
	public bool EnableScoreBoard; // 0x49
	[ProtoMember(20)]
	public bool EnableSkillBP; // 0x4A
	[ProtoMember(21)]
	public bool EnableHonorChallenge; // 0x4B
	[ProtoMember(22)]
	public bool IsCSAdvanced; // 0x4C
	[ProtoMember(23)]
	public byte[] CSAdvancedSetting; // 0x50
	[ProtoMember(24)]
	public bool EnableCSZoneSelect; // 0x58
	[ProtoMember(25)]
	public byte[] CSZoneSelect; // 0x60
	[ProtoMember(26)]
	public byte[] SpectateSettings; // 0x68
	[ProtoMember(27)]
	public RoomSkillRestriction SkillRestriction; // 0x70

	// Methods

	// RVA: 0x458A490 Offset: 0x458A490 VA: 0x458A490
	public bool TryGetRoomSettingBooleanValue(UIModelCustomRoom.ECustomRoomGameSetting settingEnum, out bool enabled) { }

	// RVA: 0x458A548 Offset: 0x458A548 VA: 0x458A548
	public void .ctor() { }
}

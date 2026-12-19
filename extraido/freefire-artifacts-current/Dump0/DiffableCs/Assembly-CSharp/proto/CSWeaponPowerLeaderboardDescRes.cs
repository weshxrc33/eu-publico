// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSWeaponPowerLeaderboardDescRes : IMessage // TypeDefIndex: 9334
{

	// Fields
	[ProtoMember(4)]
	public List<WeaponPowerLeaderboardAwardDesc> awards; // 0x10
	[ProtoMember(5)]
	public List<WeaponPowerLeaderboardTitleDesc> titles; // 0x18
	[ProtoMember(6)]
	public List<WeaponPowerSwitchDesc> switches; // 0x20
	[ProtoMember(7)]
	public WeaponPowerSettingDesc weapon_power_setting; // 0x28
	[ProtoMember(8)]
	public List<CSWeaponPowerLeaderboardDescRes.RegionDesc> region_descs; // 0x30

	// Methods

	// RVA: 0x3CB184C Offset: 0x3CB184C VA: 0x3CB184C
	public void .ctor() { }

	// RVA: 0x3CB19D4 Offset: 0x3CB19D4 VA: 0x3CB19D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class RegionDesc : IMessage // TypeDefIndex: 9333
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public WeaponPowerLeaderboardSettingsDesc settings; // 0x18
	[ProtoMember(3)]
	public List<WeaponPowerLeaderboardAreaListDesc> areas; // 0x20
	[ProtoMember(4)]
	public List<WeaponPowerLeaderboardDesc> leaderboards; // 0x28

	// Methods

	// RVA: 0x3CB20D8 Offset: 0x3CB20D8 VA: 0x3CB20D8
	public void .ctor() { }

	// RVA: 0x3CB21E4 Offset: 0x3CB21E4 VA: 0x3CB21E4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

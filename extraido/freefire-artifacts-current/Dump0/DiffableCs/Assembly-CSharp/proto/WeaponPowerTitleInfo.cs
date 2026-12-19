// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerTitleInfo : IMessage // TypeDefIndex: 6993
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint title_cfg_id; // 0x18
	[ProtoMember(3)]
	public ulong leaderboard_id; // 0x20
	[ProtoMember(4)]
	public uint weapon_id; // 0x28
	[ProtoMember(5)]
	public uint rank; // 0x2C
	[ProtoMember(6)]
	public long expire_time; // 0x30
	[ProtoMember(7)]
	public long reward_time; // 0x38
	public string RegionName; // 0x40
	public ELeaderBoardTitleRegionType RegionType; // 0x48
	public bool IsBr; // 0x4C
	public ELeaderBoardTitleType TitleType; // 0x50

	// Methods

	// RVA: 0x3A89794 Offset: 0x3A89794 VA: 0x3A89794
	public void .ctor() { }

	// RVA: 0x3A89838 Offset: 0x3A89838 VA: 0x3A89838
	private void OnConstructor() { }

	// RVA: 0x3A898A0 Offset: 0x3A898A0 VA: 0x3A898A0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

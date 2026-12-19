// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTitleInfo : IMessage // TypeDefIndex: 7376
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
	public uint rank; // 0x28
	[ProtoMember(5)]
	public long expire_time; // 0x30
	[ProtoMember(6)]
	public long reward_time; // 0x38
	public string RegionName; // 0x40
	public bool IsBr; // 0x48
	public ELeaderBoardTitleRegionType RegionType; // 0x4C

	// Methods

	// RVA: 0x3A91B20 Offset: 0x3A91B20 VA: 0x3A91B20
	public void .ctor() { }

	// RVA: 0x3A91BC4 Offset: 0x3A91BC4 VA: 0x3A91BC4
	private void OnConstructor() { }

	// RVA: 0x3A91C2C Offset: 0x3A91C2C VA: 0x3A91C2C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

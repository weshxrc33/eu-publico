// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingTitleInfo : IMessage // TypeDefIndex: 6995
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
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
	public ELeaderBoardTitleRegionType RegionType; // 0x48
	public bool IsBr; // 0x4C

	// Methods

	// RVA: 0x3A89C34 Offset: 0x3A89C34 VA: 0x3A89C34
	public void .ctor() { }

	// RVA: 0x3A89CD8 Offset: 0x3A89CD8 VA: 0x3A89CD8
	private void OnConstructor() { }

	// RVA: 0x3A89D40 Offset: 0x3A89D40 VA: 0x3A89D40 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

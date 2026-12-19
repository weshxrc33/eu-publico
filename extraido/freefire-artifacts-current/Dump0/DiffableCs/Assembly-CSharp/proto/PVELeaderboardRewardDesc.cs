// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVELeaderboardRewardDesc // TypeDefIndex: 10837
{

	// Fields
	[ProtoMember(1)]
	public uint leaderboard_id; // 0x10
	[ProtoMember(2)]
	public uint main_type; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public List<string> regions; // 0x20
	[ProtoMember(5)]
	public uint lower_rank; // 0x28
	[ProtoMember(6)]
	public uint higher_rank; // 0x2C
	[ProtoMember(7)]
	public List<AwardDesc> awards; // 0x30

	// Methods

	// RVA: 0x40A6D7C Offset: 0x40A6D7C VA: 0x40A6D7C
	public void .ctor() { }
}

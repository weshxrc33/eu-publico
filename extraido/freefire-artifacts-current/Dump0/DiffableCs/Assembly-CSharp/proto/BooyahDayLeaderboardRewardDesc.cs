// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDayLeaderboardRewardDesc // TypeDefIndex: 10598
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint rank_type; // 0x14
	[ProtoMember(3)]
	public uint rank_lower; // 0x18
	[ProtoMember(4)]
	public uint rank_upper; // 0x1C
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3FBA3A0 Offset: 0x3FBA3A0 VA: 0x3FBA3A0
	public void .ctor() { }
}

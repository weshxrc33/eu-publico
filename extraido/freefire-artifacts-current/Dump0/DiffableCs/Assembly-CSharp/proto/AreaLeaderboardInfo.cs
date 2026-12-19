// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AreaLeaderboardInfo // TypeDefIndex: 9503
{

	// Fields
	[ProtoMember(1)]
	public ELeaderboard.LeaderboardMainType main_type; // 0x10
	[ProtoMember(2)]
	public List<AreaLeaderboardInfo.SubInfo> subs; // 0x18

	// Methods

	// RVA: 0x3DAD01C Offset: 0x3DAD01C VA: 0x3DAD01C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SubInfo // TypeDefIndex: 9502
{

	// Fields
	[ProtoMember(1)]
	public ulong sub_key; // 0x10
	[ProtoMember(2)]
	public long next_award_time; // 0x18

	// Methods

	// RVA: 0x3DAD0A8 Offset: 0x3DAD0A8 VA: 0x3DAD0A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanAreaLeaderboardInfo // TypeDefIndex: 8033
{

	// Fields
	[ProtoMember(1)]
	public ELeaderboard.LeaderboardMainType main_type; // 0x10
	[ProtoMember(2)]
	public List<ClanAreaLeaderboardInfo.SubInfo> subs; // 0x18

	// Methods

	// RVA: 0x3BA4824 Offset: 0x3BA4824 VA: 0x3BA4824
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SubInfo // TypeDefIndex: 8032
{

	// Fields
	[ProtoMember(1)]
	public ulong sub_key; // 0x10
	[ProtoMember(2)]
	public long next_award_time; // 0x18

	// Methods

	// RVA: 0x3BA48B0 Offset: 0x3BA48B0 VA: 0x3BA48B0
	public void .ctor() { }
}

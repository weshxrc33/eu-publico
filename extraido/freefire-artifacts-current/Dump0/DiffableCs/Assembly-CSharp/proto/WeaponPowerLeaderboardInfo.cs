// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerLeaderboardInfo // TypeDefIndex: 9332
{

	// Fields
	[ProtoMember(1)]
	public ELeaderboard.LeaderboardMainType main_type; // 0x10
	[ProtoMember(2)]
	public List<WeaponPowerLeaderboardInfo.SubInfo> subs; // 0x18

	// Methods

	// RVA: 0x3CB17B8 Offset: 0x3CB17B8 VA: 0x3CB17B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SubInfo // TypeDefIndex: 9331
{

	// Fields
	[ProtoMember(1)]
	public ulong sub_key; // 0x10
	[ProtoMember(2)]
	public long next_award_time; // 0x18

	// Methods

	// RVA: 0x3CB1844 Offset: 0x3CB1844 VA: 0x3CB1844
	public void .ctor() { }
}

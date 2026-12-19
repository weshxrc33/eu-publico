// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchRecordPersonal : IEventContext // TypeDefIndex: 26834
{

	// Fields
	public uint Ranking; // 0x10
	public ulong MatchID; // 0x18
	public uint MatchMode; // 0x20
	public uint GameMode; // 0x24
	public uint MapID; // 0x28
	public uint GroupMode; // 0x2C
	public uint TotalRanking; // 0x30
	public int Rating; // 0x34
	public int DeltaRating; // 0x38
	public uint Kills; // 0x3C
	public ulong EndMatchTimeStamp; // 0x40
	public uint Revive; // 0x48
	public uint Knockdown; // 0x4C
	public uint Healing; // 0x50
	public uint Resurrect; // 0x54
	public uint SurvivalTime; // 0x58
	public uint HeadShoot; // 0x5C
	public uint Damage; // 0x60
	public bool IsAlive; // 0x64
	public uint Deaths; // 0x68
	public uint Arms; // 0x6C
	public AchievementData AchvData; // 0x70
	public List<TeammateStats> TeammateList; // 0x78
	public uint championshipType; // 0x80
	public MatchStats mystats; // 0x88
	public MatchIncome MatchIncome; // 0x90
	public WerewolvesInfo werewolvesInfo; // 0x98
	public ERanking.RankingMedalType BrRankMedalType; // 0xA0
	public ERanking.RankingMedalType CsRankMedalType; // 0xA4

	// Properties
	public string MapName { get; }

	// Methods

	// RVA: 0x4BF3F24 Offset: 0x4BF3F24 VA: 0x4BF3F24
	public string get_MapName() { }

	// RVA: 0x4BF4000 Offset: 0x4BF4000 VA: 0x4BF4000
	public void .ctor(MatchAccountStats matchAccountStats) { }
}

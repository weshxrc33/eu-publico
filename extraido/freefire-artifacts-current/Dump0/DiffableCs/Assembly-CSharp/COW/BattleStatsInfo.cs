// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BattleStatsInfo // TypeDefIndex: 26577
{

	// Fields
	public uint Wins; // 0x10
	public uint Kills; // 0x14
	public uint Deaths; // 0x18
	public uint MvpCount; // 0x1C
	public uint Damage; // 0x20
	public uint GamesPlayed; // 0x24
	public uint DoubleKills; // 0x28
	public uint TripleKills; // 0x2C
	public uint FourKills; // 0x30
	public uint HeadShotKills; // 0x34
	public uint Assists; // 0x38
	public uint Top10PercentTimes; // 0x3C
	public uint SurvivalTime; // 0x40
	public uint OneGameMostKills; // 0x44
	public uint OneGameMostDamage; // 0x48
	public double BRRating; // 0x50
	public double CSRating; // 0x58
	public uint IconicWeaponID; // 0x60
	public uint IconicWeaponKill; // 0x64
	public uint IconicWeaponHeadshotKill; // 0x68
	public uint IconicWeaponDamage; // 0x6C
	public uint MaxStreakGoldMedal; // 0x70
	public uint MaxStreakSilverMedal; // 0x74

	// Methods

	[IDTag(0)]
	// RVA: 0x4ADC5E8 Offset: 0x4ADC5E8 VA: 0x4ADC5E8
	public static BattleStatsInfo op_Implicit(StatsInfo info) { }

	// RVA: 0x4ADC6AC Offset: 0x4ADC6AC VA: 0x4ADC6AC
	public void .ctor() { }

	// RVA: 0x4ADC6B4 Offset: 0x4ADC6B4 VA: 0x4ADC6B4
	public void .ctor(CSPeakIconicWeaponInfo info, uint gamesPlayed) { }

	[IDTag(1)]
	// RVA: 0x4ADC718 Offset: 0x4ADC718 VA: 0x4ADC718
	public static BattleStatsInfo op_Implicit(BRStatsInfo info) { }
}

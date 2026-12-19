// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpengroupContext : IEventContext // TypeDefIndex: 12193
{

	// Fields
	public readonly bool IsRanking; // 0x10
	public readonly List<uint> MapIds; // 0x18
	public readonly uint GameMode; // 0x20
	public readonly MHDHIJFMCHE GroupMode; // 0x24
	public readonly uint Difficulty; // 0x28
	public readonly uint MatchMode; // 0x2C
	public readonly EGroup.CreateFromType FromType; // 0x30
	public readonly bool IsRandomMap; // 0x34
	public readonly bool IntraTeamDuel; // 0x35
	public readonly uint RequireRank; // 0x38
	public readonly string GroupTags; // 0x40
	public readonly uint RequireMaxRank; // 0x48
	public readonly bool HasIsRanking; // 0x4C
	public readonly bool HasMapIds; // 0x4D
	public readonly bool HasGameMode; // 0x4E
	public readonly bool HasGroupMode; // 0x4F
	public readonly bool HasDifficulty; // 0x50
	public readonly bool HasMatchMode; // 0x51
	public readonly bool HasFromType; // 0x52
	public readonly bool HasIsRandomMap; // 0x53
	public readonly bool HasIntraTeamDuel; // 0x54
	public readonly bool HasRequireRank; // 0x55
	public readonly bool HasGroupTags; // 0x56
	public readonly bool HasRequireMaxRank; // 0x57

	// Methods

	// RVA: 0x5349D10 Offset: 0x5349D10 VA: 0x5349D10
	private void .ctor(int argCount, bool isRanking, List<uint> mapIds, uint gameMode, MHDHIJFMCHE groupMode, uint difficulty, uint matchMode, EGroup.CreateFromType fromType, bool isRandomMap, bool intraTeamDuel, uint requireRank, string groupTags, uint requireMaxRank) { }

	// RVA: 0x5349E2C Offset: 0x5349E2C VA: 0x5349E2C
	public void .ctor(bool isRanking) { }

	// RVA: 0x5349E98 Offset: 0x5349E98 VA: 0x5349E98
	public void .ctor(bool isRanking, List<uint> mapIds, uint gameMode, MHDHIJFMCHE groupMode, uint difficulty, uint matchMode, EGroup.CreateFromType fromType, bool isRandomMap) { }

	// RVA: 0x5349F48 Offset: 0x5349F48 VA: 0x5349F48
	public void .ctor(bool isRanking, List<uint> mapIds, uint gameMode, MHDHIJFMCHE groupMode, uint difficulty, uint matchMode, EGroup.CreateFromType fromType, bool isRandomMap, bool intraTeamDuel) { }

	// RVA: 0x534A004 Offset: 0x534A004 VA: 0x534A004
	public void .ctor(bool isRanking, List<uint> mapIds, uint gameMode, MHDHIJFMCHE groupMode, uint difficulty, uint matchMode, EGroup.CreateFromType fromType, bool isRandomMap, bool intraTeamDuel, uint requireRank, string groupTags, uint requireMaxRank) { }
}

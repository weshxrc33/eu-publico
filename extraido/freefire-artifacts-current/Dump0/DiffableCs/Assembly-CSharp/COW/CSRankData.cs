// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSRankData : CSVBaseData // TypeDefIndex: 11404
{

	// Fields
	public uint SeasonStart; // 0x10
	public uint SeasonEnd; // 0x14
	public int Rank; // 0x18
	public int RankSortID; // 0x1C
	public string RankName; // 0x20
	public uint RankUpStar; // 0x28
	public uint LowerBound; // 0x2C
	public uint UpperBound; // 0x30
	public bool IsRankProtect; // 0x34
	public ResourceID IconRes; // 0x38
	public ResourceID BigIconRes; // 0x3C
	public ResourceID LobbyIconRes; // 0x40
	public ResourceID LadderSeasonRes; // 0x44
	public ResourceID FullScreenRankUpRes; // 0x48
	public string FullScreenRankUpClipName; // 0x50
	public string FullScreenRankUpCrossModeClipName; // 0x58
	public int RankAnimationSwitch; // 0x60
	public int RankGroup; // 0x64
	public int LobbyIconVFX; // 0x68
	public uint AchieveProtectionScore; // 0x6C
	public uint RankStage; // 0x70
	public uint FirstHeroicRank; // 0x74
	public ResourceID LadderIconUIFXRes; // 0x78
	public ResourceID CrossMatchModeIconRes; // 0x7C
	public ResourceID CrossMatchModeUIFXRes; // 0x80
	public string SuperBigIconCDN; // 0x88
	public ResourceID LadderSuperBigIconUIFXRes; // 0x90

	// Methods

	// RVA: 0x475AFE4 Offset: 0x475AFE4 VA: 0x475AFE4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475B040 Offset: 0x475B040 VA: 0x475B040 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475B994 Offset: 0x475B994 VA: 0x475B994
	public void .ctor() { }

	// RVA: 0x475BA1C Offset: 0x475BA1C VA: 0x475BA1C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475BA68 Offset: 0x475BA68 VA: 0x475BA68
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

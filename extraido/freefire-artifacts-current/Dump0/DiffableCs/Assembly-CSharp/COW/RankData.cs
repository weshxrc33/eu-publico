// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankData : CSVBaseData // TypeDefIndex: 11615
{

	// Fields
	public uint SeasonStart; // 0x10
	public uint SeasonEnd; // 0x14
	public int Rank; // 0x18
	public int RankSortID; // 0x1C
	public string RankName; // 0x20
	public int LowerBound; // 0x28
	public int UpperBound; // 0x2C
	public ResourceID IconRes; // 0x30
	public ResourceID BigIconRes; // 0x34
	public ResourceID LobbyIconRes; // 0x38
	public ResourceID LadderSeasonRes; // 0x3C
	public int RankAnimationSwitch; // 0x40
	public int RankGroup; // 0x44
	public ResourceID FullScreenRankUpRes; // 0x48
	public string FullScreenRankUpClipName; // 0x50
	public string FullScreenRankUpCrossModeClipName; // 0x58
	public int LobbyIconVFX; // 0x60
	public uint RankStage; // 0x64
	public uint StarCount; // 0x68
	public ResourceID ColorResource; // 0x6C
	public ResourceID LadderIconUIFXRes; // 0x70
	public ResourceID CrossMatchModeIconRes; // 0x74
	public ResourceID CrossMatchModeUIFXRes; // 0x78
	public string RankDetailedName; // 0x80
	public string SuperBigIconCDN; // 0x88
	public ResourceID LadderSuperBigIconUIFXRes; // 0x90

	// Methods

	// RVA: 0x4CAA084 Offset: 0x4CAA084 VA: 0x4CAA084 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CAA0E0 Offset: 0x4CAA0E0 VA: 0x4CAA0E0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CAAA24 Offset: 0x4CAAA24 VA: 0x4CAAA24
	public void .ctor() { }

	// RVA: 0x4CAAAAC Offset: 0x4CAAAAC VA: 0x4CAAAAC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CAAAF8 Offset: 0x4CAAAF8 VA: 0x4CAAAF8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

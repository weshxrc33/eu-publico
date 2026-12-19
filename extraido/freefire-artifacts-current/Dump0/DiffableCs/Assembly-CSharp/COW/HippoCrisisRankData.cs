// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisRankData : CSVBaseData, IGetId // TypeDefIndex: 11529
{

	// Fields
	public uint SeasonStart; // 0x10
	public uint SeasonEnd; // 0x14
	public uint Rank; // 0x18
	public int RankSortid; // 0x1C
	public string RankName; // 0x20
	public int LowerBound; // 0x28
	public int UpperBound; // 0x2C
	public ResourceID Icon; // 0x30
	public ResourceID BigIcon; // 0x34
	public ResourceID LadderSeasonRes; // 0x38
	public int RankAnimationSwitch; // 0x3C
	public uint RankStage; // 0x40
	public int RankGroup; // 0x44
	public ResourceID FullScreenRankUpRes; // 0x48
	public string FullScreenRankUpClipName; // 0x50
	public ResourceID LadderIconUIFX; // 0x58

	// Methods

	// RVA: 0x49BF9D8 Offset: 0x49BF9D8 VA: 0x49BF9D8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BFA34 Offset: 0x49BFA34 VA: 0x49BFA34 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BFA8C Offset: 0x49BFA8C VA: 0x49BFA8C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BFAE4 Offset: 0x49BFAE4 VA: 0x49BFAE4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BFB3C Offset: 0x49BFB3C VA: 0x49BFB3C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BFE14 Offset: 0x49BFE14 VA: 0x49BFE14
	public void .ctor() { }

	// RVA: 0x49BFE9C Offset: 0x49BFE9C VA: 0x49BFE9C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BFEE8 Offset: 0x49BFEE8 VA: 0x49BFEE8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BFEF0 Offset: 0x49BFEF0 VA: 0x49BFEF0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BFEF8 Offset: 0x49BFEF8 VA: 0x49BFEF8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

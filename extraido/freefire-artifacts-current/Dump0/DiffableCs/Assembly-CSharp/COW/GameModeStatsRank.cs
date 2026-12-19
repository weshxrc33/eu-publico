// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameModeStatsRank : CSVBaseData, IGetId // TypeDefIndex: 11496
{

	// Fields
	public uint Rank; // 0x10
	public string RankName; // 0x18
	public uint LowerBound; // 0x20
	public uint UpperBound; // 0x24
	public ResourceID Icon; // 0x28
	public ResourceID BigIcon; // 0x2C

	// Methods

	// RVA: 0x49B5800 Offset: 0x49B5800 VA: 0x49B5800 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49B585C Offset: 0x49B585C VA: 0x49B585C Slot: 14
	public uint GetId() { }

	// RVA: 0x49B58B4 Offset: 0x49B58B4 VA: 0x49B58B4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49B590C Offset: 0x49B590C VA: 0x49B590C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49B5964 Offset: 0x49B5964 VA: 0x49B5964 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49B5AF0 Offset: 0x49B5AF0 VA: 0x49B5AF0
	public void .ctor() { }

	// RVA: 0x49B5B78 Offset: 0x49B5B78 VA: 0x49B5B78
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49B5BC4 Offset: 0x49B5BC4 VA: 0x49B5BC4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49B5BCC Offset: 0x49B5BCC VA: 0x49B5BCC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49B5BD4 Offset: 0x49B5BD4 VA: 0x49B5BD4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

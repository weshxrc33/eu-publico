// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankBRStarScoreData : CSVBaseData // TypeDefIndex: 11814
{

	// Fields
	public uint Rank; // 0x10
	public uint StarCount; // 0x14
	public bool IsFuncAlive; // 0x18
	public uint LowerBound; // 0x1C
	public uint UpperBound; // 0x20
	public ResourceID ColorResource; // 0x24

	// Methods

	// RVA: 0x4F309AC Offset: 0x4F309AC VA: 0x4F309AC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F30A60 Offset: 0x4F30A60 VA: 0x4F30A60 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F30CF4 Offset: 0x4F30CF4 VA: 0x4F30CF4
	public void .ctor() { }

	// RVA: 0x4F30DD0 Offset: 0x4F30DD0 VA: 0x4F30DD0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F30E1C Offset: 0x4F30E1C VA: 0x4F30E1C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

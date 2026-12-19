// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PVEDropShowcaseData : CSVBaseData // TypeDefIndex: 11810
{

	// Fields
	public uint ConfigId; // 0x10
	public int Difficulty; // 0x14
	public uint ItemId; // 0x18
	public bool IsPVEToken; // 0x1C
	public bool IsMainDrop; // 0x1D
	public uint GoPos; // 0x20
	public string SubGoPos; // 0x28

	// Methods

	// RVA: 0x4F2FC00 Offset: 0x4F2FC00 VA: 0x4F2FC00 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2FC5C Offset: 0x4F2FC5C VA: 0x4F2FC5C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F2FE90 Offset: 0x4F2FE90 VA: 0x4F2FE90
	public void .ctor() { }

	// RVA: 0x4F2FF18 Offset: 0x4F2FF18 VA: 0x4F2FF18
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2FF64 Offset: 0x4F2FF64 VA: 0x4F2FF64
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReportProfileConfigData : CSVBaseData // TypeDefIndex: 11841
{

	// Fields
	public uint Id; // 0x10
	public string Region; // 0x18
	public uint Type; // 0x20
	public uint[] ReportMainType; // 0x28

	// Methods

	// RVA: 0x4F38AFC Offset: 0x4F38AFC VA: 0x4F38AFC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F38B58 Offset: 0x4F38B58 VA: 0x4F38B58 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F38D00 Offset: 0x4F38D00 VA: 0x4F38D00 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F38DE8 Offset: 0x4F38DE8 VA: 0x4F38DE8
	public void .ctor() { }

	// RVA: 0x4F38E70 Offset: 0x4F38E70 VA: 0x4F38E70
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F38EBC Offset: 0x4F38EBC VA: 0x4F38EBC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F38EC4 Offset: 0x4F38EC4 VA: 0x4F38EC4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

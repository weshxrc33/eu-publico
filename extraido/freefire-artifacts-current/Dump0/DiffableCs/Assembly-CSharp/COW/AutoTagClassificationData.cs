// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTagClassificationData : CSVBaseData // TypeDefIndex: 11247
{

	// Fields
	public uint MainPriority; // 0x10
	public ICDBMNGLDFK Type; // 0x14
	public int SubType; // 0x18
	public AutoSearchItemDataIDNum[] ItemArray; // 0x20

	// Methods

	// RVA: 0x43E69E8 Offset: 0x43E69E8 VA: 0x43E69E8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E6A44 Offset: 0x43E6A44 VA: 0x43E6A44 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E6DBC Offset: 0x43E6DBC VA: 0x43E6DBC
	public static int AutoSearchComparison(AutoTagClassificationData t1, AutoTagClassificationData t2) { }

	// RVA: 0x43E6E38 Offset: 0x43E6E38 VA: 0x43E6E38
	public static List<AutoTagClassificationData> GetAutoSearchSortedList() { }

	// RVA: 0x43E7188 Offset: 0x43E7188 VA: 0x43E7188
	public void .ctor() { }

	// RVA: 0x43E7210 Offset: 0x43E7210 VA: 0x43E7210
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E725C Offset: 0x43E725C VA: 0x43E725C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

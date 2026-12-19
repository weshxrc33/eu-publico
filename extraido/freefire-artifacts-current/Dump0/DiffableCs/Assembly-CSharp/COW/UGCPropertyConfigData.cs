// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPropertyConfigData : CSVBaseData, IGetId // TypeDefIndex: 11990
{

	// Fields
	public string TypeName; // 0x10
	public string PropertyValue; // 0x18
	private EBEPropertyHideRule PropertyHideRule; // 0x20
	private EBEDevOnlyRule DevOnlyRule; // 0x24
	private uint ID; // 0x28

	// Methods

	// RVA: 0x50DF340 Offset: 0x50DF340 VA: 0x50DF340 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50DF548 Offset: 0x50DF548 VA: 0x50DF548 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DF5A4 Offset: 0x50DF5A4 VA: 0x50DF5A4 Slot: 14
	public uint GetId() { }

	// RVA: 0x50DF5FC Offset: 0x50DF5FC VA: 0x50DF5FC
	public bool IsDevOnly() { }

	// RVA: 0x50DF660 Offset: 0x50DF660 VA: 0x50DF660
	public bool IsHide() { }

	// RVA: 0x50DF6C4 Offset: 0x50DF6C4 VA: 0x50DF6C4
	public void .ctor() { }

	// RVA: 0x50DF74C Offset: 0x50DF74C VA: 0x50DF74C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x50DF754 Offset: 0x50DF754 VA: 0x50DF754
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}

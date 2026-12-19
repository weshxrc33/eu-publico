// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VoucherData : CSVBaseData // TypeDefIndex: 12023
{

	// Fields
	public uint ID; // 0x10
	public uint VoucherType; // 0x14
	public uint DeductItemType; // 0x18
	public uint DeductItemID; // 0x1C
	public uint Maxmount; // 0x20
	public uint Deductmount; // 0x24
	public bool isUse; // 0x28

	// Methods

	// RVA: 0x5199FA8 Offset: 0x5199FA8 VA: 0x5199FA8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519A004 Offset: 0x519A004 VA: 0x519A004 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x519A208 Offset: 0x519A208 VA: 0x519A208
	public void .ctor() { }

	// RVA: 0x519A290 Offset: 0x519A290 VA: 0x519A290
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519A2DC Offset: 0x519A2DC VA: 0x519A2DC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

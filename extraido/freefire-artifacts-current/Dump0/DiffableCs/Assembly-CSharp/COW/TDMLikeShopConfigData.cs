// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class TDMLikeShopConfigData : CSVBaseData // TypeDefIndex: 11927
{

	// Fields
	public uint indexID; // 0x10
	public List<TDMLikeShopItem> items; // 0x18
	public uint mainItemId; // 0x20
	public uint price; // 0x24
	public uint filter; // 0x28
	public bool displayFirstOne; // 0x2C
	public uint limitation; // 0x30

	// Methods

	// RVA: 0x50CF5D0 Offset: 0x50CF5D0 VA: 0x50CF5D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50CF62C Offset: 0x50CF62C VA: 0x50CF62C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50CFAF0 Offset: 0x50CFAF0 VA: 0x50CFAF0
	public void .ctor() { }

	// RVA: 0x50CFBA8 Offset: 0x50CFBA8 VA: 0x50CFBA8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50CFBF4 Offset: 0x50CFBF4 VA: 0x50CFBF4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

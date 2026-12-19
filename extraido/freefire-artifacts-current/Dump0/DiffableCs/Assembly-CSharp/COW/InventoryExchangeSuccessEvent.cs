// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InventoryExchangeSuccessEvent : GEvent // TypeDefIndex: 12829
{

	// Fields
	public bool Success; // 0x10
	public uint PickupDataID; // 0x14
	public uint DropDataID; // 0x18
	public uint DropCount; // 0x1C

	// Methods

	// RVA: 0x55007F8 Offset: 0x55007F8 VA: 0x55007F8
	public void Reset(bool paramSuccess, uint paramPickupDataID, uint paramDropDataID, uint paramDropCount) { }

	// RVA: 0x5500704 Offset: 0x5500704 VA: 0x5500704
	public void .ctor() { }
}

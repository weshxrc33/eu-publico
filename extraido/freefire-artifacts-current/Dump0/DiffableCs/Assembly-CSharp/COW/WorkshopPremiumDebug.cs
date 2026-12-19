// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopPremiumDebug : CSVBaseData, IGetId // TypeDefIndex: 12124
{

	// Fields
	public uint store_id; // 0x10
	public string name; // 0x18
	public uint item_id; // 0x20
	public uint gems_price; // 0x24

	// Methods

	// RVA: 0x533C830 Offset: 0x533C830 VA: 0x533C830 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533C88C Offset: 0x533C88C VA: 0x533C88C Slot: 14
	public uint GetId() { }

	// RVA: 0x533C8E4 Offset: 0x533C8E4 VA: 0x533C8E4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x533C9D0 Offset: 0x533C9D0 VA: 0x533C9D0
	public void .ctor() { }

	// RVA: 0x533CA58 Offset: 0x533CA58 VA: 0x533CA58
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533CAA4 Offset: 0x533CAA4 VA: 0x533CAA4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponPrice : CSVBaseData, IGetId // TypeDefIndex: 12037
{

	// Fields
	public uint price; // 0x10
	public uint id; // 0x14

	// Methods

	// RVA: 0x519D8B4 Offset: 0x519D8B4 VA: 0x519D8B4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519D910 Offset: 0x519D910 VA: 0x519D910 Slot: 14
	public uint GetId() { }

	// RVA: 0x519D968 Offset: 0x519D968 VA: 0x519D968 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519D9C0 Offset: 0x519D9C0 VA: 0x519D9C0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519DA18 Offset: 0x519DA18 VA: 0x519DA18 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519DAB8 Offset: 0x519DAB8 VA: 0x519DAB8
	public void .ctor() { }

	// RVA: 0x519DB40 Offset: 0x519DB40 VA: 0x519DB40
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519DB8C Offset: 0x519DB8C VA: 0x519DB8C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519DB94 Offset: 0x519DB94 VA: 0x519DB94
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519DB9C Offset: 0x519DB9C VA: 0x519DB9C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesPrivilegeData : CSVBaseData, IGetId // TypeDefIndex: 11323
{

	// Fields
	public uint PrivilegeId; // 0x10
	public string PrivilegeDesc; // 0x18
	public ResourceID PrivilegeIcon; // 0x20

	// Methods

	// RVA: 0x451A2A0 Offset: 0x451A2A0 VA: 0x451A2A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451A2FC Offset: 0x451A2FC VA: 0x451A2FC Slot: 14
	public uint GetId() { }

	// RVA: 0x451A354 Offset: 0x451A354 VA: 0x451A354 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451A534 Offset: 0x451A534 VA: 0x451A534
	public void .ctor() { }

	// RVA: 0x451A5BC Offset: 0x451A5BC VA: 0x451A5BC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451A608 Offset: 0x451A608 VA: 0x451A608
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

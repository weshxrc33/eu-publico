// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIRegionalAllocationTableData : CSVBaseData, IGetId // TypeDefIndex: 11229
{

	// Fields
	public string Region; // 0x10
	public string[] Language; // 0x18
	public uint No; // 0x20

	// Methods

	// RVA: 0x43E1AB4 Offset: 0x43E1AB4 VA: 0x43E1AB4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E1B10 Offset: 0x43E1B10 VA: 0x43E1B10 Slot: 14
	public uint GetId() { }

	// RVA: 0x43E1B68 Offset: 0x43E1B68 VA: 0x43E1B68 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E1BC0 Offset: 0x43E1BC0 VA: 0x43E1BC0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E1C18 Offset: 0x43E1C18 VA: 0x43E1C18 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E1CE0 Offset: 0x43E1CE0 VA: 0x43E1CE0
	public void .ctor() { }

	// RVA: 0x43E1D68 Offset: 0x43E1D68 VA: 0x43E1D68
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E1DB4 Offset: 0x43E1DB4 VA: 0x43E1DB4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E1DBC Offset: 0x43E1DBC VA: 0x43E1DBC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E1DC4 Offset: 0x43E1DC4 VA: 0x43E1DC4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

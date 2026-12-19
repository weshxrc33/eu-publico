// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponAnimLimitedData : CSVBaseData, IGetId // TypeDefIndex: 12025
{

	// Fields
	public uint ItemID; // 0x10
	public int LimitedStyle; // 0x14

	// Methods

	// RVA: 0x519A62C Offset: 0x519A62C VA: 0x519A62C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519A688 Offset: 0x519A688 VA: 0x519A688 Slot: 14
	public uint GetId() { }

	// RVA: 0x519A6E0 Offset: 0x519A6E0 VA: 0x519A6E0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519A738 Offset: 0x519A738 VA: 0x519A738 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519A790 Offset: 0x519A790 VA: 0x519A790 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519A830 Offset: 0x519A830 VA: 0x519A830
	public void .ctor() { }

	// RVA: 0x519A8B8 Offset: 0x519A8B8 VA: 0x519A8B8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519A904 Offset: 0x519A904 VA: 0x519A904
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519A90C Offset: 0x519A90C VA: 0x519A90C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519A914 Offset: 0x519A914 VA: 0x519A914
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

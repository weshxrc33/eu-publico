// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisWeaponData : CSVBaseData, IGetId // TypeDefIndex: 11530
{

	// Fields
	public uint id; // 0x10
	public float repair_cost; // 0x14
	public float durability_cost; // 0x18
	public int durability; // 0x1C

	// Methods

	// RVA: 0x49BFF00 Offset: 0x49BFF00 VA: 0x49BFF00 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BFF5C Offset: 0x49BFF5C VA: 0x49BFF5C Slot: 14
	public uint GetId() { }

	// RVA: 0x49BFFB4 Offset: 0x49BFFB4 VA: 0x49BFFB4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49C000C Offset: 0x49C000C VA: 0x49C000C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49C0064 Offset: 0x49C0064 VA: 0x49C0064 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49C0144 Offset: 0x49C0144 VA: 0x49C0144
	public void .ctor() { }

	// RVA: 0x49C01CC Offset: 0x49C01CC VA: 0x49C01CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C0218 Offset: 0x49C0218 VA: 0x49C0218
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49C0220 Offset: 0x49C0220 VA: 0x49C0220
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49C0228 Offset: 0x49C0228 VA: 0x49C0228
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

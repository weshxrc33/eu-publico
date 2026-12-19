// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSpecializationConfig : CSVBaseData, IGetId // TypeDefIndex: 12050
{

	// Fields
	public string ShopIcon; // 0x10
	public string ShopIconBg; // 0x18
	public uint ID; // 0x20
	public uint WeaponPropertyModifyID; // 0x24
	public int WeaponType; // 0x28
	public uint WeaponID; // 0x2C

	// Methods

	// RVA: 0x51A2AB8 Offset: 0x51A2AB8 VA: 0x51A2AB8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A2B14 Offset: 0x51A2B14 VA: 0x51A2B14 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A2B6C Offset: 0x51A2B6C VA: 0x51A2B6C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51A2BC4 Offset: 0x51A2BC4 VA: 0x51A2BC4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51A2C1C Offset: 0x51A2C1C VA: 0x51A2C1C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A2D50 Offset: 0x51A2D50 VA: 0x51A2D50
	public void .ctor() { }

	// RVA: 0x51A2DD8 Offset: 0x51A2DD8 VA: 0x51A2DD8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A2E24 Offset: 0x51A2E24 VA: 0x51A2E24
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51A2E2C Offset: 0x51A2E2C VA: 0x51A2E2C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51A2E34 Offset: 0x51A2E34 VA: 0x51A2E34
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponVehicleIKFixData : CSVBaseData, IGetId // TypeDefIndex: 12060
{

	// Fields
	public float FemaleMoveAngleZ; // 0x10
	public float FemaleMoveAngleX; // 0x14
	public float FemaleIdleAngleZ; // 0x18
	public float FemaleIdleAngleX; // 0x1C
	public float MaleMoveAngleZ; // 0x20
	public float MaleMoveAngleX; // 0x24
	public float MaleIdleAngleZ; // 0x28
	public float MaleIdleAngleX; // 0x2C
	public uint MountableWeaponType; // 0x30

	// Methods

	// RVA: 0x51A5BDC Offset: 0x51A5BDC VA: 0x51A5BDC Slot: 14
	public uint GetId() { }

	// RVA: 0x51A5C34 Offset: 0x51A5C34 VA: 0x51A5C34 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51A5C8C Offset: 0x51A5C8C VA: 0x51A5C8C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51A5CE4 Offset: 0x51A5CE4 VA: 0x51A5CE4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A5E64 Offset: 0x51A5E64 VA: 0x51A5E64
	public void .ctor() { }

	// RVA: 0x51A5EEC Offset: 0x51A5EEC VA: 0x51A5EEC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51A5EF4 Offset: 0x51A5EF4 VA: 0x51A5EF4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51A5EFC Offset: 0x51A5EFC VA: 0x51A5EFC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

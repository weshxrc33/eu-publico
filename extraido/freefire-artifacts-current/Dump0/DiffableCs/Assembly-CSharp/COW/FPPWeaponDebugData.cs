// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FPPWeaponDebugData : CSVBaseData, IGetId // TypeDefIndex: 11480
{

	// Fields
	public Vector3 WeaponBindPosOffset1; // 0x10
	public Vector3 WeaponBindScale3; // 0x1C
	public Vector3 WeaponBindPosOffset2; // 0x28
	public Vector3 WeaponBindPosOffset3; // 0x34
	public Vector3 WeaponBindScale2; // 0x40
	public Vector3 WeaponBindRotateOffset2; // 0x4C
	public Vector3 WeaponBindRotateOffset3; // 0x58
	public Vector3 WeaponBindScale1; // 0x64
	public Vector3 WeaponBindRotateOffset1; // 0x70
	public uint Id; // 0x7C

	// Methods

	// RVA: 0x488B968 Offset: 0x488B968 VA: 0x488B968 Slot: 14
	public uint GetId() { }

	// RVA: 0x488B9C0 Offset: 0x488B9C0 VA: 0x488B9C0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x488BA18 Offset: 0x488BA18 VA: 0x488BA18 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x488BA70 Offset: 0x488BA70 VA: 0x488BA70 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x488BBA4 Offset: 0x488BBA4 VA: 0x488BBA4
	public void .ctor() { }

	// RVA: 0x488BC2C Offset: 0x488BC2C VA: 0x488BC2C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x488BC34 Offset: 0x488BC34 VA: 0x488BC34
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x488BC3C Offset: 0x488BC3C VA: 0x488BC3C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

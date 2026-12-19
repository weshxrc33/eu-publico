// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FPPCollectionWeapon : CSVBaseData, IGetId // TypeDefIndex: 11479
{

	// Fields
	public Vector3 WeaponBindPosOffset; // 0x10
	public Vector3 FPPBulletRotate; // 0x1C
	public Vector3 FPPBulletPos; // 0x28
	public Vector3 WeaponBindRotateOffset; // 0x34
	public Vector3 WeaponBindScale; // 0x40
	public Vector3 IKTargetRightRotate; // 0x4C
	public Vector3 IKTargetPos; // 0x58
	public Vector3 IKTargetRotate; // 0x64
	public Vector3 IKTargetRightPos; // 0x70
	public Vector3 MuzzleOffset; // 0x7C
	public uint ItemID; // 0x88
	public ResourceID FPPInGameResID; // 0x8C
	public bool IKSwitch; // 0x90
	public bool IKSwitchRight; // 0x91

	// Methods

	// RVA: 0x488B51C Offset: 0x488B51C VA: 0x488B51C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x488B578 Offset: 0x488B578 VA: 0x488B578 Slot: 14
	public uint GetId() { }

	// RVA: 0x488B5D0 Offset: 0x488B5D0 VA: 0x488B5D0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x488B628 Offset: 0x488B628 VA: 0x488B628 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x488B680 Offset: 0x488B680 VA: 0x488B680 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x488B87C Offset: 0x488B87C VA: 0x488B87C
	public void .ctor() { }

	// RVA: 0x488B904 Offset: 0x488B904 VA: 0x488B904
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x488B950 Offset: 0x488B950 VA: 0x488B950
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x488B958 Offset: 0x488B958 VA: 0x488B958
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x488B960 Offset: 0x488B960 VA: 0x488B960
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

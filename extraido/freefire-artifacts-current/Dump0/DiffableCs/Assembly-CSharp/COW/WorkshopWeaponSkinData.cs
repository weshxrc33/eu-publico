// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopWeaponSkinData : CSVBaseData, IGetId // TypeDefIndex: 12137
{

	// Fields
	public uint ItemID; // 0x10
	public ResourceID PrefabID; // 0x14
	public bool IsObsolote; // 0x18
	public EResouceLevel ResouceLevel; // 0x1C
	public string NameKey; // 0x20
	public uint Type; // 0x28
	public string TypeNameKey; // 0x30

	// Methods

	// RVA: 0x533F5BC Offset: 0x533F5BC VA: 0x533F5BC Slot: 14
	public uint GetId() { }

	// RVA: 0x533F614 Offset: 0x533F614 VA: 0x533F614 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533F670 Offset: 0x533F670 VA: 0x533F670 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x533F944 Offset: 0x533F944 VA: 0x533F944
	public void .ctor() { }

	// RVA: 0x533F9CC Offset: 0x533F9CC VA: 0x533F9CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533FA18 Offset: 0x533FA18 VA: 0x533FA18
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

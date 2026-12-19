// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IPTagConfigData : CSVBaseData, IGetId // TypeDefIndex: 11598
{

	// Fields
	public uint ItemID; // 0x10
	public ResourceID IPTagIcon; // 0x14
	public uint IPPrivilegeId; // 0x18
	public bool IsHide; // 0x1C

	// Methods

	// RVA: 0x4B44CE8 Offset: 0x4B44CE8 VA: 0x4B44CE8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B44D44 Offset: 0x4B44D44 VA: 0x4B44D44 Slot: 14
	public uint GetId() { }

	// RVA: 0x4B44D9C Offset: 0x4B44D9C VA: 0x4B44D9C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4B44ED4 Offset: 0x4B44ED4 VA: 0x4B44ED4
	public void .ctor() { }

	// RVA: 0x4B44F5C Offset: 0x4B44F5C VA: 0x4B44F5C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B44FA8 Offset: 0x4B44FA8 VA: 0x4B44FA8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

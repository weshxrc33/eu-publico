// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IPPrivilegeTagData : CSVBaseData, IGetId // TypeDefIndex: 11597
{

	// Fields
	public uint IPPrivilegeId; // 0x10
	public string IPPrivilegeDesc; // 0x18

	// Methods

	// RVA: 0x4B449F0 Offset: 0x4B449F0 VA: 0x4B449F0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B44A4C Offset: 0x4B44A4C VA: 0x4B44A4C Slot: 14
	public uint GetId() { }

	// RVA: 0x4B44AA4 Offset: 0x4B44AA4 VA: 0x4B44AA4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4B44AFC Offset: 0x4B44AFC VA: 0x4B44AFC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4B44B54 Offset: 0x4B44B54 VA: 0x4B44B54 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4B44BFC Offset: 0x4B44BFC VA: 0x4B44BFC
	public void .ctor() { }

	// RVA: 0x4B44C84 Offset: 0x4B44C84 VA: 0x4B44C84
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B44CD0 Offset: 0x4B44CD0 VA: 0x4B44CD0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4B44CD8 Offset: 0x4B44CD8 VA: 0x4B44CD8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4B44CE0 Offset: 0x4B44CE0 VA: 0x4B44CE0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileModuleCDNData : CSVBaseData, IGetId // TypeDefIndex: 11806
{

	// Fields
	public string name; // 0x10
	public string Cdn; // 0x18
	public string desc; // 0x20
	public int id; // 0x28

	// Methods

	// RVA: 0x4F2EB54 Offset: 0x4F2EB54 VA: 0x4F2EB54 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2EBB0 Offset: 0x4F2EBB0 VA: 0x4F2EBB0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2EC08 Offset: 0x4F2EC08 VA: 0x4F2EC08 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2EC60 Offset: 0x4F2EC60 VA: 0x4F2EC60 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2ECB8 Offset: 0x4F2ECB8 VA: 0x4F2ECB8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2EDB8 Offset: 0x4F2EDB8 VA: 0x4F2EDB8
	public void .ctor() { }

	// RVA: 0x4F2EE40 Offset: 0x4F2EE40 VA: 0x4F2EE40
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2EE8C Offset: 0x4F2EE8C VA: 0x4F2EE8C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2EE94 Offset: 0x4F2EE94 VA: 0x4F2EE94
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2EE9C Offset: 0x4F2EE9C VA: 0x4F2EE9C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

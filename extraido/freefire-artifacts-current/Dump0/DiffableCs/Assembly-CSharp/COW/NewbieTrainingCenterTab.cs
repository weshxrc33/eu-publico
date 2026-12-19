// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewbieTrainingCenterTab : CSVBaseData, IGetId // TypeDefIndex: 11703
{

	// Fields
	public string Title; // 0x10
	public string Icon; // 0x18
	public string IconSelected; // 0x20
	public int TabOrder; // 0x28
	public uint Id; // 0x2C

	// Methods

	// RVA: 0x4DDD588 Offset: 0x4DDD588 VA: 0x4DDD588 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDD5E4 Offset: 0x4DDD5E4 VA: 0x4DDD5E4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDD63C Offset: 0x4DDD63C VA: 0x4DDD63C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDD694 Offset: 0x4DDD694 VA: 0x4DDD694 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDD6EC Offset: 0x4DDD6EC VA: 0x4DDD6EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDD810 Offset: 0x4DDD810 VA: 0x4DDD810
	public void .ctor() { }

	// RVA: 0x4DDD898 Offset: 0x4DDD898 VA: 0x4DDD898
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDD8E4 Offset: 0x4DDD8E4 VA: 0x4DDD8E4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDD8EC Offset: 0x4DDD8EC VA: 0x4DDD8EC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDD8F4 Offset: 0x4DDD8F4 VA: 0x4DDD8F4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

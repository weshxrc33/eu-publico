// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LUPCDNData : CSVBaseData, IGetId // TypeDefIndex: 11660
{

	// Fields
	public uint ID; // 0x10
	public string DES; // 0x18
	public string URL; // 0x20

	// Methods

	// RVA: 0x4CB9608 Offset: 0x4CB9608 VA: 0x4CB9608 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB9664 Offset: 0x4CB9664 VA: 0x4CB9664 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB96BC Offset: 0x4CB96BC VA: 0x4CB96BC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CB9714 Offset: 0x4CB9714 VA: 0x4CB9714 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CB976C Offset: 0x4CB976C VA: 0x4CB976C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB9840 Offset: 0x4CB9840 VA: 0x4CB9840
	public void .ctor() { }

	// RVA: 0x4CB98C8 Offset: 0x4CB98C8 VA: 0x4CB98C8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB9914 Offset: 0x4CB9914 VA: 0x4CB9914
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CB991C Offset: 0x4CB991C VA: 0x4CB991C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CB9924 Offset: 0x4CB9924 VA: 0x4CB9924
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

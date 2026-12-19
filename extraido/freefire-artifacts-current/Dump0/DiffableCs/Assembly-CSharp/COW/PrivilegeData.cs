// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PrivilegeData : CSVBaseData, IGetId // TypeDefIndex: 11802
{

	// Fields
	public uint PrivilegeID; // 0x10
	public uint Type; // 0x14
	public ResourceID ResourceID; // 0x18

	// Methods

	// RVA: 0x4F2DBBC Offset: 0x4F2DBBC VA: 0x4F2DBBC Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2DC14 Offset: 0x4F2DC14 VA: 0x4F2DC14 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2DC70 Offset: 0x4F2DC70 VA: 0x4F2DC70 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F2DE1C Offset: 0x4F2DE1C VA: 0x4F2DE1C
	public void .ctor() { }

	// RVA: 0x4F2DEA4 Offset: 0x4F2DEA4 VA: 0x4F2DEA4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2DEF0 Offset: 0x4F2DEF0 VA: 0x4F2DEF0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

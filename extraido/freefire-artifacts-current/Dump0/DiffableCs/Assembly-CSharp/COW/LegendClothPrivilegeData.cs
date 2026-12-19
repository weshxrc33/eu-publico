// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LegendClothPrivilegeData : CSVBaseData, IGetId // TypeDefIndex: 11618
{

	// Fields
	public uint Id; // 0x10
	public uint SortId; // 0x14
	public ResourceID Icon; // 0x18
	public string PrivilegeName; // 0x20
	public string PrivilegeDesc; // 0x28
	public uint Gopos; // 0x30
	public string SubGopos; // 0x38

	// Methods

	// RVA: 0x4CAB464 Offset: 0x4CAB464 VA: 0x4CAB464 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CAB4C0 Offset: 0x4CAB4C0 VA: 0x4CAB4C0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CAB518 Offset: 0x4CAB518 VA: 0x4CAB518 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CAB7B0 Offset: 0x4CAB7B0 VA: 0x4CAB7B0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CAB96C Offset: 0x4CAB96C VA: 0x4CAB96C
	public void .ctor() { }

	// RVA: 0x4CAB9F4 Offset: 0x4CAB9F4 VA: 0x4CAB9F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CABA40 Offset: 0x4CABA40 VA: 0x4CABA40
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4CABA48 Offset: 0x4CABA48 VA: 0x4CABA48
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadoutSupportBuffData : CSVBaseData, IGetId // TypeDefIndex: 11645
{

	// Fields
	public uint[] BuffECAID; // 0x10
	public string Sml_Desc; // 0x18
	public string Hint_Desc; // 0x20
	public string Desc; // 0x28
	public ResourceID Hint_icon; // 0x30
	public ResourceID Icon; // 0x34
	public uint Id; // 0x38

	// Methods

	// RVA: 0x4CB4564 Offset: 0x4CB4564 VA: 0x4CB4564 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB3EF0 Offset: 0x4CB3EF0 VA: 0x4CB3EF0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB45C0 Offset: 0x4CB45C0 VA: 0x4CB45C0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CB4618 Offset: 0x4CB4618 VA: 0x4CB4618 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CB4670 Offset: 0x4CB4670 VA: 0x4CB4670 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB47FC Offset: 0x4CB47FC VA: 0x4CB47FC
	public void .ctor() { }

	// RVA: 0x4CB4884 Offset: 0x4CB4884 VA: 0x4CB4884
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB48D0 Offset: 0x4CB48D0 VA: 0x4CB48D0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CB48D8 Offset: 0x4CB48D8 VA: 0x4CB48D8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CB48E0 Offset: 0x4CB48E0 VA: 0x4CB48E0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

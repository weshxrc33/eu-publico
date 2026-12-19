// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponboxSettingsData : CSVBaseData, IGetId // TypeDefIndex: 12028
{

	// Fields
	public uint item_id; // 0x10
	public bool adjusttag; // 0x14
	public string adjustment; // 0x18

	// Methods

	// RVA: 0x519B040 Offset: 0x519B040 VA: 0x519B040 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519B09C Offset: 0x519B09C VA: 0x519B09C Slot: 14
	public uint GetId() { }

	// RVA: 0x519B0F4 Offset: 0x519B0F4 VA: 0x519B0F4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x519B218 Offset: 0x519B218 VA: 0x519B218 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519B2B4 Offset: 0x519B2B4 VA: 0x519B2B4
	public void .ctor() { }

	// RVA: 0x519B33C Offset: 0x519B33C VA: 0x519B33C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519B388 Offset: 0x519B388 VA: 0x519B388
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x519B390 Offset: 0x519B390 VA: 0x519B390
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

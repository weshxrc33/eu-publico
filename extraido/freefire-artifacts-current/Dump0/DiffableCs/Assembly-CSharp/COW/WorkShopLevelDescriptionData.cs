// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopLevelDescriptionData : CSVBaseData // TypeDefIndex: 12100
{

	// Fields
	public uint ID; // 0x10
	public uint GameMode; // 0x14
	public uint Template; // 0x18
	public string TagText; // 0x20
	public string ImageUrl; // 0x28
	public ResourceID SettingDataResId; // 0x30
	public ResourceID VariableDataResId; // 0x34

	// Methods

	// RVA: 0x51AE5BC Offset: 0x51AE5BC VA: 0x51AE5BC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51AE618 Offset: 0x51AE618 VA: 0x51AE618 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51AE8D4 Offset: 0x51AE8D4 VA: 0x51AE8D4
	public void .ctor() { }

	// RVA: 0x51AE95C Offset: 0x51AE95C VA: 0x51AE95C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51AE9A8 Offset: 0x51AE9A8 VA: 0x51AE9A8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

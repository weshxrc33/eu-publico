// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesSpecialData : CSVBaseData, IGetId // TypeDefIndex: 11261
{

	// Fields
	public uint iID; // 0x10
	public uint avatarID; // 0x14
	public uint itemID; // 0x18
	public int recipeHashInLobby; // 0x1C
	public int recipeHashInGame; // 0x20
	public uint mappedItemID; // 0x24

	// Methods

	// RVA: 0x43EEA08 Offset: 0x43EEA08 VA: 0x43EEA08 Slot: 14
	public uint GetId() { }

	// RVA: 0x43EEA60 Offset: 0x43EEA60 VA: 0x43EEA60 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43EEABC Offset: 0x43EEABC VA: 0x43EEABC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43EECF8 Offset: 0x43EECF8 VA: 0x43EECF8
	public void .ctor() { }

	// RVA: 0x43EED80 Offset: 0x43EED80 VA: 0x43EED80
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43EEDCC Offset: 0x43EEDCC VA: 0x43EEDCC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

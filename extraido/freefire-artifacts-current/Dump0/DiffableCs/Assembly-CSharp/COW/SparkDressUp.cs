// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkDressUp : CSVBaseData, IGetId // TypeDefIndex: 11906
{

	// Fields
	public uint ID; // 0x10
	public uint StageID; // 0x14
	public uint Sort; // 0x18
	public ResourceID SortIcon; // 0x1C
	public ResourceID ResourceID; // 0x20
	public bool IsHideDuringAnim; // 0x24
	public bool IsHideHeadMaterial; // 0x25

	// Methods

	// RVA: 0x501AF54 Offset: 0x501AF54 VA: 0x501AF54 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501AFB0 Offset: 0x501AFB0 VA: 0x501AFB0 Slot: 14
	public uint GetId() { }

	// RVA: 0x501B008 Offset: 0x501B008 VA: 0x501B008 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501B060 Offset: 0x501B060 VA: 0x501B060 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501B0B8 Offset: 0x501B0B8 VA: 0x501B0B8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501B24C Offset: 0x501B24C VA: 0x501B24C
	public void .ctor() { }

	// RVA: 0x501B2D4 Offset: 0x501B2D4 VA: 0x501B2D4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501B320 Offset: 0x501B320 VA: 0x501B320
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501B328 Offset: 0x501B328 VA: 0x501B328
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501B330 Offset: 0x501B330 VA: 0x501B330
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

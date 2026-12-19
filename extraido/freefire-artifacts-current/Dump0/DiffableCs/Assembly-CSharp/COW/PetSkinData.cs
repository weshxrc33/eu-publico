// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetSkinData : CSVBaseData // TypeDefIndex: 11782
{

	// Fields
	public uint SkinID; // 0x10
	public int PetID; // 0x14
	public int PetLevel; // 0x18
	public ResourceID UISkinPrefab; // 0x1C
	public ResourceID IngameSkinPrefab; // 0x20
	public ResourceID IngameSkinPrefab3P; // 0x24
	public ResourceID IngameSkinPrefabMode; // 0x28
	public ResourceID IngameSkinPrefab3PMode; // 0x2C
	public bool OverrideShowHideEffect; // 0x30
	public ResourceID ShowHideEffect; // 0x34

	// Methods

	// RVA: 0x4F28B48 Offset: 0x4F28B48 VA: 0x4F28B48 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F28BA4 Offset: 0x4F28BA4 VA: 0x4F28BA4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F28FD8 Offset: 0x4F28FD8 VA: 0x4F28FD8
	public void .ctor() { }

	// RVA: 0x4F29060 Offset: 0x4F29060 VA: 0x4F29060
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F290AC Offset: 0x4F290AC VA: 0x4F290AC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StartUpShaderWarmupConfig : CSVBaseData, IGetId // TypeDefIndex: 11920
{

	// Fields
	public string Platform; // 0x10
	public uint ID; // 0x18
	public int LOD; // 0x1C
	public int Shadows; // 0x20
	public ResourceID ShaderVariantName; // 0x24

	// Methods

	// RVA: 0x501D970 Offset: 0x501D970 VA: 0x501D970 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501D9CC Offset: 0x501D9CC VA: 0x501D9CC Slot: 14
	public uint GetId() { }

	// RVA: 0x501DA24 Offset: 0x501DA24 VA: 0x501DA24 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501DA7C Offset: 0x501DA7C VA: 0x501DA7C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501DAD4 Offset: 0x501DAD4 VA: 0x501DAD4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501DC38 Offset: 0x501DC38 VA: 0x501DC38
	public void .ctor() { }

	// RVA: 0x501DCC0 Offset: 0x501DCC0 VA: 0x501DCC0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501DD0C Offset: 0x501DD0C VA: 0x501DD0C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501DD14 Offset: 0x501DD14 VA: 0x501DD14
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501DD1C Offset: 0x501DD1C VA: 0x501DD1C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

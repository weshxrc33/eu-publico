// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TechBuildObjParamConfigData : CSVBaseData, IGetId // TypeDefIndex: 11936
{

	// Fields
	public uint ID; // 0x10
	public uint ConstructionObjType; // 0x14
	public ResourceID ConstructionIcon; // 0x18
	public ResourceID ConstructionSmallIcon; // 0x1C
	public string ConstructionTitle; // 0x20
	public string ConstructionDesc; // 0x28
	public string ConstructionDescCS; // 0x30

	// Methods

	// RVA: 0x50D364C Offset: 0x50D364C VA: 0x50D364C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D36A8 Offset: 0x50D36A8 VA: 0x50D36A8 Slot: 14
	public uint GetId() { }

	// RVA: 0x50D3700 Offset: 0x50D3700 VA: 0x50D3700 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D3758 Offset: 0x50D3758 VA: 0x50D3758 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D37B0 Offset: 0x50D37B0 VA: 0x50D37B0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D396C Offset: 0x50D396C VA: 0x50D396C
	public void .ctor() { }

	// RVA: 0x50D39F4 Offset: 0x50D39F4 VA: 0x50D39F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D3A40 Offset: 0x50D3A40 VA: 0x50D3A40
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D3A48 Offset: 0x50D3A48 VA: 0x50D3A48
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D3A50 Offset: 0x50D3A50 VA: 0x50D3A50
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

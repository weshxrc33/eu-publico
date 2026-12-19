// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentPrompt : CSVBaseData, IGetId // TypeDefIndex: 11798
{

	// Fields
	public uint[] RecType; // 0x10
	public string lang; // 0x18
	public string prompt; // 0x20
	public string cdn; // 0x28
	public string key; // 0x30
	public uint Type; // 0x38
	public uint Jump; // 0x3C
	public uint id; // 0x40
	public uint SubType; // 0x44
	public uint AudioType; // 0x48

	// Methods

	// RVA: 0x4F2D04C Offset: 0x4F2D04C VA: 0x4F2D04C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2D0A8 Offset: 0x4F2D0A8 VA: 0x4F2D0A8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2D100 Offset: 0x4F2D100 VA: 0x4F2D100 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2D158 Offset: 0x4F2D158 VA: 0x4F2D158 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2D1B0 Offset: 0x4F2D1B0 VA: 0x4F2D1B0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2D380 Offset: 0x4F2D380 VA: 0x4F2D380
	public void .ctor() { }

	// RVA: 0x4F2D408 Offset: 0x4F2D408 VA: 0x4F2D408
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2D454 Offset: 0x4F2D454 VA: 0x4F2D454
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2D45C Offset: 0x4F2D45C VA: 0x4F2D45C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2D464 Offset: 0x4F2D464 VA: 0x4F2D464
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

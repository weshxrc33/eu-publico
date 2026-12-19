// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameShaderWarmupConfig : CSVBaseData, IGetId // TypeDefIndex: 11582
{

	// Fields
	public string GameMode; // 0x10
	public int LOD; // 0x18
	public int Shadows; // 0x1C
	public ResourceID ShaderVariantName; // 0x20
	public int MapID; // 0x24
	public int ID; // 0x28
	public int EGamePlayOpen; // 0x2C

	// Methods

	// RVA: 0x4B3F3F0 Offset: 0x4B3F3F0 VA: 0x4B3F3F0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B3F44C Offset: 0x4B3F44C VA: 0x4B3F44C Slot: 14
	public uint GetId() { }

	// RVA: 0x4B3F4A4 Offset: 0x4B3F4A4 VA: 0x4B3F4A4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4B3F4FC Offset: 0x4B3F4FC VA: 0x4B3F4FC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4B3F554 Offset: 0x4B3F554 VA: 0x4B3F554 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4B3F700 Offset: 0x4B3F700 VA: 0x4B3F700
	public void .ctor() { }

	// RVA: 0x4B3F788 Offset: 0x4B3F788 VA: 0x4B3F788
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B3F7D4 Offset: 0x4B3F7D4 VA: 0x4B3F7D4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4B3F7DC Offset: 0x4B3F7DC VA: 0x4B3F7DC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4B3F7E4 Offset: 0x4B3F7E4 VA: 0x4B3F7E4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

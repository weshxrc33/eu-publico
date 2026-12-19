// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ActivityBuildMapConfig : CSVBaseData, IGetId // TypeDefIndex: 11222
{

	// Fields
	public string ActivityType; // 0x10
	public string MapNamePosOverrideData; // 0x18
	public string AreaNameRes; // 0x20
	public string BRMiniMapRes; // 0x28
	public uint ID; // 0x30
	public uint MapID; // 0x34

	// Methods

	// RVA: 0x42E5138 Offset: 0x42E5138 VA: 0x42E5138 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E5194 Offset: 0x42E5194 VA: 0x42E5194 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E51EC Offset: 0x42E51EC VA: 0x42E51EC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E5244 Offset: 0x42E5244 VA: 0x42E5244 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E529C Offset: 0x42E529C VA: 0x42E529C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E53E8 Offset: 0x42E53E8 VA: 0x42E53E8
	public void .ctor() { }

	// RVA: 0x42E5470 Offset: 0x42E5470 VA: 0x42E5470
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E54BC Offset: 0x42E54BC VA: 0x42E54BC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E54C4 Offset: 0x42E54C4 VA: 0x42E54C4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E54CC Offset: 0x42E54CC VA: 0x42E54CC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

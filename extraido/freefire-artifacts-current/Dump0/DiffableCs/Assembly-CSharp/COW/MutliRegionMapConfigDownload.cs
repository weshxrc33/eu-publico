// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MutliRegionMapConfigDownload : CSVBaseData, IGetId // TypeDefIndex: 11697
{

	// Fields
	public string Region; // 0x10
	public string CheckEndTime; // 0x18
	public string CheckStartTime; // 0x20
	public string DownloadEndTime; // 0x28
	public string DownloadStartTime; // 0x30
	public ResourceID[] MapRegionDLC; // 0x38
	public uint OptionalRedefID; // 0x40
	public uint MapID; // 0x44
	public uint ID; // 0x48

	// Methods

	// RVA: 0x4DDBEC4 Offset: 0x4DDBEC4 VA: 0x4DDBEC4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDBF20 Offset: 0x4DDBF20 VA: 0x4DDBF20 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDBF78 Offset: 0x4DDBF78 VA: 0x4DDBF78 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDBFD0 Offset: 0x4DDBFD0 VA: 0x4DDBFD0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDC028 Offset: 0x4DDC028 VA: 0x4DDC028 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDC254 Offset: 0x4DDC254 VA: 0x4DDC254
	public void .ctor() { }

	// RVA: 0x4DDC2DC Offset: 0x4DDC2DC VA: 0x4DDC2DC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDC328 Offset: 0x4DDC328 VA: 0x4DDC328
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDC330 Offset: 0x4DDC330 VA: 0x4DDC330
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDC338 Offset: 0x4DDC338 VA: 0x4DDC338
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

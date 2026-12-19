// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisKeyConnectData : CSVBaseData, IGetId // TypeDefIndex: 11526
{

	// Fields
	public uint id; // 0x10
	public string key; // 0x18

	// Methods

	// RVA: 0x49BF178 Offset: 0x49BF178 VA: 0x49BF178 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BF1D4 Offset: 0x49BF1D4 VA: 0x49BF1D4 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BF22C Offset: 0x49BF22C VA: 0x49BF22C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BF284 Offset: 0x49BF284 VA: 0x49BF284 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BF2DC Offset: 0x49BF2DC VA: 0x49BF2DC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BF384 Offset: 0x49BF384 VA: 0x49BF384
	public void .ctor() { }

	// RVA: 0x49BF40C Offset: 0x49BF40C VA: 0x49BF40C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BF458 Offset: 0x49BF458 VA: 0x49BF458
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BF460 Offset: 0x49BF460 VA: 0x49BF460
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BF468 Offset: 0x49BF468 VA: 0x49BF468
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

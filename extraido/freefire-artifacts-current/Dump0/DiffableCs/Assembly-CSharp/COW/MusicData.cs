// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MusicData : CSVBaseData, IGetId // TypeDefIndex: 11694
{

	// Fields
	public ResourceID MusicResId; // 0x10
	public uint iID; // 0x14
	public uint IsIP; // 0x18
	public uint SortId; // 0x1C

	// Methods

	// RVA: 0x4DDB44C Offset: 0x4DDB44C VA: 0x4DDB44C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDB4A8 Offset: 0x4DDB4A8 VA: 0x4DDB4A8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDB500 Offset: 0x4DDB500 VA: 0x4DDB500 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDB558 Offset: 0x4DDB558 VA: 0x4DDB558 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDB5B0 Offset: 0x4DDB5B0 VA: 0x4DDB5B0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDB6EC Offset: 0x4DDB6EC VA: 0x4DDB6EC
	public void .ctor() { }

	// RVA: 0x4DDB774 Offset: 0x4DDB774 VA: 0x4DDB774
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDB7C0 Offset: 0x4DDB7C0 VA: 0x4DDB7C0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDB7C8 Offset: 0x4DDB7C8 VA: 0x4DDB7C8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDB7D0 Offset: 0x4DDB7D0 VA: 0x4DDB7D0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

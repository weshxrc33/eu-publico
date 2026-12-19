// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisConsumableData : CSVBaseData, IGetId // TypeDefIndex: 11523
{

	// Fields
	public uint id; // 0x10
	public float dmg_inc; // 0x14
	public float bite_armor; // 0x18

	// Methods

	// RVA: 0x49BE7A4 Offset: 0x49BE7A4 VA: 0x49BE7A4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BE800 Offset: 0x49BE800 VA: 0x49BE800 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BE858 Offset: 0x49BE858 VA: 0x49BE858 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BE8B0 Offset: 0x49BE8B0 VA: 0x49BE8B0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BE908 Offset: 0x49BE908 VA: 0x49BE908 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BE9C8 Offset: 0x49BE9C8 VA: 0x49BE9C8
	public void .ctor() { }

	// RVA: 0x49BEA50 Offset: 0x49BEA50 VA: 0x49BEA50
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BEA9C Offset: 0x49BEA9C VA: 0x49BEA9C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BEAA4 Offset: 0x49BEAA4 VA: 0x49BEAA4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BEAAC Offset: 0x49BEAAC VA: 0x49BEAAC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

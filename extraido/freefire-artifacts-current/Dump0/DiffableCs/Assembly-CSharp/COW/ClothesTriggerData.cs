// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesTriggerData : CSVBaseData, IGetId // TypeDefIndex: 11325
{

	// Fields
	public uint[] TriggerID; // 0x10
	public uint[] MultiStateTriggerID; // 0x18
	public float MultiStateTransTime; // 0x20
	public uint MultiState; // 0x24
	public uint ID; // 0x28
	public ResourceID IngameFemaleSkeletonAnimation; // 0x2C
	public ResourceID IngameMaleSkeletonAnimation; // 0x30
	public ResourceID FemaleSkeletonAnimation; // 0x34
	public ResourceID MaleSkeletonAnimation; // 0x38
	public bool HideResidentEffect; // 0x3C

	// Methods

	// RVA: 0x451A91C Offset: 0x451A91C VA: 0x451A91C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451A978 Offset: 0x451A978 VA: 0x451A978 Slot: 14
	public uint GetId() { }

	// RVA: 0x451A9D0 Offset: 0x451A9D0 VA: 0x451A9D0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451AA28 Offset: 0x451AA28 VA: 0x451AA28 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451AA80 Offset: 0x451AA80 VA: 0x451AA80 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451AC74 Offset: 0x451AC74 VA: 0x451AC74
	public void .ctor() { }

	// RVA: 0x451ACFC Offset: 0x451ACFC VA: 0x451ACFC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451AD48 Offset: 0x451AD48 VA: 0x451AD48
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451AD50 Offset: 0x451AD50 VA: 0x451AD50
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x451AD58 Offset: 0x451AD58 VA: 0x451AD58
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

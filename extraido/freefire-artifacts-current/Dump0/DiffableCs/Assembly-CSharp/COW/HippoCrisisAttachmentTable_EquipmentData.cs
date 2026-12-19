// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisAttachmentTable_EquipmentData : CSVBaseData, IGetId // TypeDefIndex: 11522
{

	// Fields
	public uint id; // 0x10
	public float bite_resist; // 0x14
	public int durability_loss_reduction; // 0x18

	// Methods

	// RVA: 0x49BE494 Offset: 0x49BE494 VA: 0x49BE494 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BE4F0 Offset: 0x49BE4F0 VA: 0x49BE4F0 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BE548 Offset: 0x49BE548 VA: 0x49BE548 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BE5A0 Offset: 0x49BE5A0 VA: 0x49BE5A0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BE5F8 Offset: 0x49BE5F8 VA: 0x49BE5F8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BE6B8 Offset: 0x49BE6B8 VA: 0x49BE6B8
	public void .ctor() { }

	// RVA: 0x49BE740 Offset: 0x49BE740 VA: 0x49BE740
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BE78C Offset: 0x49BE78C VA: 0x49BE78C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BE794 Offset: 0x49BE794 VA: 0x49BE794
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BE79C Offset: 0x49BE79C VA: 0x49BE79C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

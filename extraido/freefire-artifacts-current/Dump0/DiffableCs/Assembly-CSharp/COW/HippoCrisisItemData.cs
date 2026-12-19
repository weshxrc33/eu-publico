// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisItemData : CSVBaseData, IGetId // TypeDefIndex: 11525
{

	// Fields
	public uint id; // 0x10
	public uint Weight; // 0x14
	public uint SellPrice; // 0x18
	public int[] CanEquipSlots; // 0x20
	public bool CanInSafeBox; // 0x28
	public uint VirtualParamVal; // 0x2C
	public uint PurchasePlusCnt; // 0x30
	public uint BuyPrice; // 0x34
	public string ItemApplicationShowKay; // 0x38

	// Methods

	// RVA: 0x49BEDA4 Offset: 0x49BEDA4 VA: 0x49BEDA4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BEE00 Offset: 0x49BEE00 VA: 0x49BEE00 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BEE58 Offset: 0x49BEE58 VA: 0x49BEE58 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BEEB0 Offset: 0x49BEEB0 VA: 0x49BEEB0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BEF08 Offset: 0x49BEF08 VA: 0x49BEF08 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BF08C Offset: 0x49BF08C VA: 0x49BF08C
	public void .ctor() { }

	// RVA: 0x49BF114 Offset: 0x49BF114 VA: 0x49BF114
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BF160 Offset: 0x49BF160 VA: 0x49BF160
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BF168 Offset: 0x49BF168 VA: 0x49BF168
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BF170 Offset: 0x49BF170 VA: 0x49BF170
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

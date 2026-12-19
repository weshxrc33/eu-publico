// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PayItemDisplay_iOS_Data : CSVBaseData // TypeDefIndex: 11749
{

	// Fields
	public ResourceID ResourceId; // 0x10
	public string ItemIdentifier; // 0x18
	public string CostString; // 0x20
	public string ResourceName; // 0x28
	public string CdnUrlKey; // 0x30
	public string CostCurrency; // 0x38
	public int VirtualCurrencyAmount; // 0x40
	public float CostAmount; // 0x44
	public int BonusVirtualCurrencyAmount; // 0x48
	public int FirstTimeBonusVirtualCurrencyAmount; // 0x4C

	// Methods

	// RVA: 0x4DEBF18 Offset: 0x4DEBF18 VA: 0x4DEBF18 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DEBF88 Offset: 0x4DEBF88 VA: 0x4DEBF88 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DEC1F4 Offset: 0x4DEC1F4 VA: 0x4DEC1F4
	public void .ctor() { }

	// RVA: 0x4DEC27C Offset: 0x4DEC27C VA: 0x4DEC27C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DEC2C8 Offset: 0x4DEC2C8 VA: 0x4DEC2C8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

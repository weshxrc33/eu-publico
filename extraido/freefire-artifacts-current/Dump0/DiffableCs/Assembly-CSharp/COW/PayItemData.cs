// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PayItemData // TypeDefIndex: 24569
{

	// Fields
	public string ItemIdentifier; // 0x10
	public int VirtualCurrencyCount; // 0x18
	public int BonusVirtualCurrencyCount; // 0x1C
	public int PromotionVirtualCurrencyCount; // 0x20
	public double CostAmount; // 0x28
	public string CostString; // 0x30
	public string CdnUrl; // 0x38
	public string ResourceName; // 0x40
	public ResourceID ResourceId; // 0x48
	public Subscription Subscription; // 0x50
	public long RebateId; // 0x58

	// Methods

	// RVA: 0x44558E4 Offset: 0x44558E4 VA: 0x44558E4
	public static string Brief(PayItemData data) { }

	// RVA: 0x4455E80 Offset: 0x4455E80 VA: 0x4455E80
	public static string Detail(PayItemData data) { }

	// RVA: 0x445679C Offset: 0x445679C VA: 0x445679C
	public void .ctor() { }
}

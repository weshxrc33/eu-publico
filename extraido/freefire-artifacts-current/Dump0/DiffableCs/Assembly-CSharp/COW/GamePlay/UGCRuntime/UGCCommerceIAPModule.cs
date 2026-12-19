// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCCommerceIAPModule : IUGCModule // TypeDefIndex: 38258
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private UIModelUGCCommerceIAP m_CommerceIAPModel; // 0x18
	private bool m_PurchaseRegionSwitch; // 0x20

	// Methods

	// RVA: 0x6EF5F7C Offset: 0x6EF5F7C VA: 0x6EF5F7C
	public UGCCommerceIAPModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6EF6204 Offset: 0x6EF6204 VA: 0x6EF6204 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6EF62E4 Offset: 0x6EF62E4 VA: 0x6EF62E4 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6EF6348 Offset: 0x6EF6348 VA: 0x6EF6348 Slot: 6
	public void Destroy() { }

	// RVA: 0x6EF63BC Offset: 0x6EF63BC VA: 0x6EF63BC
	public void OpenPremiumStore() { }

	// RVA: 0x6EF6564 Offset: 0x6EF6564 VA: 0x6EF6564
	public void OpenPremiumPurchase(string itemCode, int count) { }

	// RVA: 0x6EF64A4 Offset: 0x6EF64A4 VA: 0x6EF64A4
	public bool IsPurchaseRegionOpen() { }

	// RVA: 0x6EF6670 Offset: 0x6EF6670 VA: 0x6EF6670
	public void .ctor() { }
}

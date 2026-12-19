// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINoneItemPurchaseController : UIPopupWindowController // TypeDefIndex: 17656
{

	// Fields
	private UINoneItemPurchaseView m_View; // 0xF0
	private Action m_SuccessCallback; // 0xF8
	private UIModelUser m_ModelUser; // 0x100
	private UIModelMall m_ModelMall; // 0x108
	private EInventory.CurrencyType m_CurrencyType; // 0x110
	private uint m_Price; // 0x114

	// Methods

	// RVA: 0x23CCA80 Offset: 0x23CCA80 VA: 0x23CCA80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23CCDA0 Offset: 0x23CCDA0 VA: 0x23CCDA0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x23CCE04 Offset: 0x23CCE04 VA: 0x23CCE04
	public static ResourceID GetResourceID() { }

	// RVA: 0x23CCEB0 Offset: 0x23CCEB0 VA: 0x23CCEB0
	private void OnGemsPurchaseBtnClick() { }

	// RVA: 0x23CCFB4 Offset: 0x23CCFB4 VA: 0x23CCFB4
	private void OnGoldPurchaseBtnClick() { }

	// RVA: 0x23CD014 Offset: 0x23CD014 VA: 0x23CD014
	public void SetData(EInventory.CurrencyType costType, uint price, string desLabel, Action successCallback, string titleKey = "") { }

	// RVA: 0x23CCF10 Offset: 0x23CCF10 VA: 0x23CCF10
	private void PurchaseItem() { }

	// RVA: 0x23CD284 Offset: 0x23CD284 VA: 0x23CD284
	public void .ctor() { }

	// RVA: 0x23CD28C Offset: 0x23CD28C VA: 0x23CD28C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23CD294 Offset: 0x23CD294 VA: 0x23CD294
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

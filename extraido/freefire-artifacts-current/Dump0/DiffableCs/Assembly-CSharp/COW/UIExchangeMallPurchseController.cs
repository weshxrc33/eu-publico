// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIExchangeMallPurchseController : UIMallPurchaseBaseController // TypeDefIndex: 17646
{

	// Fields
	protected ExchangeStoreItemDesc m_ExchangeStoreItem; // 0x150
	private UIExchangeMallPurchseController.EFromType m_EntryFrom; // 0x158

	// Properties
	protected override int ItemCount { get; set; }

	// Methods

	// RVA: 0x23A6BC4 Offset: 0x23A6BC4 VA: 0x23A6BC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x23A4034 Offset: 0x23A4034 VA: 0x23A4034 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23A496C Offset: 0x23A496C VA: 0x23A496C Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x23A3DE8 Offset: 0x23A3DE8 VA: 0x23A3DE8 Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x23A6C70 Offset: 0x23A6C70 VA: 0x23A6C70
	protected void OnExchangeBtnClick() { }

	// RVA: 0x23A42A4 Offset: 0x23A42A4 VA: 0x23A42A4 Slot: 83
	public virtual void RefreshData(ExchangeStoreItemDesc exchangeStoreItem, UIExchangeMallPurchseController.EFromType entryFrom = 1) { }

	// RVA: 0x23A47C0 Offset: 0x23A47C0 VA: 0x23A47C0
	protected void SetExchangeIcon(UISprite sprite) { }

	// RVA: 0x23A4904 Offset: 0x23A4904 VA: 0x23A4904
	public void .ctor() { }

	// RVA: 0x23A6D70 Offset: 0x23A6D70 VA: 0x23A6D70
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }

	// RVA: 0x23A6D78 Offset: 0x23A6D78 VA: 0x23A6D78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23A6D80 Offset: 0x23A6D80 VA: 0x23A6D80
	public int <>iFixBaseProxy_get_ItemCount() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFromType // TypeDefIndex: 17645
{

	// Fields
	public int value__; // 0x0
	public const UIExchangeMallPurchseController.EFromType NONE = 0;
	public const UIExchangeMallPurchseController.EFromType MALL = 1;
	public const UIExchangeMallPurchseController.EFromType EXCHANGE_POP = 2;
}

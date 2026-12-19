// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCHudInternalPurchaseConfirmController : UIMallPurchaseBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19497
{

	// Fields
	private UIModelUGCCommerceIAP m_Model; // 0x150
	private WorkshopProductInfo m_Data; // 0x158
	private string m_ItemCode; // 0x160
	private int m_ItemCount; // 0x168
	private static readonly Color32 m_PurchaseLimitedTextColor; // 0x0
	private static readonly Color32 m_TextGreyColor; // 0x4
	private bool m_NoProductTipsShown; // 0x16C

	// Methods

	// RVA: 0x2BFDBD8 Offset: 0x2BFDBD8 VA: 0x2BFDBD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BFDC84 Offset: 0x2BFDC84 VA: 0x2BFDC84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BFDF50 Offset: 0x2BFDF50 VA: 0x2BFDF50
	public void RecordPageOpenLog(EUGCCommerceIAPLogInfo logInfo) { }

	// RVA: 0x2BFE010 Offset: 0x2BFE010 VA: 0x2BFE010 Slot: 28
	protected override void OnUIOpen() { }

	[IDTag(0)]
	// RVA: 0x2BFE234 Offset: 0x2BFE234 VA: 0x2BFE234
	public void SetViewData(string itemCode, int count) { }

	// RVA: 0x2BFE2D4 Offset: 0x2BFE2D4 VA: 0x2BFE2D4
	public void SetViewState(bool messageWindow, bool empty) { }

	[IDTag(1)]
	// RVA: 0x2BFE45C Offset: 0x2BFE45C VA: 0x2BFE45C
	public void SetViewData(WorkshopProductInfo data, int count = 1) { }

	// RVA: 0x2BFEDC4 Offset: 0x2BFEDC4 VA: 0x2BFEDC4
	private void HandleSpecialProductStatus() { }

	// RVA: 0x2BFF27C Offset: 0x2BFF27C VA: 0x2BFF27C
	public void SetConfirmBtnState(bool enable) { }

	// RVA: 0x2BFF358 Offset: 0x2BFF358 VA: 0x2BFF358
	private void OnUGCTokenPurchaseBtnClick() { }

	// RVA: 0x2BFF914 Offset: 0x2BFF914 VA: 0x2BFF914
	private bool CanAffordPurchase() { }

	// RVA: 0x2BFF848 Offset: 0x2BFF848 VA: 0x2BFF848
	private bool IsProductNotListed() { }

	// RVA: 0x2BFF1F4 Offset: 0x2BFF1F4 VA: 0x2BFF1F4
	private bool IsProductSoldOut() { }

	// RVA: 0x2BFF998 Offset: 0x2BFF998 VA: 0x2BFF998
	public uint GetTotalPrice() { }

	// RVA: 0x2BFFCC8 Offset: 0x2BFFCC8 VA: 0x2BFFCC8
	public void OnBtnClose() { }

	// RVA: 0x2BFFD54 Offset: 0x2BFFD54 VA: 0x2BFFD54
	public void CloseByEvent() { }

	// RVA: 0x2BFE94C Offset: 0x2BFE94C VA: 0x2BFE94C
	private void InitItemInfoForUGC(BaseItemInfo baseItemInfo) { }

	// RVA: 0x2BFEB80 Offset: 0x2BFEB80 VA: 0x2BFEB80
	private void ShowLimitedPurchaseAsItem(uint limited_purchase_times, uint account_purchase_times) { }

	// RVA: 0x2BFFDB8 Offset: 0x2BFFDB8 VA: 0x2BFFDB8 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x2BFFE68 Offset: 0x2BFFE68 VA: 0x2BFFE68
	public void RefreshViewData() { }

	// RVA: 0x2BFFEE0 Offset: 0x2BFFEE0 VA: 0x2BFFEE0 Slot: 83
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C00100 Offset: 0x2C00100 VA: 0x2C00100 Slot: 84
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C0018C Offset: 0x2C0018C VA: 0x2C0018C
	public void .ctor() { }

	// RVA: 0x2C00194 Offset: 0x2C00194 VA: 0x2C00194
	private static void .cctor() { }

	// RVA: 0x2C001FC Offset: 0x2C001FC VA: 0x2C001FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C00204 Offset: 0x2C00204 VA: 0x2C00204
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2C0020C Offset: 0x2C0020C VA: 0x2C0020C
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCHudInternalPurchaseExchangeController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19501
{

	// Fields
	private UIUGCHudInternalPurchaseExchangeView m_View; // 0xF0
	private UIModelUGCCommerceIAP m_Model; // 0xF8
	private UIModelUser m_ModelUser; // 0x100
	private uint m_TokenID; // 0x108
	private uint m_Count; // 0x10C
	private uint m_Price; // 0x110
	private WorkshopProductInfo m_Data; // 0x118
	private uint m_ExchangeCount; // 0x120
	private EUGCCommerceIAPLogInfo m_PageOpenLogInfo; // 0x124

	// Methods

	// RVA: 0x2C03084 Offset: 0x2C03084 VA: 0x2C03084
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C03138 Offset: 0x2C03138 VA: 0x2C03138 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C03470 Offset: 0x2C03470 VA: 0x2C03470 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2BFFA5C Offset: 0x2BFFA5C VA: 0x2BFFA5C
	public void RecordPageOpenLog(EUGCCommerceIAPLogInfo logInfo) { }

	// RVA: 0x2BFFB34 Offset: 0x2BFFB34 VA: 0x2BFFB34
	public void SetViewData(uint count, uint price, WorkshopProductInfo data) { }

	// RVA: 0x2C03694 Offset: 0x2C03694 VA: 0x2C03694
	public void RefreshViewData() { }

	// RVA: 0x2C039D0 Offset: 0x2C039D0 VA: 0x2C039D0
	private void OnConfirmBtnClick() { }

	// RVA: 0x2C03D08 Offset: 0x2C03D08 VA: 0x2C03D08
	private EInsufficientDiamondsGotoType GetInsufficientDiamondsGotoType() { }

	// RVA: 0x2C03DBC Offset: 0x2C03DBC VA: 0x2C03DBC
	public void OnBtnClose() { }

	// RVA: 0x2C03E80 Offset: 0x2C03E80 VA: 0x2C03E80
	public void CloseByEvent() { }

	// RVA: 0x2C03EE4 Offset: 0x2C03EE4 VA: 0x2C03EE4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C03FE8 Offset: 0x2C03FE8 VA: 0x2C03FE8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C040A4 Offset: 0x2C040A4 VA: 0x2C040A4
	public void .ctor() { }

	// RVA: 0x2C040AC Offset: 0x2C040AC VA: 0x2C040AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C040B4 Offset: 0x2C040B4 VA: 0x2C040B4
	public void <>iFixBaseProxy_OnUIOpen() { }
}

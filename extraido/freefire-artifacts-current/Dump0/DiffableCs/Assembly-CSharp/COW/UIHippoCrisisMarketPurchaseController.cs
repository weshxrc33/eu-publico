// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisMarketPurchaseController : UIPopupWindowController // TypeDefIndex: 16960
{

	// Fields
	private UIHippoCrisisMarketPurchaseView m_View; // 0xF0
	private HippoCrisisStoreItemData m_StoreItemData; // 0xF8
	private CHJDJHMPOJG m_ItemData; // 0x100
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x108
	private bool m_CanMatPurchageSuccess; // 0x110
	private bool m_IsStack; // 0x111
	private uint m_PurchaseCnt; // 0x114
	private uint m_MaxCanPurchaseCnt; // 0x118
	private const uint MaxDefaultPurchaseCnt = 10000;
	private uint m_NumPlusNum; // 0x11C
	private EHippoCrisisPurchaseMethod m_PurchaseMethod; // 0x120
	private bool m_EquipImmediately; // 0x124
	private EHippoInventory.EquipType m_PurchaseDest; // 0x128
	private uint m_PurchaseToSlot; // 0x12C
	private uint m_OperationType; // 0x130
	private uint m_AttachmentPurchaseToSlot; // 0x134
	private ulong m_TargetSlotUniqueId; // 0x138

	// Methods

	// RVA: 0x201EF34 Offset: 0x201EF34 VA: 0x201EF34
	public static ResourceID GetResourceID() { }

	// RVA: 0x201EFE0 Offset: 0x201EFE0 VA: 0x201EFE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x201F4E4 Offset: 0x201F4E4 VA: 0x201F4E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x201F548 Offset: 0x201F548 VA: 0x201F548
	private void OnExchangeBtnClick() { }

	// RVA: 0x201F968 Offset: 0x201F968 VA: 0x201F968
	private void OnCancelBtnClick() { }

	// RVA: 0x201F9CC Offset: 0x201F9CC VA: 0x201F9CC
	private void OnMoneyPurchaseBtnClick() { }

	// RVA: 0x201FB68 Offset: 0x201FB68 VA: 0x201FB68
	private void OnMinusBtnClick() { }

	// RVA: 0x201FE20 Offset: 0x201FE20 VA: 0x201FE20
	private void OnPlusBtnClick() { }

	// RVA: 0x201FFF0 Offset: 0x201FFF0 VA: 0x201FFF0
	private void OnNumPlusBtnClick() { }

	// RVA: 0x20202C8 Offset: 0x20202C8 VA: 0x20202C8
	private void OnSliderValueChange() { }

	// RVA: 0x201FDC0 Offset: 0x201FDC0 VA: 0x201FDC0
	private void SetModifyBtnView() { }

	// RVA: 0x20204B8 Offset: 0x20204B8 VA: 0x20204B8
	private void SetMinBtnView() { }

	// RVA: 0x20205C8 Offset: 0x20205C8 VA: 0x20205C8
	private void SetPlusBtnView() { }

	// RVA: 0x2020730 Offset: 0x2020730 VA: 0x2020730
	private void CalculateMaxAndMinCnt(uint price, uint weight) { }

	// RVA: 0x2020A50 Offset: 0x2020A50 VA: 0x2020A50
	public void SetMarketPurchaseView(HippoCrisisStoreItemData storeData, bool needEquipImmediately = false, EHippoInventory.EquipType purchaseDest = 0, uint purchaseDestSlot = 0, uint operationType = 0, ulong targetSlotUniqueId = 0, uint attachmentDestSlot = 0) { }

	// RVA: 0x202147C Offset: 0x202147C VA: 0x202147C
	private void EnableInputCnt() { }

	// RVA: 0x201FCF0 Offset: 0x201FCF0 VA: 0x201FCF0
	private void RefreshCountInput() { }

	// RVA: 0x20216D4 Offset: 0x20216D4 VA: 0x20216D4
	private void OnCountInputSubmit() { }

	// RVA: 0x2021940 Offset: 0x2021940 VA: 0x2021940
	private void OnCountInputChanged() { }

	// RVA: 0x2020D34 Offset: 0x2020D34 VA: 0x2020D34
	private void SetMoneyUseView() { }

	// RVA: 0x2021064 Offset: 0x2021064 VA: 0x2021064
	private void SetMaterialExchangeView() { }

	// RVA: 0x201F6DC Offset: 0x201F6DC VA: 0x201F6DC
	private void RequestPurchase() { }

	// RVA: 0x2021BD4 Offset: 0x2021BD4 VA: 0x2021BD4
	public void .ctor() { }

	// RVA: 0x2021BE8 Offset: 0x2021BE8 VA: 0x2021BE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2021BF0 Offset: 0x2021BF0 VA: 0x2021BF0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
